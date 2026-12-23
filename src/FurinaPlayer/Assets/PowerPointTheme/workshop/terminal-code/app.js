/* FurinaPlayer Workshop SDK notice (host-clock integration):
MIT License

Copyright (c) 2026 Moekotori

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

*/
"use strict";
(() => {
  // workshop/terminal-code/src/timeline.js
  function positionMs(clock2, now) {
    if (!clock2) return 0;
    const elapsed = Math.max(0, Math.min(1500, now - clock2.sampledAtMs));
    const extra = clock2.state === "playing" ? elapsed * (clock2.playbackRate || 1) : 0;
    const limit = clock2.durationSeconds > 0 ? clock2.durationSeconds * 1e3 : Infinity;
    return Math.max(0, Math.min(limit, clock2.positionSeconds * 1e3 + extra));
  }
  var lineStart = (line) => line?.words?.[0]?.startMs ?? line?.timeMs ?? 0;
  function activeLine(lines, time) {
    let result = -1;
    for (let i = 0; i < lines.length; i++) if (lineStart(lines[i]) <= time) result = i;
    return result;
  }
  function createLineLookup(lines) {
    const ordered = lines.every((line, i) => i === 0 || lineStart(lines[i - 1]) <= lineStart(line));
    return (time) => {
      if (!ordered) return activeLine(lines, time);
      let low = 0, high = lines.length;
      while (low < high) {
        const mid = low + high >>> 1;
        if (lineStart(lines[mid]) <= time) low = mid + 1;
        else high = mid;
      }
      return low - 1;
    };
  }
  function wordProgress(word, nextWord, nextLine, time) {
    const end = word.endMs ?? nextWord?.startMs ?? nextLine?.timeMs ?? word.startMs + 1e3;
    return Math.max(0, Math.min(1, (time - word.startMs) / Math.max(1, end - word.startMs)));
  }
  function timestamp(ms, precise = false) {
    const value = Math.max(0, Math.floor(Number.isFinite(ms) ? ms : 0));
    const seconds = Math.floor(value / 1e3);
    const base = `${String(Math.floor(seconds / 60)).padStart(2, "0")}:${String(seconds % 60).padStart(2, "0")}`;
    return precise ? `${base}.${String(value % 1e3).padStart(3, "0")}` : base;
  }
  var hasLiveSpectrum = (spectrum2) => spectrum2?.state === "pcm" || spectrum2?.state === "live";
  function spectrumLevels(spectrum2, playing) {
    const bands = spectrum2?.bands ?? [];
    const available = playing && hasLiveSpectrum(spectrum2) && bands.length > 0;
    return Array.from({ length: 28 }, (_, column) => {
      if (!available) return 0;
      const start = Math.floor(column * bands.length / 28);
      const end = Math.max(start + 1, Math.floor((column + 1) * bands.length / 28));
      let sum = 0;
      for (let i = start; i < end; i++) sum += Math.max(0, Math.min(1, Number(bands[i]) || 0));
      return sum / (end - start);
    });
  }

  // workshop/terminal-code/src/token-simulation.js
  var TOKENS_PER_SECOND = 4096;
  function simulatedTokens(positionMs2, durationSeconds) {
    if (!Number.isFinite(durationSeconds) || durationSeconds <= 0) return null;
    const total = Math.ceil(durationSeconds * TOKENS_PER_SECOND);
    const elapsed = Math.max(0, Math.min(durationSeconds, Number.isFinite(positionMs2) ? positionMs2 / 1e3 : 0));
    return { used: elapsed >= durationSeconds ? total : Math.min(total, Math.floor(elapsed * TOKENS_PER_SECOND)), total };
  }

  // workshop/terminal-code/src/view.js
  var el = (id) => document.getElementById(id);
  function text(id, value) {
    const target = el(id);
    if (target.textContent !== value) target.textContent = value;
  }
  var make = (tag, className, content) => {
    const node = document.createElement(tag);
    node.className = className;
    if (content !== void 0) node.textContent = content;
    return node;
  };
  var graphemes = new Intl.Segmenter(void 0, { granularity: "grapheme" });
  var tokenNumber = new Intl.NumberFormat("en-US");
  var TerminalView = class {
    constructor(seek) {
      this.seek = seek;
      this.key = null;
      this.words = [];
      this.events = [];
      this.bars = Array.from({ length: 28 }, () => make("i", ""));
      this.barLevels = new Int16Array(28).fill(-1);
      el("spectrum").replaceChildren(...this.bars);
    }
    reset() {
      this.key = null;
      this.words = [];
    }
    appearance(appearance) {
      if (typeof appearance?.fullscreen === "boolean") {
        document.documentElement.dataset.fullscreen = appearance.fullscreen ? "true" : "false";
      }
      if (appearance?.tone === "light" || appearance?.tone === "dark") {
        document.documentElement.dataset.tone = appearance.tone;
        return;
      }
      if (!appearance?.appBg) return;
      const probe = make("span", "");
      probe.style.color = appearance.appBg;
      probe.hidden = true;
      document.body.append(probe);
      const rgb = getComputedStyle(probe).color.match(/[\d.]+/g)?.map(Number);
      probe.remove();
      if (rgb?.length >= 3) document.documentElement.dataset.tone = rgb[0] * 0.2126 + rgb[1] * 0.7152 + rgb[2] * 0.0722 > 145 ? "light" : "dark";
    }
    event(message2, kind = "\u2713") {
      this.events.unshift({ time: (/* @__PURE__ */ new Date()).toLocaleTimeString("en-GB", { hour12: false }), message: message2, kind });
      this.events.length = Math.min(3, this.events.length);
      el("events").replaceChildren(...this.events.map((entry) => {
        const row = make("li", "");
        row.append(make("span", "", entry.time), make("span", "event-mark", entry.kind), make("span", "", entry.message));
        return row;
      }));
    }
    metadata(track2, lyrics) {
      text("title", track2?.title || lyrics?.title || "Ready when you are");
      text("artist", track2?.artist || lyrics?.artist || "FurinaPlayer / Terminal Code");
      const album = track2?.album || lyrics?.album || "";
      text("album", album);
      const hideAlbum = !album || album === (track2?.title || lyrics?.title);
      if (el("album").hidden !== hideAlbum) el("album").hidden = hideAlbum;
      const providers = { local: "local lyrics", manual: "manual lyrics", cached: "cached lyrics", remote: "remote lyrics", none: "no lyrics" };
      text("provider", providers[lyrics?.provider] || "waiting");
    }
    lyrics(lyrics, index, revision2, canSeek) {
      const key = `${revision2}:${index}:${canSeek}`;
      if (key === this.key) return;
      const previousKey = this.key;
      const smoothStep = previousKey && this.renderRevision === revision2 && Math.abs(index - this.renderIndex) === 1 && !matchMedia("(prefers-reduced-motion: reduce)").matches && !document.hidden;
      const direction = index > this.renderIndex ? 1 : -1;
      this.renderIndex = index;
      this.renderRevision = revision2;
      this.key = key;
      this.words = [];
      const container = el("lyrics");
      container.getAnimations?.({ subtree: true }).forEach((animation) => animation.cancel());
      const previousPositions = smoothStep ? new Map(Array.from(container.children, (row) => [row.dataset.lineIndex, row.getBoundingClientRect().top])) : null;
      container.replaceChildren();
      const lines = lyrics?.lines ?? [];
      const fraction = lines.length && lyrics?.kind === "synced" ? Math.max(0, index + 1) / lines.length : 0;
      const cells = Math.round(fraction * 16);
      text("lyric-map", `${"\u2501".repeat(cells)}${"\xB7".repeat(16 - cells)} ${Math.round(fraction * 100)}%`);
      text("lyric-format", lyrics?.kind === "synced" ? lines.some((line) => line.words?.length) ? "WORD SYNC" : "LINE SYNC" : "TEXT MODE");
      text("attached", lyrics?.kind === "synced" ? "Lyrics attached" : lyrics?.kind === "plain" ? "Plain lyrics attached" : lyrics?.kind === "instrumental" ? "Instrumental track" : "Waiting for lyrics");
      text("document-meta", `UTF-8 \xB7 ${lyrics?.kind === "synced" ? `line ${String(Math.max(0, index + 1)).padStart(2, "0")}/${String(lines.length).padStart(2, "0")}` : lyrics?.kind === "plain" ? "plain text / no timestamps" : "current track lyrics"}`);
      if (lyrics?.kind === "plain") {
        container.append(make("div", "plain", (lyrics.plainText || lines.map((line) => line.text).join("\n") || "No lyrics available").slice(0, 16e3)));
      } else if (!lines.length || lyrics?.kind === "instrumental") {
        container.append(make("div", "empty", lyrics?.kind === "instrumental" ? "\u266A  Instrumental\nNo words needed. Let the music speak." : "\u2026  Waiting for lyrics\nPlay a track or load lyrics in FurinaPlayer."));
      } else {
        const start = Math.max(0, Math.min(index - 3, lines.length - 8));
        for (let i = start; i < Math.min(lines.length, start + 8); i++) {
          const line = lines[i];
          const row = make("button", `lyric-row ${i === index ? "active" : i < index ? "past" : "future"}`);
          row.type = "button";
          row.dataset.lineIndex = String(i);
          row.disabled = !canSeek;
          row.setAttribute("aria-label", `${timestamp(line.timeMs)} ${line.text}, seek to this line`);
          if (i === index) row.setAttribute("aria-current", "true");
          row.onclick = () => this.seek(line.timeMs, lyrics.offsetMs || 0);
          const copy = make("span", "lyric-copy");
          if (i === index && line.words?.length) {
            this.words = line.words.map((word) => {
              const span = make("span", "word", word.text);
              span.dataset.characters = String(Math.max(1, Array.from(graphemes.segment(word.text)).length));
              return span;
            });
            copy.append(...this.words);
          } else copy.append(document.createTextNode(line.text));
          if (i === index) {
            if (!line.words?.length) {
              const cursor = make("span", "cursor");
              cursor.setAttribute("aria-hidden", "true");
              copy.append(cursor);
            }
            if (line.translation) copy.append(make("span", "lyric-detail", line.translation));
            this.detail = make("span", "lyric-detail", line.words?.length ? `word 00/${String(line.words.length).padStart(2, "0")} \xB7 offset ${lyrics.offsetMs || 0}ms` : `line timing \xB7 offset ${lyrics.offsetMs || 0}ms`);
            copy.append(this.detail);
          }
          row.append(make("span", "lyric-time", timestamp(line.timeMs, true)), make("span", "lyric-prompt", i === index ? "\u276F" : ""), copy);
          container.append(row);
        }
      }
      this.upcoming(lines, index);
      if (previousPositions) {
        const moves = Array.from(container.children, (row) => {
          const before = previousPositions.get(row.dataset.lineIndex);
          return { row, entering: before === void 0, delta: before === void 0 ? direction * 12 : before - row.getBoundingClientRect().top };
        });
        for (const { row, entering, delta } of moves) {
          row.animate([
            { transform: `translateY(${delta}px)`, opacity: entering ? 0 : 1 },
            { transform: "translateY(0)", opacity: 1 }
          ], { duration: 280, easing: "cubic-bezier(.22,.7,.25,1)" });
        }
      }
    }
    upcoming(lines, index) {
      const next = lines.slice(index + 1, index + 4);
      el("next-lines").replaceChildren(...next.map((line, i) => {
        const row = make("li", "");
        const label = make("span", "next-text", line.text);
        label.title = line.text;
        row.append(make("span", "", String(i + 1).padStart(2, "0")), label, make("span", "", timestamp(line.timeMs)));
        return row;
      }));
      text("next-summary", next.length ? `${next.length} lines \xB7 coming up in this track` : lines.length ? "end of lyrics" : "Waiting for lyrics");
    }
    progress(lyrics, index, time) {
      const line = lyrics?.lines[index];
      let currentWord = 0;
      let head = 0;
      line?.words?.forEach((word, i) => {
        if (word.startMs <= time) head = i;
      });
      this.words.forEach((node, i) => {
        const word = line.words[i];
        if (word.startMs <= time) currentWord++;
        const count = Number(node.dataset.characters);
        const amount = wordProgress(word, line.words[i + 1], lyrics.lines[index + 1], time);
        const progress = String(time < word.startMs ? 0 : Math.min(count, Math.floor(amount * count) + 1) / count);
        if (node.style.getPropertyValue("--progress") !== progress) node.style.setProperty("--progress", progress);
        if (node.classList.contains("typing-head") !== (i === head)) node.classList.toggle("typing-head", i === head);
      });
      if (this.detail && line) {
        const offset = lyrics.offsetMs || 0;
        const label = line.words?.length ? `word ${String(currentWord).padStart(2, "0")}/${String(line.words.length).padStart(2, "0")}` : "line timing";
        const detail = `${label} \xB7 offset ${offset > 0 ? "+" : ""}${offset}ms`;
        if (this.detail.textContent !== detail) this.detail.textContent = detail;
      }
    }
    playback(clock2, position, canControl2) {
      const tokenKey = `${Math.floor(position / 1e3)}:${clock2?.durationSeconds ?? 0}`;
      if (tokenKey !== this.tokenKey) {
        this.tokenKey = tokenKey;
        const tokens = simulatedTokens(position >= (clock2?.durationSeconds ?? Infinity) * 1e3 ? position : Math.floor(position / 1e3) * 1e3, clock2?.durationSeconds);
        text("token-used", tokens ? tokenNumber.format(tokens.used) : "\u2014");
        text("token-total", tokens ? tokenNumber.format(tokens.total) : "unknown budget");
        const percent = tokens ? Math.min(100, tokens.used / tokens.total * 100) : 0;
        text("token-percent", tokens ? `${Math.floor(percent)}%` : "\u2014");
        el("transport-progress").style.setProperty("--filled", `${percent}%`);
      }
      const state = clock2?.state || "idle";
      text("token-state", state === "playing" ? "Streaming\u2026" : state === "paused" ? "Paused." : "Ready.");
      text("companion-state", state === "playing" ? "listening, meow." : state === "paused" ? "taking a break." : "ready, meow.");
      text("shell-command", state === "playing" ? "listening --follow" : state === "paused" ? "paused \xB7 press space to resume" : "waiting for a track");
      text("remaining", clock2?.durationSeconds > 0 ? `${timestamp(Math.max(0, clock2.durationSeconds * 1e3 - position))} left` : "--:-- left");
      text("playback-rate", Number.isFinite(clock2?.playbackRate) && clock2.playbackRate > 0 ? `${Number(clock2.playbackRate.toFixed(2))}\xD7` : "\u2014");
      text("live", state === "playing" ? "LIVE" : state.toUpperCase());
      text("position", `${timestamp(position)} / ${clock2?.durationSeconds ? timestamp(clock2.durationSeconds * 1e3) : "--:--"}`);
      text("follow-state", state === "playing" ? "Following lyrics\u2026" : state === "paused" ? "Session paused." : "Waiting for session\u2026");
      text("play", state === "playing" ? "[space] pause" : "[space] play");
      el("play").disabled = !canControl2;
    }
    spectrum(spectrum2, playing) {
      const levels = spectrumLevels(spectrum2, playing);
      this.bars.forEach((bar, i) => {
        const level = Math.round(levels[i] * 100);
        if (this.barLevels[i] === level) return;
        this.barLevels[i] = level;
        bar.style.setProperty("--level", `${level}%`);
        bar.classList.toggle("peak", level > 70);
      });
      const live = playing && hasLiveSpectrum(spectrum2);
      text("spectrum-state", live ? "live" : playing ? "unavailable" : "idle");
    }
    dispose() {
      this.words = [];
      this.events = [];
      this.detail = null;
      this.bars = [];
    }
  };

  // workshop/terminal-code/src/audio-panel.js
  var element = (id) => document.getElementById(id);
  function text2(id, value) {
    const node = element(id);
    if (node.textContent !== value) node.textContent = value;
  }
  var rate = (value) => Number.isFinite(value) && value > 0 ? `${Number((value / 1e3).toFixed(3))} kHz` : "\u2014";
  function renderAudioPanel(packet, playing) {
    const audio = packet?.audio;
    text2("codec", audio?.codec?.toUpperCase() || "\u2014");
    text2("sample-rate", rate(audio?.sampleRate));
    text2("bit-depth", audio?.bitDepth ? `${audio.bitDepth}-bit` : "\u2014");
    text2("output-device", audio?.outputDevice || audio?.outputBackend || "\u2014");
    const deviceTitle = audio?.outputDevice || audio?.outputBackend || "";
    if (element("output-device").title !== deviceTitle) element("output-device").title = deviceTitle;
    text2("gain", Number.isFinite(audio?.replayGainDb) ? `${audio.replayGainDb > 0 ? "+" : ""}${audio.replayGainDb.toFixed(1)} dB` : audio?.replayGainActive === false ? "off" : "\u2014");
    text2("output-detail", audio ? [audio.outputBackend, audio.outputMode, rate(audio.deviceSampleRate)].filter(Boolean).join(" \xB7 ") : "Waiting for audio details");
    text2("signal-path", audio ? `${audio.codec?.toUpperCase() || "SOURCE"} \u2192 ${rate(audio.sampleRate)} \u2192 ${rate(audio.deviceSampleRate)} \u2192 OUT` : "SOURCE \u2192 DECODER \u2192 OUTPUT");
    text2("rate-state", audio?.sampleRate && audio?.deviceSampleRate ? audio.sampleRate === audio.deviceSampleRate ? "SAME RATE" : "RATE CONVERTED" : "RATE UNKNOWN");
    const levels = playing ? packet?.levels : null;
    for (const [id, key] of [["peak", "peakDb"], ["rms", "rmsDb"]]) {
      const value = levels?.[key];
      const available = Number.isFinite(value);
      const width = `${available ? Math.round(Math.max(0, Math.min(100, (value + 60) / 60 * 100))) : 0}%`;
      if (element(id).style.width !== width) element(id).style.width = width;
      text2(`${id}-value`, available ? `${value.toFixed(1)}` : "\u2014");
    }
    text2("meter-source", levels?.source === "native_post_dsp" ? "dBFS \xB7 native post-DSP" : levels?.source === "pre_native_estimated_post_dsp" ? "dBFS \xB7 input / pre-DSP" : playing ? "Levels unavailable" : "dBFS \xB7 paused / idle");
  }

  // workshop/terminal-code/src/interaction.js
  function createLyricsInteraction(post2) {
    let enabled = false, timer = null, pointer = null;
    function move(event) {
      if (!enabled) return;
      pointer = {
        x: Math.max(0, Math.min(1, event.clientX / Math.max(1, innerWidth))),
        y: Math.max(0, Math.min(1, event.clientY / Math.max(1, innerHeight)))
      };
      if (timer !== null) return;
      timer = setTimeout(() => {
        timer = null;
        if (enabled && pointer) post2({ type: "furinaplayer:stage-ui:interaction", action: "pointer", ...pointer });
        pointer = null;
      }, 50);
    }
    function keydown2(event) {
      if (!enabled || event.defaultPrevented || event.repeat || event.key !== "Escape" || event.ctrlKey || event.shiftKey || event.altKey || event.metaKey || event.target.closest?.("input,textarea,select,[contenteditable]")) return;
      event.preventDefault();
      post2({ type: "furinaplayer:stage-ui:interaction", action: "back" });
    }
    document.addEventListener("pointermove", move, { passive: true });
    document.addEventListener("keydown", keydown2);
    return {
      configure(features) {
        enabled = features?.includes("lyrics-interaction") === true;
      },
      dispose() {
        enabled = false;
        clearTimeout(timer);
        timer = null;
        pointer = null;
        document.removeEventListener("pointermove", move);
        document.removeEventListener("keydown", keydown2);
      }
    };
  }

  // workshop/terminal-code/src/client.js
  var lyricsState = null;
  var clock = null;
  var track = null;
  var spectrum = null;
  var frameIntervalMs = null;
  var raf = null;
  var lastDraw = -Infinity;
  var revision = 0;
  var capabilities = /* @__PURE__ */ new Set();
  var request = 0;
  var disposed = false;
  var initialized = false;
  var controlRequest = null;
  var controlTimeout = null;
  var audioPacket = null;
  var audioEvents = false;
  var lookupLine = () => -1;
  var animateWords = false;
  var post = (message2) => parent.postMessage({ protocolVersion: 1, ...message2 }, "*");
  var interaction = createLyricsInteraction(post);
  var canControl = () => capabilities.has("playback:control") && Boolean(clock?.currentTrackId);
  var view = new TerminalView((timeMs, offsetMs) => command("seek", { positionSeconds: Math.max(0, (timeMs - offsetMs) / 1e3) }));
  function command(name, payload = {}) {
    if (!canControl() || controlRequest || disposed) return;
    controlRequest = String(++request);
    post({ type: "furinaplayer:stage-ui:command", requestId: controlRequest, command: name, payload });
    controlTimeout = setTimeout(() => {
      controlRequest = null;
      controlTimeout = null;
      view.event("control request timed out", "!");
    }, 5e3);
  }
  function stop() {
    if (raf !== null) cancelAnimationFrame(raf);
    raf = null;
  }
  var needsWordFrames = () => animateWords && frameIntervalMs !== null && clock?.state === "playing" && !document.hidden && !disposed && performance.timeOrigin + performance.now() - clock.sampledAtMs < 1500;
  function drawAudio() {
    if (document.hidden || disposed) return;
    const packet = audioPacket?.trackId === clock?.currentTrackId ? audioPacket : null;
    renderAudioPanel(packet, clock?.state === "playing");
    view.spectrum(audioEvents ? packet?.spectrum : spectrum, clock?.state === "playing");
  }
  function draw() {
    if (document.hidden || disposed) return;
    const lyrics = lyricsState?.trackId === clock?.currentTrackId ? lyricsState?.lyrics : null;
    const position = positionMs(clock, performance.timeOrigin + performance.now());
    const time = position + (lyrics?.offsetMs || 0);
    const index = lyrics?.kind === "synced" ? lookupLine(time) : -1;
    animateWords = Boolean(lyrics?.lines[index]?.words?.length);
    view.lyrics(lyrics, index, revision, canControl());
    view.progress(lyrics, index, time);
    view.playback(clock, position, canControl());
  }
  function tick(now) {
    raf = null;
    if (now - lastDraw >= Math.max(33, frameIntervalMs ?? Infinity)) {
      lastDraw = now;
      draw();
    }
    if (needsWordFrames()) raf = requestAnimationFrame(tick);
  }
  function restart() {
    if (disposed) return;
    const motion = clock?.state === "playing" && !document.hidden && frameIntervalMs !== null ? "running" : "paused";
    if (document.documentElement.dataset.motion !== motion) document.documentElement.dataset.motion = motion;
    draw();
    if (needsWordFrames()) {
      if (raf === null) raf = requestAnimationFrame(tick);
    } else stop();
  }
  function updateClock(next, motion) {
    const changedTrack = clock?.currentTrackId !== next?.currentTrackId;
    const changedState = clock?.state !== next?.state;
    if (changedTrack) {
      if (lyricsState?.trackId !== next?.currentTrackId) {
        lyricsState = null;
        lookupLine = () => -1;
      }
      if (track?.id !== next?.currentTrackId) track = null;
      spectrum = null;
      revision++;
      view.reset();
      if (audioPacket?.trackId !== next?.currentTrackId) audioPacket = null;
      if (next?.currentTrackId) view.event("current track attached");
    }
    clock = next;
    if (changedState && next?.state !== "playing" && audioPacket) audioPacket = { ...audioPacket, levels: null, spectrum: null };
    frameIntervalMs = motion?.frameIntervalMs ?? null;
    if (changedState && next) view.event(`playback ${next.state}`);
    view.metadata(track, lyricsState?.trackId === clock?.currentTrackId ? lyricsState?.lyrics : null);
    if (changedTrack || changedState) drawAudio();
  }
  function message(event) {
    if (disposed || event.source !== parent || event.data?.protocolVersion !== 1) return;
    const data = event.data;
    if (data.type === "furinaplayer:stage-ui:ping") {
      post({ type: "furinaplayer:stage-ui:pong" });
      return;
    }
    if (data.type === "furinaplayer:stage-ui:init") {
      interaction.configure(data.features);
      capabilities = new Set(data.capabilities || []);
      audioEvents = data.features?.includes("audio-events") === true;
      view.appearance(data.appearance);
      if (!initialized) {
        initialized = true;
        view.event("host bridge connected");
      }
    } else if (data.type === "furinaplayer:stage-ui:appearance") {
      view.appearance(data.appearance);
      return;
    } else if (data.type === "furinaplayer:stage-ui:lyrics") {
      if (lyricsState?.trackId === data.trackId && lyricsState?.revision === data.revision) return;
      lyricsState = data;
      revision++;
      view.reset();
      lookupLine = createLineLookup(data.lyrics?.lines ?? []);
      view.metadata(track, data.lyrics);
      view.event(data.lyrics?.kind === "synced" ? "lyrics synchronized" : data.lyrics?.kind === "plain" ? "plain lyrics loaded" : data.lyrics?.kind === "instrumental" ? "instrumental track" : "lyrics cleared");
    } else if (data.type === "furinaplayer:stage-ui:clock") {
      updateClock(data.clock, data.motion);
    } else if (data.type === "furinaplayer:stage-ui:state") {
      if ("currentTrack" in data) {
        track = data.currentTrack;
        view.metadata(track, lyricsState?.lyrics);
      }
      if (!audioEvents) spectrum = data.spectrum ?? null;
      if (!audioEvents) drawAudio();
    } else if (data.type === "furinaplayer:stage-ui:audio") {
      audioEvents = true;
      audioPacket = data;
      drawAudio();
      return;
    } else if (data.type === "furinaplayer:stage-ui:result" && data.requestId === controlRequest) {
      clearTimeout(controlTimeout);
      controlTimeout = null;
      controlRequest = null;
      if (!data.ok) view.event("playback command rejected", "!");
    } else return;
    restart();
  }
  function keydown(event) {
    if (event.code !== "Space" || event.repeat || event.altKey || event.ctrlKey || event.metaKey || event.target.closest("button,input,textarea,[contenteditable]")) return;
    event.preventDefault();
    command("playPause");
  }
  function dispose() {
    disposed = true;
    stop();
    clearTimeout(controlTimeout);
    document.documentElement.dataset.motion = "paused";
    interaction.dispose();
    document.getAnimations().forEach((animation) => animation.cancel());
    window.removeEventListener("message", message);
    document.removeEventListener("visibilitychange", visibility);
    document.removeEventListener("keydown", keydown);
    document.getElementById("play").onclick = null;
    lyricsState = null;
    track = null;
    clock = null;
    spectrum = null;
    audioPacket = null;
    lookupLine = () => -1;
    capabilities.clear();
    view.dispose();
  }
  window.addEventListener("message", message);
  window.addEventListener("pagehide", dispose, { once: true });
  function visibility() {
    restart();
    if (!document.hidden) drawAudio();
  }
  document.addEventListener("visibilitychange", visibility);
  document.addEventListener("keydown", keydown);
  document.getElementById("play").onclick = () => command("playPause");
  window.addEventListener("error", () => post({ type: "furinaplayer:stage-ui:error" }));
  window.addEventListener("unhandledrejection", () => post({ type: "furinaplayer:stage-ui:error" }));
  draw();
  drawAudio();
  post({ type: "furinaplayer:stage-ui:ready" });
})();
