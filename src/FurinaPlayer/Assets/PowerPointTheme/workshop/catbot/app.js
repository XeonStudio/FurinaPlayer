/*
# CatBot:3 Audio Visualizer

Original Canvas renderer and Action List algorithms: CatBot:3.
Source: https://catbot-3.com/pages/tools/audio-visualizer/
Retrieved: 2026-10-01. Original source hashes are recorded in SOURCES.json.

The FurinaPlayer project owner reports the author has granted permission to integrate
this work into FurinaPlayer. This is a project-specific permission record, not a claim
that the upstream project has a public open-source license. Original rights
remain with CatBot:3. No broader sublicensing permission is asserted here.

Changes: split rendering and action functions into responsibility modules;
replace standalone browser audio playback with the FurinaPlayer sandbox bridge;
adapt host lyrics; restore the original waveform/RMS algorithms in an isolated
host analysis worker; provide Web Audio-compatible FFT display frames, settings
and lifecycle cleanup. No upstream songs, artwork,
site analytics, export dependencies or proprietary C4 font are included.

Outfit font: the exact OUTFIT-VARIABLEFONT_WGHT.TTF served by the author's site,
retrieved 2026-10-01 and losslessly converted to WOFF2 using wawoff2 2.0.1
(build tool only). Outfit Project Authors; SIL Open Font License 1.1, bundled
in ui/font-licenses.json. Original source hashes are in SOURCES.json.
Noto Sans SC: Google Fonts v40, SIL Open Font License 1.1, bundled in the same
license file. Unicode subsets load only when required by the displayed text.
Noto subsets are unchanged WOFF2 distributions; Outfit outlines are unchanged
by the format conversion. No remote font requests at runtime.

1.1.1 FurinaPlayer integration changes: real accessible transport hit targets and
anonymous-session control support; paused-state repaint fix. At the user's
request, Outfit is also used for numeric readouts and labels instead of the
upstream monospace fallback. Chinese/Japanese glyphs retain Noto Sans SC fallback.

*/
"use strict";
(() => {
  // workshop/apple-music-lyrics/src/bridge.js
  var HostBridge = class {
    constructor(post2) {
      this.post = post2;
      this.nextId = 0;
      this.pending = /* @__PURE__ */ new Map();
      this.queue = [];
      this.running = false;
      this.closed = false;
    }
    request(command2, payload = {}, timeoutMs = 5e3) {
      if (this.closed) return Promise.reject(new Error("closed"));
      if (this.pending.size >= 8) return Promise.reject(new Error("busy"));
      return new Promise((resolve, reject) => {
        const requestId = String(++this.nextId);
        const timer = setTimeout(() => {
          this.pending.delete(requestId);
          reject(new Error("timeout"));
        }, Math.max(5e3, Math.min(3e4, timeoutMs)));
        this.pending.set(requestId, { resolve, reject, timer });
        this.post({ type: "furinaplayer:stage-ui:command", requestId, command: command2, payload });
      });
    }
    control(command2, payload = {}, valid = () => true) {
      if (this.closed || this.queue.length >= 8) return Promise.reject(new Error("busy"));
      return new Promise((resolve, reject) => {
        this.queue.push({ command: command2, payload, valid, resolve, reject });
        this.drain();
      });
    }
    async drain() {
      if (this.running) return;
      this.running = true;
      while (this.queue.length && !this.closed) {
        const item = this.queue.shift();
        try {
          if (!item.valid()) throw new Error("track-changed");
          item.resolve(await this.request(item.command, item.payload));
        } catch (error) {
          item.reject(error);
        }
      }
      this.running = false;
    }
    receive(message) {
      const request = this.pending.get(message.requestId);
      if (!request) return;
      clearTimeout(request.timer);
      this.pending.delete(message.requestId);
      if (message.ok) request.resolve(message.value);
      else request.reject(new Error(message.error || "command-failed"));
    }
    dispose() {
      this.closed = true;
      for (const request of this.pending.values()) {
        clearTimeout(request.timer);
        request.reject(new Error("closed"));
      }
      for (const item of this.queue) item.reject(new Error("closed"));
      this.pending.clear();
      this.queue.length = 0;
    }
  };

  // workshop/catbot-audio/src/upstream/actions-common.js
  var clamp = (n, a, b) => Math.max(a, Math.min(b, n));
  var pad2 = (n) => String(Math.floor(n)).padStart(2, "0");
  function normalize01(value, lo, hi) {
    return clamp((value - lo) / Math.max(1e-4, hi - lo), 0, 1);
  }
  function smoothstep(edge0, edge1, value) {
    const t2 = normalize01(value, edge0, edge1);
    return t2 * t2 * (3 - 2 * t2);
  }
  var ACTION_COLOR_SLOTS = ["bg", "primary", "accent", "ink"];
  var ACTION_GLOW_SLOT_NUMBERS = Object.freeze({ 1: "bg", 2: "primary", 3: "accent", 4: "ink" });
  var ACTION_DEFAULT_GLOW_SLOTS = Object.freeze(["primary", "accent"]);
  var ACTION_EFFECT_NAMES = /* @__PURE__ */ new Set(["blur", "motion-blur", "exposure", "glow", "shake-x", "shake-y", "shake-zoom"]);
  var ACTION_EFFECT_DEFAULTS = {
    blur: { duration: "1", amount: "35" },
    "motion-blur": { duration: "1", amount: "30" },
    exposure: { duration: "1", amount: "28" },
    glow: { duration: "1", amount: "65", colors: "2,3" },
    "shake-x": { duration: "0.35", amount: "28", count: "4" },
    "shake-y": { duration: "0.35", amount: "28", count: "4" },
    "shake-zoom": { duration: "0.35", amount: "30", count: "4" }
  };
  var MASH_CARD = { x: 20, y: 650, w: 702, h: 196, cut: 20, gap: 24, intro: 0.56, outro: 0.42 };
  var INTRO_DEFAULT_DURATION = 5;
  var fmtPreciseTime = (seconds) => {
    const safe = Math.max(0, Number(seconds) || 0);
    const totalMs = Math.round(safe * 1e3);
    const ms = totalMs % 1e3;
    const totalSeconds = Math.floor(totalMs / 1e3);
    const s = totalSeconds % 60;
    const totalMinutes = Math.floor(totalSeconds / 60);
    const m = totalMinutes % 60;
    const h = Math.floor(totalMinutes / 60);
    const body = h ? `${h}:${pad2(m)}:${pad2(s)}` : `${pad2(m)}:${pad2(s)}`;
    return `${body}.${String(ms).padStart(3, "0")}`;
  };
  var EFFECT_MAX_BLUR_PX = 36;
  var EFFECT_MAX_SHAKE_PX = 80;
  var EFFECT_MAX_SHAKE_ZOOM = 60;

  // workshop/catbot-audio/src/upstream/actions-colors.js
  function hexToRgb(hex) {
    const m = /^#?([0-9a-f]{6})$/i.exec(String(hex || "").trim());
    if (!m) return null;
    const n = parseInt(m[1], 16);
    return { r: n >> 16 & 255, g: n >> 8 & 255, b: n & 255 };
  }
  function normalizeHexColor(value) {
    const raw = String(value || "").trim();
    const short = /^#?([0-9a-f]{3})$/i.exec(raw);
    if (short) {
      return `#${short[1].split("").map((ch) => ch + ch).join("")}`.toUpperCase();
    }
    const long = /^#?([0-9a-f]{6})$/i.exec(raw);
    return long ? `#${long[1]}`.toUpperCase() : "";
  }
  function mixHex(a, b, amount) {
    const ca = hexToRgb(a);
    const cb = hexToRgb(b);
    if (!ca || !cb) return amount >= 1 ? b : a;
    const t2 = clamp(amount, 0, 1);
    const toHex = (n) => Math.round(n).toString(16).padStart(2, "0");
    return `#${toHex(ca.r + (cb.r - ca.r) * t2)}${toHex(ca.g + (cb.g - ca.g) * t2)}${toHex(ca.b + (cb.b - ca.b) * t2)}`.toUpperCase();
  }
  function mixColorSlots(from, to, amount) {
    const out = {};
    for (const slot of ACTION_COLOR_SLOTS) out[slot] = mixHex(from[slot], to[slot], amount);
    return out;
  }

  // workshop/catbot-audio/src/upstream/actions-grammar.js
  function tokenizeActionLine(line) {
    const tokens = [];
    const re = /([^\s"'=]+=)?("(?:[^"\\]*(?:\\.[^"\\]*)*)"|'(?:[^'\\]*(?:\\.[^'\\]*)*)')|[^\s]+/g;
    let m = null;
    while (m = re.exec(line)) {
      const quoted = m[2];
      if (quoted != null) {
        const inner = quoted.slice(1, -1).replace(/\\(.)/g, "$1");
        tokens.push((m[1] || "") + inner);
      } else {
        tokens.push(m[0]);
      }
    }
    return tokens;
  }
  function parseActionArgs(tokens) {
    const args = {};
    const positionals = [];
    for (const token of tokens) {
      const eq = token.indexOf("=");
      if (eq > 0) {
        args[token.slice(0, eq).trim().toLowerCase()] = token.slice(eq + 1).trim();
      } else {
        positionals.push(token);
      }
    }
    return { args, positionals };
  }
  function parseTimestamp(value) {
    const raw = String(value || "").trim();
    if (!raw) return NaN;
    if (/^\d+(?:\.\d+)?$/.test(raw)) return Number(raw);
    const parts = raw.split(":");
    if (parts.length < 2 || parts.length > 3) return NaN;
    const seconds = Number(parts.pop());
    const minutes = Number(parts.pop());
    const hours = parts.length ? Number(parts.pop()) : 0;
    if (![seconds, minutes, hours].every(Number.isFinite)) return NaN;
    if (seconds < 0 || seconds >= 60 || minutes < 0 || minutes >= 60 || hours < 0) return NaN;
    return hours * 3600 + minutes * 60 + seconds;
  }
  function readNumber(args, keys, fallback = NaN) {
    for (const key of keys) {
      if (args[key] == null || args[key] === "") continue;
      const n = Number(args[key]);
      if (Number.isFinite(n)) return n;
    }
    return fallback;
  }
  function readPositiveDuration(args, fallback) {
    const value = readNumber(args, ["duration", "dur", "len"], fallback);
    return Number.isFinite(value) && value > 0 ? value : fallback;
  }
  function readBoolean(value) {
    if (value == null || value === "") return null;
    const normalized = String(value).trim().toLowerCase();
    if (normalized === "true") return true;
    if (normalized === "false") return false;
    return void 0;
  }
  function subtitleSplitParams(args, line, errors, warnings) {
    const parsedSplit = readBoolean(args.split);
    if (parsedSplit === void 0) {
      errors.push({ line, message: `Subtitle split must be true or false, received "${args.split}".` });
      return null;
    }
    const split = parsedSplit ?? false;
    const roleValue = String(args.role || "").trim().toLowerCase();
    const role = roleValue === "main" || roleValue === "sub" ? roleValue : "";
    if (roleValue && !role) warnings.push({ line, message: `Subtitle role "${args.role}" is invalid; use main or sub.` });
    if (!split && roleValue) warnings.push({ line, message: "Subtitle role is ignored unless split=true." });
    if (split && !role) warnings.push({ line, message: "Subtitle split=true needs role=main or role=sub; rendering as a normal subtitle." });
    return {
      x: readNumber(args, ["x"], 0.5),
      y: readNumber(args, ["y"], 0.95),
      split: split && Boolean(role),
      role: split ? role : ""
    };
  }
  function normalizeEffectName(value) {
    const name = String(value || "").trim().toLowerCase();
    if (name === "gaussian-blur" || name === "gaussian") return "blur";
    if (name === "motion" || name === "motionblur") return "motion-blur";
    if (name === "shake-horizontal") return "shake-x";
    if (name === "shake-vertical") return "shake-y";
    if (name === "shake-z" || name === "zoom-shake") return "shake-zoom";
    return name;
  }
  function normalizeGlowSlots(value) {
    const aliases = { background: "bg", navy: "primary", mustard: "accent", black: "ink" };
    const slots = [];
    for (const token of String(value || "").toLowerCase().split(/[\s,]+/).filter(Boolean)) {
      const slot = ACTION_GLOW_SLOT_NUMBERS[token] || aliases[token] || token;
      if (ACTION_COLOR_SLOTS.includes(slot) && !slots.includes(slot)) slots.push(slot);
    }
    return slots;
  }
  function parseFlatActionList(text, songDuration = 0, sourceLineNumbers = null) {
    const actions = [];
    const errors = [];
    const warnings = [];
    const lines = String(text || "").split(/\r?\n/);
    for (let index = 0; index < lines.length; index++) {
      const rawLine = lines[index];
      const raw = rawLine.trim();
      const line = sourceLineNumbers?.[index] ?? index + 1;
      if (!raw || raw.startsWith("#")) continue;
      const tokens = tokenizeActionLine(raw);
      if (tokens.length < 2) {
        errors.push({ line, message: "Expected: timestamp action ..." });
        continue;
      }
      const time = parseTimestamp(tokens[0]);
      if (!Number.isFinite(time) || time < 0) {
        errors.push({ line, message: `Invalid timestamp "${tokens[0]}".` });
        continue;
      }
      if (songDuration > 0 && time > songDuration + 1e-3) {
        warnings.push({ line, message: `${fmtPreciseTime(time)} is outside the current audio duration ${fmtPreciseTime(songDuration)}.` });
      }
      const actionName = normalizeEffectName(tokens[1]);
      const { args, positionals } = parseActionArgs(tokens.slice(2));
      const base = { time, line, raw };
      if (actionName === "bpm") {
        const bpm = Number(positionals[0] ?? args.bpm ?? args.value);
        if (!Number.isFinite(bpm) || bpm <= 0) {
          errors.push({ line, message: "BPM action needs a positive number." });
          continue;
        }
        actions.push({ ...base, type: "bpm", bpm: clamp(bpm, 1, 999) });
        continue;
      }
      if (actionName === "color" || actionName === "palette") {
        const colors = {};
        for (const slot of ACTION_COLOR_SLOTS) {
          const hex = normalizeHexColor(args[slot]);
          if (hex) colors[slot] = hex;
          else if (args[slot]) errors.push({ line, message: `Invalid ${slot} color "${args[slot]}".` });
        }
        if (!Object.keys(colors).length) {
          errors.push({ line, message: "Color action needs at least one slot, such as primary=#F2D15B." });
          continue;
        }
        actions.push({ ...base, type: "color", colors, duration: Math.max(0, readNumber(args, ["duration", "dur"], 0)) });
        continue;
      }
      if (actionName === "genre") {
        const value = (args.genre || args.name || args.value || positionals.join(" ")).trim();
        if (!value) {
          errors.push({ line, message: 'Genre action needs name="...".' });
          continue;
        }
        actions.push({ ...base, type: "genre", genre: value });
        continue;
      }
      if (actionName === "intro") {
        const duration = readPositiveDuration(args, INTRO_DEFAULT_DURATION);
        const blur = clamp(readNumber(args, ["blur", "amount", "radius"], 0), 0, 100);
        actions.push({ ...base, type: "intro", duration, params: { blur: Math.max(0, blur) } });
        if (blur > 0) {
          actions.push({
            ...base,
            type: "effect",
            effect: "blur",
            scope: "background",
            duration,
            params: { amount: blur },
            raw: `${raw} [intro blur]`
          });
        }
        continue;
      }
      if (actionName === "text") {
        const textValue = args.text || args.label || positionals.join(" ");
        if (!textValue) {
          errors.push({ line, message: 'Text action needs text="...".' });
          continue;
        }
        actions.push({
          ...base,
          type: "text",
          duration: readPositiveDuration(args, 3),
          text: textValue,
          params: {
            x: readNumber(args, ["x"], 0.5),
            y: readNumber(args, ["y"], 0.5),
            size: readNumber(args, ["size"], 86),
            align: args.align || "center"
          }
        });
        continue;
      }
      if (actionName === "subtitle" || actionName === "sub") {
        const textValue = args.text || args.label || positionals.join(" ");
        if (!textValue) {
          errors.push({ line, message: 'Subtitle action needs text="...".' });
          continue;
        }
        const params = subtitleSplitParams(args, line, errors, warnings);
        if (!params) continue;
        actions.push({
          ...base,
          type: "subtitle",
          duration: readPositiveDuration(args, 4),
          text: textValue,
          params
        });
        continue;
      }
      if (actionName === "mash" || actionName === "mashcard") {
        const animTime = MASH_CARD.intro + MASH_CARD.outro;
        const durationArg = readNumber(args, ["duration", "dur", "len"], NaN);
        const holdArg = readNumber(args, ["hold"], NaN);
        const hold = Number.isFinite(durationArg) && durationArg > 0 ? Math.max(0, durationArg - animTime) : Number.isFinite(holdArg) && holdArg > 0 ? holdArg : 3;
        actions.push({
          ...base,
          type: "mash",
          hold,
          duration: animTime + hold,
          title: args.title || positionals[0] || "Untitled sample",
          author: args.author || args.artist || positionals[1] || "--",
          origin: args.origin || args.from || positionals.slice(2).join(" ") || "--"
        });
        continue;
      }
      if (actionName === "effect" || ACTION_EFFECT_NAMES.has(actionName)) {
        const effect = normalizeEffectName(actionName === "effect" ? positionals.shift() || args.type || args.effect || args.name : actionName);
        if (!ACTION_EFFECT_NAMES.has(effect)) {
          errors.push({ line, message: `Unknown effect "${effect || "(missing)"}".` });
          continue;
        }
        const amountFallback = Number(ACTION_EFFECT_DEFAULTS[effect]?.amount) || 30;
        const amount = clamp(
          readNumber(args, ["amount", "strength", "radius", "blur"], Number(positionals[0]) || amountFallback),
          effect === "exposure" ? -100 : 0,
          100
        );
        if (effect.startsWith("shake-")) {
          let duration = readPositiveDuration(args, Number(ACTION_EFFECT_DEFAULTS[effect].duration) || 0.35);
          const countRaw = readNumber(args, ["count", "times", "n"], NaN);
          let count = Number.isFinite(countRaw) ? clamp(Math.round(countRaw), 1, 999) : 4;
          let bpm = readNumber(args, ["bpm"], NaN);
          const legacyHz = readNumber(args, ["hz", "rate"], NaN);
          if (Number.isFinite(legacyHz) && legacyHz > 0 && !Number.isFinite(bpm) && !Number.isFinite(countRaw)) {
            bpm = legacyHz * 60;
            count = clamp(Math.max(1, Math.round(duration * legacyHz)), 1, 999);
            duration = 1 / legacyHz;
          }
          actions.push({
            ...base,
            type: "effect",
            effect,
            duration,
            params: {
              amount,
              count,
              bpm: Number.isFinite(bpm) && bpm > 0 ? clamp(bpm, 1, 999) : null
            }
          });
          continue;
        }
        const glowTargetArg = args.colors ?? args.color ?? args.slots ?? args.objects;
        const parsedGlowSlots = effect === "glow" ? normalizeGlowSlots(glowTargetArg) : [];
        if (effect === "glow" && glowTargetArg != null && !parsedGlowSlots.length) {
          warnings.push({ line, message: `Glow colors "${glowTargetArg}" are invalid; using 2,3.` });
        }
        actions.push({
          ...base,
          type: "effect",
          effect,
          duration: readPositiveDuration(args, 1),
          params: {
            amount,
            angle: readNumber(args, ["angle"], 0),
            ...effect === "glow" ? {
              glowSlots: parsedGlowSlots.length ? parsedGlowSlots : [...ACTION_DEFAULT_GLOW_SLOTS]
            } : {}
          }
        });
        continue;
      }
      errors.push({ line, message: `Unknown action "${tokens[1]}".` });
    }
    actions.sort((a, b) => a.time - b.time || a.line - b.line);
    return { actions, errors, warnings };
  }

  // workshop/catbot-audio/src/upstream/actions-batches.js
  var BATCH_NAME_RE = /^[A-Za-z][A-Za-z0-9_-]*$/;
  var BATCH_CALL_SUBTITLE_ARGS = /* @__PURE__ */ new Set(["split", "role", "x", "y"]);
  function cloneBatchAction(action, { time, line, raw, batchName, batchOffset, batchOrder, callParams = null }) {
    const params = action.params ? {
      ...action.params,
      ...Array.isArray(action.params.glowSlots) ? { glowSlots: [...action.params.glowSlots] } : {}
    } : null;
    if (action.type === "subtitle" && callParams) {
      if (callParams.x != null) params.x = callParams.x;
      if (callParams.y != null) params.y = callParams.y;
      if (callParams.split != null) params.split = callParams.split;
      if (callParams.role != null) params.role = callParams.role;
      if (params.split !== true || !["main", "sub"].includes(params.role)) {
        params.split = false;
        params.role = "";
      }
    }
    return {
      ...action,
      time,
      line,
      raw,
      batchName,
      batchOffset,
      batchOrder,
      ...action.colors ? { colors: { ...action.colors } } : {},
      ...params ? { params } : {}
    };
  }
  function withWorkspace(value, workspace, annotateWorkspace) {
    return annotateWorkspace ? { ...value, workspace } : value;
  }
  function parseBatchCall(entry, errors, warnings, annotateWorkspace) {
    const { tokens, line, workspace } = entry;
    const issue = (value) => withWorkspace(value, workspace, annotateWorkspace);
    const time = parseTimestamp(tokens[0]);
    if (!Number.isFinite(time) || time < 0) {
      errors.push(issue({ line, message: `Invalid timestamp "${tokens[0]}".` }));
      return null;
    }
    const name = tokens[2] || "";
    const { args, positionals } = parseActionArgs(tokens.slice(3));
    if (!BATCH_NAME_RE.test(name) || positionals.length) {
      errors.push(issue({ line, message: "Batch call needs exactly one valid batch name, followed only by key=value parameters." }));
      return null;
    }
    const unknown = Object.keys(args).filter((key) => !BATCH_CALL_SUBTITLE_ARGS.has(key));
    if (unknown.length) {
      errors.push(issue({ line, message: `Unknown batch call parameter "${unknown[0]}".` }));
      return null;
    }
    const callParams = {};
    if (args.x != null) {
      const x = Number(args.x);
      if (!Number.isFinite(x)) errors.push(issue({ line, message: `Batch call x must be a number, received "${args.x}".` }));
      else callParams.x = x;
    }
    if (args.y != null) {
      const y = Number(args.y);
      if (!Number.isFinite(y)) errors.push(issue({ line, message: `Batch call y must be a number, received "${args.y}".` }));
      else callParams.y = y;
    }
    const split = readBoolean(args.split);
    if (split === void 0) errors.push(issue({ line, message: `Batch call split must be true or false, received "${args.split}".` }));
    else if (split != null) callParams.split = split;
    const roleValue = String(args.role || "").trim().toLowerCase();
    const role = roleValue === "main" || roleValue === "sub" ? roleValue : "";
    if (roleValue && !role) warnings.push(issue({ line, message: `Batch call role "${args.role}" is invalid; use main or sub.` }));
    if (role) callParams.role = role;
    if (split === false && roleValue) warnings.push(issue({ line, message: "Batch call role is ignored because split=false." }));
    if (split === true && !role) warnings.push(issue({ line, message: "Batch call split=true needs role=main or role=sub; subtitles render normally." }));
    if (split !== true) delete callParams.role;
    if (split === true && !role) callParams.split = false;
    if (errors.some((error) => error.line === line && (!annotateWorkspace || error.workspace === workspace))) return null;
    return { time, name, callParams };
  }
  function parseActionSources(sources, songDuration = 0, annotateWorkspace = false) {
    const actions = [];
    const errors = [];
    const warnings = [];
    const definitions = /* @__PURE__ */ new Map();
    const batches = [];
    const topLevel = [];
    for (const source of sources) {
      const lines = String(source.text || "").split(/\r?\n/);
      const workspace = source.workspace;
      const issue = (value) => withWorkspace(value, workspace, annotateWorkspace);
      for (let index = 0; index < lines.length; index += 1) {
        const rawLine = lines[index];
        const raw = rawLine.trim();
        const line = index + 1;
        if (!/^batch\b/i.test(raw)) {
          topLevel.push({ rawLine, raw, line, workspace, definitionsOnly: source.definitionsOnly });
          continue;
        }
        const header = /^batch\s+([A-Za-z][A-Za-z0-9_-]*)\s*\{\s*$/i.exec(raw);
        if (!header) {
          errors.push(issue({ line, message: "Malformed batch definition. Expected: batch Name {" }));
          if (raw.includes("{")) {
            while (index + 1 < lines.length && lines[index + 1].trim() !== "}") index += 1;
            if (index + 1 < lines.length) index += 1;
          }
          continue;
        }
        const name = header[1];
        const key = name.toLowerCase();
        const duplicate = definitions.has(key);
        if (duplicate) errors.push(issue({ line, message: `Duplicate batch "${name}".` }));
        const children = [];
        let closed = false;
        for (index += 1; index < lines.length; index += 1) {
          const childRawLine = lines[index];
          const childRaw = childRawLine.trim();
          const childLine = index + 1;
          if (childRaw === "}") {
            closed = true;
            break;
          }
          if (!childRaw || childRaw.startsWith("#")) continue;
          if (/^batch\b/i.test(childRaw)) {
            errors.push(issue({ line: childLine, message: `Nested batch definitions are not allowed inside "${name}".` }));
            continue;
          }
          const childMatch = /^\+([^\s]+)\s+(.+)$/.exec(childRaw);
          if (!childMatch) {
            errors.push(issue({ line: childLine, message: `Batch "${name}" actions need a +relative timestamp.` }));
            continue;
          }
          const offset = parseTimestamp(childMatch[1]);
          if (!Number.isFinite(offset) || offset < 0) {
            errors.push(issue({ line: childLine, message: `Invalid batch offset "+${childMatch[1]}".` }));
            continue;
          }
          const body = childMatch[2].trim();
          if (/^call\b/i.test(body)) {
            errors.push(issue({ line: childLine, message: `Nested batch calls are not allowed inside "${name}".` }));
            continue;
          }
          const parsed = parseFlatActionList(`${fmtPreciseTime(offset)} ${body}`, 0, [childLine]);
          errors.push(...parsed.errors.map((value) => issue(value)));
          warnings.push(...parsed.warnings.map((value) => issue(value)));
          if (!parsed.errors.length && parsed.actions.length) {
            for (const action of parsed.actions) {
              action.raw = `${childRaw}${action.raw?.includes("[intro blur]") ? " [intro blur]" : ""}`;
            }
            children.push({ offset, line: childLine, raw: childRaw, actions: parsed.actions });
          }
        }
        if (!closed) {
          errors.push(issue({ line, message: `Batch "${name}" is missing its closing }.` }));
          break;
        }
        if (!children.length) errors.push(issue({ line, message: `Batch "${name}" must contain at least one valid action.` }));
        if (!duplicate) {
          const definition = { name, key, line, workspace, children };
          definitions.set(key, definition);
          batches.push({
            name,
            line,
            ...annotateWorkspace ? { workspace } : {},
            children: children.map((child) => ({ offset: child.offset, line: child.line, actionCount: child.actions.length }))
          });
        }
      }
    }
    const calls = [];
    for (const source of sources) {
      const flatLines = [];
      const flatLineNumbers = [];
      const entries = topLevel.filter((entry) => entry.workspace === source.workspace);
      for (const entry of entries) {
        if (!entry.raw || entry.raw.startsWith("#")) continue;
        if (entry.definitionsOnly) {
          errors.push(withWorkspace({ line: entry.line, message: "Workspace 2 accepts batch definitions and comments only." }, entry.workspace, annotateWorkspace));
          continue;
        }
        const tokens = tokenizeActionLine(entry.raw);
        if (tokens.length >= 2 && String(tokens[1]).toLowerCase() === "call") calls.push({ ...entry, tokens });
        else {
          flatLines.push(entry.rawLine);
          flatLineNumbers.push(entry.line);
        }
      }
      const flat = parseFlatActionList(flatLines.join("\n"), songDuration, flatLineNumbers);
      errors.push(...flat.errors.map((value) => withWorkspace(value, source.workspace, annotateWorkspace)));
      warnings.push(...flat.warnings.map((value) => withWorkspace(value, source.workspace, annotateWorkspace)));
      for (const action of flat.actions) actions.push(annotateWorkspace ? { ...action, workspace: source.workspace } : action);
    }
    for (const call of calls) {
      const parsedCall = parseBatchCall(call, errors, warnings, annotateWorkspace);
      if (!parsedCall) continue;
      const { time, name, callParams } = parsedCall;
      const definition = definitions.get(name.toLowerCase());
      if (!definition) {
        errors.push(withWorkspace({ line: call.line, message: `Unknown batch "${name}".` }, call.workspace, annotateWorkspace));
        continue;
      }
      let order = 0;
      for (const child of definition.children) {
        const actionTime = time + child.offset;
        if (songDuration > 0 && actionTime > songDuration + 1e-3) {
          warnings.push(withWorkspace({
            line: call.line,
            message: `${fmtPreciseTime(actionTime)} from batch "${definition.name}" is outside the current audio duration ${fmtPreciseTime(songDuration)}.`
          }, call.workspace, annotateWorkspace));
        }
        for (const template of child.actions) {
          const expanded = cloneBatchAction(template, {
            time: actionTime,
            line: call.line,
            raw: `${call.raw} -> ${child.raw}${template.raw?.includes("[intro blur]") ? " [intro blur]" : ""}`,
            batchName: definition.name,
            batchOffset: child.offset,
            batchOrder: order,
            callParams
          });
          actions.push(annotateWorkspace ? { ...expanded, workspace: call.workspace, definitionWorkspace: definition.workspace } : expanded);
          order += 1;
        }
      }
    }
    appendAmbiguousSubtitleWarnings(actions, warnings, annotateWorkspace);
    actions.sort((a, b) => a.time - b.time || a.line - b.line || (a.batchOrder ?? -1) - (b.batchOrder ?? -1));
    errors.sort((a, b) => (a.workspace || 0) - (b.workspace || 0) || a.line - b.line);
    warnings.sort((a, b) => (a.workspace || 0) - (b.workspace || 0) || a.line - b.line);
    return { actions, errors, warnings, batches };
  }
  function parseActionList(text, songDuration = 0) {
    return parseActionSources([{ text, workspace: 1, definitionsOnly: false }], songDuration, false);
  }

  // workshop/catbot-audio/src/upstream/actions-subtitles.js
  function subtitleTimeKey(action) {
    return Math.round((Number(action?.time) || 0) * 1e3);
  }
  function appendAmbiguousSubtitleWarnings(actions, warnings, annotateWorkspace) {
    const groups = /* @__PURE__ */ new Map();
    for (const action of actions) {
      if (action.type !== "subtitle" || action.params?.split !== true) continue;
      const key = subtitleTimeKey(action);
      const group = groups.get(key) || [];
      group.push(action);
      groups.set(key, group);
    }
    for (const group of groups.values()) {
      const mains = group.filter((action2) => action2.params?.role === "main");
      const subs = group.filter((action2) => action2.params?.role === "sub");
      if (mains.length <= 1 && subs.length <= 1) continue;
      const action = group[0];
      warnings.push(withWorkspace({
        line: action.line,
        message: "Split subtitles at the same timestamp need exactly one main and one sub role; ambiguous entries render independently."
      }, action.workspace, annotateWorkspace));
    }
  }
  function resolveSubtitlePresentation(actions = [], time = 0, { presorted = false } = {}) {
    const subtitles = presorted ? actions : actions.filter((action) => action?.type === "subtitle" && Number.isFinite(Number(action.time))).sort((a, b) => subtitleTimeKey(a) - subtitleTimeKey(b) || (a.line || 0) - (b.line || 0) || (a.batchOrder ?? -1) - (b.batchOrder ?? -1));
    if (!subtitles.length) return { timestampMs: null, nextTime: Infinity, items: [] };
    const groups = [];
    for (const action of subtitles) {
      const timestampMs = subtitleTimeKey(action);
      const last = groups[groups.length - 1];
      if (last?.timestampMs === timestampMs) last.actions.push(action);
      else groups.push({ timestampMs, actions: [action] });
    }
    let activeTimestampMs = null;
    let activeGroupIndex = -1;
    for (let index = 0; index < groups.length; index += 1) {
      const { timestampMs, actions: group2 } = groups[index];
      if (timestampMs > Math.round(time * 1e3)) break;
      const nextTimestampMs2 = groups[index + 1]?.timestampMs ?? Infinity;
      const groupActive = group2.some((action) => {
        const naturalEnd = Number(action.time) + Math.max(0.01, Number(action.duration) || 4);
        const effectiveEnd2 = Math.min(naturalEnd, nextTimestampMs2 / 1e3);
        return time >= Number(action.time) && time < effectiveEnd2;
      });
      if (groupActive) {
        activeTimestampMs = timestampMs;
        activeGroupIndex = index;
      }
    }
    if (activeTimestampMs == null) return { timestampMs: null, nextTime: Infinity, items: [] };
    const nextTimestampMs = groups[activeGroupIndex + 1]?.timestampMs ?? Infinity;
    const group = groups[activeGroupIndex].actions;
    const mains = group.filter((action) => action.params?.split === true && action.params?.role === "main");
    const subs = group.filter((action) => action.params?.split === true && action.params?.role === "sub");
    const paired = mains.length === 1 && subs.length === 1 ? /* @__PURE__ */ new Set([mains[0], subs[0]]) : /* @__PURE__ */ new Set();
    const effectiveEnd = (action) => Math.min(
      Number(action.time) + Math.max(0.01, Number(action.duration) || 4),
      nextTimestampMs / 1e3
    );
    const items = [];
    if (paired.size) {
      items.push({ type: "split", main: mains[0], sub: subs[0], effectiveEnd: Math.min(effectiveEnd(mains[0]), effectiveEnd(subs[0])) });
    }
    for (const action of group) {
      if (!paired.has(action)) items.push({ type: "single", action, effectiveEnd: effectiveEnd(action) });
    }
    return { timestampMs: activeTimestampMs, nextTime: nextTimestampMs / 1e3, items };
  }

  // workshop/catbot-audio/src/upstream/actions-tempo.js
  function parseBpmValue(value) {
    const parsed = Number(value);
    return Number.isFinite(parsed) && parsed > 0 ? parsed : 0;
  }
  function getBpmAtTime(time, fallbackBpm, bpmTimeline = []) {
    const fallback = parseBpmValue(fallbackBpm);
    if (!Array.isArray(bpmTimeline) || !bpmTimeline.length) return fallback;
    let current = fallback;
    for (const point of bpmTimeline) {
      if (!point || typeof point.time !== "number") continue;
      if (point.time > time) break;
      const next = parseBpmValue(point.bpm);
      if (next > 0) current = next;
    }
    return current;
  }
  function buildTempoSegments(state2) {
    const points = (state2.bpmTimeline || []).filter((p) => Number.isFinite(p.time) && parseBpmValue(p.bpm) > 0).sort((a, b) => a.time - b.time);
    const segments = [];
    let bpm = parseBpmValue(state2.bpm);
    let start = 0;
    let beat = 0;
    segments.push({ time: 0, bpm, beat });
    for (const point of points) {
      const t2 = Math.max(0, point.time);
      if (t2 < start) continue;
      if (bpm > 0) beat += (t2 - start) * bpm / 60;
      bpm = parseBpmValue(point.bpm);
      start = t2;
      segments.push({ time: t2, bpm, beat });
    }
    return segments;
  }
  function getTempoStateAtTime(state2, time) {
    const segments = buildTempoSegments(state2);
    let segment = segments[0] || { time: 0, bpm: 0, beat: 0 };
    for (const candidate of segments) {
      if (candidate.time > time) break;
      segment = candidate;
    }
    const bpm = parseBpmValue(segment.bpm);
    const beat = segment.beat + (bpm > 0 ? (time - segment.time) * bpm / 60 : 0);
    return { bpm, beat, segment };
  }
  function bpmMotionPosition(state2, time) {
    const shifted = time + (Number(state2.bpmDelayMs) || 0) / 1e3;
    const tempo = getTempoStateAtTime(state2, shifted);
    if (!tempo.bpm) return 0.5;
    const frac = (tempo.beat % 2 + 2) % 2;
    return frac <= 1 ? frac : 2 - frac;
  }
  function recentBpmPop(state2, time) {
    let age = Infinity;
    for (const action of state2.actions || []) {
      if (action.type !== "bpm" || action.time > time) continue;
      age = Math.min(age, time - action.time);
    }
    if (age > 0.72) return 0;
    return Math.sin(age / 0.72 * Math.PI) * (1 - age / 0.72);
  }

  // workshop/catbot-audio/src/upstream/actions-effects.js
  function effectEnvelope(local, duration) {
    const fade = Math.min(0.22, duration / 3);
    if (fade <= 1e-3) return 1;
    return Math.min(smoothstep(0, fade, local), 1 - smoothstep(duration - fade, duration, local));
  }
  function activeActionWindow(action, time) {
    const duration = Number(action.duration) || 0;
    return duration > 0 && time >= action.time && time <= action.time + duration;
  }
  function resolveActionColorSlots(state2, time, baseSlots) {
    let slots = { ...baseSlots };
    const colorActions = (state2.actions || []).filter((action) => action.type === "color");
    for (const action of colorActions) {
      if (action.time > time) break;
      const target = { ...slots, ...action.colors };
      if (action.duration > 0 && time < action.time + action.duration) {
        slots = mixColorSlots(slots, target, smoothstep(action.time, action.time + action.duration, time));
        break;
      }
      slots = target;
    }
    return slots;
  }
  function resolveActiveGenre(state2, time) {
    const base = state2.genre || "";
    let current = base;
    let prev = base;
    let switchTime = -Infinity;
    const genreActions = (state2.actions || []).filter((action) => action.type === "genre").sort((a, b) => a.time - b.time || a.line - b.line);
    for (const action of genreActions) {
      if (action.time > time) break;
      prev = current;
      current = action.genre;
      switchTime = action.time;
    }
    return { genre: current, prev, switchTime };
  }
  function shakeTiming(state2, action) {
    const count = clamp(Math.round(Number(action.params?.count) || 1), 1, 999);
    const burst = Math.max(0.05, Number(action.duration) || 0.35);
    const bpm = parseBpmValue(action.params?.bpm) || getBpmAtTime(action.time, state2.bpm, state2.bpmTimeline) || 120;
    const interval = 60 / bpm;
    return { count, burst, interval, total: (count - 1) * interval + burst };
  }
  function activeEffectsAtTime(state2, time, scope = "frame") {
    const effects = [];
    for (const action of state2.actions || []) {
      if (action.type !== "effect") continue;
      if ((action.scope || "frame") !== scope) continue;
      if (action.effect.startsWith("shake-")) {
        const timing = shakeTiming(state2, action);
        const local2 = time - action.time;
        if (local2 < 0 || local2 > timing.total) continue;
        const burstIndex = Math.min(timing.count - 1, Math.floor(local2 / timing.interval));
        const burstLocal = local2 - burstIndex * timing.interval;
        if (burstLocal < 0 || burstLocal > timing.burst) continue;
        effects.push({
          name: action.effect,
          amount: Number(action.params?.amount) || 0,
          burstIndex,
          burstProgress: burstLocal / timing.burst,
          angle: 0,
          envelope: 1
          // burst waveform handles its own decay
        });
        continue;
      }
      if (!activeActionWindow(action, time)) continue;
      const local = time - action.time;
      const duration = Number(action.duration) || 1;
      const parsedGlowSlots = action.effect === "glow" ? normalizeGlowSlots(action.params?.glowSlots?.join?.(",") || action.params?.glowSlots) : [];
      effects.push({
        name: action.effect,
        local,
        duration,
        amount: Number(action.params?.amount) || 0,
        glowSlots: action.effect === "glow" ? parsedGlowSlots.length ? parsedGlowSlots : [...ACTION_DEFAULT_GLOW_SLOTS] : [],
        envelope: effectEnvelope(local, duration)
      });
    }
    return effects;
  }
  function shakeWave(effect) {
    const u = clamp(effect.burstProgress ?? 0, 0, 1);
    const dir = (effect.burstIndex ?? 0) % 2 === 0 ? 1 : -1;
    return Math.sin(Math.PI * 2 * u) * (1 - u) * dir;
  }
  function combineFrameEffects(effects, time) {
    const out = {
      blur: 0,
      exposure: 0,
      glow: 0,
      glowSlots: { bg: 0, primary: 0, accent: 0, ink: 0 },
      shakeX: 0,
      shakeY: 0,
      shakeZoom: 0,
      motionStrength: 0
    };
    for (const effect of effects) {
      const strength = effect.amount / 100 * (effect.envelope ?? 1);
      if (effect.name === "blur") out.blur += Math.max(0, strength) * EFFECT_MAX_BLUR_PX;
      else if (effect.name === "exposure") out.exposure += strength;
      else if (effect.name === "glow") {
        const glowStrength = Math.max(0, strength);
        const slots = normalizeGlowSlots(effect.glowSlots?.join?.(",") || effect.glowSlots);
        for (const slot of slots.length ? slots : ACTION_DEFAULT_GLOW_SLOTS) {
          out.glowSlots[slot] = clamp(out.glowSlots[slot] + glowStrength, 0, 1);
        }
        out.glow = Math.max(out.glow, ...Object.values(out.glowSlots));
      } else if (effect.name === "motion-blur") {
        out.motionStrength += Math.max(0, strength);
      } else if (effect.name === "shake-x") {
        out.shakeX += shakeWave(effect) * (effect.amount / 100) * EFFECT_MAX_SHAKE_PX;
      } else if (effect.name === "shake-y") {
        out.shakeY += shakeWave(effect) * (effect.amount / 100) * EFFECT_MAX_SHAKE_PX;
      } else if (effect.name === "shake-zoom") {
        out.shakeZoom += shakeWave(effect) * (effect.amount / 100) * EFFECT_MAX_SHAKE_ZOOM;
      }
    }
    out.motionStrength = clamp(out.motionStrength, 0, 1);
    return out;
  }

  // workshop/catbot-audio/src/upstream/stage-common.js
  var clamp2 = (n, a, b) => Math.max(a, Math.min(b, n));
  var pad22 = (n) => String(Math.floor(n)).padStart(2, "0");
  var fmtTime = (seconds) => {
    const safe = Math.max(0, seconds || 0);
    const h = Math.floor(safe / 3600);
    const m = Math.floor(safe % 3600 / 60);
    const s = Math.floor(safe % 60);
    return h ? `${h}:${pad22(m)}:${pad22(s)}` : `${m}:${pad22(s)}`;
  };
  function normalize012(value, lo, hi) {
    return clamp2((value - lo) / Math.max(1e-4, hi - lo), 0, 1);
  }
  function smoothstep2(edge0, edge1, value) {
    const t2 = normalize012(value, edge0, edge1);
    return t2 * t2 * (3 - 2 * t2);
  }
  function easeOutCubic(t2) {
    return 1 - Math.pow(1 - clamp2(t2, 0, 1), 3);
  }
  function easeOutBack(t2) {
    const c1 = 1.70158;
    const c3 = c1 + 1;
    const p = clamp2(t2, 0, 1) - 1;
    return 1 + c3 * p * p * p + c1 * p * p;
  }
  var CANVAS_W = 1920;
  var CANVAS_H = 1080;
  var SPECTRUM_BAR_WIDTH = 6;
  var FONT_BODY = 'Outfit, "Noto Sans SC", system-ui, sans-serif';
  var FONT_MONO = FONT_BODY;
  var RIGHT_PANEL_LEFT = 760;
  var RIGHT_PANEL_RIGHT = 1780;
  var RIGHT_PANEL_W = RIGHT_PANEL_RIGHT - RIGHT_PANEL_LEFT;
  var LEFT_STAGE_CENTER_X = RIGHT_PANEL_LEFT / 2;
  var COVER_W = 460;
  var COVER_H = 460;
  var CANVAS_TRANSPORT_W = 380;
  var META_TITLE_Y = 88;
  var TITLE_MAX_WIDTH_RATIO = 0.92;
  var TITLE_BASE_FONT_SIZE = 76;
  var TITLE_MIN_FONT_SIZE = 62;
  var TITLE_SCROLL_HOLD_SECONDS = 3;
  var TITLE_SCROLL_SPEED = 80;
  var TITLE_SCROLL_END_HOLD_SECONDS = 0.7;
  var TITLE_SCROLL_WIPE_SECONDS = 0.45;
  var TITLE_SCROLL_WIPE_SOFTNESS = 96;
  var META_BY_Y = 126;
  var META_ARTIST_Y = 158;
  var META_QUALITY_LABEL_Y = META_ARTIST_Y - 24;
  var META_QUALITY_VALUE_Y = META_ARTIST_Y;
  var META_QUALITY_MARK_Y = META_BY_Y - 18;
  var META_DIVIDER_OFFSET = 184;
  var META_METRIC_GAP = 30;
  var RIGHT_GROUP_HEIGHT = 858;
  var RIGHT_GROUP_Y = (CANVAS_H - RIGHT_GROUP_HEIGHT) / 2;
  var LEFT_ORBIT = { cx: LEFT_STAGE_CENTER_X, cy: 512, outerR: 440, coverX: LEFT_STAGE_CENTER_X - COVER_W / 2, coverY: 270, coverW: COVER_W, coverH: COVER_H };
  var INFO_PANEL = { x: RIGHT_PANEL_LEFT, y: RIGHT_GROUP_Y + 0, w: RIGHT_PANEL_W, h: 280 };
  var SPECTRUM_PANEL = { x: RIGHT_PANEL_LEFT, y: RIGHT_GROUP_Y + 330, w: RIGHT_PANEL_W, h: 260 };
  var CANVAS_TRANSPORT = { x: LEFT_STAGE_CENTER_X - CANVAS_TRANSPORT_W / 2, y: 838, w: CANVAS_TRANSPORT_W, h: 156 };
  var WAVEFORM_PANEL = { x: RIGHT_PANEL_LEFT, y: RIGHT_GROUP_Y + 642, w: RIGHT_PANEL_W, h: 64 };
  var METER_PANEL = { x: RIGHT_PANEL_LEFT, y: RIGHT_GROUP_Y + 752, w: 540, h: 80 };
  var SUMMARY_PANEL = { x: RIGHT_PANEL_LEFT + 600, y: RIGHT_GROUP_Y + 752, w: RIGHT_PANEL_RIGHT - (RIGHT_PANEL_LEFT + 600), h: 80 };
  var RHS_FOOTER_Y = RIGHT_GROUP_Y + 896;
  var INTRO_BANNER = {
    x: 74,
    y: 250,
    w: 1772,
    h: 560,
    coverX: 150,
    coverY: 300,
    coverSize: 410,
    contentX: 650,
    contentRight: 1776
  };
  var themeColorSlotsCache = null;
  function invalidateThemeColorSlots() {
    themeColorSlotsCache = null;
  }
  function cssColor(name, fallback) {
    const v = getComputedStyle(document.documentElement).getPropertyValue(name).trim();
    return v || fallback;
  }
  var colorAlphaCache = /* @__PURE__ */ new Map();
  var COLOR_ALPHA_CACHE_MAX = 4e3;
  function rgba(hexish, alpha2) {
    const key = `${hexish}|${alpha2}`;
    const cached = colorAlphaCache.get(key);
    if (cached !== void 0) return cached;
    let value;
    const parsed = hexToRgb(hexish);
    if (parsed) {
      value = `rgba(${parsed.r}, ${parsed.g}, ${parsed.b}, ${alpha2})`;
    } else {
      const probe = document.createElement("span");
      probe.style.color = hexish;
      document.body.appendChild(probe);
      const rgb = getComputedStyle(probe).color;
      probe.remove();
      const m = /rgba?\((\d+),\s*(\d+),\s*(\d+)/.exec(rgb);
      value = m ? `rgba(${m[1]}, ${m[2]}, ${m[3]}, ${alpha2})` : hexish;
    }
    if (colorAlphaCache.size >= COLOR_ALPHA_CACHE_MAX) colorAlphaCache.clear();
    colorAlphaCache.set(key, value);
    return value;
  }
  function alpha(color, amount) {
    return rgba(color, amount);
  }
  function getThemeColorSlots() {
    if (!themeColorSlotsCache) {
      themeColorSlotsCache = {
        bg: cssColor("--color-bg", "#e8e4dc"),
        primary: cssColor("--color-primary", "#0f1c4a"),
        accent: cssColor("--color-accent", "#e6b817"),
        ink: cssColor("--color-ink", "#0a0a0a")
      };
    }
    return themeColorSlotsCache;
  }
  function deriveColors(slots) {
    const bg = slots.bg || "#e8e4dc";
    const primary = slots.primary || "#0f1c4a";
    const accent = slots.accent || "#e6b817";
    const ink = slots.ink || "#0a0a0a";
    return {
      bg,
      primary,
      accent,
      ink,
      panel: alpha(primary, 0.055),
      grid: alpha(primary, 0.075),
      hair: alpha(ink, 0.18),
      hairStrong: alpha(ink, 0.36),
      navySoft: alpha(primary, 0.18),
      accentSoft: alpha(accent, 0.32)
    };
  }
  function getColors(slots = null) {
    return deriveColors(slots || getThemeColorSlots());
  }
  function rmsToDb(rms) {
    return 20 * Math.log10(Math.max(0, rms || 0) + 1e-8);
  }
  function rmsIndexAtTime(state2, time) {
    if (!state2.rms.length || !state2.duration) return -1;
    return clamp2(Math.floor(clamp2(time, 0, state2.duration) / state2.duration * state2.rms.length), 0, state2.rms.length - 1);
  }
  function getCurrentRmsAtTime(state2, time) {
    const idx = rmsIndexAtTime(state2, time);
    if (idx < 0) return state2.loudness;
    return rmsToDb(state2.rms[idx]);
  }
  var localDynamicRangeCache = { rmsRef: null, idx: -2, value: null };
  function getLocalDynamicRangeAtTime(state2, time) {
    const idx = rmsIndexAtTime(state2, time);
    if (idx < 0 || state2.rms.length < 8) return state2.dynamicRange;
    if (localDynamicRangeCache.rmsRef === state2.rms && localDynamicRangeCache.idx === idx) {
      return localDynamicRangeCache.value;
    }
    const radius = Math.max(4, Math.round(state2.rms.length * 0.018));
    const window2 = state2.rms.slice(Math.max(0, idx - radius), Math.min(state2.rms.length, idx + radius + 1));
    if (window2.length < 4) return state2.dynamicRange;
    const sorted = window2.sort((a, b) => a - b);
    const at = (p) => sorted[Math.min(sorted.length - 1, Math.max(0, Math.floor(sorted.length * p)))];
    const value = 20 * Math.log10((at(0.9) + 1e-8) / (at(0.15) + 1e-8));
    localDynamicRangeCache.rmsRef = state2.rms;
    localDynamicRangeCache.idx = idx;
    localDynamicRangeCache.value = value;
    return value;
  }
  var subtitleActionCache = { source: null, actions: [] };
  function subtitleActionsForState(state2) {
    if (subtitleActionCache.source === state2.actions) return subtitleActionCache.actions;
    subtitleActionCache = {
      source: state2.actions,
      actions: (state2.actions || []).filter((action) => action?.type === "subtitle" && Number.isFinite(Number(action.time))).sort((a, b) => a.time - b.time || (a.line || 0) - (b.line || 0) || (a.batchOrder ?? -1) - (b.batchOrder ?? -1))
    };
    return subtitleActionCache.actions;
  }
  function actionRuntime(state2, time) {
    const colors = getColors(resolveActionColorSlots(state2, time, getThemeColorSlots()));
    return {
      colors,
      effects: activeEffectsAtTime(state2, time, "frame"),
      backgroundEffects: activeEffectsAtTime(state2, time, "background"),
      overlays: (state2.actions || []).filter((action) => {
        if (action.type === "intro" || action.type === "text") return activeActionWindow(action, time);
        if (action.type === "mash") return activeActionWindow(action, time);
        return false;
      }),
      subtitlePresentation: resolveSubtitlePresentation(subtitleActionsForState(state2), time, { presorted: true })
    };
  }
  function drawCornerBrackets(ctx2, x, y, w, h, size, colors) {
    ctx2.save();
    ctx2.strokeStyle = colors.accent;
    ctx2.lineWidth = 6;
    ctx2.beginPath();
    ctx2.moveTo(x, y + size);
    ctx2.lineTo(x, y);
    ctx2.lineTo(x + size, y);
    ctx2.moveTo(x + w - size, y);
    ctx2.lineTo(x + w, y);
    ctx2.lineTo(x + w, y + size);
    ctx2.moveTo(x + w, y + h - size);
    ctx2.lineTo(x + w, y + h);
    ctx2.lineTo(x + w - size, y + h);
    ctx2.moveTo(x + size, y + h);
    ctx2.lineTo(x, y + h);
    ctx2.lineTo(x, y + h - size);
    ctx2.stroke();
    ctx2.restore();
  }
  var BG_CELL = 64;
  var BG_PAD_X = 84;
  var BG_PAD_Y = 80;
  var BG_COLS = Math.floor((CANVAS_W - 2 * BG_PAD_X) / BG_CELL);
  var BG_ROWS = Math.floor((CANVAS_H - 2 * BG_PAD_Y) / BG_CELL);
  var BG_FILL_RATIO = 0.025;
  var BG_DIAG_RATIO = 0.035;
  var BG_OPEN_RATIO = 0.18;
  var BG_SCATTER_COUNT = 10;
  var BG_ARC_MOTIFS = [
    { cx: LEFT_STAGE_CENTER_X, cy: LEFT_ORBIT.cy, r: 548, a0: -2.95, a1: 0.58, ticks: 11 },
    { cx: RIGHT_PANEL_RIGHT - 80, cy: 575, r: 438, a0: 2.9, a1: 5.05, ticks: 8 },
    { cx: 960, cy: 542, r: 860, a0: 3.52, a1: 4.42, ticks: 5 }
  ];
  var ORBIT_PREVIEW_FRAME_MS = 1e3 / 60;
  var GLOW_MASK_W = Math.ceil(CANVAS_W / 4);
  var GLOW_MASK_H = Math.ceil(CANVAS_H / 4);
  function overlayCoord(value, total, fallback) {
    const n = Number(value);
    if (!Number.isFinite(n)) return fallback;
    return n >= 0 && n <= 1 ? n * total : n;
  }
  var SUBTITLE = {
    safe: 18,
    maxW: 1520,
    minW: 420,
    padX: 46,
    mainSize: 38,
    minMainSize: 20,
    subSize: 24,
    minSubSize: 16,
    inSec: 0.24,
    outSec: 0.42,
    cut: 15
  };
  var SUBTITLE_BARCODE_WIDTHS = [3, 6, 2, 8, 4, 3, 7, 2, 5, 3, 9, 2, 6, 4];
  var SUBTITLE_RAIL_THICKNESS = 7;
  var SUBTITLE_BARCODE_HEIGHT = SUBTITLE_RAIL_THICKNESS;
  var SUBTITLE_BARCODE_GAP = 3;
  var SUBTITLE_BARCODE_SPAN = SUBTITLE_BARCODE_WIDTHS.reduce((sum, width) => sum + width, 0) + SUBTITLE_BARCODE_GAP * (SUBTITLE_BARCODE_WIDTHS.length - 1);

  // workshop/catbot-audio/src/i18n.js
  var labels = {
    "audio.stage.titleFallback": "Untitled signal",
    "audio.stage.artistFallback": "Unknown source",
    "audio.stage.from": "From",
    "audio.stage.by": "By",
    "audio.stage.duration": "Duration"
  };
  var t = (key) => labels[key] || key;

  // workshop/catbot-audio/src/upstream/stage-metadata.js
  var fontGen = 0;
  var titleLayoutCache = { text: null, maxWidth: 0, rollingEnabled: null, fontGen: -1, size: 0, textWidth: 0 };
  var monoMeasureCache = { font: "", text: "", fontGen: -1, width: 0 };
  function measureMonoWidthCached(ctx2, font, text) {
    if (monoMeasureCache.font === font && monoMeasureCache.text === text && monoMeasureCache.fontGen === fontGen) {
      return monoMeasureCache.width;
    }
    ctx2.font = font;
    const w = ctx2.measureText(text).width;
    monoMeasureCache.font = font;
    monoMeasureCache.text = text;
    monoMeasureCache.fontGen = fontGen;
    monoMeasureCache.width = w;
    return w;
  }
  function fittedTitleFontSize(ctx2, text, maxWidth, baseSize = TITLE_BASE_FONT_SIZE) {
    let size = Math.max(0.1, Number(baseSize) || TITLE_BASE_FONT_SIZE);
    const widthLimit = Math.max(0.1, Number(maxWidth) || 0.1);
    for (let attempt = 0; attempt < 3; attempt += 1) {
      ctx2.font = `${size}px ${FONT_BODY}`;
      const width = ctx2.measureText(String(text || "")).width;
      if (!Number.isFinite(width) || width <= widthLimit || width <= 0) return size;
      size = Math.max(0.1, size * widthLimit / width);
    }
    return size;
  }
  function drawAdaptiveTitle(ctx2, text, x, y, maxWidth, time, colors, rollingEnabled = true) {
    if (
      titleLayoutCache.text !== text ||
      titleLayoutCache.maxWidth !== maxWidth ||
      titleLayoutCache.rollingEnabled !== rollingEnabled ||
      titleLayoutCache.fontGen !== fontGen
    ) {
      if (!rollingEnabled) {
        const size2 = fittedTitleFontSize(ctx2, text, maxWidth);
        titleLayoutCache = { text, maxWidth, rollingEnabled, fontGen, size: size2, textWidth: 0 };
      } else {
        let size2 = TITLE_BASE_FONT_SIZE;
        ctx2.font = `${size2}px ${FONT_BODY}`;
        let tw = ctx2.measureText(text).width;
        while (size2 > TITLE_MIN_FONT_SIZE && tw > maxWidth) {
          size2 -= 3;
          ctx2.font = `${size2}px ${FONT_BODY}`;
          tw = ctx2.measureText(text).width;
        }
        titleLayoutCache = { text, maxWidth, rollingEnabled, fontGen, size: size2, textWidth: tw };
      }
    }
    const size = titleLayoutCache.size;
    ctx2.font = `${size}px ${FONT_BODY}`;
    ctx2.fillStyle = colors.primary;
    if (!rollingEnabled) {
      ctx2.fillText(text, x, y);
      return;
    }
    const textWidth = titleLayoutCache.textWidth;
    if (textWidth <= maxWidth) {
      ctx2.fillText(text, x, y);
      return;
    }
    const overflow = textWidth - maxWidth;
    const scrollDuration = overflow / Math.max(1, TITLE_SCROLL_SPEED);
    const wipeDuration = Math.max(0.01, TITLE_SCROLL_WIPE_SECONDS);
    const cycleDuration = TITLE_SCROLL_HOLD_SECONDS + scrollDuration + TITLE_SCROLL_END_HOLD_SECONDS + wipeDuration * 2;
    const safeTime = Number.isFinite(time) ? time : 0;
    const phase = cycleDuration > 0 ? (safeTime % cycleDuration + cycleDuration) % cycleDuration : 0;
    const scrollEnd = TITLE_SCROLL_HOLD_SECONDS + scrollDuration;
    const endHoldEnd = scrollEnd + TITLE_SCROLL_END_HOLD_SECONDS;
    const wipeOutEnd = endHoldEnd + wipeDuration;
    const isReveal = phase > wipeOutEnd;
    const isResetCovered = phase > endHoldEnd;
    const offset = phase <= TITLE_SCROLL_HOLD_SECONDS ? 0 : isResetCovered ? isReveal ? 0 : overflow : Math.min(overflow, (phase - TITLE_SCROLL_HOLD_SECONDS) * TITLE_SCROLL_SPEED);
    ctx2.save();
    ctx2.beginPath();
    ctx2.rect(x, y - size * 0.92, maxWidth, size * 1.2);
    ctx2.clip();
    ctx2.fillText(text, x - offset, y);
    if (phase > endHoldEnd) {
      const titleTop = y - size * 0.92;
      const titleH = size * 1.2;
      const wipePhase = isReveal ? (phase - wipeOutEnd) / wipeDuration : (phase - endHoldEnd) / wipeDuration;
      const wipeProgress = clamp2(wipePhase, 0, 1);
      drawTitleWipe(ctx2, x, titleTop, maxWidth, titleH, wipeProgress, isReveal, colors);
    }
    ctx2.restore();
  }
  function drawTitleWipe(ctx2, x, y, w, h, progress, reveal, colors) {
    const soft = Math.min(TITLE_SCROLL_WIPE_SOFTNESS, w * 0.35);
    const edgeX = x + w * progress;
    ctx2.save();
    ctx2.fillStyle = alpha(colors.bg, 0.98);
    if (reveal) {
      ctx2.fillRect(edgeX, y, x + w - edgeX, h);
      if (edgeX > x) {
        const grad = ctx2.createLinearGradient(edgeX - soft, 0, edgeX, 0);
        grad.addColorStop(0, alpha(colors.bg, 0));
        grad.addColorStop(1, alpha(colors.bg, 0.98));
        ctx2.fillStyle = grad;
        ctx2.fillRect(Math.max(x, edgeX - soft), y, soft, h);
      }
    } else {
      ctx2.fillRect(x, y, edgeX - x, h);
      if (edgeX < x + w) {
        const grad = ctx2.createLinearGradient(edgeX, 0, edgeX + soft, 0);
        grad.addColorStop(0, alpha(colors.bg, 0.98));
        grad.addColorStop(1, alpha(colors.bg, 0));
        ctx2.fillStyle = grad;
        ctx2.fillRect(edgeX, y, soft, h);
      }
    }
    ctx2.restore();
  }
  function qualityLabel(state2) {
    if (!state2.bitrateKbps || !state2.sampleRate) return "Local audio";
    const base = `~${Math.round(state2.bitrateKbps)}kbps / ${(state2.sampleRate / 1e3).toFixed(1)}kHz`;
    return state2.bitDepth ? `${state2.bitDepth}-bit / ${base}` : base;
  }
  function trackDisplay(state2) {
    const t2 = (state2.trackNo || "").trim();
    if (!t2) return "--";
    return /^\d+$/.test(t2) ? t2.padStart(2, "0") : t2;
  }
  function drawBpmMotion(ctx2, state2, x, y, w, h, time, colors) {
    const p = bpmMotionPosition(state2, time);
    ctx2.save();
    ctx2.strokeStyle = alpha(colors.ink, 0.26);
    ctx2.lineWidth = 1;
    ctx2.strokeRect(x, y, w, h);
    ctx2.fillStyle = alpha(colors.primary, 0.07);
    ctx2.fillRect(x, y, w, h);
    for (let i = 0; i <= 8; i++) {
      const px = x + w * i / 8;
      ctx2.strokeStyle = alpha(colors.ink, i % 4 === 0 ? 0.22 : 0.1);
      ctx2.beginPath();
      ctx2.moveTo(px, y);
      ctx2.lineTo(px, y + h);
      ctx2.stroke();
    }
    const lineX = x + 8 + (w - 16) * p;
    const edge = Math.max(0, 1 - Math.min(p, 1 - p) / 0.08);
    const grow = edge * 5;
    ctx2.strokeStyle = colors.accent;
    ctx2.lineWidth = 6 + edge * 3;
    ctx2.beginPath();
    ctx2.moveTo(lineX, y - 3 - grow);
    ctx2.lineTo(lineX, y + h + 3 + grow);
    ctx2.stroke();
    ctx2.restore();
  }
  function drawMetadataConsole(ctx2, state2, colors, time) {
    const title = state2.title || state2.fallbackTitle || t("audio.stage.titleFallback");
    const artist = state2.artist || t("audio.stage.artistFallback");
    const activeGenre = resolveActiveGenre(state2, time);
    const genre = activeGenre.genre || "Genre";
    const bpm = getBpmAtTime(time, state2.bpm, state2.bpmTimeline);
    const bpmText = bpm ? bpm.toFixed(2) : "--";
    const bpmPop = recentBpmPop(state2, time);
    const { x, y, w } = INFO_PANEL;
    ctx2.save();
    ctx2.fillStyle = colors.accent;
    ctx2.fillRect(x, y - 14, 8, 8);
    ctx2.font = `16px ${FONT_MONO}`;
    ctx2.fillStyle = alpha(colors.primary, 0.85);
    const fromText = `${t("audio.stage.from")}: ${state2.album?.trim() || "--"}`;
    const fromX = x + 22;
    const fromMaxW = w - 86;
    ctx2.fillText(fromText, fromX, y - 5, fromMaxW);
    const fromWidth = Math.min(measureMonoWidthCached(ctx2, `16px ${FONT_MONO}`, fromText), fromMaxW);
    const fromDashX = fromX + fromWidth + 18;
    const fromDashEnd = Math.min(fromDashX + 24, x + w - 18);
    if (fromDashEnd - fromDashX >= 10) {
      ctx2.strokeStyle = colors.accent;
      ctx2.beginPath();
      ctx2.moveTo(fromDashX, y - 9);
      ctx2.lineTo(fromDashEnd, y - 9);
      ctx2.stroke();
    }
    ctx2.fillStyle = colors.primary;
    drawAdaptiveTitle(ctx2, title, x, y + META_TITLE_Y, w * TITLE_MAX_WIDTH_RATIO, time, colors, state2.titleRollingEnabled !== false);
    ctx2.font = `16px ${FONT_MONO}`;
    ctx2.fillStyle = alpha(colors.ink, 0.62);
    ctx2.fillText(t("audio.stage.by"), x, y + META_BY_Y);
    ctx2.font = `28px ${FONT_BODY}`;
    ctx2.fillStyle = colors.primary;
    ctx2.fillText(String(artist), x, y + META_ARTIST_Y, 640);
    ctx2.font = `16px ${FONT_MONO}`;
    ctx2.fillStyle = alpha(colors.primary, 0.72);
    ctx2.textAlign = "right";
    ctx2.fillText("Quality", x + w, y + META_QUALITY_LABEL_Y);
    ctx2.fillText(qualityLabel(state2), x + w, y + META_QUALITY_VALUE_Y);
    ctx2.textAlign = "left";
    const dividerY = y + META_DIVIDER_OFFSET;
    ctx2.strokeStyle = alpha(colors.ink, 0.23);
    ctx2.beginPath();
    ctx2.moveTo(x, dividerY);
    ctx2.lineTo(x + w, dividerY);
    ctx2.stroke();
    const metricY = dividerY + META_METRIC_GAP;
    const durW = 85;
    const durRight = x + w;
    const durColLeft = x + w - durW;
    const bpmX = x;
    const OSC_GAP = 30;
    const OSC_W = 136;
    ctx2.textAlign = "left";
    ctx2.font = `16px ${FONT_MONO}`;
    ctx2.fillStyle = alpha(colors.ink, 0.62);
    ctx2.fillText("BPM", bpmX, metricY);
    ctx2.font = `30px ${FONT_MONO}`;
    ctx2.fillStyle = bpmText === "--" ? alpha(colors.ink, 0.4) : colors.primary;
    if (bpmPop > 0 && bpmText !== "--") {
      ctx2.save();
      ctx2.translate(bpmX, metricY + 42);
      ctx2.scale(1 + bpmPop * 0.18, 1 + bpmPop * 0.18);
      ctx2.fillStyle = colors.accent;
      ctx2.globalAlpha = 0.42 * bpmPop;
      ctx2.fillText(bpmText, 0, 0, 130);
      ctx2.globalAlpha = 1;
      ctx2.fillStyle = colors.primary;
      ctx2.fillText(bpmText, 0, 0, 130);
      ctx2.restore();
    } else {
      ctx2.fillText(bpmText, bpmX, metricY + 42, 130);
    }
    const bpmValW = clamp2(measureMonoWidthCached(ctx2, `30px ${FONT_MONO}`, bpmText), 70, 130);
    const oscX = bpmX + bpmValW + OSC_GAP;
    drawBpmMotion(ctx2, state2, oscX, metricY + 22, OSC_W, 20, time, colors);
    const bpmGenreDivX = oscX + OSC_W + OSC_GAP;
    const genreX = bpmGenreDivX + 30;
    const genreDurDivX = durColLeft - 30;
    ctx2.font = `16px ${FONT_MONO}`;
    ctx2.fillStyle = alpha(colors.ink, 0.62);
    ctx2.fillText("Genre", genreX, metricY);
    const genreSize = 25;
    const genreBaselineY = metricY + 42;
    const genreMaxW = Math.max(60, genreDurDivX - 20 - genreX);
    ctx2.font = `${genreSize}px ${FONT_MONO}`;
    const genreWipe = TITLE_SCROLL_WIPE_SECONDS;
    const genrePhase = time - activeGenre.switchTime;
    const genreSwitching = Number.isFinite(activeGenre.switchTime) && genrePhase >= 0 && genrePhase < genreWipe * 2 && activeGenre.prev !== activeGenre.genre;
    if (genreSwitching) {
      const boxTop = genreBaselineY - genreSize * 0.92;
      const boxH = genreSize * 1.2;
      ctx2.save();
      ctx2.beginPath();
      ctx2.rect(genreX, boxTop, genreMaxW, boxH);
      ctx2.clip();
      if (genrePhase < genreWipe) {
        const prevText = activeGenre.prev || "Genre";
        ctx2.fillStyle = activeGenre.prev ? colors.primary : alpha(colors.ink, 0.4);
        ctx2.fillText(prevText, genreX, genreBaselineY, genreMaxW);
        drawTitleWipe(ctx2, genreX, boxTop, genreMaxW, boxH, genrePhase / genreWipe, false, colors);
      } else {
        ctx2.fillStyle = activeGenre.genre ? colors.primary : alpha(colors.ink, 0.4);
        ctx2.fillText(genre, genreX, genreBaselineY, genreMaxW);
        drawTitleWipe(ctx2, genreX, boxTop, genreMaxW, boxH, (genrePhase - genreWipe) / genreWipe, true, colors);
      }
      ctx2.restore();
    } else {
      ctx2.fillStyle = activeGenre.genre ? colors.primary : alpha(colors.ink, 0.4);
      ctx2.fillText(genre, genreX, genreBaselineY, genreMaxW);
    }
    ctx2.textAlign = "right";
    ctx2.font = `16px ${FONT_MONO}`;
    ctx2.fillStyle = alpha(colors.ink, 0.62);
    ctx2.fillText(t("audio.stage.duration"), durRight, metricY);
    ctx2.font = `30px ${FONT_MONO}`;
    ctx2.fillStyle = state2.duration ? colors.primary : alpha(colors.ink, 0.4);
    ctx2.fillText(fmtTime(state2.duration), durRight, metricY + 42);
    ctx2.textAlign = "left";
    ctx2.strokeStyle = alpha(colors.ink, 0.16);
    for (const dx of [bpmGenreDivX, genreDurDivX]) {
      ctx2.beginPath();
      ctx2.moveTo(dx, metricY - 10);
      ctx2.lineTo(dx, metricY + 58);
      ctx2.stroke();
    }
    ctx2.restore();
  }

  // workshop/catbot-audio/src/upstream/stage-orbit.js
  var coverCanvasCache = { image: null, w: 0, h: 0, canvas: null };
  function getScaledCoverCanvas(image, w, h) {
    if (!image) return null;
    if (coverCanvasCache.image === image && coverCanvasCache.w === w && coverCanvasCache.h === h && coverCanvasCache.canvas) {
      return coverCanvasCache.canvas;
    }
    const iw = image.width || image.naturalWidth || 0;
    const ih = image.height || image.naturalHeight || 0;
    if (!iw || !ih) return null;
    if (!coverCanvasCache.canvas) {
      coverCanvasCache.canvas = document.createElement("canvas");
    }
    const c = coverCanvasCache.canvas;
    if (c.width !== w || c.height !== h) {
      c.width = w;
      c.height = h;
    }
    const cctx = c.getContext("2d");
    cctx.imageSmoothingEnabled = true;
    cctx.imageSmoothingQuality = "high";
    const scale = Math.max(w / iw, h / ih);
    const sw = w / scale;
    const sh = h / scale;
    cctx.clearRect(0, 0, w, h);
    cctx.drawImage(image, (iw - sw) / 2, (ih - sh) / 2, sw, sh, 0, 0, w, h);
    coverCanvasCache.image = image;
    coverCanvasCache.w = w;
    coverCanvasCache.h = h;
    return c;
  }
  function drawCoverImage(ctx2, image, x, y, w, h, colors, time) {
    ctx2.save();
    ctx2.fillStyle = alpha(colors.primary, 0.09);
    ctx2.fillRect(x, y, w, h);
    const cached = getScaledCoverCanvas(image, w, h);
    if (cached) {
      ctx2.drawImage(cached, x, y, w, h);
    }
    ctx2.restore();
  }
  function orbitRingAngles(timeSeconds) {
    const time = Number.isFinite(Number(timeSeconds)) ? Number(timeSeconds) : 0;
    return {
      inner: time * 0.1,
      spokes: time * -0.16,
      outer: time * 0.065
    };
  }
  var ORBIT_SPRITE_SIZE = 900;
  var ORBIT_SPRITE_HALF = ORBIT_SPRITE_SIZE / 2;
  var orbitSpriteCache = { key: "", inner: null, spokes: null, outer: null };
  function makeOrbitSpriteCanvas() {
    const c = document.createElement("canvas");
    c.width = ORBIT_SPRITE_SIZE;
    c.height = ORBIT_SPRITE_SIZE;
    return c;
  }
  function getOrbitRingSprites(colors) {
    const key = `${colors.primary}|${colors.ink}`;
    if (orbitSpriteCache.key === key && orbitSpriteCache.inner) {
      return orbitSpriteCache;
    }
    if (!orbitSpriteCache.inner) {
      orbitSpriteCache.inner = makeOrbitSpriteCanvas();
      orbitSpriteCache.spokes = makeOrbitSpriteCanvas();
      orbitSpriteCache.outer = makeOrbitSpriteCanvas();
    }
    const { outerR } = LEFT_ORBIT;
    const innerCtx = orbitSpriteCache.inner.getContext("2d");
    innerCtx.clearRect(0, 0, ORBIT_SPRITE_SIZE, ORBIT_SPRITE_SIZE);
    innerCtx.save();
    innerCtx.translate(ORBIT_SPRITE_HALF, ORBIT_SPRITE_HALF);
    innerCtx.setLineDash([12, 15]);
    innerCtx.strokeStyle = alpha(colors.ink, 0.16);
    innerCtx.lineWidth = 1;
    innerCtx.beginPath();
    innerCtx.arc(0, 0, 304, 0, Math.PI * 2);
    innerCtx.stroke();
    innerCtx.restore();

    const spokesCtx = orbitSpriteCache.spokes.getContext("2d");
    spokesCtx.clearRect(0, 0, ORBIT_SPRITE_SIZE, ORBIT_SPRITE_SIZE);
    spokesCtx.save();
    spokesCtx.translate(ORBIT_SPRITE_HALF, ORBIT_SPRITE_HALF);
    for (let deg = 0; deg < 360; deg += 15) {
      const rad = deg * Math.PI / 180;
      const long = deg % 90 === 0;
      const r1 = outerR - (long ? 38 : 22);
      const r2 = outerR - 6;
      spokesCtx.strokeStyle = long ? alpha(colors.primary, 0.7) : alpha(colors.ink, 0.22);
      spokesCtx.lineWidth = long ? 1.6 : 1;
      spokesCtx.beginPath();
      spokesCtx.moveTo(Math.cos(rad) * r1, Math.sin(rad) * r1);
      spokesCtx.lineTo(Math.cos(rad) * r2, Math.sin(rad) * r2);
      spokesCtx.stroke();
    }
    spokesCtx.restore();

    const outerCtx = orbitSpriteCache.outer.getContext("2d");
    outerCtx.clearRect(0, 0, ORBIT_SPRITE_SIZE, ORBIT_SPRITE_SIZE);
    outerCtx.save();
    outerCtx.translate(ORBIT_SPRITE_HALF, ORBIT_SPRITE_HALF);
    outerCtx.setLineDash([12, 15]);
    outerCtx.strokeStyle = alpha(colors.ink, 0.16);
    outerCtx.lineWidth = 1;
    outerCtx.beginPath();
    outerCtx.arc(0, 0, 386, 0, Math.PI * 2);
    outerCtx.stroke();
    outerCtx.restore();

    orbitSpriteCache.key = key;
    return orbitSpriteCache;
  }
  function drawOrbitRotatingRings(ctx2, colors, rotationTimeSeconds) {
    const { cx, cy } = LEFT_ORBIT;
    const angles = orbitRingAngles(rotationTimeSeconds);
    const sprites = getOrbitRingSprites(colors);
    ctx2.save();
    ctx2.translate(cx, cy);
    ctx2.save();
    ctx2.rotate(angles.inner);
    ctx2.drawImage(sprites.inner, -ORBIT_SPRITE_HALF, -ORBIT_SPRITE_HALF);
    ctx2.restore();
    ctx2.save();
    ctx2.rotate(angles.spokes);
    ctx2.drawImage(sprites.spokes, -ORBIT_SPRITE_HALF, -ORBIT_SPRITE_HALF);
    ctx2.restore();
    ctx2.save();
    ctx2.rotate(angles.outer);
    ctx2.drawImage(sprites.outer, -ORBIT_SPRITE_HALF, -ORBIT_SPRITE_HALF);
    ctx2.restore();
    ctx2.restore();
  }
  function drawOrbitDots(ctx2, state2, colors, time) {
    const { cx, cy, outerR } = LEFT_ORBIT;
    ctx2.save();
    ctx2.translate(cx, cy);
    const orbitDots = [
      [outerR, 202, 5, colors.accent],
      [outerR - 24, 16, 4, colors.primary],
      [outerR - 74, 300, 3, colors.ink],
      [outerR - 112, 128, 3, colors.primary]
    ];
    for (const [r, deg, size, color] of orbitDots) {
      const rad = (deg + time * 3) * Math.PI / 180;
      ctx2.fillStyle = alpha(color, color === colors.accent ? 0.9 : 0.62);
      ctx2.beginPath();
      ctx2.arc(Math.cos(rad) * r, Math.sin(rad) * r, size, 0, Math.PI * 2);
      ctx2.fill();
    }
    ctx2.restore();
  }
  function drawOrbitOverlay(state2, time, rotationTimeSeconds = performance.now() / 1e3) {
    const ctx2 = state2.orbitCtx;
    if (!ctx2) return;
    const colors = getColors(resolveActionColorSlots(state2, time, getThemeColorSlots()));
    ctx2.clearRect(0, 52, 845, 920);
    drawOrbitRotatingRings(ctx2, colors, rotationTimeSeconds);
    drawOrbitDots(ctx2, state2, colors, time);
    ctx2.clearRect(LEFT_ORBIT.coverX, LEFT_ORBIT.coverY, LEFT_ORBIT.coverW, LEFT_ORBIT.coverH);
  }
  function drawOrbitCoverSystem(ctx2, state2, colors, time, rotationTimeSeconds) {
    const { cx, cy, outerR, coverX, coverY, coverW, coverH } = LEFT_ORBIT;
    const inlineRings = !(ctx2 === state2.ctx && state2.orbitOverlayEnabled);
    ctx2.save();
    ctx2.translate(cx, cy);
    for (const [r, lw, isOuter] of [[268, 1, false], [342, 1.5, false], [outerR, 1, true]]) {
      ctx2.setLineDash([]);
      ctx2.strokeStyle = isOuter ? alpha(colors.primary, 0.24) : alpha(colors.ink, 0.16);
      ctx2.lineWidth = lw;
      ctx2.beginPath();
      ctx2.arc(0, 0, r, 0, Math.PI * 2);
      ctx2.stroke();
    }
    ctx2.restore();
    if (inlineRings) drawOrbitRotatingRings(ctx2, colors, rotationTimeSeconds);
    ctx2.save();
    ctx2.translate(cx, cy);
    for (const [label, deg] of [["N", -180], ["W", -90]]) {
      const rad = deg * Math.PI / 180;
      ctx2.font = `18px ${FONT_MONO}`;
      ctx2.fillStyle = colors.primary;
      ctx2.textAlign = "center";
      ctx2.fillText(label, Math.cos(rad) * 358, Math.sin(rad) * 358 + 7);
    }
    ctx2.restore();
    if (inlineRings) drawOrbitDots(ctx2, state2, colors, time);
    drawCoverImage(ctx2, state2.coverBitmap, coverX, coverY, coverW, coverH, colors, time);
    drawCornerBrackets(ctx2, coverX, coverY, coverW, coverH, 38, colors);
    ctx2.save();
    ctx2.font = `18px ${FONT_MONO}`;
    ctx2.fillStyle = colors.primary;
    ctx2.textAlign = "center";
    ctx2.fillText(state2.album?.trim() || "\u2014", cx, coverY - 38, coverW);
    ctx2.fillText(`#${trackDisplay(state2)}`, cx, coverY + coverH + 50, coverW);
    ctx2.fillText("270", coverX - 44, cy + 6);
    ctx2.fillText("90", coverX + coverW + 46, cy + 6);
    ctx2.fillStyle = colors.accent;
    ctx2.fillText("^", cx, coverY - 16);
    ctx2.fillText("v", cx, coverY + coverH + 28);
    ctx2.restore();
  }

  // workshop/catbot-audio/src/upstream/stage-intro.js
  var introBgDecorCache = null;
  function introBgRegion() {
    const { x, y, w, h, contentX } = INTRO_BANNER;
    return { left: contentX - 10, top: y + 40, right: x + w - 30, bottom: y + h - 38 };
  }
  function buildIntroBgDecor() {
    const { left, top, right, bottom } = introBgRegion();
    const cols = Math.max(1, Math.floor((right - left) / BG_CELL));
    const rows = Math.max(1, Math.floor((bottom - top) / BG_CELL));
    const cells = [];
    for (let row = 0; row < rows; row++) {
      for (let col = 0; col < cols; col++) {
        cells.push({ col, row, x: left + col * BG_CELL, y: top + row * BG_CELL, key: `${col},${row}` });
      }
    }
    const sample = (ratio) => {
      const set = /* @__PURE__ */ new Set();
      for (const c of cells) if (Math.random() < ratio) set.add(c.key);
      return set;
    };
    const fillCells = sample(BG_FILL_RATIO * 1.6);
    const openCells = sample(BG_OPEN_RATIO);
    const diags = cells.filter(() => Math.random() < BG_DIAG_RATIO * 1.6).map((c) => ({ ...c, slash: Math.random() < 0.5 }));
    const scatter = [];
    const kinds = ["dot", "dot", "square", "plus", "tick", "chev"];
    const spanX = right - left;
    const spanY = bottom - top;
    for (let i = 0; i < 8; i++) {
      const kind = kinds[Math.random() * kinds.length | 0];
      scatter.push({
        kind,
        x: left + Math.random() * spanX,
        y: top + Math.random() * spanY,
        s: kind === "dot" ? 1 + Math.random() * 1.6 : kind === "square" ? 5 + (Math.random() * 4 | 0) : 6 + Math.random() * 8,
        horizontal: Math.random() < 0.5,
        ch: Math.random() < 0.5 ? ">>" : "<<"
      });
    }
    return { left, top, right, bottom, cols, rows, cells, fillCells, openCells, diags, scatter };
  }
  function getIntroBgDecor() {
    if (!introBgDecorCache) introBgDecorCache = buildIntroBgDecor();
    return introBgDecorCache;
  }
  function drawIntroGrid(ctx2, colors) {
    const decor = getIntroBgDecor();
    const { left, top, right, bottom, cols, rows } = decor;
    const isOpen = (col, row) => decor.openCells.has(`${col},${row}`);
    ctx2.save();
    ctx2.beginPath();
    ctx2.rect(left, top, right - left, bottom - top);
    ctx2.clip();
    ctx2.strokeStyle = colors.grid;
    ctx2.lineWidth = 1;
    for (let col = 0; col <= cols; col++) {
      const gx = left + col * BG_CELL;
      for (let row = 0; row < rows; row++) {
        if (col > 0 && isOpen(col - 1, row) || col < cols && isOpen(col, row)) continue;
        const gy = top + row * BG_CELL;
        ctx2.beginPath();
        ctx2.moveTo(gx, gy);
        ctx2.lineTo(gx, gy + BG_CELL);
        ctx2.stroke();
      }
    }
    for (let row = 0; row <= rows; row++) {
      const gy = top + row * BG_CELL;
      for (let col = 0; col < cols; col++) {
        if (row > 0 && isOpen(col, row - 1) || row < rows && isOpen(col, row)) continue;
        const gx = left + col * BG_CELL;
        ctx2.beginPath();
        ctx2.moveTo(gx, gy);
        ctx2.lineTo(gx + BG_CELL, gy);
        ctx2.stroke();
      }
    }
    ctx2.fillStyle = alpha(colors.primary, 0.05);
    for (const c of decor.cells) {
      if (decor.fillCells.has(c.key)) ctx2.fillRect(c.x, c.y, BG_CELL, BG_CELL);
    }
    ctx2.strokeStyle = alpha(colors.ink, 0.1);
    ctx2.lineWidth = 0.8;
    for (const d of decor.diags) {
      ctx2.beginPath();
      if (d.slash) {
        ctx2.moveTo(d.x, d.y + BG_CELL);
        ctx2.lineTo(d.x + BG_CELL, d.y);
      } else {
        ctx2.moveTo(d.x, d.y);
        ctx2.lineTo(d.x + BG_CELL, d.y + BG_CELL);
      }
      ctx2.stroke();
    }
    for (const b of decor.scatter) {
      if (b.kind === "dot") {
        ctx2.fillStyle = alpha(colors.ink, 0.22);
        ctx2.beginPath();
        ctx2.arc(b.x, b.y, b.s, 0, Math.PI * 2);
        ctx2.fill();
      } else if (b.kind === "square") {
        ctx2.fillStyle = alpha(colors.primary, 0.18);
        ctx2.fillRect(b.x - b.s / 2, b.y - b.s / 2, b.s, b.s);
      } else if (b.kind === "plus") {
        ctx2.strokeStyle = alpha(colors.ink, 0.22);
        ctx2.lineWidth = 1.2;
        ctx2.beginPath();
        ctx2.moveTo(b.x - b.s, b.y);
        ctx2.lineTo(b.x + b.s, b.y);
        ctx2.moveTo(b.x, b.y - b.s);
        ctx2.lineTo(b.x, b.y + b.s);
        ctx2.stroke();
      } else if (b.kind === "tick") {
        ctx2.strokeStyle = alpha(colors.ink, 0.2);
        ctx2.lineWidth = 1.2;
        ctx2.beginPath();
        if (b.horizontal) {
          ctx2.moveTo(b.x, b.y);
          ctx2.lineTo(b.x + b.s, b.y);
        } else {
          ctx2.moveTo(b.x, b.y);
          ctx2.lineTo(b.x, b.y + b.s);
        }
        ctx2.stroke();
      } else {
        ctx2.fillStyle = alpha(colors.accent, 0.4);
        ctx2.font = `13px ${FONT_MONO}`;
        ctx2.fillText(b.ch, b.x, b.y);
      }
    }
    ctx2.restore();
  }
  function drawIntroShell(ctx2, colors, reveal) {
    const { x, y, w, h } = INTRO_BANNER;
    ctx2.save();
    ctx2.fillStyle = alpha(colors.bg, 0.28);
    ctx2.fillRect(0, 0, CANVAS_W, CANVAS_H);
    ctx2.beginPath();
    ctx2.moveTo(x, y);
    ctx2.lineTo(x + w, y);
    ctx2.lineTo(x + w, y + h - 22);
    ctx2.lineTo(x + w - 22, y + h);
    ctx2.lineTo(x + 22, y + h);
    ctx2.lineTo(x, y + h - 22);
    ctx2.closePath();
    ctx2.fillStyle = alpha(colors.bg, 0.82);
    ctx2.fill();
    ctx2.strokeStyle = alpha(colors.ink, 0.24);
    ctx2.lineWidth = 1.4;
    ctx2.stroke();
    drawIntroGrid(ctx2, colors);
    ctx2.fillStyle = colors.accent;
    ctx2.fillRect(x - 4, y + 76, 8 * reveal, 18);
    ctx2.fillRect(INTRO_BANNER.contentX, y + 104, 28 * reveal, 10);
    ctx2.fillRect(INTRO_BANNER.contentX, y + 251, 28 * reveal, 6);
    ctx2.fillRect(x + w - 114, y + 70, 16 * reveal, 4);
    ctx2.restore();
  }
  function drawIntroArchivePanel(ctx2, state2, colors) {
    const frameX = INTRO_BANNER.coverX;
    const frameY = INTRO_BANNER.coverY;
    const frameSize = INTRO_BANNER.coverSize;
    ctx2.save();
    ctx2.fillStyle = alpha(colors.bg, 0.58);
    ctx2.fillRect(frameX, frameY, frameSize, frameSize);
    ctx2.strokeStyle = alpha(colors.ink, 0.2);
    ctx2.lineWidth = 1.2;
    ctx2.strokeRect(frameX, frameY, frameSize, frameSize);
    drawCoverImage(ctx2, state2.coverBitmap || null, frameX, frameY, frameSize, frameSize, colors, 0);
    drawCornerBrackets(ctx2, frameX, frameY, frameSize, frameSize, 32, colors);
    ctx2.restore();
  }
  function drawEllipsizedText(ctx2, text, x, y, maxWidth, size, fontFamily) {
    const value = String(text ?? "");
    ctx2.font = `${size}px ${fontFamily}`;
    if (maxWidth <= 0) return;
    if (ctx2.measureText(value).width <= maxWidth) {
      ctx2.fillText(value, x, y);
      return;
    }
    const ell = "\u2026";
    let lo = 0;
    let hi = value.length;
    while (lo < hi) {
      const mid = Math.ceil((lo + hi) / 2);
      const candidate = value.slice(0, mid).trimEnd() + ell;
      if (ctx2.measureText(candidate).width <= maxWidth) lo = mid;
      else hi = mid - 1;
    }
    ctx2.fillText(lo > 0 ? value.slice(0, lo).trimEnd() + ell : ell, x, y);
  }
  function drawIntroFittedText(ctx2, text, x, y, maxWidth, maxSize, minSize, fontFamily) {
    let size = maxSize;
    const value = String(text || "");
    ctx2.font = `${size}px ${fontFamily}`;
    while (size > minSize && ctx2.measureText(value).width > maxWidth) {
      size -= 4;
      ctx2.font = `${size}px ${fontFamily}`;
    }
    drawEllipsizedText(ctx2, value, x, y, maxWidth, size, fontFamily);
    return size;
  }
  function drawIntroMicroWaveform(ctx2, state2, x, y, w, h, colors, time) {
    const peaks = state2.peaks || [];
    const bars = 150;
    const step = w / bars;
    const midY = y + h / 2;
    ctx2.save();
    ctx2.strokeStyle = alpha(colors.ink, 0.14);
    ctx2.lineWidth = 1;
    ctx2.beginPath();
    ctx2.moveTo(x, midY);
    ctx2.lineTo(x + w, midY);
    ctx2.stroke();
    ctx2.strokeStyle = alpha(colors.ink, 0.28);
    for (let i = 0; i < bars; i++) {
      const peak = peaks.length ? peaks[Math.min(peaks.length - 1, Math.floor(i / Math.max(1, bars - 1) * (peaks.length - 1)))] : null;
      const fallback = 0.16 + 0.38 * Math.abs(Math.sin(i * 0.31) * Math.cos(i * 0.13));
      const peakH = typeof peak === "number" ? peak : peak?.height || 0;
      const height = Math.max(2, (peak != null ? clamp2(peakH, 0, 1) : fallback) * h);
      const px = x + i * step + step / 2;
      ctx2.beginPath();
      ctx2.moveTo(px, midY - height / 2);
      ctx2.lineTo(px, midY + height / 2);
      ctx2.stroke();
    }
    if (state2.duration > 0) {
      const playX = x + clamp2(time / state2.duration, 0, 1) * w;
      ctx2.strokeStyle = alpha(colors.accent, 0.76);
      ctx2.lineWidth = 2;
      ctx2.beginPath();
      ctx2.moveTo(playX, y - 3);
      ctx2.lineTo(playX, y + h + 3);
      ctx2.stroke();
    }
    ctx2.restore();
  }
  function drawIntroOverlay(ctx2, state2, action, colors, time) {
    const local = time - action.time;
    const duration = Math.max(0.01, action.duration || INTRO_DEFAULT_DURATION);
    const fadeIn = 0.72 + smoothstep2(0, Math.min(0.65, duration * 0.2), local) * 0.28;
    const fadeOut = 1 - smoothstep2(duration - Math.min(0.8, duration * 0.24), duration, local);
    const alphaValue = clamp2(fadeIn * fadeOut, 0, 1);
    if (alphaValue <= 1e-3) return;
    const reveal = easeOutCubic(normalize012(local, 0, Math.min(0.95, duration * 0.26)));
    const title = state2.title || state2.fallbackTitle || t("audio.stage.titleFallback");
    const artist = state2.artist || t("audio.stage.artistFallback");
    const album = state2.album || "Signal Archive";
    const track2 = trackDisplay(state2);
    const { x, y, h, contentX, contentRight } = INTRO_BANNER;
    ctx2.save();
    ctx2.globalAlpha = alphaValue;
    drawIntroShell(ctx2, colors, reveal);
    drawIntroArchivePanel(ctx2, state2, colors);
    ctx2.textAlign = "left";
    ctx2.fillStyle = colors.accent;
    ctx2.fillRect(contentX, y + 60, 9, 9);
    const introHeader = `${t("audio.stage.from")}: ${album}`;
    ctx2.fillStyle = alpha(colors.primary, 0.82);
    const introHeaderX = contentX + 22;
    const introHeaderMaxW = 470;
    drawEllipsizedText(ctx2, introHeader, introHeaderX, y + 70, introHeaderMaxW, 15, FONT_MONO);
    const introHeaderEnd = introHeaderX + Math.min(ctx2.measureText(introHeader).width, introHeaderMaxW);
    ctx2.strokeStyle = alpha(colors.accent, 0.62);
    ctx2.lineWidth = 2;
    const introDashStart = introHeaderEnd + 18;
    const introDashEnd = Math.min(introDashStart + 366 * reveal, contentX + 600);
    if (introDashEnd > introDashStart) {
      ctx2.beginPath();
      ctx2.moveTo(introDashStart, y + 66);
      ctx2.lineTo(introDashEnd, y + 66);
      ctx2.stroke();
    }
    ctx2.textAlign = "right";
    ctx2.font = `14px ${FONT_MONO}`;
    ctx2.fillStyle = colors.accent;
    ctx2.fillText(">>", contentRight, y + 70);
    ctx2.fillStyle = alpha(colors.primary, 0.76);
    ctx2.fillText("AUDIO VISUALIZATION INTERFACE", contentRight - 34, y + 70);
    ctx2.textAlign = "left";
    ctx2.fillStyle = colors.primary;
    drawIntroFittedText(ctx2, title, contentX, y + 220, contentRight - contentX - 56, 116, 60, FONT_BODY);
    ctx2.strokeStyle = alpha(colors.ink, 0.16);
    ctx2.lineWidth = 1.2;
    ctx2.beginPath();
    ctx2.moveTo(contentX, y + 258);
    ctx2.lineTo(contentRight, y + 258);
    ctx2.stroke();
    ctx2.strokeStyle = colors.accent;
    ctx2.lineWidth = 4;
    ctx2.beginPath();
    ctx2.moveTo(contentX, y + 258);
    ctx2.lineTo(contentX + 170 * reveal, y + 258);
    ctx2.stroke();
    const metaY = y + 354;
    const albumX = contentX + 450;
    const metaSepX = albumX - 70;
    const trackBoxW = 176;
    const trackBoxH = 112;
    const trackBoxX = contentRight - trackBoxW;
    const trackBoxY = metaY - 30;
    ctx2.textAlign = "left";
    ctx2.font = `15px ${FONT_MONO}`;
    ctx2.fillStyle = alpha(colors.primary, 0.72);
    ctx2.fillText("ARTIST", contentX, metaY);
    ctx2.fillText("ALBUM", albumX, metaY);
    ctx2.fillStyle = colors.primary;
    drawEllipsizedText(ctx2, artist, contentX, metaY + 54, metaSepX - 24 - contentX, 33, FONT_BODY);
    drawEllipsizedText(ctx2, album, albumX, metaY + 54, trackBoxX - 24 - albumX, 33, FONT_BODY);
    ctx2.strokeStyle = alpha(colors.ink, 0.18);
    ctx2.lineWidth = 1.2;
    ctx2.beginPath();
    ctx2.moveTo(metaSepX, metaY - 16);
    ctx2.lineTo(metaSepX, metaY + 78);
    ctx2.stroke();
    ctx2.strokeStyle = alpha(colors.ink, 0.18);
    ctx2.strokeRect(trackBoxX, trackBoxY, trackBoxW, trackBoxH);
    ctx2.textAlign = "center";
    const trackCx = trackBoxX + trackBoxW / 2;
    ctx2.font = `14px ${FONT_MONO}`;
    ctx2.fillStyle = alpha(colors.primary, 0.68);
    ctx2.fillText("TRACK", trackCx, trackBoxY + 34);
    ctx2.font = `46px ${FONT_MONO}`;
    ctx2.fillStyle = colors.primary;
    ctx2.fillText(track2, trackCx, trackBoxY + 88);
    ctx2.fillStyle = colors.accent;
    ctx2.fillRect(trackBoxX + trackBoxW - 34, trackBoxY - 2, 28 * reveal, 3);
    ctx2.fillRect(trackBoxX + 6, trackBoxY + trackBoxH - 2, 28 * reveal, 3);
    ctx2.textAlign = "left";
    const waveY = y + h - 72;
    ctx2.fillStyle = colors.accent;
    ctx2.beginPath();
    ctx2.moveTo(contentX, waveY + 4);
    ctx2.lineTo(contentX, waveY + 18);
    ctx2.lineTo(contentX + 12, waveY + 11);
    ctx2.closePath();
    ctx2.fill();
    ctx2.textAlign = "left";
    ctx2.font = `13px ${FONT_MONO}`;
    ctx2.fillStyle = alpha(colors.primary, 0.7);
    ctx2.fillText("WAVEFORM PREVIEW", contentX + 24, waveY + 14);
    const waveLabelRight = contentX + 24 + ctx2.measureText("WAVEFORM PREVIEW").width;
    ctx2.textAlign = "right";
    ctx2.fillStyle = alpha(colors.primary, 0.72);
    ctx2.fillText("LIVE FEED", contentRight - 22, waveY + 14);
    const liveLabelLeft = contentRight - 22 - ctx2.measureText("LIVE FEED").width;
    ctx2.fillStyle = colors.accent;
    ctx2.beginPath();
    ctx2.arc(contentRight - 8, waveY + 10, 4, 0, Math.PI * 2);
    ctx2.fill();
    ctx2.textAlign = "left";
    const waveStartX = waveLabelRight + 28;
    const waveEndX = liveLabelLeft - 24;
    drawIntroMicroWaveform(ctx2, state2, waveStartX, waveY - 5, Math.max(80, waveEndX - waveStartX), 38, colors, time);
    ctx2.restore();
  }

  // workshop/catbot-audio/src/upstream/stage-subtitles.js
  function subtitleCardPath(ctx2, x, y, w, h, cut = SUBTITLE.cut) {
    ctx2.beginPath();
    ctx2.moveTo(x + cut, y);
    ctx2.lineTo(x + w, y);
    ctx2.lineTo(x + w, y + h - cut);
    ctx2.lineTo(x + w - cut, y + h);
    ctx2.lineTo(x, y + h);
    ctx2.lineTo(x, y + cut);
    ctx2.closePath();
  }
  function subtitleFittedSize(ctx2, text, preferred, minimum, maxWidth) {
    ctx2.font = `${preferred}px ${FONT_BODY}`;
    const measured = ctx2.measureText(text).width;
    if (!measured || measured <= maxWidth) return preferred;
    return Math.max(minimum, Math.floor(preferred * maxWidth / measured));
  }
  function subtitleRailNoise(seed, index) {
    let value = Number(seed) >>> 0 ^ Math.imul(index + 1, 2654435761);
    value ^= value >>> 16;
    value = Math.imul(value, 2146121005);
    value ^= value >>> 15;
    value = Math.imul(value, 2221713035);
    value ^= value >>> 16;
    return (value >>> 0) / 4294967296;
  }
  function subtitleBarcodeRanks(seed) {
    const order = SUBTITLE_BARCODE_WIDTHS.map((_, index) => ({
      index,
      value: subtitleRailNoise(seed, index)
    })).sort((a, b) => a.value - b.value || a.index - b.index);
    const ranks = new Array(order.length);
    order.forEach((entry, rank) => {
      ranks[entry.index] = rank;
    });
    return ranks;
  }
  function subtitleRailSeed(text, start) {
    let hash = 2166136261;
    for (const character of `${Number(start) || 0}|${String(text || "")}`) {
      hash ^= character.codePointAt(0);
      hash = Math.imul(hash, 16777619);
    }
    return hash >>> 0;
  }
  function subtitleRailPose(localSeconds, durationSeconds, cardW, cardH, randomSeed = 0) {
    const total = Math.max(0.01, Number(durationSeconds) || 0.01);
    const local = clamp2(Number(localSeconds) || 0, 0, total);
    const width = Math.max(1, Number(cardW) || 1);
    const height = Math.max(1, Number(cardH) || 1);
    const introDuration = Math.min(SUBTITLE.inSec, total / 3);
    const outroDuration = Math.min(SUBTITLE.outSec, total / 3);
    const exitStart = Math.max(introDuration, total - outroDuration);
    const railLength = Math.max(8, (height - 24) / 2);
    const cut = Math.min(SUBTITLE.cut, width / 4, height / 4);
    const startY = height * 3 / 4;
    const cornerY = cut + railLength / 2;
    if (local <= introDuration) {
      return {
        phase: "park",
        edge: "left",
        x: 0,
        y: startY,
        angle: Math.PI / 2,
        length: railLength,
        alpha: 1,
        fragments: []
      };
    }
    if (local < exitStart) {
      const cueProgress = normalize012(local, introDuration, exitStart);
      return {
        phase: "track",
        edge: "left",
        x: 0,
        y: startY + (cornerY - startY) * cueProgress,
        angle: Math.PI / 2,
        length: railLength,
        alpha: 1,
        fragments: []
      };
    }
    const exitProgress = normalize012(local, exitStart, total);
    const cornerMorphEnd = 0.36;
    if (exitProgress <= cornerMorphEnd) {
      const morph = smoothstep2(0, cornerMorphEnd, exitProgress);
      const diagonalLength = cut * Math.SQRT2;
      const segments2 = [];
      if (morph <= 0.5) {
        const handoff = smoothstep2(0, 0.5, morph);
        const incomingLength = railLength * (1 - handoff);
        const growingDiagonal = diagonalLength * handoff;
        segments2.push({
          kind: "incoming",
          x: 0,
          y: cut + incomingLength / 2,
          angle: Math.PI / 2,
          length: incomingLength,
          alpha: 1
        });
        segments2.push({
          kind: "diagonal",
          x: growingDiagonal / (2 * Math.SQRT2),
          y: cut - growingDiagonal / (2 * Math.SQRT2),
          angle: -Math.PI / 4,
          length: growingDiagonal,
          alpha: 1
        });
      } else {
        const handoff = smoothstep2(0.5, 1, morph);
        const shrinkingDiagonal = diagonalLength * (1 - handoff);
        const growingHorizontal = SUBTITLE_BARCODE_SPAN * easeOutCubic(handoff);
        segments2.push({
          kind: "diagonal",
          x: cut - shrinkingDiagonal / (2 * Math.SQRT2),
          y: shrinkingDiagonal / (2 * Math.SQRT2),
          angle: Math.PI * 3 / 4,
          length: shrinkingDiagonal,
          alpha: 1
        });
        segments2.push({
          kind: "horizontal",
          x: cut + growingHorizontal / 2,
          y: 0,
          angle: 0,
          length: growingHorizontal,
          alpha: 1
        });
      }
      const lastSegment = segments2[segments2.length - 1];
      const primary2 = lastSegment.length > 1e-3 ? lastSegment : segments2[0];
      return {
        ...primary2,
        phase: "corner-morph",
        edge: "corner",
        segments: segments2,
        fragments: []
      };
    }
    const barcodeProgress = normalize012(exitProgress, cornerMorphEnd, 1);
    const barcodeGrowth = smoothstep2(0, 0.28, barcodeProgress);
    const barcodeStretch = 1 + barcodeGrowth * 0.18;
    const horizontalAlpha = 1 - smoothstep2(0, 0.28, barcodeProgress);
    const eraseProgress = normalize012(barcodeProgress, 0.28, 1);
    const ranks = subtitleBarcodeRanks(randomSeed);
    const segments = [];
    if (horizontalAlpha > 1e-3) {
      const horizontalLength = SUBTITLE_BARCODE_SPAN * barcodeStretch;
      segments.push({
        kind: "horizontal",
        x: cut + horizontalLength / 2,
        y: 0,
        angle: 0,
        length: horizontalLength,
        thickness: SUBTITLE_RAIL_THICKNESS,
        alpha: horizontalAlpha
      });
    }
    let barcodeOffset = 0;
    SUBTITLE_BARCODE_WIDTHS.forEach((barWidth, index) => {
      const orderStart = ranks[index] / Math.max(1, ranks.length - 1) * 0.82;
      const barAlpha = barcodeGrowth * (1 - smoothstep2(orderStart, Math.min(1, orderStart + 0.18), eraseProgress));
      const height2 = SUBTITLE_RAIL_THICKNESS + (SUBTITLE_BARCODE_HEIGHT - SUBTITLE_RAIL_THICKNESS) * barcodeGrowth;
      segments.push({
        kind: "barcode",
        index,
        order: ranks[index],
        x: cut + (barcodeOffset + barWidth / 2) * barcodeStretch,
        y: 0,
        angle: Math.PI / 2,
        length: height2,
        thickness: barWidth * barcodeStretch,
        alpha: barAlpha
      });
      barcodeOffset += barWidth + SUBTITLE_BARCODE_GAP;
    });
    const primary = segments.find((segment) => segment.alpha > 1e-3) || { x: cut + SUBTITLE_BARCODE_SPAN / 2, y: 0, angle: 0, length: 0, alpha: 0 };
    return {
      ...primary,
      phase: "barcode",
      edge: "top",
      segments,
      fragments: []
    };
  }
  function drawSubtitleRailSegment(ctx2, segment, cardX, cardY, colors) {
    if (!(segment?.length > 0) || !(segment?.alpha > 1e-3)) return;
    const thickness = Number(segment.thickness) || SUBTITLE_RAIL_THICKNESS;
    const centerX = cardX + segment.x;
    const centerY = cardY + segment.y;
    ctx2.save();
    ctx2.translate(centerX, centerY);
    ctx2.rotate(segment.angle);
    ctx2.globalAlpha *= segment.alpha;
    ctx2.fillStyle = colors.accent;
    ctx2.fillRect(-segment.length / 2, -thickness / 2, segment.length, thickness);
    ctx2.restore();
  }
  function drawSubtitleRail(ctx2, pose, cardX, cardY, colors) {
    const segments = Array.isArray(pose.segments) ? pose.segments : [pose, ...pose.fragments || []];
    for (const segment of segments) {
      drawSubtitleRailSegment(ctx2, segment, cardX, cardY, colors);
    }
  }
  function drawSubtitleOverlay(ctx2, item, colors, time) {
    const main = item.type === "split" ? item.main : item.action;
    const sub = item.type === "split" ? item.sub : null;
    const mainText = String(main?.text || "");
    const subText = String(sub?.text || "");
    if (!mainText) return;
    const start = Math.min(Number(main.time) || 0, Number(sub?.time) || Infinity);
    const effectiveEnd = Number(item.effectiveEnd);
    if (time < start || time >= effectiveEnd) return;
    const local = time - start;
    const remaining = effectiveEnd - time;
    const inP = easeOutBack(normalize012(local, 0, Math.min(SUBTITLE.inSec, Math.max(0.01, effectiveEnd - start))));
    const fadeOut = smoothstep2(0, Math.min(SUBTITLE.outSec, Math.max(0.01, effectiveEnd - start) / 2), remaining);
    if (fadeOut <= 1e-3) return;
    const maxTextW = SUBTITLE.maxW - SUBTITLE.padX * 2 - 34;
    const mainSize = subtitleFittedSize(ctx2, mainText, SUBTITLE.mainSize, SUBTITLE.minMainSize, maxTextW);
    ctx2.font = `${mainSize}px ${FONT_BODY}`;
    const mainW = ctx2.measureText(mainText).width;
    const subSize = subText ? subtitleFittedSize(ctx2, subText, SUBTITLE.subSize, SUBTITLE.minSubSize, maxTextW) : 0;
    ctx2.font = `${subSize || SUBTITLE.subSize}px ${FONT_BODY}`;
    const subW = subText ? ctx2.measureText(subText).width : 0;
    const cardW = clamp2(Math.ceil(Math.max(mainW, subW) + SUBTITLE.padX * 2 + 34), SUBTITLE.minW, SUBTITLE.maxW);
    const cardH = subText ? 114 : 78;
    const anchorX = overlayCoord(main.params?.x, CANVAS_W, CANVAS_W / 2);
    const anchorY = overlayCoord(main.params?.y, CANVAS_H, CANVAS_H * 0.95);
    const cardX = clamp2(anchorX - cardW / 2, SUBTITLE.safe, CANVAS_W - SUBTITLE.safe - cardW);
    const cardY = clamp2(anchorY - cardH / 2, SUBTITLE.safe, CANVAS_H - SUBTITLE.safe - cardH);
    const centerX = cardX + cardW / 2;
    const centerY = cardY + cardH / 2;
    const scale = 0.92 + 0.08 * inP;
    const rise = (1 - easeOutCubic(clamp2(local / SUBTITLE.inSec, 0, 1))) * 16;
    ctx2.save();
    ctx2.globalAlpha = fadeOut;
    ctx2.translate(centerX, centerY + rise);
    ctx2.scale(scale, scale);
    ctx2.translate(-centerX, -centerY);
    subtitleCardPath(ctx2, cardX + 10, cardY + 10, cardW, cardH);
    ctx2.fillStyle = alpha(colors.primary, 0.18);
    ctx2.fill();
    ctx2.strokeStyle = alpha(colors.primary, 0.52);
    ctx2.lineWidth = 1;
    ctx2.stroke();
    subtitleCardPath(ctx2, cardX, cardY, cardW, cardH);
    ctx2.fillStyle = alpha(colors.bg, 0.965);
    ctx2.fill();
    ctx2.strokeStyle = alpha(colors.ink, 0.62);
    ctx2.lineWidth = 1.25;
    ctx2.stroke();
    ctx2.save();
    subtitleCardPath(ctx2, cardX, cardY, cardW, cardH);
    ctx2.clip();
    ctx2.strokeStyle = alpha(colors.ink, 0.045);
    ctx2.lineWidth = 1;
    const gridSize = 32;
    for (let gx = cardX + gridSize; gx < cardX + cardW; gx += gridSize) {
      ctx2.beginPath();
      ctx2.moveTo(gx, cardY);
      ctx2.lineTo(gx, cardY + cardH);
      ctx2.stroke();
    }
    for (let gy = cardY + gridSize; gy < cardY + cardH; gy += gridSize) {
      ctx2.beginPath();
      ctx2.moveTo(cardX, gy);
      ctx2.lineTo(cardX + cardW, gy);
      ctx2.stroke();
    }
    ctx2.restore();
    const railPose = subtitleRailPose(
      local,
      effectiveEnd - start,
      cardW,
      cardH,
      subtitleRailSeed(`${mainText}
${subText}`, start)
    );
    ctx2.save();
    if (railPose.phase === "corner-morph" || railPose.phase === "barcode") {
      ctx2.globalAlpha = Math.max(ctx2.globalAlpha, 0.58);
    }
    drawSubtitleRail(ctx2, railPose, cardX, cardY, colors);
    ctx2.restore();
    const textX = cardX + SUBTITLE.padX;
    ctx2.textAlign = "left";
    ctx2.textBaseline = "alphabetic";
    ctx2.font = `${mainSize}px ${FONT_BODY}`;
    ctx2.fillStyle = colors.primary;
    ctx2.fillText(mainText, textX, cardY + (subText ? 47 : 51), maxTextW);
    if (subText) {
      ctx2.font = `${subSize}px ${FONT_BODY}`;
      ctx2.fillStyle = alpha(colors.ink, 0.78);
      ctx2.fillText(subText, textX, cardY + 84, maxTextW);
    }
    const total = Math.max(0.01, effectiveEnd - start);
    const progress = clamp2(local / total, 0, 1);
    const progressX = cardX + 24;
    const progressW = cardW - 48;
    const progressY = cardY + cardH - 10;
    ctx2.fillStyle = alpha(colors.ink, 0.16);
    ctx2.fillRect(progressX, progressY, progressW, 2);
    ctx2.fillStyle = colors.accent;
    ctx2.fillRect(progressX, progressY, progressW * progress, 2);
    ctx2.strokeStyle = alpha(colors.ink, 0.54);
    ctx2.lineWidth = 1;
    for (const tickX of [progressX, progressX + progressW / 2, progressX + progressW]) {
      ctx2.beginPath();
      ctx2.moveTo(tickX, progressY - 4);
      ctx2.lineTo(tickX, progressY + 4);
      ctx2.stroke();
    }
    ctx2.strokeStyle = colors.accent;
    ctx2.lineWidth = 1.5;
    ctx2.beginPath();
    ctx2.moveTo(cardX, cardY + 14);
    ctx2.lineTo(cardX, cardY);
    ctx2.lineTo(cardX + 14, cardY);
    ctx2.moveTo(cardX + cardW - 14, cardY + cardH);
    ctx2.lineTo(cardX + cardW, cardY + cardH);
    ctx2.lineTo(cardX + cardW, cardY + cardH - 14);
    ctx2.stroke();
    ctx2.restore();
  }

  // workshop/catbot-audio/src/upstream/stage-mash.js
  function mashCardPath(ctx2, w, h, cut) {
    ctx2.beginPath();
    ctx2.moveTo(cut, 0);
    ctx2.lineTo(w, 0);
    ctx2.lineTo(w, h - cut);
    ctx2.lineTo(w - cut, h);
    ctx2.lineTo(0, h);
    ctx2.lineTo(0, cut);
    ctx2.closePath();
  }
  function drawCompassRose(ctx2, cx, cy, r, colors, a = 1) {
    ctx2.save();
    ctx2.translate(cx, cy);
    ctx2.strokeStyle = alpha(colors.ink, 0.12 * a);
    ctx2.lineWidth = 1;
    for (const rr of [r, r * 0.6]) {
      ctx2.beginPath();
      ctx2.arc(0, 0, rr, 0, Math.PI * 2);
      ctx2.stroke();
    }
    for (let i = 0; i < 8; i++) {
      const long = i % 2 === 0;
      const len = long ? r * 0.96 : r * 0.5;
      const half = long ? r * 0.07 : r * 0.05;
      ctx2.save();
      ctx2.rotate(i * Math.PI / 4);
      ctx2.beginPath();
      ctx2.moveTo(0, -len);
      ctx2.lineTo(half, 0);
      ctx2.lineTo(0, len * 0.18);
      ctx2.lineTo(-half, 0);
      ctx2.closePath();
      ctx2.fillStyle = alpha(colors.ink, 0.06 * a);
      ctx2.fill();
      ctx2.strokeStyle = alpha(colors.ink, 0.12 * a);
      ctx2.stroke();
      ctx2.restore();
    }
    ctx2.restore();
  }
  var mashBgDecorCache = null;
  function getMashBgDecor(w, h) {
    const key = `${w}x${h}`;
    if (mashBgDecorCache && mashBgDecorCache.key === key) return mashBgDecorCache;
    const cols = Math.max(1, Math.floor(w / BG_CELL));
    const rows = Math.max(1, Math.floor(h / BG_CELL));
    const cells = [];
    for (let row = 0; row < rows; row++) {
      for (let col = 0; col < cols; col++) {
        cells.push({ col, row, x: col * BG_CELL, y: row * BG_CELL, key: `${col},${row}` });
      }
    }
    const sample = (ratio) => {
      const set = /* @__PURE__ */ new Set();
      for (const c of cells) if (Math.random() < ratio) set.add(c.key);
      return set;
    };
    const fillCells = sample(BG_FILL_RATIO * 1.8);
    const openCells = sample(BG_OPEN_RATIO);
    const diags = cells.filter(() => Math.random() < BG_DIAG_RATIO * 1.8).map((c) => ({ ...c, slash: Math.random() < 0.5 }));
    const scatter = [];
    const kinds = ["dot", "dot", "square", "plus", "tick", "chev"];
    for (let i = 0; i < 6; i++) {
      const kind = kinds[Math.random() * kinds.length | 0];
      scatter.push({
        kind,
        x: Math.random() * w,
        y: Math.random() * h,
        s: kind === "dot" ? 1 + Math.random() * 1.6 : kind === "square" ? 5 + (Math.random() * 4 | 0) : 6 + Math.random() * 8,
        horizontal: Math.random() < 0.5,
        ch: Math.random() < 0.5 ? ">>" : "<<"
      });
    }
    mashBgDecorCache = { key, cols, rows, cells, fillCells, openCells, diags, scatter };
    return mashBgDecorCache;
  }
  function drawMashBgField(ctx2, w, h, colors) {
    const decor = getMashBgDecor(w, h);
    const { cols, rows } = decor;
    const isOpen = (col, row) => decor.openCells.has(`${col},${row}`);
    ctx2.strokeStyle = colors.grid;
    ctx2.lineWidth = 1;
    for (let col = 0; col <= cols; col++) {
      const gx = col * BG_CELL;
      for (let row = 0; row < rows; row++) {
        if (col > 0 && isOpen(col - 1, row) || col < cols && isOpen(col, row)) continue;
        const gy = row * BG_CELL;
        ctx2.beginPath();
        ctx2.moveTo(gx, gy);
        ctx2.lineTo(gx, gy + BG_CELL);
        ctx2.stroke();
      }
    }
    for (let row = 0; row <= rows; row++) {
      const gy = row * BG_CELL;
      for (let col = 0; col < cols; col++) {
        if (row > 0 && isOpen(col, row - 1) || row < rows && isOpen(col, row)) continue;
        const gx = col * BG_CELL;
        ctx2.beginPath();
        ctx2.moveTo(gx, gy);
        ctx2.lineTo(gx + BG_CELL, gy);
        ctx2.stroke();
      }
    }
    ctx2.fillStyle = alpha(colors.primary, 0.05);
    for (const c of decor.cells) if (decor.fillCells.has(c.key)) ctx2.fillRect(c.x, c.y, BG_CELL, BG_CELL);
    ctx2.strokeStyle = alpha(colors.ink, 0.1);
    ctx2.lineWidth = 0.8;
    for (const d of decor.diags) {
      ctx2.beginPath();
      if (d.slash) {
        ctx2.moveTo(d.x, d.y + BG_CELL);
        ctx2.lineTo(d.x + BG_CELL, d.y);
      } else {
        ctx2.moveTo(d.x, d.y);
        ctx2.lineTo(d.x + BG_CELL, d.y + BG_CELL);
      }
      ctx2.stroke();
    }
    for (const b of decor.scatter) {
      if (b.kind === "dot") {
        ctx2.fillStyle = alpha(colors.ink, 0.22);
        ctx2.beginPath();
        ctx2.arc(b.x, b.y, b.s, 0, Math.PI * 2);
        ctx2.fill();
      } else if (b.kind === "square") {
        ctx2.fillStyle = alpha(colors.primary, 0.18);
        ctx2.fillRect(b.x - b.s / 2, b.y - b.s / 2, b.s, b.s);
      } else if (b.kind === "plus") {
        ctx2.strokeStyle = alpha(colors.ink, 0.22);
        ctx2.lineWidth = 1.2;
        ctx2.beginPath();
        ctx2.moveTo(b.x - b.s, b.y);
        ctx2.lineTo(b.x + b.s, b.y);
        ctx2.moveTo(b.x, b.y - b.s);
        ctx2.lineTo(b.x, b.y + b.s);
        ctx2.stroke();
      } else if (b.kind === "tick") {
        ctx2.strokeStyle = alpha(colors.ink, 0.2);
        ctx2.lineWidth = 1.2;
        ctx2.beginPath();
        if (b.horizontal) {
          ctx2.moveTo(b.x, b.y);
          ctx2.lineTo(b.x + b.s, b.y);
        } else {
          ctx2.moveTo(b.x, b.y);
          ctx2.lineTo(b.x, b.y + b.s);
        }
        ctx2.stroke();
      } else {
        ctx2.fillStyle = alpha(colors.accent, 0.4);
        ctx2.font = `13px ${FONT_MONO}`;
        ctx2.fillText(b.ch, b.x, b.y);
      }
    }
  }
  function drawMashRulers(ctx2, w, h, colors) {
    ctx2.save();
    ctx2.strokeStyle = alpha(colors.ink, 0.34);
    ctx2.lineWidth = 1;
    const y0 = h * 0.3;
    const y1 = h * 0.7;
    const shortTick = 4;
    const longTick = 7;
    const drawL = (edgeX, dir) => {
      ctx2.beginPath();
      ctx2.moveTo(edgeX, y0);
      ctx2.lineTo(edgeX, y1);
      ctx2.stroke();
      let n = 0;
      for (let yy = y0; yy <= y1 + 0.1; yy += 8) {
        const long = n % 4 === 0;
        ctx2.beginPath();
        ctx2.moveTo(edgeX, yy);
        ctx2.lineTo(edgeX + dir * (long ? longTick : shortTick), yy);
        ctx2.stroke();
        n += 1;
      }
      ctx2.beginPath();
      ctx2.moveTo(edgeX, y1);
      ctx2.lineTo(edgeX + dir * longTick, y1);
      ctx2.stroke();
    };
    drawL(13, 1);
    drawL(w - 13, -1);
    ctx2.restore();
  }
  function drawMashBrackets(ctx2, w, h, colors) {
    ctx2.save();
    ctx2.strokeStyle = colors.accent;
    ctx2.lineWidth = 2;
    const s = 16;
    const m = 12;
    ctx2.beginPath();
    ctx2.moveTo(w - m - s, m);
    ctx2.lineTo(w - m, m);
    ctx2.moveTo(w - m, m);
    ctx2.lineTo(w - m, m + s);
    ctx2.stroke();
    ctx2.restore();
  }
  function drawMashCard(ctx2, card, colors, x, y, alphaValue, scale = 1) {
    const { w, h, cut } = MASH_CARD;
    ctx2.save();
    ctx2.translate(x + w / 2, y + h / 2);
    ctx2.scale(scale, scale);
    ctx2.translate(-w / 2, -h / 2);
    ctx2.globalAlpha = alphaValue;
    ctx2.save();
    mashCardPath(ctx2, w, h, cut);
    ctx2.clip();
    ctx2.fillStyle = alpha(colors.bg, 0.86);
    ctx2.fillRect(0, 0, w, h);
    drawMashBgField(ctx2, w, h, colors);
    drawCompassRose(ctx2, w * 0.85, h * 0.52, h * 0.6, colors, 1);
    const veil = ctx2.createLinearGradient(0, 0, w, 0);
    veil.addColorStop(0, alpha(colors.bg, 0.95));
    veil.addColorStop(0.45, alpha(colors.bg, 0.9));
    veil.addColorStop(0.82, alpha(colors.bg, 0.12));
    veil.addColorStop(1, alpha(colors.bg, 0));
    ctx2.fillStyle = veil;
    ctx2.fillRect(0, 0, w, h);
    ctx2.restore();
    mashCardPath(ctx2, w, h, cut);
    ctx2.strokeStyle = alpha(colors.ink, 0.72);
    ctx2.lineWidth = 1.5;
    ctx2.stroke();
    drawMashRulers(ctx2, w, h, colors);
    drawMashBrackets(ctx2, w, h, colors);
    const textX = 44;
    const textMaxW = w * 0.75;
    ctx2.textAlign = "left";
    if ("letterSpacing" in ctx2) ctx2.letterSpacing = "4px";
    ctx2.font = `14px ${FONT_MONO}`;
    ctx2.fillStyle = alpha(colors.ink, 0.55);
    ctx2.fillText("SAMPLE SOURCE", textX, 46);
    if ("letterSpacing" in ctx2) ctx2.letterSpacing = "0px";
    ctx2.fillStyle = colors.primary;
    drawEllipsizedText(ctx2, card.title || "Untitled sample", textX, 102, textMaxW, 42, FONT_BODY);
    ctx2.fillStyle = alpha(colors.ink, 0.78);
    drawEllipsizedText(ctx2, card.author || "--", textX, 142, textMaxW, 22, FONT_BODY);
    ctx2.fillStyle = alpha(colors.primary, 0.7);
    drawEllipsizedText(ctx2, card.origin || "--", textX, 172, textMaxW, 14, FONT_MONO);
    ctx2.restore();
  }
  function mashStackInfluence(action, time) {
    const local = time - action.time;
    if (local <= 0) return 0;
    const intro = MASH_CARD.intro;
    const hold = Math.max(0, Number(action.hold) || 0);
    const outro = MASH_CARD.outro;
    const exitStart = intro + hold;
    if (local < intro) return easeOutCubic(normalize012(local, 0, intro));
    if (local < exitStart) return 1;
    if (local < exitStart + outro) return 1 - smoothstep2(exitStart, exitStart + outro, local);
    return 0;
  }
  function drawMashCards(ctx2, state2, colors, time) {
    const active = (state2.actions || []).filter((action) => action.type === "mash" && activeActionWindow(action, time)).sort((a, b) => b.time - a.time || b.line - a.line);
    for (const card of active.slice().reverse()) {
      const newer = active.filter((candidate) => candidate.time > card.time || candidate.time === card.time && candidate.line > card.line);
      const lift = newer.reduce((sum, candidate) => sum + (MASH_CARD.h + MASH_CARD.gap) * mashStackInfluence(candidate, time), 0);
      const local = time - card.time;
      const inProgress = easeOutBack(normalize012(local, 0, MASH_CARD.intro));
      const exitStart = MASH_CARD.intro + card.hold;
      const exitProgress = normalize012(local, exitStart, exitStart + MASH_CARD.outro);
      const x = -MASH_CARD.w - 30 + (MASH_CARD.x + MASH_CARD.w + 30) * inProgress;
      const y = MASH_CARD.y - lift;
      const alphaValue = 1 - exitProgress;
      const scale = 1 + Math.sin(exitProgress * Math.PI) * 0.08;
      drawMashCard(ctx2, card, colors, x, y, alphaValue, scale);
    }
  }

  // workshop/catbot-audio/src/upstream/stage-background.js
  var bgDecorCache = null;
  function shuffleBg(arr) {
    for (let i = arr.length - 1; i > 0; i--) {
      const j = Math.floor(Math.random() * (i + 1));
      [arr[i], arr[j]] = [arr[j], arr[i]];
    }
    return arr;
  }
  function rectsOverlap(a, b) {
    return a.x < b.x + b.w && a.x + a.w > b.x && a.y < b.y + b.h && a.y + a.h > b.y;
  }
  function bgProtectedRects() {
    return [
      { x: LEFT_ORBIT.coverX - 72, y: LEFT_ORBIT.coverY - 72, w: LEFT_ORBIT.coverW + 144, h: LEFT_ORBIT.coverH + 144 },
      { x: CANVAS_TRANSPORT.x - 60, y: CANVAS_TRANSPORT.y - 82, w: CANVAS_TRANSPORT.w + 120, h: CANVAS_TRANSPORT.h + 110 },
      { x: INFO_PANEL.x - 40, y: INFO_PANEL.y - 36, w: INFO_PANEL.w + 80, h: 250 }
    ];
  }
  function bgIsProtected(x, y, w = 1, h = 1) {
    const rect = { x, y, w, h };
    return bgProtectedRects().some((protectedRect) => rectsOverlap(rect, protectedRect));
  }
  function sampleBalancedBg(cells, ratio) {
    const left = shuffleBg(cells.filter((cell) => cell.x + BG_CELL / 2 < CANVAS_W / 2));
    const right = shuffleBg(cells.filter((cell) => cell.x + BG_CELL / 2 >= CANVAS_W / 2));
    const total = Math.round(cells.length * ratio);
    const leftTarget = Math.min(left.length, Math.floor(total / 2));
    const rightTarget = Math.min(right.length, total - leftTarget);
    const picked = [...left.slice(0, leftTarget), ...right.slice(0, rightTarget)];
    const short = total - picked.length;
    if (short > 0) picked.push(...shuffleBg([...left.slice(leftTarget), ...right.slice(rightTarget)]).slice(0, short));
    return new Set(picked.map((cell) => cell.key));
  }
  function buildBgDecor() {
    const cells = [];
    const specialCells = [];
    for (let row = 0; row < BG_ROWS; row++) {
      for (let col = 0; col < BG_COLS; col++) {
        const x = BG_PAD_X + col * BG_CELL;
        const y = BG_PAD_Y + row * BG_CELL;
        const cell = { col, row, x, y, key: `${col},${row}` };
        cells.push(cell);
        if (!bgIsProtected(x, y, BG_CELL, BG_CELL)) specialCells.push(cell);
      }
    }
    const fillCells = sampleBalancedBg(specialCells, BG_FILL_RATIO);
    const diagCells = sampleBalancedBg(specialCells, BG_DIAG_RATIO);
    const openCells = sampleBalancedBg(specialCells, BG_OPEN_RATIO);
    const diags = [];
    for (const cell of specialCells) {
      if (diagCells.has(cell.key)) diags.push({ ...cell, slash: Math.random() < 0.5 });
    }
    const scatter = [];
    const kinds = ["dot", "dot", "square", "plus", "tick", "chev"];
    const spanX = CANVAS_W - 2 * BG_PAD_X;
    const spanY = CANVAS_H - 2 * BG_PAD_Y;
    for (let i = 0; i < BG_SCATTER_COUNT; i++) {
      let x = BG_PAD_X;
      let y = BG_PAD_Y;
      let guard = 0;
      do {
        x = BG_PAD_X + Math.random() * spanX;
        y = BG_PAD_Y + Math.random() * spanY;
        guard += 1;
      } while (bgIsProtected(x - 18, y - 18, 36, 36) && guard < 30);
      if (bgIsProtected(x - 18, y - 18, 36, 36)) continue;
      const kind = kinds[Math.random() * kinds.length | 0];
      scatter.push({
        kind,
        x,
        y,
        s: kind === "dot" ? 1 + Math.random() * 1.6 : kind === "square" ? 5 + (Math.random() * 4 | 0) : 6 + Math.random() * 8,
        horizontal: Math.random() < 0.5,
        ch: Math.random() < 0.5 ? ">>" : "<<"
      });
    }
    return { cells, fillCells, diags, openCells, scatter };
  }
  function getBgDecor() {
    if (!bgDecorCache) bgDecorCache = buildBgDecor();
    return bgDecorCache;
  }
  var bgCanvasCache = { key: "", canvas: null };
  function drawPanelBackground(ctx2, colors) {
    const cacheKey = `${colors.bg}|${colors.primary}|${colors.accent}|${colors.ink}|${fontGen}`;
    if (bgCanvasCache.key === cacheKey && bgCanvasCache.canvas) {
      ctx2.drawImage(bgCanvasCache.canvas, 0, 0);
      return;
    }
    if (!bgCanvasCache.canvas) {
      bgCanvasCache.canvas = document.createElement("canvas");
      bgCanvasCache.canvas.width = CANVAS_W;
      bgCanvasCache.canvas.height = CANVAS_H;
    }
    const bctx = bgCanvasCache.canvas.getContext("2d", { alpha: false });
    bctx.fillStyle = colors.bg;
    bctx.fillRect(0, 0, CANVAS_W, CANVAS_H);
    const glow = bctx.createRadialGradient(940, 520, 80, 960, 540, 1040);
    glow.addColorStop(0, alpha(colors.accent, 0.05));
    glow.addColorStop(0.58, alpha(colors.bg, 0));
    glow.addColorStop(1, alpha(colors.primary, 0.03));
    bctx.fillStyle = glow;
    bctx.fillRect(0, 0, CANVAS_W, CANVAS_H);
    const decor = getBgDecor();
    bctx.save();
    for (const motif of BG_ARC_MOTIFS) {
      bctx.strokeStyle = alpha(colors.primary, 0.045);
      bctx.lineWidth = 1;
      bctx.beginPath();
      bctx.arc(motif.cx, motif.cy, motif.r, motif.a0, motif.a1);
      bctx.stroke();
      bctx.strokeStyle = alpha(colors.ink, 0.055);
      bctx.beginPath();
      for (let i = 0; i < motif.ticks; i++) {
        const t2 = motif.ticks <= 1 ? 0 : i / (motif.ticks - 1);
        const a = motif.a0 + (motif.a1 - motif.a0) * t2;
        const r1 = motif.r - 14;
        const r2 = motif.r + 14;
        bctx.moveTo(motif.cx + Math.cos(a) * r1, motif.cy + Math.sin(a) * r1);
        bctx.lineTo(motif.cx + Math.cos(a) * r2, motif.cy + Math.sin(a) * r2);
      }
      bctx.stroke();
    }
    const isOpen = (col, row) => decor.openCells.has(`${col},${row}`);
    bctx.strokeStyle = colors.grid;
    bctx.lineWidth = 1;
    bctx.beginPath();
    for (let col = 0; col <= BG_COLS; col++) {
      const x = BG_PAD_X + col * BG_CELL;
      for (let row = 0; row < BG_ROWS; row++) {
        const leftOpen = col > 0 && isOpen(col - 1, row);
        const rightOpen = col < BG_COLS && isOpen(col, row);
        if (leftOpen || rightOpen) continue;
        const y = BG_PAD_Y + row * BG_CELL;
        bctx.moveTo(x, y);
        bctx.lineTo(x, y + BG_CELL);
      }
    }
    for (let row = 0; row <= BG_ROWS; row++) {
      const y = BG_PAD_Y + row * BG_CELL;
      for (let col = 0; col < BG_COLS; col++) {
        const topOpen = row > 0 && isOpen(col, row - 1);
        const bottomOpen = row < BG_ROWS && isOpen(col, row);
        if (topOpen || bottomOpen) continue;
        const x = BG_PAD_X + col * BG_CELL;
        bctx.moveTo(x, y);
        bctx.lineTo(x + BG_CELL, y);
      }
    }
    bctx.stroke();
    bctx.fillStyle = alpha(colors.primary, 0.05);
    for (const c of decor.cells) {
      if (decor.fillCells.has(c.key)) bctx.fillRect(c.x, c.y, BG_CELL, BG_CELL);
    }
    bctx.strokeStyle = alpha(colors.ink, 0.1);
    bctx.lineWidth = 0.8;
    bctx.beginPath();
    for (const d of decor.diags) {
      if (d.slash) {
        bctx.moveTo(d.x, d.y + BG_CELL);
        bctx.lineTo(d.x + BG_CELL, d.y);
      } else {
        bctx.moveTo(d.x, d.y);
        bctx.lineTo(d.x + BG_CELL, d.y + BG_CELL);
      }
    }
    bctx.stroke();
    for (const b of decor.scatter) {
      if (b.kind === "dot") {
        bctx.fillStyle = alpha(colors.ink, 0.22);
        bctx.beginPath();
        bctx.arc(b.x, b.y, b.s, 0, Math.PI * 2);
        bctx.fill();
      } else if (b.kind === "square") {
        bctx.fillStyle = alpha(colors.primary, 0.18);
        bctx.fillRect(b.x - b.s / 2, b.y - b.s / 2, b.s, b.s);
      } else if (b.kind === "plus") {
        bctx.strokeStyle = alpha(colors.ink, 0.22);
        bctx.lineWidth = 1.2;
        bctx.beginPath();
        bctx.moveTo(b.x - b.s, b.y);
        bctx.lineTo(b.x + b.s, b.y);
        bctx.moveTo(b.x, b.y - b.s);
        bctx.lineTo(b.x, b.y + b.s);
        bctx.stroke();
      } else if (b.kind === "tick") {
        bctx.strokeStyle = alpha(colors.ink, 0.2);
        bctx.lineWidth = 1.2;
        bctx.beginPath();
        if (b.horizontal) {
          bctx.moveTo(b.x, b.y);
          bctx.lineTo(b.x + b.s, b.y);
        } else {
          bctx.moveTo(b.x, b.y);
          bctx.lineTo(b.x, b.y + b.s);
        }
        bctx.stroke();
      } else {
        bctx.fillStyle = alpha(colors.accent, 0.4);
        bctx.font = `13px ${FONT_MONO}`;
        bctx.fillText(b.ch, b.x, b.y);
      }
    }
    bctx.restore();
    bgCanvasCache.key = cacheKey;
    ctx2.drawImage(bgCanvasCache.canvas, 0, 0);
  }

  // workshop/catbot-audio/src/upstream/stage-signal.js
  var SPEC_PAD_L = 48;
  var SPEC_PAD_T = 32;
  var SPEC_PAD_R = 40;
  var SPEC_PAD_B = 58;
  var spectrumGridCache = { key: "", canvas: null };
  var spectrumBarMapCache = { key: "", map: null };
  function getSpectrumGridCanvas(state2, colors, nyquist) {
    const { w, h } = SPECTRUM_PANEL;
    const durSec = Math.floor(state2.duration || 0);
    const key = `${colors.primary}|${colors.ink}|${nyquist}|${durSec}|${fontGen}`;
    if (spectrumGridCache.key === key && spectrumGridCache.canvas) {
      return spectrumGridCache.canvas;
    }
    const cw = w + SPEC_PAD_L + SPEC_PAD_R;
    const ch = h + SPEC_PAD_T + SPEC_PAD_B;
    if (!spectrumGridCache.canvas) {
      spectrumGridCache.canvas = document.createElement("canvas");
      spectrumGridCache.canvas.width = cw;
      spectrumGridCache.canvas.height = ch;
    } else if (spectrumGridCache.canvas.width !== cw || spectrumGridCache.canvas.height !== ch) {
      spectrumGridCache.canvas.width = cw;
      spectrumGridCache.canvas.height = ch;
    }
    const g = spectrumGridCache.canvas.getContext("2d");
    g.clearRect(0, 0, cw, ch);
    const ox = SPEC_PAD_L;
    const oy = SPEC_PAD_T;
    g.strokeStyle = alpha(colors.ink, 0.22);
    g.beginPath();
    g.moveTo(ox, oy + h);
    g.lineTo(ox + w, oy + h);
    g.stroke();
    const labels2 = [
      ["20", 20],
      ["200", 200],
      ["1K", 1e3],
      ["2K", 2e3],
      ["5K", 5e3],
      ["10K", 1e4],
      ["20K", 2e4]
    ];
    g.font = `14px ${FONT_MONO}`;
    g.fillStyle = alpha(colors.primary, 0.74);
    g.strokeStyle = alpha(colors.ink, 0.18);
    g.setLineDash([3, 5]);
    g.beginPath();
    for (const [label, hz] of labels2) {
      if (hz > nyquist) continue;
      const px = ox + Math.log(hz / 20) / Math.log(Math.max(1, nyquist) / 20) * w;
      g.fillText(label, px - 14, oy - 10);
      g.moveTo(px, oy);
      g.lineTo(px, oy + h);
    }
    g.stroke();
    g.setLineDash([]);
    g.font = `13px ${FONT_MONO}`;
    g.fillStyle = alpha(colors.ink, 0.56);
    g.strokeStyle = alpha(colors.ink, 0.06);
    g.beginPath();
    for (const db of [0, -20, -40, -60, -80, -100]) {
      const py = oy + Math.abs(db) / 100 * h;
      g.fillText(String(db), ox - 36, py + 4);
      g.moveTo(ox, py);
      g.lineTo(ox + w, py);
    }
    g.stroke();
    g.font = `14px ${FONT_MONO}`;
    g.fillStyle = alpha(colors.ink, 0.58);
    const ticks = Math.max(1, Math.floor(state2.duration / 60));
    for (let i = 0; i <= ticks; i++) {
      const px = ox + i / ticks * w;
      g.fillText(fmtTime(state2.duration / ticks * i), px - 10, oy + h + 44);
    }
    spectrumGridCache.key = key;
    return spectrumGridCache.canvas;
  }
  function getSpectrumBarMap(bars, bw, nyquist, srcLen, minFreq, maxFreq, isLive) {
    const { x, w } = SPECTRUM_PANEL;
    const key = `${bars}|${bw}|${nyquist}|${srcLen}|${minFreq}|${maxFreq}|${isLive ? 1 : 0}`;
    if (spectrumBarMapCache.key === key && spectrumBarMapCache.map) {
      return spectrumBarMapCache.map;
    }
    const barXs = new Float32Array(bars);
    const bLo = new Uint16Array(bars);
    const bHi = new Uint16Array(bars);
    const bFrac = new Float32Array(bars);
    const rolloff = new Float32Array(bars);
    const bBins = new Uint16Array(bars);
    const logRatioNyq = Math.log(Math.max(1, nyquist) / 20);
    const safeMinF = Math.max(10, minFreq || 25);
    const safeMaxF = Math.max(safeMinF + 10, maxFreq || 2e4);
    const logRatioBand = Math.log(safeMaxF / safeMinF);
    for (let i = 0; i < bars; i++) {
      barXs[i] = x + i / bars * w;
      const pct = bars > 1 ? i / (bars - 1) : 0;
      const hz = 20 * Math.exp(logRatioNyq * pct);
      if (isLive && srcLen > 1) {
        const clampedHz = clamp2(hz, safeMinF, safeMaxF);
        const pos = Math.log(clampedHz / safeMinF) / logRatioBand * (srcLen - 1);
        const lo = Math.min(srcLen - 1, Math.max(0, Math.floor(pos)));
        const hi = Math.min(srcLen - 1, lo + 1);
        bLo[i] = lo;
        bHi[i] = hi;
        bFrac[i] = pos - lo;
        rolloff[i] = hz > safeMaxF ? Math.max(0.2, 1 - (hz - safeMaxF) / Math.max(1e3, nyquist - safeMaxF)) : 1;
      } else if (srcLen > 0) {
        bBins[i] = Math.min(srcLen - 1, Math.floor(hz / nyquist * srcLen));
      }
    }
    const map = { barXs, bLo, bHi, bFrac, rolloff, bBins };
    spectrumBarMapCache = { key, map };
    return map;
  }
  function drawSpectrum(ctx2, state2, colors, time, frequencyData) {
    const { x, y, w, h } = SPECTRUM_PANEL;
    const nyquist = (state2.sampleRate || 44100) / 2;
    ctx2.save();
    ctx2.drawImage(getSpectrumGridCanvas(state2, colors, nyquist), x - SPEC_PAD_L, y - SPEC_PAD_T);
    const bw = clamp2(Math.round(state2.barWidth || SPECTRUM_BAR_WIDTH), 1, 12);
    const bars = Math.max(1, Math.floor(w / Math.max(1, bw + 1)));
    if (!state2._smoothBars || state2._smoothBars.length !== bars) {
      state2._smoothBars = new Float32Array(bars);
      state2._smoothBarsTs = performance.now();
    }
    const smoothBars = state2._smoothBars;
    const nowMs = performance.now();
    const dt = state2._smoothBarsTs ? clamp2((nowMs - state2._smoothBarsTs) / 1e3, 4e-3, 0.05) : 1 / 60;
    state2._smoothBarsTs = nowMs;
    const attack = 1 - Math.exp(-dt * 36);
    const release = 1 - Math.exp(-dt * 11);
    const isLive = Boolean(frequencyData && frequencyData.mode === "live" && frequencyData.bands);
    const srcLen = isLive ? (frequencyData.len || frequencyData.bands.length) : (frequencyData?.length || 0);
    const map = getSpectrumBarMap(bars, bw, nyquist, srcLen, frequencyData?.minFreq || 25, frequencyData?.maxFreq || 2e4, isLive);
    let maxLevel = 0;
    const bandsArr = isLive ? frequencyData.bands : null;
    const liveActive = isLive && frequencyData.active === true;
    const hasByteFrames = !isLive && frequencyData && frequencyData.length > 0;
    for (let i = 0; i < bars; i++) {
      let target = 0;
      if (liveActive) {
        const t = bandsArr[map.bLo[i]] * (1 - map.bFrac[i]) + bandsArr[map.bHi[i]] * map.bFrac[i];
        target = t * map.rolloff[i];
        if (target < 0) target = 0;
        else if (target > 1) target = 1;
      } else if (hasByteFrames) {
        target = clamp2(frequencyData[map.bBins[i]] / 255, 0, 1);
      }
      const prev = smoothBars[i];
      const next = prev + (target - prev) * (target > prev ? attack : release);
      const cleaned = next < 1e-3 && target === 0 ? 0 : next;
      smoothBars[i] = cleaned;
      if (cleaned > maxLevel) maxLevel = cleaned;
    }
    state2._spectrumSettling = maxLevel > 1e-3;
    if (maxLevel > 1e-3) {
      ctx2.fillStyle = alpha(colors.primary, 0.84);
      ctx2.beginPath();
      for (let i = 0; i < bars; i++) {
        const bh = smoothBars[i] * h * 0.95;
        if (bh < 1) continue;
        ctx2.rect(map.barXs[i], y + h - bh, bw, bh);
      }
      ctx2.fill();
    }
    ctx2.restore();
  }
  var waveformCanvasCache = { peaksRef: null, colorKey: "", canvas: null };
  function getWaveformStaticCanvas(peaks, colors) {
    const { w, h } = WAVEFORM_PANEL;
    const colorKey = `${colors.primary}|${colors.ink}`;
    if (waveformCanvasCache.peaksRef === peaks && waveformCanvasCache.colorKey === colorKey && waveformCanvasCache.canvas) {
      return waveformCanvasCache.canvas;
    }
    const cw = w + 4;
    const ch = h + 4;
    if (!waveformCanvasCache.canvas) {
      waveformCanvasCache.canvas = document.createElement("canvas");
      waveformCanvasCache.canvas.width = cw;
      waveformCanvasCache.canvas.height = ch;
    } else if (waveformCanvasCache.canvas.width !== cw || waveformCanvasCache.canvas.height !== ch) {
      waveformCanvasCache.canvas.width = cw;
      waveformCanvasCache.canvas.height = ch;
    }
    const wc = waveformCanvasCache.canvas.getContext("2d");
    wc.clearRect(0, 0, cw, ch);
    const ox = 2;
    const oy = 2;
    wc.strokeStyle = alpha(colors.ink, 0.18);
    wc.strokeRect(ox, oy, w, h);
    wc.strokeStyle = alpha(colors.ink, 0.12);
    wc.beginPath();
    wc.moveTo(ox, oy + h - 4);
    wc.lineTo(ox + w, oy + h - 4);
    wc.stroke();
    const step = peaks.length ? w / peaks.length : w;
    const barW = Math.max(1, step * 0.68);
    const baseY = oy + h - 4;
    const usableH = Math.max(8, h - 8);
    wc.fillStyle = alpha(colors.primary, 0.58);
    wc.beginPath();
    for (let i = 0; i < peaks.length; i++) {
      const p = peaks[i];
      const hVal = typeof p === "number" ? p : p?.height || 0;
      const rVal = typeof p === "number" ? p : p?.rms || 0;
      const barH = Math.max(rVal > 1e-8 ? 1.5 : 0, clamp2(hVal, 0, 1) * usableH);
      const px = ox + i * step + Math.max(0, (step - barW) / 2);
      if (barH > 0) wc.rect(px, baseY - barH, barW, barH);
    }
    wc.fill();
    waveformCanvasCache.peaksRef = peaks;
    waveformCanvasCache.colorKey = colorKey;
    return waveformCanvasCache.canvas;
  }
  function drawWaveform(ctx2, state2, colors, currentTime) {
    const { x, y, w, h } = WAVEFORM_PANEL;
    const peaks = state2.peaks || [];
    ctx2.save();
    ctx2.drawImage(getWaveformStaticCanvas(peaks, colors), x - 2, y - 2);
    const playX = x + clamp2(currentTime / Math.max(1, state2.duration), 0, 1) * w;
    ctx2.strokeStyle = colors.accent;
    ctx2.lineWidth = 5;
    ctx2.beginPath();
    ctx2.moveTo(playX, y - 5);
    ctx2.lineTo(playX, y + h + 5);
    ctx2.stroke();
    ctx2.fillStyle = colors.accent;
    ctx2.fillRect(playX - 23, y - 28, 46, 20);
    ctx2.fillStyle = colors.primary;
    ctx2.font = `13px ${FONT_MONO}`;
    ctx2.textAlign = "center";
    ctx2.textBaseline = "alphabetic";
    ctx2.fillText(fmtTime(currentTime), playX, y - 13);
    ctx2.textAlign = "left";
    ctx2.restore();
  }
  function drawGauge(ctx2, x, y, w, h, label, value, unit, colors, pct = 0.6) {
    ctx2.save();
    ctx2.font = `15px ${FONT_MONO}`;
    ctx2.fillStyle = colors.accent;
    ctx2.fillText(label, x, y);
    ctx2.font = `34px ${FONT_MONO}`;
    ctx2.fillStyle = colors.primary;
    ctx2.fillText(value, x + 16, y + 46);
    ctx2.font = `15px ${FONT_MONO}`;
    ctx2.fillStyle = alpha(colors.ink, 0.62);
    ctx2.fillText(unit, x + w - 44, y + 44);
    ctx2.strokeStyle = alpha(colors.ink, 0.24);
    ctx2.beginPath();
    ctx2.moveTo(x, y + 84);
    ctx2.lineTo(x + w, y + 84);
    ctx2.stroke();
    ctx2.strokeStyle = colors.accent;
    ctx2.lineWidth = 6;
    ctx2.beginPath();
    ctx2.moveTo(x, y + 84);
    ctx2.lineTo(x + w * clamp2(pct, 0, 1), y + 84);
    ctx2.stroke();
    ctx2.restore();
  }
  function drawMeters(ctx2, state2, colors, currentTime) {
    const { x, y, w, h } = METER_PANEL;
    const dynamicRange = getLocalDynamicRangeAtTime(state2, currentTime);
    const loudness = getCurrentRmsAtTime(state2, currentTime);
    const dr = dynamicRange == null ? "--" : dynamicRange.toFixed(1);
    const loud = loudness == null ? "--" : loudness.toFixed(1);
    const gaugeW = Math.min(250, (w - 32) / 2);
    const gap = 32;
    drawGauge(ctx2, x, y, gaugeW, h, "Dynamic range", dr, "dB", colors, dynamicRange ? dynamicRange / 16 : 0.1);
    drawGauge(ctx2, x + gaugeW + gap, y, gaugeW, h, "Loudness*", loud, "dB", colors, loudness ? clamp2((loudness + 60) / 60, 0, 1) : 0.1);
  }
  function drawMetaSummary(ctx2, state2, colors) {
    const { x, y, w } = SUMMARY_PANEL;
    const ext = state2.audioFile ? (state2.audioFile.name.split(".").pop() || "").toUpperCase() : "";
    const channels = state2.channels ? state2.channels === 1 ? "Mono" : state2.channels === 2 ? "Stereo" : `${state2.channels} ch` : "--";
    const items = [
      ["Sample rate", state2.sampleRate ? `${(state2.sampleRate / 1e3).toFixed(1)} kHz` : "--"],
      ["Bit depth", state2.bitDepth ? `${state2.bitDepth}-bit` : "--"],
      ["Channels", channels],
      ["Bitrate", state2.bitrateKbps ? `${Math.round(state2.bitrateKbps)} kbps` : "--"],
      ["File size", state2.audioFile ? `${(state2.audioFile.size / 1048576).toFixed(1)} MB` : "--"],
      ["Format", ext || "--"]
    ];
    ctx2.save();
    ctx2.textAlign = "left";
    const colW = w / 3;
    for (let i = 0; i < items.length; i++) {
      const [label, value] = items[i];
      const cx = x + i % 3 * colW;
      const labelY = y + (i / 3 | 0) * 58;
      ctx2.font = `13px ${FONT_MONO}`;
      ctx2.fillStyle = alpha(colors.ink, 0.6);
      ctx2.fillText(label, cx, labelY);
      ctx2.font = `18px ${FONT_MONO}`;
      ctx2.fillStyle = value === "--" ? alpha(colors.ink, 0.4) : colors.primary;
      ctx2.fillText(value, cx, labelY + 24, colW - 12);
    }
    ctx2.restore();
  }

  // workshop/catbot-audio/src/upstream/stage-transport.js
  function canvasTransportButtons() {
    const { x, y, w, h } = CANVAS_TRANSPORT;
    const cy = y + h * 0.55;
    return [
      { id: "back", cx: x + 48, cy, r: 36 },
      { id: "toggle", cx: x + w / 2, cy, r: 54 },
      { id: "forward", cx: x + w - 48, cy, r: 36 }
    ];
  }
  function drawTransportIcon(ctx2, button, playing, colors) {
    const { id: id2, cx, cy } = button;
    ctx2.save();
    if (id2 === "toggle") {
      ctx2.fillStyle = colors.bg;
      if (playing) {
        ctx2.fillRect(cx - 10, cy - 16, 7, 32);
        ctx2.fillRect(cx + 3, cy - 16, 7, 32);
      } else {
        ctx2.beginPath();
        ctx2.moveTo(cx - 9, cy - 18);
        ctx2.lineTo(cx - 9, cy + 18);
        ctx2.lineTo(cx + 19, cy);
        ctx2.closePath();
        ctx2.fill();
      }
    } else {
      const dir = id2 === "back" ? -1 : 1;
      const iconW = 28;
      const iconH = 30;
      ctx2.fillStyle = colors.primary;
      for (let i = 0; i < 2; i++) {
        const offset = i * 14;
        ctx2.beginPath();
        if (dir > 0) {
          ctx2.moveTo(cx - 13 + offset, cy - iconH / 2);
          ctx2.lineTo(cx - 13 + offset, cy + iconH / 2);
          ctx2.lineTo(cx - 13 + offset + iconW * 0.62, cy);
        } else {
          ctx2.moveTo(cx + 13 - offset, cy - iconH / 2);
          ctx2.lineTo(cx + 13 - offset, cy + iconH / 2);
          ctx2.lineTo(cx + 13 - offset - iconW * 0.62, cy);
        }
        ctx2.closePath();
        ctx2.fill();
      }
    }
    ctx2.restore();
  }
  function drawCanvasTransport(ctx2, state2, colors, time) {
    const { x, y, w, h } = CANVAS_TRANSPORT;
    const playing = state2.playing || state2.exportRendering;
    ctx2.save();
    const buttons = canvasTransportButtons();
    for (const button of buttons) {
      const isToggle = button.id === "toggle";
      ctx2.strokeStyle = alpha(colors.ink, 0.28);
      ctx2.lineWidth = 1.4;
      ctx2.beginPath();
      ctx2.arc(button.cx, button.cy, button.r, 0, Math.PI * 2);
      ctx2.stroke();
      if (isToggle) {
        ctx2.strokeStyle = alpha(colors.primary, 0.18);
        ctx2.beginPath();
        ctx2.arc(button.cx, button.cy, button.r + 22, 0, Math.PI * 2);
        ctx2.stroke();
        for (let i = 0; i < 6; i++) {
          const a = i / 6 * Math.PI * 2 + time * 0.38;
          ctx2.fillStyle = i % 2 ? alpha(colors.primary, 0.45) : colors.accent;
          ctx2.beginPath();
          ctx2.arc(button.cx + Math.cos(a) * (button.r + 22), button.cy + Math.sin(a) * (button.r + 22), i % 2 ? 2.4 : 3.7, 0, Math.PI * 2);
          ctx2.fill();
        }
        ctx2.fillStyle = colors.primary;
        ctx2.beginPath();
        ctx2.arc(button.cx, button.cy, button.r - 4, 0, Math.PI * 2);
        ctx2.fill();
        ctx2.fillStyle = colors.bg;
        ctx2.textAlign = "center";
        drawTransportIcon(ctx2, button, playing, colors);
      } else {
        ctx2.textAlign = "center";
        drawTransportIcon(ctx2, button, playing, colors);
      }
    }
    ctx2.textAlign = "left";
    ctx2.restore();
  }

  // workshop/catbot-audio/src/upstream/stage-effects.js
  function getActionSurface(state2, key = "action") {
    const canvasKey = key === "action" ? "actionCanvas" : `${key}Canvas`;
    const ctxKey = key === "action" ? "actionCtx" : `${key}Ctx`;
    if (!state2[canvasKey]) {
      state2[canvasKey] = document.createElement("canvas");
      state2[canvasKey].width = CANVAS_W;
      state2[canvasKey].height = CANVAS_H;
      state2[ctxKey] = state2[canvasKey].getContext("2d", { alpha: false });
      state2[ctxKey].imageSmoothingQuality = "high";
    }
    return { canvas: state2[canvasKey], ctx: state2[ctxKey] };
  }
  function resetActionSurface(surface) {
    surface.ctx.setTransform(1, 0, 0, 1, 0, 0);
    surface.ctx.clearRect(0, 0, CANVAS_W, CANVAS_H);
  }
  var motionHistoryByCanvas = /* @__PURE__ */ new WeakMap();
  var glowMaskByCanvas = /* @__PURE__ */ new WeakMap();
  function createEffectSurface(width, height, alphaEnabled) {
    const canvas2 = document.createElement("canvas");
    canvas2.width = width;
    canvas2.height = height;
    const ctx2 = canvas2.getContext("2d", { alpha: alphaEnabled });
    ctx2.imageSmoothingEnabled = true;
    ctx2.imageSmoothingQuality = "high";
    return { canvas: canvas2, ctx: ctx2 };
  }
  function motionHistoryFor(canvas2) {
    let history = motionHistoryByCanvas.get(canvas2);
    if (!history) {
      history = {
        surfaces: [createEffectSurface(CANVAS_W, CANVAS_H, false), createEffectSurface(CANVAS_W, CANVAS_H, false)],
        current: 0,
        valid: false,
        lastTime: NaN
      };
      motionHistoryByCanvas.set(canvas2, history);
    }
    return history;
  }
  function resetMotionHistory(canvas2) {
    const history = motionHistoryByCanvas.get(canvas2);
    if (!history) return;
    history.valid = false;
    history.lastTime = NaN;
  }
  function motionBlurTemporalParams(strength, frameDelta) {
    const normalizedStrength = clamp2(Number(strength) || 0, 0, 1);
    const tau = 0.015 + 0.12 * normalizedStrength;
    const resetAfter = Math.max(0.25, tau * 3);
    const retention = Number.isFinite(frameDelta) && frameDelta > 0 ? Math.exp(-frameDelta / tau) : 0;
    return { strength: normalizedStrength, tau, resetAfter, retention, mix: 0.55 * normalizedStrength };
  }
  function updateMotionAccumulator(destinationCanvas, source, strength, time) {
    const history = motionHistoryFor(destinationCanvas);
    const delta = time - history.lastTime;
    const temporal = motionBlurTemporalParams(strength, delta);
    const mustReset = !history.valid || !Number.isFinite(delta) || delta <= 0 || delta > temporal.resetAfter;
    if (mustReset) {
      const surface = history.surfaces[history.current];
      surface.ctx.globalCompositeOperation = "copy";
      surface.ctx.globalAlpha = 1;
      surface.ctx.filter = "none";
      surface.ctx.drawImage(source, 0, 0, CANVAS_W, CANVAS_H);
      history.valid = true;
      history.lastTime = time;
      return surface.canvas;
    }
    const nextIndex = history.current === 0 ? 1 : 0;
    const previous = history.surfaces[history.current];
    const next = history.surfaces[nextIndex];
    next.ctx.globalCompositeOperation = "copy";
    next.ctx.globalAlpha = 1;
    next.ctx.filter = "none";
    next.ctx.drawImage(source, 0, 0, CANVAS_W, CANVAS_H);
    next.ctx.globalCompositeOperation = "source-over";
    next.ctx.globalAlpha = temporal.retention;
    next.ctx.drawImage(previous.canvas, 0, 0, CANVAS_W, CANVAS_H);
    next.ctx.globalAlpha = 1;
    history.current = nextIndex;
    history.lastTime = time;
    return next.canvas;
  }
  function glowMaskFor(canvas2) {
    let mask = glowMaskByCanvas.get(canvas2);
    if (!mask) {
      mask = {
        sample: createEffectSurface(GLOW_MASK_W, GLOW_MASK_H, false),
        output: createEffectSurface(GLOW_MASK_W, GLOW_MASK_H, true),
        outputData: null
      };
      glowMaskByCanvas.set(canvas2, mask);
    }
    return mask;
  }
  function colorDistanceSquared(r, g, b, target) {
    const dr = r - target.r;
    const dg = g - target.g;
    const db = b - target.b;
    return dr * dr + dg * dg + db * db;
  }
  function projectedColorSimilarity(r, g, b, background, target) {
    const vx = target.r - background.r;
    const vy = target.g - background.g;
    const vz = target.b - background.b;
    const lengthSq = vx * vx + vy * vy + vz * vz;
    if (lengthSq < 1) return 0;
    const px = r - background.r;
    const py = g - background.g;
    const pz = b - background.b;
    const projection = clamp2((px * vx + py * vy + pz * vz) / lengthSq, 0, 1);
    if (projection < 0.08) return 0;
    const rx = px - vx * projection;
    const ry = py - vy * projection;
    const rz = pz - vz * projection;
    const residualSq = rx * rx + ry * ry + rz * rz;
    if (residualSq >= 32 * 32) return 0;
    return projection * (1 - Math.sqrt(residualSq) / 32);
  }
  function buildSelectiveGlowMask(destinationCanvas, source, glowSlots, colors) {
    const record = glowMaskFor(destinationCanvas);
    record.sample.ctx.globalCompositeOperation = "copy";
    record.sample.ctx.globalAlpha = 1;
    record.sample.ctx.filter = "none";
    record.sample.ctx.drawImage(source, 0, 0, GLOW_MASK_W, GLOW_MASK_H);
    const sampled = record.sample.ctx.getImageData(0, 0, GLOW_MASK_W, GLOW_MASK_H);
    if (!record.outputData) record.outputData = record.output.ctx.createImageData(GLOW_MASK_W, GLOW_MASK_H);
    const output = record.outputData.data;
    const background = hexToRgb(colors.bg) || { r: 232, g: 228, b: 220 };
    const targets = Object.entries(glowSlots).filter(([, strength]) => strength > 1e-3).map(([slot, strength]) => ({ slot, strength, rgb: hexToRgb(colors[slot]) })).filter((target) => target.rgb);
    for (let i = 0; i < sampled.data.length; i += 4) {
      const r = sampled.data[i];
      const g = sampled.data[i + 1];
      const b = sampled.data[i + 2];
      let bestScore = 0;
      let bestColor = null;
      for (const target of targets) {
        const directDistanceSq = colorDistanceSquared(r, g, b, target.rgb);
        const direct = directDistanceSq < 72 * 72 ? 1 - Math.sqrt(directDistanceSq) / 72 : 0;
        const projected = target.slot === "bg" ? 0 : projectedColorSimilarity(r, g, b, background, target.rgb);
        const score = Math.max(direct, projected) * target.strength;
        if (score > bestScore) {
          bestScore = score;
          bestColor = target.rgb;
        }
      }
      output[i] = bestColor?.r || 0;
      output[i + 1] = bestColor?.g || 0;
      output[i + 2] = bestColor?.b || 0;
      output[i + 3] = Math.round(clamp2(bestScore, 0, 1) * 255);
    }
    record.output.ctx.putImageData(record.outputData, 0, 0);
    return record.output.canvas;
  }
  function drawEffectImage(ctx2, source, fx, dx, dy, scale = 1, alphaValue = 1) {
    const overscan = 1 + Math.min(0.08, (Math.abs(fx.shakeX) + Math.abs(fx.shakeY)) / 1600) + Math.abs(fx.shakeZoom) / 500;
    const finalScale = clamp2(overscan * scale * (1 + fx.shakeZoom / 180), 0.72, 1.45);
    const w = CANVAS_W * finalScale;
    const h = CANVAS_H * finalScale;
    ctx2.globalAlpha = alphaValue;
    ctx2.drawImage(source, (CANVAS_W - w) / 2 + dx, (CANVAS_H - h) / 2 + dy, w, h);
  }
  function applyCanvasEffects(ctx2, state2, source, effects, time, colors) {
    const fx = combineFrameEffects(effects, time);
    ctx2.save();
    ctx2.clearRect(0, 0, CANVAS_W, CANVAS_H);
    ctx2.fillStyle = colors.bg;
    ctx2.fillRect(0, 0, CANVAS_W, CANVAS_H);
    const brightness = clamp2(1 + fx.exposure, 0.2, 2.6);
    const contrast = clamp2(1 + fx.exposure * 0.28, 0.45, 2.1);
    const baseFilter = `${fx.blur > 0.01 ? `blur(${fx.blur.toFixed(2)}px) ` : ""}brightness(${brightness}) contrast(${contrast})`;
    ctx2.filter = baseFilter;
    drawEffectImage(ctx2, source, fx, fx.shakeX, fx.shakeY, 1, 1);
    if (fx.motionStrength > 1e-3) {
      const accumulated = updateMotionAccumulator(ctx2.canvas, source, fx.motionStrength, time);
      const temporal = motionBlurTemporalParams(fx.motionStrength, 0);
      ctx2.save();
      ctx2.filter = baseFilter;
      drawEffectImage(ctx2, accumulated, fx, fx.shakeX, fx.shakeY, 1, temporal.mix);
      ctx2.restore();
    } else resetMotionHistory(ctx2.canvas);
    if (fx.glow > 0.01) {
      const glowMask = buildSelectiveGlowMask(ctx2.canvas, source, fx.glowSlots, colors);
      ctx2.save();
      ctx2.globalCompositeOperation = "lighter";
      ctx2.filter = `blur(${(18 + fx.glow * 18).toFixed(2)}px) brightness(${1 + fx.glow * 0.55})`;
      drawEffectImage(ctx2, glowMask, fx, fx.shakeX, fx.shakeY, 1.015, clamp2(fx.glow * 0.45, 0.08, 0.5));
      ctx2.restore();
    }
    ctx2.restore();
  }

  // workshop/catbot-audio/src/upstream/stage-scene.js
  function drawTextOverlay(ctx2, action, colors, time) {
    const local = time - action.time;
    const duration = Math.max(0.01, action.duration || 3);
    const fade = Math.min(smoothstep2(0, 0.25, local), 1 - smoothstep2(duration - 0.35, duration, local));
    if (fade <= 1e-3) return;
    const size = clamp2(Number(action.params?.size) || 86, 18, 220);
    const x = overlayCoord(action.params?.x, CANVAS_W, CANVAS_W / 2);
    const y = overlayCoord(action.params?.y, CANVAS_H, CANVAS_H / 2);
    const lift = (1 - easeOutCubic(normalize012(local, 0, 0.65))) * 30;
    ctx2.save();
    ctx2.globalAlpha = fade;
    ctx2.textAlign = ["left", "right", "center"].includes(action.params?.align) ? action.params.align : "center";
    ctx2.font = `${size}px ${FONT_BODY}`;
    ctx2.fillStyle = colors.primary;
    ctx2.shadowColor = alpha(colors.accent, 0.38);
    ctx2.shadowBlur = 22;
    ctx2.fillText(action.text, x, y + lift, CANVAS_W * 0.82);
    ctx2.restore();
  }
  function drawActionOverlays(ctx2, state2, runtime, time) {
    for (const action of runtime.overlays) {
      if (action.type === "intro") drawIntroOverlay(ctx2, state2, action, runtime.colors, time);
      else if (action.type === "text") drawTextOverlay(ctx2, action, runtime.colors, time);
    }
    for (const item of runtime.subtitlePresentation?.items || []) drawSubtitleOverlay(ctx2, item, runtime.colors, time);
    drawMashCards(ctx2, state2, runtime.colors, time);
  }
  function drawCoreScene(ctx2, state2, colors, currentTime = 0, frequencyData = null, orbitRotationTime = currentTime) {
    drawPanelBackground(ctx2, colors, currentTime);
    drawOrbitCoverSystem(ctx2, state2, colors, currentTime, orbitRotationTime);
    drawMetadataConsole(ctx2, state2, colors, currentTime);
    drawSpectrum(ctx2, state2, colors, currentTime, frequencyData);
    drawCanvasTransport(ctx2, state2, colors, currentTime);
    drawWaveform(ctx2, state2, colors, currentTime);
    drawMeters(ctx2, state2, colors, currentTime);
    drawMetaSummary(ctx2, state2, colors);
    ctx2.save();
    ctx2.font = `13px ${FONT_MONO}`;
    ctx2.fillStyle = alpha(colors.ink, 0.45);
    ctx2.fillText("*estimated short-window RMS metrics", SPECTRUM_PANEL.x, RHS_FOOTER_Y);
    ctx2.restore();
  }
  function drawSceneWithBackgroundEffects(ctx2, state2, runtime, currentTime, frequencyData, orbitRotationTime) {
    if (!runtime.backgroundEffects.length) {
      drawCoreScene(ctx2, state2, runtime.colors, currentTime, frequencyData, orbitRotationTime);
      return;
    }
    const baseSurface = getActionSurface(state2, "actionBase");
    resetActionSurface(baseSurface);
    drawCoreScene(baseSurface.ctx, state2, runtime.colors, currentTime, frequencyData, orbitRotationTime);
    applyCanvasEffects(ctx2, state2, baseSurface.canvas, runtime.backgroundEffects, currentTime, runtime.colors);
  }
  function drawComposedScene(ctx2, state2, runtime, currentTime, frequencyData, orbitRotationTime) {
    drawSceneWithBackgroundEffects(ctx2, state2, runtime, currentTime, frequencyData, orbitRotationTime);
    drawActionOverlays(ctx2, state2, runtime, currentTime);
  }
  function drawScene(ctx2, state2, currentTime = 0, frequencyData = null, options = {}) {
    const orbitRotationTime = Number.isFinite(Number(options.orbitRotationTime)) ? Number(options.orbitRotationTime) : performance.now() / 1e3;
    const runtime = actionRuntime(state2, currentTime);
    if (ctx2 === state2.ctx) {
      const inline = runtime.effects.length > 0 || runtime.backgroundEffects.length > 0;
      if (inline !== state2.orbitRingsInline && state2.orbitCtx) {
        if (inline) state2.orbitCtx.clearRect(0, 0, CANVAS_W, CANVAS_H);
        else drawOrbitOverlay(state2, currentTime, orbitRotationTime);
      }
      state2.orbitRingsInline = inline;
    }
    if (runtime.effects.length) {
      const surface = getActionSurface(state2, "actionFrame");
      resetActionSurface(surface);
      drawComposedScene(surface.ctx, state2, runtime, currentTime, frequencyData, orbitRotationTime);
      applyCanvasEffects(ctx2, state2, surface.canvas, runtime.effects, currentTime, runtime.colors);
      return;
    }
    drawComposedScene(ctx2, state2, runtime, currentTime, frequencyData, orbitRotationTime);
  }
  function canvasPointFromEvent(state2, event) {
    const rect = state2.canvas.getBoundingClientRect();
    if (!rect.width || !rect.height) return null;
    return {
      x: (event.clientX - rect.left) / rect.width * CANVAS_W,
      y: (event.clientY - rect.top) / rect.height * CANVAS_H
    };
  }
  function hitCanvasTransport(state2, event) {
    const point = canvasPointFromEvent(state2, event);
    if (!point) return null;
    for (const button of canvasTransportButtons()) {
      if (Math.hypot(point.x - button.cx, point.y - button.cy) <= button.r + 8) {
        return button.id;
      }
    }
    return null;
  }
  function waveformTimeFromEvent(state2, event) {
    const point = canvasPointFromEvent(state2, event);
    if (!point) return null;
    const { x, y, w, h } = WAVEFORM_PANEL;
    if (point.x < x || point.x > x + w || point.y < y - 18 || point.y > y + h + 18) return null;
    return clamp2((point.x - x) / Math.max(1, w), 0, 1) * (state2.duration || 0);
  }

  // workshop/catbot-audio/src/model.js
  var compareGeneration = (next, current) => Number.isFinite(next?.generation) && Number.isFinite(current?.generation) ? next.generation - current.generation : 0;
  function position(clock2, now2) {
    if (!clock2) return 0;
    const elapsed = clock2.state === "playing" ? Math.max(0, Math.min(1500, now2 - clock2.sampledAtMs)) : 0;
    return Math.max(0, Math.min(
      clock2.durationSeconds > 0 ? clock2.durationSeconds : Infinity,
      clock2.positionSeconds + elapsed * (clock2.playbackRate || 1) / 1e3
    ));
  }
  function findLine(lines, milliseconds) {
    let left = 0, right = lines.length;
    while (left < right) {
      const mid = left + right >>> 1;
      if (lines[mid].timeMs <= milliseconds) left = mid + 1;
      else right = mid;
    }
    return left - 1;
  }
  function subtitleCues(doc, seconds, duration) {
    if (doc?.kind === "plain" && doc.plainText) return { index: 0, cues: [{ type: "subtitle", time: 0, duration: duration || 8, text: doc.plainText.split("\n").filter(Boolean).slice(0, 2).join(" \xB7 ").slice(0, 500), params: {} }] };
    if (!doc || doc.kind !== "synced") return { index: -1, cues: [] };
    const offset = (doc.offsetMs || 0) / 1e3;
    const index = findLine(doc.lines, (seconds + offset) * 1e3);
    if (index < 0) return { index, cues: [] };
    const line = doc.lines[index];
    const start = Math.max(0, line.timeMs / 1e3 - offset);
    const end = Math.min(
      line.endMs / 1e3 - offset || Infinity,
      doc.lines[index + 1]?.timeMs / 1e3 - offset || Infinity,
      duration || start + 8
    );
    const cue = {
      type: "subtitle",
      time: start,
      duration: Math.max(0.01, end - start),
      text: line.text,
      params: { split: Boolean(line.translation), role: line.translation ? "main" : "" }
    };
    return { index, cues: line.translation ? [cue, { ...cue, text: line.translation, params: { split: true, role: "sub" } }] : [cue] };
  }

  // workshop/catbot-audio/src/preferences.js
  var defaults = { tone: "original", bg: "#e8e4dc", primary: "#0f1c4a", accent: "#e6b817", ink: "#0a0a0a", barWidth: 6, titleRolling: true, actions: "" };
  var ids = { "bar-width": "barWidth", "title-rolling": "titleRolling" };
  var Preferences = class {
    constructor(bridge2, state2, refresh2, notify2) {
      this.bridge = bridge2;
      this.state = state2;
      this.refresh = refresh2;
      this.notify = notify2;
      this.value = { ...defaults };
      this.hostTone = "light";
      this.actions = [];
      this.dialog = document.getElementById("settings");
      document.getElementById("open-settings").onclick = () => {
        this.fill();
        this.dialog.showModal();
      };
      document.getElementById("apply").onclick = () => this.save();
      document.getElementById("reset").onclick = () => {
        this.value = { ...defaults };
        this.fill();
        this.save();
      };
      document.getElementById("credits").onclick = (event) => {
        event.preventDefault();
        notify2("\u539F\u7248\u8BBE\u8BA1\u4E0E\u7ED8\u5236\uFF1ACatBot:3 \xB7 catbot-3.com");
      };
    }
    normalize(value) {
      const next = { ...defaults };
      if (!value || typeof value !== "object") return next;
      if (["original", "dark", "auto"].includes(value.tone)) next.tone = value.tone;
      for (const key of ["bg", "primary", "accent", "ink"]) if (/^#[a-f\d]{6}$/i.test(value[key])) next[key] = value[key];
      if (Number.isFinite(value.barWidth)) next.barWidth = Math.max(1, Math.min(12, Math.round(value.barWidth)));
      if (typeof value.titleRolling === "boolean") next.titleRolling = value.titleRolling;
      if (typeof value.actions === "string") next.actions = value.actions.slice(0, 12e3);
      return next;
    }
    fill() {
      for (const [key, value] of Object.entries(this.value)) {
        const id2 = Object.entries(ids).find(([, field]) => field === key)?.[0] || key;
        const el = document.getElementById(id2);
        if (!el) continue;
        if (el.type === "checkbox") el.checked = value;
        else el.value = value;
      }
    }
    apply() {
      const dark = this.value.tone === "dark" || this.value.tone === "auto" && this.hostTone === "dark";
      for (const key of ["bg", "primary", "accent", "ink"]) {
        let color = this.value[key];
        if (dark) {
          let channels = [1, 3, 5].map((i) => 255 - parseInt(color.slice(i, i + 2), 16));
          if (channels.every((v) => v > 238)) channels = [238, 238, 238];
          if (channels.every((v) => v < 17)) channels = [17, 17, 17];
          color = "#" + channels.map((v) => v.toString(16).padStart(2, "0")).join("");
        }
        document.documentElement.style.setProperty("--color-" + key, color);
      }
      invalidateThemeColorSlots();
      document.documentElement.style.colorScheme = dark ? "dark" : "light";
      this.state.barWidth = this.value.barWidth;
      this.state.titleRollingEnabled = this.value.titleRolling;
      const parsed = parseActionList(this.value.actions, this.state.duration);
      this.actions = parsed.actions.slice(0, 128);
      this.state.bpmTimeline = this.actions.filter((action) => action.type === "bpm").map((action) => ({ time: action.time, bpm: action.bpm }));
      if (parsed.errors.length) this.notify("Action List \u7B2C " + parsed.errors[0].line + " \u884C\uFF1A" + parsed.errors[0].message);
      this.refresh();
    }
    async load() {
      try {
        const result = await this.bridge.request("storage:get", { key: "catbot:settings" });
        if (this.bridge.closed) return;
        this.value = this.normalize(result);
        this.apply();
      } catch {
      }
    }
    save() {
      const value = {};
      for (const key of Object.keys(defaults)) {
        const id2 = Object.entries(ids).find(([, field]) => field === key)?.[0] || key, el = document.getElementById(id2);
        value[key] = el.type === "checkbox" ? el.checked : key === "barWidth" ? Number(el.value) : el.value;
      }
      this.value = this.normalize(value);
      this.apply();
      this.dialog.close();
      this.bridge.request("storage:set", { key: "catbot:settings", value: this.value }).catch(() => this.notify("\u8BBE\u7F6E\u672A\u4FDD\u5B58\uFF0C\u672C\u6B21\u753B\u9762\u4ECD\u53EF\u4F7F\u7528"));
    }
  };

  // workshop/catbot-audio/src/media.js
  var Media = class {
    constructor(bridge2, state2, currentId, refresh2) {
      this.bridge = bridge2;
      this.state = state2;
      this.currentId = currentId;
      this.refresh = refresh2;
      this.url = null;
      this.image = null;
      this.token = 0;
      this.timer = null;
      this.closed = false;
      this.available = false;
      this.frames = null;
      this.nextFrames = null;
      this.spectrumBusy = false;
      this.lastSpectrumRequest = -Infinity;
      this.frameIndex = -1;
      this.frameSource = null;
      this.fft = new Uint8Array(8192);
      this.liveBands = null;
      this.liveBandsLen = 0;
      this.liveBandsUpdatedAt = -Infinity;
      this.liveMinFreq = 25;
      this.liveMaxFreq = 2e4;
      this.spectrumGeneration = 0;
      this.lastPosition = null;
      this.heartbeat = setInterval(() => {
        const trackId = this.currentId();
        if (this.available && !this.closed && !document.hidden && trackId) this.bridge.request("audio:canvasHeartbeat", { trackId }).catch(() => {
        });
      }, 2e3);
    }
    cover(url) {
      if (url === this.url) return;
      this.url = url;
      const token = ++this.token;
      if (this.image) {
        this.image.onload = this.image.onerror = null;
        this.image.src = "";
      }
      this.state.coverBitmap = null;
      this.image = null;
      if (!url || !/^(furinaplayer-cover:|furinaplayer-workshop:|blob:)/.test(url)) {
        this.refresh();
        return;
      }
      const image = new Image();
      this.image = image;
      image.onload = () => {
        if (!this.closed && token === this.token) {
          this.state.coverBitmap = image;
          this.refresh();
        }
      };
      image.onerror = () => {
        if (token === this.token) {
          this.state.coverBitmap = null;
          this.refresh();
        }
      };
      image.src = url;
    }
    waveform(trackId) {
      clearTimeout(this.timer);
      this.timer = null;
      this.state.peaks = [];
      this.state.rms = [];
      this.state.loudness = this.state.dynamicRange = null;
      this.state.profileTrackId = null;
      this.frames = this.nextFrames = null;
      this.frameSource = null;
      this.frameIndex = -1;
      this.fft.fill(0);
      if (!trackId || !this.available) return;
      let attempts = 0;
      const read = async () => {
        if (this.closed || trackId !== this.currentId()) return;
        try {
          const value = await this.bridge.request("audio:getCanvasProfile", { trackId });
          if (this.closed || trackId !== this.currentId() || value?.trackId !== trackId) return;
          if (value.status === "ready" && value.peaks?.length === 1400 && value.rms?.length === 480) {
            this.state.peaks = value.peaks;
            this.state.rms = value.rms;
            this.state.sampleRate = value.sampleRate;
            this.state.channels = value.channels;
            this.state.loudness = value.loudness;
            this.state.dynamicRange = value.dynamicRange;
            this.state.bitrateKbps = value.fileSizeBytes * 8 / Math.max(1e-3, value.durationSeconds) / 1e3;
            this.state.audioFile = { name: "current." + value.fileFormat, size: value.fileSizeBytes };
            this.state.profileTrackId = trackId;
            this.refresh();
          } else if (value.status === "pending" && ++attempts < 120) this.timer = setTimeout(read, 1e3);
        } catch {
        }
      };
      void read();
    }
    setLiveSpectrum(spec) {
      if (!spec || typeof spec !== "object") return;
      const src = Array.isArray(spec.bands64) && spec.bands64.length >= 8
        ? spec.bands64
        : Array.isArray(spec.bands) && spec.bands.length >= 8
          ? spec.bands
          : null;
      if (!src) return;
      const n = src.length;
      if (!this.liveBands || this.liveBands.length !== n) {
        this.liveBands = new Float32Array(n);
      }
      for (let i = 0; i < n; i++) {
        const v = Number(src[i]);
        this.liveBands[i] = Number.isFinite(v) ? (v < 0 ? 0 : v > 1 ? 1 : v) : 0;
      }
      this.liveBandsLen = n;
      this.liveBandsUpdatedAt = performance.now();
      if (Number.isFinite(spec.minFreq) && spec.minFreq > 0) this.liveMinFreq = spec.minFreq;
      if (Number.isFinite(spec.maxFreq) && spec.maxFreq > this.liveMinFreq) this.liveMaxFreq = spec.maxFreq;
    }
    spectrum(seconds, playing) {
      if (this.liveBands !== null) {
        return {
          mode: "live",
          bands: this.liveBands,
          len: this.liveBandsLen,
          minFreq: this.liveMinFreq,
          maxFreq: this.liveMaxFreq,
          active: Boolean(this.available && playing && !document.hidden && (performance.now() - this.liveBandsUpdatedAt < 1500))
        };
      }
      if (!this.available || !playing || document.hidden) {
        this.fft.fill(0);
        return this.fft;
      }
      if (this.lastPosition !== null && (seconds < this.lastPosition - 0.1 || seconds > this.lastPosition + 0.75)) {
        this.frames = this.nextFrames = this.frameSource = null;
        this.frameIndex = -1;
        this.fft.fill(0);
        this.spectrumGeneration++;
        this.lastSpectrumRequest = -Infinity;
      }
      this.lastPosition = seconds;
      if (this.nextFrames && seconds >= this.nextFrames.startSeconds) {
        this.frames = this.nextFrames;
        this.nextFrames = null;
        this.frameSource = null;
      }
      const packet = this.frames;
      const valid = packet && seconds >= packet.startSeconds && seconds < packet.startSeconds + packet.frames.length * packet.frameIntervalSeconds;
      if (valid) {
        const index = Math.min(packet.frames.length - 1, Math.max(0, Math.floor((seconds - packet.startSeconds) / packet.frameIntervalSeconds)));
        if (index !== this.frameIndex || packet !== this.frameSource) {
          const data = atob(packet.frames[index]);
          if (data.length === 8192) for (let i = 0; i < 8192; i++) this.fft[i] = data.charCodeAt(i);
          this.frameIndex = index;
          this.frameSource = packet;
        }
      } else this.fft.fill(0);
      const end = valid ? packet.startSeconds + packet.frames.length * packet.frameIntervalSeconds : seconds;
      if (!this.spectrumBusy && !this.nextFrames && performance.now() - this.lastSpectrumRequest > 100 && (end - seconds < 0.25 || !valid)) {
        const trackId = this.currentId(), generation = this.spectrumGeneration;
        this.spectrumBusy = true;
        this.lastSpectrumRequest = performance.now();
        this.bridge.request("audio:getCanvasSpectrum", { trackId, positionSeconds: valid ? end : seconds }).then((value) => {
          if (this.closed || generation !== this.spectrumGeneration || trackId !== this.currentId() || value?.trackId !== trackId) return;
          if (value.status === "ready" && value.frames?.length <= 32 && value.frames.every((frame) => typeof frame === "string" && frame.length <= 10924)) {
            if (value.startSeconds <= seconds) {
              this.frames = value;
              this.frameSource = null;
            } else this.nextFrames = value;
          } else if (value.status === "unavailable") this.lastSpectrumRequest = performance.now() + 2e3;
        }).catch(() => {
        }).finally(() => {
          this.spectrumBusy = false;
        });
      }
      return this.fft;
    }
    dispose() {
      this.closed = true;
      clearTimeout(this.timer);
      clearInterval(this.heartbeat);
      this.timer = null;
      ++this.token;
      this.bridge.request("audio:releaseCanvas").catch(() => {
      });
      this.frames = this.nextFrames = this.frameSource = null;
      this.fft.fill(0);
      if (this.image) {
        this.image.onload = this.image.onerror = null;
        this.image.src = "";
      }
      this.image = null;
      this.state.coverBitmap = null;
      this.state.peaks = [];
    }
  };

  // workshop/catbot-audio/src/transport.js
  function canControl(clock2, capabilities2) {
    return capabilities2.has("playback:control") && Boolean(clock2 && (clock2.currentTrackId || clock2.durationSeconds > 0 || ["playing", "paused", "loading"].includes(clock2.state)));
  }
  function transportAction(control, clock2, now2) {
    if (control === "toggle") return { name: "playPause", payload: {} };
    if (!["back", "forward"].includes(control)) return null;
    const seconds = position(clock2, now2) + (control === "back" ? -5 : 5);
    return { name: "seek", payload: { positionSeconds: Math.max(0, Math.min(clock2?.durationSeconds || Infinity, seconds)) } };
  }
  function sameSession(next, original) {
    return next?.currentTrackId === original?.currentTrackId && (!Number.isFinite(next?.generation) || !Number.isFinite(original?.generation) || next.generation === original.generation);
  }
  function mountTransport(shell, activate) {
    const labels2 = { back: "\u540E\u9000 5 \u79D2", toggle: "\u64AD\u653E / \u6682\u505C", forward: "\u524D\u8FDB 5 \u79D2" };
    const elements = canvasTransportButtons().map((button) => {
      const element = document.createElement("button");
      element.type = "button";
      element.className = "canvas-transport-hit";
      element.dataset.control = button.id;
      element.setAttribute("aria-label", labels2[button.id]);
      element.title = labels2[button.id];
      const radius = button.r + 8;
      Object.assign(element.style, {
        left: `${(button.cx - radius) / CANVAS_W * 100}%`,
        top: `${(button.cy - radius) / CANVAS_H * 100}%`,
        width: `${radius * 2 / CANVAS_W * 100}%`,
        height: `${radius * 2 / CANVAS_H * 100}%`
      });
      element.onclick = (event) => {
        event.stopPropagation();
        activate(button.id);
      };
      shell.append(element);
      return element;
    });
    let lastEnabled = null;
    let lastPlaying = null;
    return {
      update(enabled, playing) {
        const en = Boolean(enabled);
        const pl = Boolean(playing);
        if (en === lastEnabled && pl === lastPlaying) return;
        lastEnabled = en;
        lastPlaying = pl;
        for (const element of elements) element.disabled = !en;
        const toggle = elements.find((element) => element.dataset.control === "toggle");
        toggle.setAttribute("aria-label", pl ? "\u6682\u505C" : "\u64AD\u653E");
        toggle.title = pl ? "\u6682\u505C" : "\u64AD\u653E";
      },
      dispose() {
        for (const element of elements) {
          element.onclick = null;
          element.remove();
        }
      }
    };
  }

  // workshop/catbot-audio/src/client.js
  var canvas = document.getElementById("stage");
  var ctx = canvas.getContext("2d", { alpha: false });
  var orbitCanvas = document.getElementById("orbit");
  var orbitCtx = orbitCanvas.getContext("2d");
  var state = {
    canvas,
    ctx,
    orbitCanvas,
    orbitCtx,
    orbitOverlayEnabled: true,
    orbitRingsInline: false,
    coverBitmap: null,
    peaks: [],
    rms: [],
    actions: [],
    bpmTimeline: [],
    duration: 0,
    sampleRate: 0,
    channels: 0,
    bitrateKbps: 0,
    bitDepth: null,
    loudness: null,
    dynamicRange: null,
    title: "",
    artist: "",
    album: "",
    trackNo: "",
    genre: "",
    bpm: "",
    bpmDelayMs: 0,
    titleRollingEnabled: true,
    barWidth: SPECTRUM_BAR_WIDTH,
    audioFile: null,
    codec: "",
    playing: false,
    exportRendering: false
  };
  var post = (message) => parent.postMessage({ protocolVersion: 1, ...message }, "*");
  var bridge = new HostBridge(post);
  var reduced = matchMedia("(prefers-reduced-motion: reduce)");
  var clock = null;
  var docPacket = null;
  var track = null;
  var frameInterval = null;
  var raf = null;
  var lastDraw = -Infinity;
  var capabilities = /* @__PURE__ */ new Set();
  var disposed = false;
  var lyricIndex = -2;
  var actionSource = null;
  var lastPosition = 0;
  var statusTimer = null;
  var fallbackTrack = null;
  var lyricsEvents = false;
  var hostReduced = false;
  var sceneDirty = false;
  var now = () => performance.timeOrigin + performance.now();
  var id = () => clock?.currentTrackId || null;
  function notify(text) {
    if (disposed) return;
    clearTimeout(statusTimer);
    document.getElementById("status").textContent = text;
    statusTimer = setTimeout(() => {
      document.getElementById("status").textContent = "";
    }, 3500);
  }
  var preferences = new Preferences(bridge, state, () => {
    lyricIndex = -2;
    actionSource = null;
    refresh();
  }, notify);
  var media = new Media(bridge, state, id, refresh);
  var transport = mountTransport(canvas.parentElement, activateTransport);
  function metadata() {
    const current = track?.id === id() ? track : null;
    state.title = current?.title || "";
    state.artist = current?.artist || "";
    state.album = current?.album || "";
    state.genre = current?.genre || "";
    state.trackNo = current?.trackNo ? String(current.trackNo) : "";
    state.bpm = current?.bpm || "";
    state.bpmDelayMs = current?.beatOffsetMs || 0;
    if (state.profileTrackId !== id()) {
      state.sampleRate = current?.sampleRate || 0;
      state.bitrateKbps = (current?.bitrate || 0) / 1e3;
    }
    state.bitDepth = current?.bitDepth || null;
    media.cover(current?.coverUrl || null);
  }
  function setClock(next, motion, current) {
    if (!next || compareGeneration(next, clock) < 0) return;
    const changed = next.currentTrackId !== id();
    clock = next;
    frameInterval = motion?.frameIntervalMs ?? null;
    if (changed) {
      if (docPacket?.trackId !== id()) docPacket = null;
      lyricIndex = -2;
      actionSource = null;
      fallbackTrack = null;
      state.channels = 0;
      state.loudness = null;
      state.audioFile = null;
      state.codec = "";
      track = current?.id === id() ? current : null;
      metadata();
      media.waveform(id());
    } else if (current?.id === id()) {
      track = current;
      metadata();
    }
    state.duration = clock.durationSeconds || 0;
    state.playing = clock.state === "playing";
    if (!lyricsEvents && id() && capabilities.has("lyrics:read") && fallbackTrack !== id()) {
      const requested = id();
      fallbackTrack = requested;
      bridge.request("lyrics:get", { trackId: requested }).then((lyrics) => {
        if (id() === requested && !disposed) {
          docPacket = { trackId: requested, lyrics };
          lyricIndex = -2;
          refresh();
        }
      }).catch(() => {
      });
    }
  }
  function stop() {
    if (raf !== null) cancelAnimationFrame(raf);
    raf = null;
  }
  function live() {
    return !disposed && !document.hidden && frameInterval !== null;
  }
  function draw() {
    if (disposed || document.hidden) return;
    sceneDirty = false;
    transport.update(canControl(clock, capabilities), state.playing);
    const seconds = position(clock, now());
    const doc = docPacket?.trackId === id() ? docPacket.lyrics : null;
    const cue = subtitleCues(doc, seconds, state.duration);
    if (cue.index !== lyricIndex || actionSource !== preferences.actions) {
      lyricIndex = cue.index;
      actionSource = preferences.actions;
      state.actions = [...preferences.actions, ...cue.cues].sort((a, b) => a.time - b.time);
    }
    const frozen = reduced.matches || hostReduced;
    state.orbitOverlayEnabled = !frozen;
    state.orbitCtx = frozen ? null : orbitCtx;
    const renderTime = frozen ? lastPosition : performance.now() / 1e3;
    if (!frozen) lastPosition = renderTime;
    const spectrum = media.spectrum(seconds, state.playing && now() - clock.sampledAtMs < 1500);
    ctx.save();
    ctx.setTransform(canvas.width / CANVAS_W, 0, 0, canvas.height / CANVAS_H, 0, 0);
    const actions = state.actions;
    if (reduced.matches || hostReduced) state.actions = actions.filter((a) => a.type === "subtitle" || a.type === "color" || a.type === "genre" || a.type === "bpm");
    try {
      drawScene(ctx, state, seconds, spectrum, { orbitRotationTime: renderTime });
    } catch (error) {
      post({ type: "furinaplayer:stage-ui:error" });
      notify("\u753B\u9762\u7ED8\u5236\u5931\u8D25");
      dispose();
    } finally {
      state.actions = actions;
      ctx.restore();
    }
    if (!state.orbitRingsInline) {
      if (frozen) orbitCtx.clearRect(0, 0, CANVAS_W, CANVAS_H);
      else drawOrbitOverlay(state, seconds, renderTime);
    }
  }
  function tick(at) {
    raf = null;
    const isReduced = reduced.matches || hostReduced;
    const targetInterval = isReduced ? 250 : frameInterval && frameInterval > 18 ? frameInterval - 1.5 : 0;
    if (targetInterval === 0 || at - lastDraw >= targetInterval) {
      lastDraw = at;
      if (sceneDirty || state.playing || state._spectrumSettling || isReduced) draw();
      else if (!state.orbitRingsInline) drawOrbitOverlay(state, position(clock, now()), performance.now() / 1e3);
    }
    if (live()) raf = requestAnimationFrame(tick);
  }
  function refresh() {
    if (disposed) return;
    sceneDirty = true;
    if (!live()) {
      stop();
      draw();
    } else {
      if (raf === null) raf = requestAnimationFrame(tick);
    }
  }
  function receive(event) {
    if (disposed || event.source !== parent || event.data?.protocolVersion !== 1) return;
    const data = event.data;
    switch (data.type) {
      case "furinaplayer:stage-ui:ping":
        post({ type: "furinaplayer:stage-ui:pong" });
        return;
      case "furinaplayer:stage-ui:result":
        bridge.receive(data);
        return;
      case "furinaplayer:stage-ui:init":
        capabilities = new Set(data.capabilities || []);
        lyricsEvents = data.features?.includes("lyrics-events");
        media.available = capabilities.has("audio:canvas") && data.features?.includes("canvas-audio") === true;
        hostReduced = data.uiContext?.reducedMotion === true;
        if (typeof data.appearance?.fullscreen === "boolean") {
          document.documentElement.dataset.fullscreen = data.appearance.fullscreen ? "true" : "false";
        }
        preferences.hostTone = data.appearance?.tone || "light";
        preferences.apply();
        if (capabilities.has("storage")) void preferences.load();
        break;
      case "furinaplayer:stage-ui:appearance":
        if (typeof data.appearance?.fullscreen === "boolean") {
          document.documentElement.dataset.fullscreen = data.appearance.fullscreen ? "true" : "false";
        }
        preferences.hostTone = data.appearance?.tone || "light";
        preferences.apply();
        break;
      case "furinaplayer:stage-ui:clock":
        setClock(data.clock, data.motion, data.currentTrack);
        break;
      case "furinaplayer:stage-ui:state":
        if (data.playback && compareGeneration(data.playback, clock) < 0) return;
        if (data.playback && compareGeneration(data.playback, clock) >= 0 && (!clock || compareGeneration(data.playback, clock) > 0))
          setClock({ ...data.playback, sampledAtMs: now(), playbackRate: 1 }, data.motion, data.currentTrack);
        if (data.spectrum) media.setLiveSpectrum(data.spectrum);
        if (data.currentTrack?.id === id()) {
          track = data.currentTrack;
          metadata();
        }
        break;
      case "furinaplayer:stage-ui:lyrics":
        if (id() && data.trackId !== id()) return;
        if (data.lyrics?.lines?.some((line, index, lines) => index > 0 && line.timeMs < lines[index - 1].timeMs)) data.lyrics.lines.sort((a, b) => a.timeMs - b.timeMs);
        docPacket = data;
        lyricIndex = -2;
        break;
      case "furinaplayer:stage-ui:audio": {
        if (data.trackId !== id()) return;
        let audioMetaChanged = false;
        if (data.spectrum) {
          media.setLiveSpectrum(data.spectrum);
        }
        if (data.audio && state.profileTrackId !== id()) {
          const nextSr = data.audio.sampleRate || state.sampleRate;
          const nextBd = data.audio.bitDepth || state.bitDepth;
          const nextCh = data.audio.channels || 0;
          const nextBr = (data.audio.bitrate || 0) / 1e3;
          const nextCodec = data.audio.codec || "";
          if (
            nextSr !== state.sampleRate ||
            nextBd !== state.bitDepth ||
            nextCh !== state.channels ||
            nextBr !== state.bitrateKbps ||
            nextCodec !== state.codec
          ) {
            state.sampleRate = nextSr;
            state.bitDepth = nextBd;
            state.channels = nextCh;
            state.bitrateKbps = nextBr;
            state.codec = nextCodec;
            audioMetaChanged = true;
          }
        }
        if (audioMetaChanged || !live() || raf === null) refresh();
        return;
      }
      default:
        return;
    }
    refresh();
  }
  function command(name, payload = {}) {
    if (!canControl(clock, capabilities)) {
      notify("\u5F53\u524D\u6CA1\u6709\u53EF\u63A7\u5236\u7684\u64AD\u653E\u4F1A\u8BDD");
      return;
    }
    const requested = clock;
    bridge.control(name, payload, () => !disposed && sameSession(clock, requested)).catch(() => notify("\u64AD\u653E\u64CD\u4F5C\u672A\u5B8C\u6210\uFF0C\u8BF7\u91CD\u8BD5"));
  }
  function activateTransport(control) {
    const action = transportAction(control, clock, now());
    if (action) command(action.name, action.payload);
  }
  function pointer(event) {
    const control = hitCanvasTransport(state, event);
    if (control) {
      activateTransport(control);
      return;
    }
    const seconds = waveformTimeFromEvent(state, event);
    if (seconds !== null) command("seek", { positionSeconds: seconds });
  }
  function keyboard(event) {
    if (event.repeat || event.altKey || event.ctrlKey || event.metaKey || event.target.closest("input,textarea,select,button") || preferences.dialog.open) return;
    if (event.code === "Space") {
      event.preventDefault();
      command("playPause");
    }
    if (event.code === "ArrowLeft" || event.code === "ArrowRight") {
      event.preventDefault();
      activateTransport(event.code === "ArrowLeft" ? "back" : "forward");
    }
    if (event.code === "Escape") post({ type: "furinaplayer:stage-ui:interaction", action: "back" });
  }
  function dispose() {
    if (disposed) return;
    disposed = true;
    stop();
    clearTimeout(statusTimer);
    transport.dispose();
    media.dispose();
    bridge.dispose();
    window.removeEventListener("message", receive);
    document.removeEventListener("visibilitychange", refresh);
    document.removeEventListener("keydown", keyboard);
    canvas.removeEventListener("click", pointer);
    reduced.removeEventListener("change", refresh);
    docPacket = track = clock = null;
    state.actions = [];
    state.rms = [];
    for (const key of Object.keys(state)) if (/Canvas$|Ctx$/.test(key) || key === "actionFrame" || key === "actionBase") state[key] = null;
    canvas.width = canvas.height = orbitCanvas.width = orbitCanvas.height = 1;
  }
  canvas.addEventListener("click", pointer);
  document.addEventListener("keydown", keyboard);
  window.addEventListener("message", receive);
  document.addEventListener("visibilitychange", refresh);
  reduced.addEventListener("change", refresh);
  window.addEventListener("pagehide", dispose, { once: true });
  preferences.apply();
  document.fonts.ready.then(() => {
    fontGen += 1;
    bgCanvasCache.key = "";
    spectrumGridCache.key = "";
    refresh();
  });
  draw();
  post({ type: "furinaplayer:stage-ui:ready" });
})();
