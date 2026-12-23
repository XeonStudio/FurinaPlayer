/* ==========================================================================
   FurinaPlayer Built-In Lyric Styles Engine (25 1-to-1 Faithful Renderers)
   ========================================================================== */
(function (global) {
  'use strict';

  const STYLES = [
    { id: 'default', furinaPlayerId: 'default', zh: '简约', tw: '簡約', en: 'Minimal', bg: 'linear-gradient(135deg,#1e293b,#0f172a)', ink: '#f8fafc', swatches: ['#8ab4ff','#3b82f6','#1e293b','#f8fafc'] },
    { id: 'luminous', furinaPlayerId: 'luminous', zh: '浮光', tw: '浮光', en: 'Gleam', bg: 'linear-gradient(120deg,#070911,#1e294a)', ink: '#f7f8ff', swatches: ['#a2c2ff','#60a5fa','#070911','#f7f8ff'] },
    { id: 'afterglow', furinaPlayerId: 'afterglow', zh: '余音', tw: '餘音', en: 'Afterglow Words', bg: 'linear-gradient(135deg,#181a20,#0d1017)', ink: '#ffffff', swatches: ['#ffffff','#d1d5db','#0d1017','#6b7280'] },
    { id: 'afterglowCover', furinaPlayerId: 'afterglowCover', zh: '余晖', tw: '餘暉', en: 'Afterlight', bg: 'linear-gradient(135deg,#4f3222,#1b1513)', ink: '#fdf6ec', swatches: ['#f1c28f','#d97706','#4f3222','#fdf6ec'] },
    { id: 'seamlessCover', furinaPlayerId: 'seamlessCover', zh: '融景', tw: '融景', en: 'Seamless', bg: 'linear-gradient(135deg,#2c2420,#141110)', ink: '#f8f5f0', swatches: ['#e7c8a9','#a78b71','#2c2420','#f8f5f0'] },
    { id: 'folded', furinaPlayerId: 'folded', zh: '折光', tw: '折光', en: 'Prism', bg: 'linear-gradient(135deg,#072233,#1b1033)', ink: '#f1f5f7', swatches: ['#45d8ee','#a174e5','#020912','#f1f5f7'] },
    { id: 'roseVinyl', furinaPlayerId: 'roseVinyl', zh: '留声', tw: '留聲', en: 'Resonance', bg: 'linear-gradient(135deg,#3b1d2b,#171116)', ink: '#f8f0f4', swatches: ['#f5b3cf','#be185d','#3b1d2b','#f8f0f4'] },
    { id: 'kineticPoster', furinaPlayerId: 'kineticPoster', zh: '跃字', tw: '躍字', en: 'Kinetic', bg: 'linear-gradient(135deg,#0b1c33,#060e1a)', ink: '#ffd0c7', swatches: ['#ff776d','#ffd0c7','#060e1a','#38bdf8'] },
    { id: 'coverStage', furinaPlayerId: 'coverStage', zh: '画境', tw: '畫境', en: 'Canvas', bg: 'linear-gradient(180deg,#383a42,#17191e)', ink: '#f8fafc', swatches: ['#e5e7eb','#9ca3af','#383a42','#f8fafc'] },
    { id: 'coverOnly', furinaPlayerId: 'coverOnly', zh: '纯封面', tw: '純封面', en: 'Cover only', bg: 'linear-gradient(135deg,#252836,#12141c)', ink: '#f8fafc', swatches: ['#38bdf8','#818cf8','#252836','#f8fafc'] },
    { id: 'jizura', furinaPlayerId: 'jizura', zh: 'Afterglow', tw: 'Afterglow', en: 'Afterglow', bg: 'linear-gradient(135deg,#eae4f6,#ddd4ee)', ink: '#3a2c5e', swatches: ['#8e6fd6','#f29db4','#eae4f6','#3a2c5e'] },
    { id: 'blossom', furinaPlayerId: 'blossom', zh: 'Blossom', tw: 'Blossom', en: 'Blossom', bg: 'linear-gradient(135deg,#3d1d33,#160f1d)', ink: '#fff5f9', swatches: ['#ffb7d5','#f472b6','#3d1d33','#fff5f9'] },
    { id: 'cassette', furinaPlayerId: 'cassette', zh: '磁带', tw: '磁帶', en: 'Cassette', bg: 'linear-gradient(180deg,#1b1730,#7a3e48)', ink: '#fef3c7', swatches: ['#fbbf24','#d97742','#2b272a','#fef3c7'] },
    { id: 'curtain', furinaPlayerId: 'curtain', zh: '垂帘', tw: '垂簾', en: 'Curtain', bg: 'linear-gradient(90deg,#0d1016,#151923)', ink: '#f3ede2', swatches: ['#e2c799','#f3ede2','#0d1016','#374151'] },
    { id: 'disc', furinaPlayerId: 'disc', zh: '唱盘', tw: '唱盤', en: 'Disc', bg: 'linear-gradient(135deg,#2a303c,#0a0c12)', ink: '#f8fafc', swatches: ['#e2e8f0','#94a3b8','#2a303c','#f8fafc'] },
    { id: 'cinema', furinaPlayerId: 'cinema', zh: '影幕', tw: '影幕', en: 'Cinema', bg: 'linear-gradient(135deg,#0d1520,#04050b)', ink: '#ffffff', swatches: ['#ff7aa8','#ffb36b','#04050b','#ffffff'] },
    { id: 'kineticChars', furinaPlayerId: 'kineticChars', zh: '跃动', tw: '躍動', en: 'Kinetic Type', bg: 'linear-gradient(135deg,#111827,#0b0e14)', ink: '#f8fafc', swatches: ['#7dd3fc','#38bdf8','#0b0e14','#f8fafc'] },
    { id: 'haloOrbit', furinaPlayerId: 'haloOrbit', zh: '环绕', tw: '環繞', en: 'Orbit', bg: 'linear-gradient(135deg,#10253f,#060913)', ink: '#e0f2fe', swatches: ['#6cc2ff','#38bdf8','#10253f','#e0f2fe'] },
    { id: 'haloWheel', furinaPlayerId: 'haloWheel', zh: '转盘', tw: '轉盤', en: 'Halo wheel', bg: 'linear-gradient(135deg,#1e1b4b,#060913)', ink: '#e0e7ff', swatches: ['#818cf8','#a5b4fc','#1e1b4b','#e0e7ff'] },
    { id: 'pvStars', furinaPlayerId: 'pvStars', zh: '星图', tw: '星圖', en: 'Constellation', bg: 'linear-gradient(135deg,#11182c,#050812)', ink: '#ede5d2', swatches: ['#f2c14e','#ede5d2','#11182c','#050812'] },
    { id: 'pvScatter', furinaPlayerId: 'pvScatter', zh: '散墨', tw: '散墨', en: 'Scattered ink', bg: 'linear-gradient(135deg,#161b2e,#050812)', ink: '#ede5d2', swatches: ['#f2c14e','#ede5d2','#161b2e','#050812'] },
    { id: 'pvScroll', furinaPlayerId: 'pvScroll', zh: '长卷', tw: '長卷', en: 'Handscroll', bg: 'linear-gradient(135deg,#141a29,#050812)', ink: '#ede5d2', swatches: ['#f2c14e','#ede5d2','#141a29','#050812'] },
    { id: 'mist', furinaPlayerId: 'mist', zh: '雾窗', tw: '霧窗', en: 'Misted glass', bg: 'linear-gradient(135deg,#243b55,#101926)', ink: '#f0f7ff', swatches: ['#93c5fd','#e0f2fe','#243b55','#101926'] },
    { id: 'visualNovel', furinaPlayerId: 'visualNovel', zh: '视觉小说', tw: '視覺小說', en: 'Visual novel', bg: 'linear-gradient(135deg,#462638,#1c101b)', ink: '#ffd2df', swatches: ['#ffd2df','#f472b6','#462638','#1c101b'] },
    { id: 'catbot', furinaPlayerId: 'catbot', zh: 'CatBot:3 · 音频可视化', tw: 'CatBot:3 · 音訊視覺化', en: 'CatBot:3 · Audio Visualizer', bg: 'linear-gradient(135deg,#e8e4dc,#dcd7cc)', ink: '#0f1c4a', swatches: ['#0f1c4a','#e6b817','#e8e4dc','#0a0a0a'] },
    { id: 'spectrumTide', furinaPlayerId: 'spectrumTide', zh: 'Spectrum Tide · 频谱流彩', tw: 'Spectrum Tide · 頻譜流彩', en: 'Spectrum Tide', bg: 'linear-gradient(135deg,#2d5250,#3e304e)', ink: '#f4edf7', swatches: ['#4b8d82','#e7b3a1','#a98cac','#3e304e'] },
    { id: 'terminalCode', furinaPlayerId: 'terminalCode', zh: 'Terminal Code · 终端歌词', tw: 'Terminal Code · 終端歌詞', en: 'Terminal Code', bg: 'linear-gradient(135deg,#241b18,#141210)', ink: '#f4efe6', swatches: ['#a9472c','#e88f70','#1e1b18','#f4efe6'] }
  ];

  const LEGACY_STYLE_MAP = {
    cinemaStage: 'cinema',
    editorial: 'default',
    panorama: 'default',
    cutBoard: 'default'
  };

  function normalizeStyleId(id) {
    if (!id || id === 'none') return 'none';
    if (String(id).startsWith('none:')) return id;
    if (LEGACY_STYLE_MAP[id]) return LEGACY_STYLE_MAP[id];
    return STYLES.some(s => s.id === id) ? id : 'cinema';
  }

  const JIZURA_LOOKS = [
    { id: 'mist', name: 'MIST', bg: '#EAE4F6', fg: '#3A2C5E', sub: '#7C6EA8', accent: '#8E6FD6', accent2: '#D95F88', dim: '#DDD4EE', ghostA: '#B7A5E8', ghostB: '#F6B7C8' },
    { id: 'night', name: 'NIGHT', bg: '#0E1A38', fg: '#F4F1FF', sub: '#9AA6D4', accent: '#F2C66B', accent2: '#7FB4FF', dim: '#182652', ghostA: '#F2C66B', ghostB: '#7FB4FF' },
    { id: 'dusk', name: 'DUSK', bg: '#F6D4C0', fg: '#5A2A3A', sub: '#9B5E70', accent: '#D6455E', accent2: '#E28730', dim: '#EEC0AE', ghostA: '#F2A24E', ghostB: '#D6455E' },
    { id: 'paper', name: 'SPECIMEN', bg: '#EFE9DB', fg: '#242424', sub: '#7C766A', accent: '#C8392B', accent2: '#8A7A5A', dim: '#E2DBC9', ghostA: '#C8392B', ghostB: '#8A7A5A' },
    { id: 'rhythm', name: 'SYNTH', bg: '#0A1020', fg: '#F1F3FF', sub: '#9AA0C8', accent: '#48D9EA', accent2: '#F276AD', dim: '#15243C', ghostA: '#48D9EA', ghostB: '#F276AD' }
  ];

  // Segment text into tokens (words for Latin, graphemes for CJK)
  const graphemeSeg = typeof Intl !== 'undefined' && Intl.Segmenter
    ? new Intl.Segmenter(undefined, { granularity: 'grapheme' })
    : null;

  function segmentText(text) {
    if (!text) return [];
    const tokens = [];
    const chars = graphemeSeg
      ? Array.from(graphemeSeg.segment(text), s => s.segment)
      : Array.from(text);
    let buf = '';
    for (let i = 0; i < chars.length; i++) {
      const ch = chars[i];
      if (/^[A-Za-z0-9\u00C0-\u024F''\u2019\-]$/.test(ch)) {
        buf += ch;
      } else {
        if (buf) { tokens.push(buf); buf = ''; }
        if (ch === ' ' && tokens.length > 0) {
          tokens[tokens.length - 1] += ' ';
        } else {
          tokens.push(ch);
        }
      }
    }
    if (buf) tokens.push(buf);
    return tokens.length ? tokens : [text];
  }

  function seededRand(seed) {
    let t = seed | 0;
    return function () {
      t = (t + 1831565813) | 0;
      let s = Math.imul(t ^ (t >>> 15), 1 | t);
      s = (s + Math.imul(s ^ (s >>> 7), 61 | s)) ^ s;
      return ((s ^ (s >>> 14)) >>> 0) / 4294967296;
    };
  }

  function escapeHtml(str) {
    return String(str ?? '')
      .replace(/&/g, '&amp;')
      .replace(/</g, '&lt;')
      .replace(/>/g, '&gt;')
      .replace(/"/g, '&quot;');
  }

  function formatMs(ms) {
    const sec = Math.max(0, Math.floor((ms || 0) / 1000));
    const m = Math.floor(sec / 60);
    const s = sec % 60;
    return `${String(m).padStart(2, '0')}:${String(s).padStart(2, '0')}`;
  }

  function clamp(v, min, max) {
    return v < min ? min : v > max ? max : v;
  }

  // Fallback cover SVG data URL when no album cover is loaded
  const FALLBACK_COVER = 'data:image/svg+xml;utf8,' + encodeURIComponent(
    '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 240 240">' +
    '<defs><linearGradient id="g" x1="0" y1="0" x2="1" y2="1">' +
    '<stop offset="0%" stop-color="#334155"/><stop offset="100%" stop-color="#0f172a"/>' +
    '</linearGradient></defs><rect width="240" height="240" fill="url(#g)"/>' +
    '<circle cx="120" cy="120" r="56" fill="none" stroke="rgba(255,255,255,0.22)" stroke-width="4"/>' +
    '<circle cx="120" cy="120" r="18" fill="rgba(255,255,255,0.35)"/></svg>'
  );

  // ========================================================================
  // Shared Engine State
  // ========================================================================
  const ctx = {
    container: null,
    styleId: 'none',
    callbacks: { onSeek: () => {}, onTogglePlay: () => {} },
    track: { title: '等待播放歌曲', artist: 'FurinaPlayer', album: 'Presentation' },
    coverUrl: '',
    palette: null,
    lyrics: { kind: 'synced', lines: [] },
    timedLines: [],
    playback: { isPlaying: false, positionSec: 0, durationSec: 0, anchoredAt: 0, generation: 1 },
    audio: { peakDb: -60, rmsDb: -60, energy: 0, bands: new Array(32).fill(0.06), bands64: new Array(64).fill(0.04) },
    realSpectrum: { bands: null, energy: 0, updatedAt: 0 },
    envelope: { trackId: null, peaks: null, rms: null, sampleRate: 44100 },
    audioMeta: {
      codec: 'FLAC',
      sampleRate: 44100,
      deviceSampleRate: 44100,
      bitDepth: 24,
      channels: 2,
      bitrateKbps: 1256,
      outputDevice: 'FurinaPlayer Core Audio',
      outputBackend: 'WASAPI Shared',
      outputMode: 'Shared'
    },
    activeIndex: -1,
    jizuraLookIdx: 0,
    rafId: 0,
    dom: {}
  };

  function getEffectiveMs() {
    if (!ctx.playback.isPlaying) {
      return ctx.playback.positionSec * 1000;
    }
    const elapsed = (performance.now() - ctx.playback.anchoredAt);
    const ms = ctx.playback.positionSec * 1000 + Math.max(0, Math.min(elapsed, 2000));
    if (ctx.playback.durationSec > 0) {
      return Math.min(ms, ctx.playback.durationSec * 1000);
    }
    return ms;
  }

  function prepareTimedLines() {
    const raw = Array.isArray(ctx.lyrics?.lines) ? ctx.lyrics.lines : [];
    const totalMs = Math.max(ctx.playback.durationSec * 1000, (raw[raw.length - 1]?.timeMs || 0) + 5000);
    ctx.timedLines = raw.map((line, i) => {
      const startMs = Math.max(0, Number(line.timeMs) || 0);
      const nextStart = raw[i + 1] ? Math.max(startMs + 400, Number(raw[i + 1].timeMs) || startMs + 3500) : Math.max(startMs + 4000, totalMs);
      const activeSpan = Math.min(6500, Math.max(700, (nextStart - startMs) * 0.88));
      const endMs = startMs + activeSpan;
      const tokens = segmentText(line.text || '');
      const weights = tokens.map(tk => Math.max(1, tk.trim().length));
      const sumW = weights.reduce((a, b) => a + b, 0) || 1;
      let acc = 0;
      const words = tokens.map((tk, wi) => {
        const wStart = startMs + (activeSpan * acc) / sumW;
        acc += weights[wi];
        const wEnd = startMs + (activeSpan * acc) / sumW;
        return { text: tk, startMs: wStart, endMs: wEnd };
      });
      return {
        index: i,
        text: line.text || '',
        translation: line.translation || '',
        startMs,
        endMs,
        words
      };
    });
  }

  function computeActiveIndex(ms) {
    const lines = ctx.timedLines;
    if (!lines.length) return -1;
    let idx = -1;
    for (let i = 0; i < lines.length; i++) {
      if (lines[i].startMs <= ms + 160) idx = i;
      else break;
    }
    return idx;
  }

  function getNoticeText() {
    if (ctx.lyrics?.kind === 'instrumental') return { title: '纯音乐，请享受旋律', sub: 'Instrumental' };
    return { title: '暂无同步滚动歌词', sub: ctx.track?.title || 'FurinaPlayer' };
  }

  function getCoverSrc() {
    return ctx.coverUrl || FALLBACK_COVER;
  }

  function applyPaletteVars(stageEl) {
    if (!stageEl) return;
    const p = ctx.palette;
    if (p && p.c1 && p.c2) {
      stageEl.style.setProperty('--furinaplayer-a1-rgb', `${p.c1.r} ${p.c1.g} ${p.c1.b}`);
      stageEl.style.setProperty('--furinaplayer-a2-rgb', `${p.c2.r} ${p.c2.g} ${p.c2.b}`);
      if (p.base) {
        stageEl.style.setProperty('--furinaplayer-base-rgb', `${p.base.r} ${p.base.g} ${p.base.b}`);
      }
    } else {
      stageEl.style.setProperty('--furinaplayer-a1-rgb', '124 156 255');
      stageEl.style.setProperty('--furinaplayer-a2-rgb', '244 114 182');
      stageEl.style.setProperty('--furinaplayer-base-rgb', '12 16 28');
    }
  }

  function bindCoverPlayClick(el) {
    if (!el) return;
    el.addEventListener('click', (e) => {
      e.stopPropagation();
      ctx.callbacks.onTogglePlay();
    });
  }

  // ========================================================================
  // Helper: Word-sweep HTML & Scroll List Renderer
  // ========================================================================
  function createWordSpans(container, line, useSweep) {
    container.innerHTML = '';
    if (!line.words || !line.words.length) {
      container.textContent = line.text;
      return [];
    }
    const spans = [];
    line.words.forEach((w) => {
      const sp = document.createElement('span');
      sp.className = useSweep ? 'furinaplayer-word furinaplayer-word--sweep' : 'furinaplayer-word';
      sp.textContent = w.text;
      sp._startMs = w.startMs;
      sp._endMs = w.endMs;
      container.appendChild(sp);
      spans.push(sp);
    });
    return spans;
  }

  function updateWordSpansProgress(spans, ms, isActive, isPast) {
    if (!spans || !spans.length) return;
    for (let i = 0; i < spans.length; i++) {
      const sp = spans[i];
      let p = 0;
      if (isPast) p = 1;
      else if (isActive) {
        const dur = Math.max(80, sp._endMs - sp._startMs);
        p = clamp((ms - sp._startMs) / dur, 0, 1);
      }
      sp.style.setProperty('--furinaplayer-word-p', p.toFixed(3));
      if (p >= 0.85) sp.setAttribute('data-lit', 'true');
      else sp.removeAttribute('data-lit');
    }
  }

  function buildScrollList(scrollEl, opts) {
    scrollEl.innerHTML = '';
    const lines = ctx.timedLines;
    if (!lines.length) {
      const n = getNoticeText();
      scrollEl.innerHTML = `<div class="furinaplayer-empty-notice"><p>${escapeHtml(n.title)}</p><small>${escapeHtml(n.sub)}</small></div>`;
      return [];
    }
    const items = [];
    const padTop = document.createElement('div');
    padTop.style.height = opts.padTop || '26cqh';
    scrollEl.appendChild(padTop);

    lines.forEach((line, i) => {
      const item = document.createElement('div');
      item.className = 'furinaplayer-lyric-item furinaplayer-line';
      item.dataset.index = String(i);

      const main = document.createElement('div');
      main.className = 'furinaplayer-lyric-item__main';
      const wordSpans = opts.wordSweep ? createWordSpans(main, line, true) : null;
      if (!opts.wordSweep) main.textContent = line.text;
      item.appendChild(main);

      if (line.translation) {
        const tr = document.createElement('div');
        tr.className = 'furinaplayer-lyric-item__trans';
        tr.textContent = line.translation;
        item.appendChild(tr);
      }

      item.addEventListener('click', (e) => {
        e.stopPropagation();
        ctx.callbacks.onSeek(line.startMs / 1000);
      });

      scrollEl.appendChild(item);
      items.push({ el: item, spans: wordSpans, line });
    });

    const padBot = document.createElement('div');
    padBot.style.height = opts.padBot || '36cqh';
    scrollEl.appendChild(padBot);
    return items;
  }

  function syncScrollItems(scrollEl, items, activeIdx, ms, anchorRatio = 0.48, immediate = false) {
    if (!scrollEl || !items || !items.length) return;
    items.forEach((entry, idx) => {
      const el = entry.el;
      const isActive = idx === activeIdx;
      const isPast = activeIdx >= 0 && idx < activeIdx;
      el.dataset.active = isActive ? 'true' : 'false';
      el.dataset.past = isPast ? 'true' : 'false';
      const dist = activeIdx < 0 ? idx : Math.abs(idx - activeIdx);
      el.dataset.dist = dist <= 3 ? String(dist) : 'far';
      if (entry.spans) {
        updateWordSpansProgress(entry.spans, ms, isActive, isPast);
      }
    });
    const target = activeIdx >= 0 ? items[activeIdx]?.el : items[0]?.el;
    if (target) {
      const top = target.offsetTop - scrollEl.clientHeight * anchorRatio + target.clientHeight / 2;
      if (immediate) {
        const prevBeh = scrollEl.style.scrollBehavior;
        scrollEl.style.scrollBehavior = 'auto';
        scrollEl.scrollTop = Math.max(0, top);
        scrollEl.style.scrollBehavior = prevBeh;
      } else {
        scrollEl.scrollTo({ top: Math.max(0, top), behavior: 'smooth' });
      }
    }
  }

  // ========================================================================
  // Style Builders (All 25 FurinaPlayer Styles)
  // ========================================================================
  function mountScrollFamily(stage, styleId) {
    const cover = getCoverSrc();
    const title = escapeHtml(ctx.track?.title || '等待播放歌曲');
    const artist = escapeHtml(ctx.track?.artist || 'FurinaPlayer');
    const album = escapeHtml(ctx.track?.album || '');

    if (styleId === 'default' || styleId === 'afterglowCover' || styleId === 'coverStage') {
      const subText = album && styleId === 'coverStage' ? `${artist} · ${album}` : artist;
      const wrapCls = styleId === 'coverStage' ? 'furinaplayer-cs-grid' : 'furinaplayer-split';
      const leftCls = styleId === 'coverStage' ? 'furinaplayer-cs-frame' : 'furinaplayer-left-card';
      const artCls = styleId === 'coverStage' ? 'furinaplayer-cs-art' : 'furinaplayer-cover-box';
      const metaCls = styleId === 'coverStage' ? 'furinaplayer-cs-copy' : 'furinaplayer-meta-block';
      stage.innerHTML = `
        <div class="furinaplayer-bg-cover-blur"></div>
        <div class="furinaplayer-bg-vignette"></div>
        <div class="furinaplayer-stage-layer">
          <div class="${wrapCls}">
            <div class="${leftCls}">
              <div class="${artCls}" title="点击切换播放/暂停"><img src="${escapeHtml(cover)}" alt=""></div>
              <div class="${metaCls}">
                <h2 data-furinaplayer-title>${title}</h2>
                <p data-furinaplayer-sub>${subText}</p>
              </div>
            </div>
            <div class="furinaplayer-scroll" data-furinaplayer-scroll></div>
          </div>
        </div>`;
      const bg = stage.querySelector('.furinaplayer-bg-cover-blur');
      if (bg) bg.style.backgroundImage = `url("${cover}")`;
      bindCoverPlayClick(stage.querySelector(`.${artCls}`));
      const scrollEl = stage.querySelector('[data-furinaplayer-scroll]');
      ctx.dom.items = buildScrollList(scrollEl, { wordSweep: styleId === 'afterglowCover' });
      return {
        updateTrack() {
          const img = stage.querySelector(`.${artCls} img`);
          if (img) img.src = getCoverSrc();
          if (bg) bg.style.backgroundImage = `url("${getCoverSrc()}")`;
          stage.querySelector('[data-furinaplayer-title]').textContent = ctx.track?.title || '等待播放歌曲';
          const a = ctx.track?.artist || 'FurinaPlayer';
          const al = ctx.track?.album || '';
          stage.querySelector('[data-furinaplayer-sub]').textContent = (al && styleId === 'coverStage') ? `${a} · ${al}` : a;
        },
        updateLyrics() {
          ctx.dom.items = buildScrollList(scrollEl, { wordSweep: styleId === 'afterglowCover' });
          syncScrollItems(scrollEl, ctx.dom.items, ctx.activeIndex, getEffectiveMs(), 0.48, true);
        },
        onTick(ms, idx, changed, force) {
          if (changed || force) syncScrollItems(scrollEl, ctx.dom.items, idx, ms, 0.48, force);
          else if (styleId === 'afterglowCover' && idx >= 0 && ctx.dom.items[idx]?.spans) {
            updateWordSpansProgress(ctx.dom.items[idx].spans, ms, true, false);
          }
        }
      };
    }

    if (styleId === 'seamlessCover') {
      stage.innerHTML = `
        <div class="furinaplayer-seamless-ambient"></div>
        <img class="furinaplayer-seamless-artwork" src="${escapeHtml(cover)}" alt="" title="点击切换播放/暂停">
        <div class="furinaplayer-seamless-layout">
          <div class="furinaplayer-seamless-meta">
            <h2 data-furinaplayer-title>${title}</h2>
            <p data-furinaplayer-sub>${artist}${album ? ` — ${album}` : ''}</p>
          </div>
          <div class="furinaplayer-scroll" data-furinaplayer-scroll></div>
        </div>`;
      const amb = stage.querySelector('.furinaplayer-seamless-ambient');
      amb.style.backgroundImage = `url("${cover}")`;
      const art = stage.querySelector('.furinaplayer-seamless-artwork');
      bindCoverPlayClick(art);
      const scrollEl = stage.querySelector('[data-furinaplayer-scroll]');
      ctx.dom.items = buildScrollList(scrollEl, { wordSweep: true });
      return {
        updateTrack() {
          const c = getCoverSrc();
          amb.style.backgroundImage = `url("${c}")`;
          art.src = c;
          stage.querySelector('[data-furinaplayer-title]').textContent = ctx.track?.title || '等待播放歌曲';
          stage.querySelector('[data-furinaplayer-sub]').textContent = `${ctx.track?.artist || 'FurinaPlayer'}${ctx.track?.album ? ` — ${ctx.track.album}` : ''}`;
        },
        updateLyrics() {
          ctx.dom.items = buildScrollList(scrollEl, { wordSweep: true });
          syncScrollItems(scrollEl, ctx.dom.items, ctx.activeIndex, getEffectiveMs(), 0.48, true);
        },
        onTick(ms, idx, changed, force) {
          if (changed || force) syncScrollItems(scrollEl, ctx.dom.items, idx, ms, 0.48, force);
          else if (idx >= 0 && ctx.dom.items[idx]?.spans) {
            updateWordSpansProgress(ctx.dom.items[idx].spans, ms, true, false);
          }
        }
      };
    }

    if (styleId === 'luminous' || styleId === 'folded') {
      const deco = styleId === 'luminous'
        ? '<div class="furinaplayer-luminous-aurora"></div><div class="furinaplayer-luminous-beam"></div>'
        : '<div class="furinaplayer-folded-prism"></div><div class="furinaplayer-folded-creases"></div>';
      stage.innerHTML = `
        ${styleId === 'luminous' ? '<div class="furinaplayer-bg-cover-blur"></div>' : ''}
        ${deco}
        <div class="furinaplayer-mini-header">
          <h3 class="furinaplayer-mini-header__title" data-furinaplayer-title>${title}</h3>
          <p class="furinaplayer-mini-header__sub" data-furinaplayer-sub>${artist}</p>
        </div>
        <div class="furinaplayer-stage-layer">
          <div class="furinaplayer-scroll" data-furinaplayer-scroll></div>
        </div>`;
      const bg = stage.querySelector('.furinaplayer-bg-cover-blur');
      if (bg) bg.style.backgroundImage = `url("${cover}")`;
      const scrollEl = stage.querySelector('[data-furinaplayer-scroll]');
      const sweep = styleId === 'luminous';
      ctx.dom.items = buildScrollList(scrollEl, { wordSweep: sweep });
      return {
        updateTrack() {
          if (bg) bg.style.backgroundImage = `url("${getCoverSrc()}")`;
          stage.querySelector('[data-furinaplayer-title]').textContent = ctx.track?.title || '等待播放歌曲';
          stage.querySelector('[data-furinaplayer-sub]').textContent = ctx.track?.artist || 'FurinaPlayer';
        },
        updateLyrics() {
          ctx.dom.items = buildScrollList(scrollEl, { wordSweep: sweep });
          syncScrollItems(scrollEl, ctx.dom.items, ctx.activeIndex, getEffectiveMs(), 0.48, true);
        },
        onTick(ms, idx, changed, force) {
          if (changed || force) syncScrollItems(scrollEl, ctx.dom.items, idx, ms, 0.48, force);
          else if (sweep && idx >= 0 && ctx.dom.items[idx]?.spans) {
            updateWordSpansProgress(ctx.dom.items[idx].spans, ms, true, false);
          }
        }
      };
    }

    if (styleId === 'roseVinyl') {
      stage.innerHTML = `
        <div class="furinaplayer-bg-cover-blur"></div>
        <div class="furinaplayer-bg-vignette"></div>
        <div class="furinaplayer-stage-layer">
          <div class="furinaplayer-rv-grid">
            <div class="furinaplayer-rv-left">
              <div class="furinaplayer-rv-turntable" title="点击切换播放/暂停">
                <div class="furinaplayer-rv-record">
                  <div class="furinaplayer-rv-label">
                    <img data-rv-label src="${escapeHtml(cover)}" alt="">
                    <div class="furinaplayer-rv-spindle"></div>
                  </div>
                </div>
                <div class="furinaplayer-rv-sleeve">
                  <img data-rv-sleeve src="${escapeHtml(cover)}" alt="">
                </div>
              </div>
              <div class="furinaplayer-rv-meta">
                <h2 data-furinaplayer-title>${title}</h2>
                <p data-furinaplayer-sub>${artist}${album ? ` · ${album}` : ''}</p>
              </div>
            </div>
            <div class="furinaplayer-scroll" data-furinaplayer-scroll></div>
          </div>
        </div>`;
      const bg = stage.querySelector('.furinaplayer-bg-cover-blur');
      bg.style.backgroundImage = `url("${cover}")`;
      bindCoverPlayClick(stage.querySelector('.furinaplayer-rv-turntable'));
      const scrollEl = stage.querySelector('[data-furinaplayer-scroll]');
      ctx.dom.items = buildScrollList(scrollEl, { wordSweep: false, padTop: '14cqh' });
      return {
        updateTrack() {
          const c = getCoverSrc();
          bg.style.backgroundImage = `url("${c}")`;
          stage.querySelector('[data-rv-label]').src = c;
          stage.querySelector('[data-rv-sleeve]').src = c;
          stage.querySelector('[data-furinaplayer-title]').textContent = ctx.track?.title || '等待播放歌曲';
          stage.querySelector('[data-furinaplayer-sub]').textContent = `${ctx.track?.artist || 'FurinaPlayer'}${ctx.track?.album ? ` · ${ctx.track.album}` : ''}`;
        },
        updateLyrics() {
          ctx.dom.items = buildScrollList(scrollEl, { wordSweep: false, padTop: '14cqh' });
          syncScrollItems(scrollEl, ctx.dom.items, ctx.activeIndex, getEffectiveMs(), 0.34, true);
        },
        onTick(ms, idx, changed, force) {
          if (changed || force) syncScrollItems(scrollEl, ctx.dom.items, idx, ms, 0.34, force);
        }
      };
    }

    if (styleId === 'coverOnly') {
      stage.innerHTML = `
        <div class="furinaplayer-bg-cover-blur"></div>
        <div class="furinaplayer-bg-vignette"></div>
        <div class="furinaplayer-stage-layer">
          <div class="furinaplayer-coveronly-wrap">
            <div class="furinaplayer-coveronly-card" title="点击切换播放/暂停">
              <img src="${escapeHtml(cover)}" alt="">
            </div>
            <div class="furinaplayer-coveronly-caption">
              <h2 data-furinaplayer-title>${title}</h2>
              <p data-furinaplayer-sub>${artist}${album ? ` — ${album}` : ''}</p>
            </div>
          </div>
        </div>`;
      const bg = stage.querySelector('.furinaplayer-bg-cover-blur');
      bg.style.backgroundImage = `url("${cover}")`;
      bindCoverPlayClick(stage.querySelector('.furinaplayer-coveronly-card'));
      return {
        updateTrack() {
          const c = getCoverSrc();
          bg.style.backgroundImage = `url("${c}")`;
          stage.querySelector('.furinaplayer-coveronly-card img').src = c;
          stage.querySelector('[data-furinaplayer-title]').textContent = ctx.track?.title || '等待播放歌曲';
          stage.querySelector('[data-furinaplayer-sub]').textContent = `${ctx.track?.artist || 'FurinaPlayer'}${ctx.track?.album ? ` — ${ctx.track.album}` : ''}`;
        },
        updateLyrics() {},
        onTick() {}
      };
    }

    return null;
  }

  // 3. AFTERGLOW (Pure Typographic Focus, No Cover Column)
  function mountAfterglow(stage) {
    stage.innerHTML = `
      <div class="furinaplayer-bg-cover-blur"></div>
      <div class="furinaplayer-bg-vignette"></div>
      <div class="furinaplayer-mini-header">
        <h3 class="furinaplayer-mini-header__title" data-furinaplayer-title>${escapeHtml(ctx.track?.title || '等待播放歌曲')}</h3>
        <p class="furinaplayer-mini-header__sub" data-furinaplayer-sub>${escapeHtml(ctx.track?.artist || 'FurinaPlayer')}</p>
      </div>
      <div class="furinaplayer-stage-layer">
        <div class="furinaplayer-afterglow-stage">
          <div class="furinaplayer-ag-ghost" data-ag-prev></div>
          <div class="furinaplayer-ag-current" data-ag-cur>
            <div class="furinaplayer-ag-current__main" data-ag-main></div>
            <div class="furinaplayer-ag-current__trans" data-ag-trans></div>
          </div>
          <div class="furinaplayer-ag-ghost" data-ag-next></div>
        </div>
      </div>`;
    const bg = stage.querySelector('.furinaplayer-bg-cover-blur');
    bg.style.backgroundImage = `url("${getCoverSrc()}")`;
    const prevEl = stage.querySelector('[data-ag-prev]');
    const mainEl = stage.querySelector('[data-ag-main]');
    const transEl = stage.querySelector('[data-ag-trans]');
    const nextEl = stage.querySelector('[data-ag-next]');
    let spans = [];

    function renderActive(idx) {
      const lines = ctx.timedLines;
      if (!lines.length) {
        const n = getNoticeText();
        prevEl.textContent = '';
        mainEl.textContent = n.title;
        transEl.textContent = n.sub;
        nextEl.textContent = '';
        spans = [];
        return;
      }
      const i = idx >= 0 ? idx : 0;
      const cur = lines[i];
      prevEl.textContent = lines[i - 1]?.text || '';
      spans = createWordSpans(mainEl, cur, true);
      transEl.textContent = cur.translation || '';
      nextEl.textContent = lines[i + 1]?.text || '';
    }
    stage.querySelector('[data-ag-cur]').addEventListener('click', (e) => {
      e.stopPropagation();
      ctx.callbacks.onTogglePlay();
    });
    renderActive(ctx.activeIndex);
    return {
      updateTrack() {
        bg.style.backgroundImage = `url("${getCoverSrc()}")`;
        stage.querySelector('[data-furinaplayer-title]').textContent = ctx.track?.title || '等待播放歌曲';
        stage.querySelector('[data-furinaplayer-sub]').textContent = ctx.track?.artist || 'FurinaPlayer';
      },
      updateLyrics() { renderActive(ctx.activeIndex); },
      onTick(ms, idx, changed, force) {
        if (changed || force) renderActive(idx);
        updateWordSpansProgress(spans, ms, idx >= 0, false);
      }
    };
  }

  // 8. KINETIC POSTER (Canvas2D Aurora + Bokeh + 3D Z-Depth Text)
  function mountKineticPoster(stage) {
    stage.innerHTML = `
      <canvas class="furinaplayer-canvas-layer" data-kd-canvas></canvas>
      <div class="furinaplayer-mini-header">
        <h3 class="furinaplayer-mini-header__title" data-furinaplayer-title>${escapeHtml(ctx.track?.title || '等待播放歌曲')}</h3>
        <p class="furinaplayer-mini-header__sub" data-furinaplayer-sub>${escapeHtml(ctx.track?.artist || 'FurinaPlayer')}</p>
      </div>
      <div class="furinaplayer-kd-perspective">
        <div class="furinaplayer-kd-ghosts">
          <div class="furinaplayer-kd-ghost" data-kd-prev></div>
          <div class="furinaplayer-kd-ghost furinaplayer-kd-ghost--next" data-kd-next></div>
        </div>
        <div class="furinaplayer-kd-active" data-kd-wrap>
          <div class="furinaplayer-kd-main" data-kd-main></div>
          <div class="furinaplayer-kd-trans" data-kd-trans></div>
        </div>
      </div>`;
    const canvas = stage.querySelector('[data-kd-canvas]');
    const g = canvas.getContext('2d');
    const rand = seededRand(2026);
    const bokeh = Array.from({ length: 18 }, () => ({
      x: rand(), y: rand(), r: 14 + rand() * 38, vx: (rand() - 0.5) * 0.008, vy: -0.004 - rand() * 0.01, a: 0.06 + rand() * 0.14
    }));

    function renderLine(idx) {
      const lines = ctx.timedLines;
      const prevEl = stage.querySelector('[data-kd-prev]');
      const nextEl = stage.querySelector('[data-kd-next]');
      const mainEl = stage.querySelector('[data-kd-main]');
      const transEl = stage.querySelector('[data-kd-trans]');
      const wrap = stage.querySelector('[data-kd-wrap]');
      if (!lines.length) {
        const n = getNoticeText();
        prevEl.textContent = '';
        nextEl.textContent = '';
        mainEl.textContent = n.title;
        transEl.textContent = n.sub;
        return;
      }
      const i = idx >= 0 ? idx : 0;
      const cur = lines[i];
      prevEl.textContent = lines[i - 1]?.text || '';
      nextEl.textContent = lines[i + 1]?.text || '';
      wrap.style.animation = 'none';
      void wrap.offsetWidth;
      wrap.style.animation = '';
      mainEl.innerHTML = '';
      segmentText(cur.text).forEach((tk, k) => {
        const sp = document.createElement('span');
        sp.className = 'furinaplayer-kd-char';
        sp.style.setProperty('--ci', String(k));
        sp.textContent = tk;
        mainEl.appendChild(sp);
      });
      transEl.textContent = cur.translation || '';
    }
    renderLine(ctx.activeIndex);

    return {
      updateTrack() {
        stage.querySelector('[data-furinaplayer-title]').textContent = ctx.track?.title || '等待播放歌曲';
        stage.querySelector('[data-furinaplayer-sub]').textContent = ctx.track?.artist || 'FurinaPlayer';
      },
      updateLyrics() { renderLine(ctx.activeIndex); },
      onTick(ms, idx, changed, force, now) {
        if (changed || force) renderLine(idx);
        const W = canvas.width = stage.clientWidth || 1280;
        const H = canvas.height = stage.clientHeight || 720;
        const t = now * 0.001;
        const p = ctx.palette;
        const c1 = p?.c1 ? `${p.c1.r},${p.c1.g},${p.c1.b}` : '96,165,250';
        const c2 = p?.c2 ? `${p.c2.r},${p.c2.g},${p.c2.b}` : '255,119,109';
        g.fillStyle = '#060e1a';
        g.fillRect(0, 0, W, H);

        // Diagonal shafts & aurora blobs
        g.save();
        g.globalCompositeOperation = 'lighter';
        const g1 = g.createRadialGradient(W * (0.28 + Math.sin(t * 0.25) * 0.08), H * 0.3, 0, W * 0.28, H * 0.3, W * 0.55);
        g1.addColorStop(0, `rgba(${c1}, 0.34)`);
        g1.addColorStop(1, 'rgba(0,0,0,0)');
        g.fillStyle = g1;
        g.fillRect(0, 0, W, H);

        const g2 = g.createRadialGradient(W * (0.72 + Math.cos(t * 0.2) * 0.07), H * 0.72, 0, W * 0.72, H * 0.72, W * 0.5);
        g2.addColorStop(0, `rgba(${c2}, 0.28)`);
        g2.addColorStop(1, 'rgba(0,0,0,0)');
        g.fillStyle = g2;
        g.fillRect(0, 0, W, H);

        for (let i = 0; i < 3; i++) {
          g.save();
          g.translate(W * (0.2 + i * 0.28 + Math.sin(t * 0.3 + i) * 0.04), -H * 0.1);
          g.rotate(0.45);
          const sg = g.createLinearGradient(0, 0, W * 0.14, 0);
          sg.addColorStop(0, 'rgba(255,255,255,0)');
          sg.addColorStop(0.5, `rgba(${i % 2 ? c2 : c1}, 0.11)`);
          sg.addColorStop(1, 'rgba(255,255,255,0)');
          g.fillStyle = sg;
          g.fillRect(0, 0, W * 0.14, H * 1.6);
          g.restore();
        }
        bokeh.forEach((b, k) => {
          const bx = ((b.x + (ctx.playback.isPlaying ? t * b.vx : 0)) % 1 + 1) % 1 * W;
          const by = ((b.y + (ctx.playback.isPlaying ? t * b.vy : 0)) % 1 + 1) % 1 * H;
          g.beginPath();
          g.arc(bx, by, b.r * (W / 1280), 0, Math.PI * 2);
          g.fillStyle = `rgba(${k % 2 ? c1 : c2}, ${b.a})`;
          g.fill();
        });
        g.restore();
      }
    };
  }

  // 11. JIZURA (Afterglow - Editorial Graphic Poster with 5 Switchable Looks)
  function mountJizura(stage) {
    stage.innerHTML = `
      <div class="furinaplayer-jz-poster">
        <div class="furinaplayer-jz-ghost-word" data-jz-ga>AFTERGLOW</div>
        <div class="furinaplayer-jz-ghost-word furinaplayer-jz-ghost-word--b" data-jz-gb>SPECIMEN</div>
        <div class="furinaplayer-jz-top">
          <div class="furinaplayer-jz-meta" data-jz-meta>FurinaPlayer // JIZURA SPECIMEN</div>
          <button type="button" class="furinaplayer-jz-look-btn" data-jz-look></button>
        </div>
        <div class="furinaplayer-jz-center">
          <div class="furinaplayer-jz-prev" data-jz-prev></div>
          <div class="furinaplayer-jz-active" data-jz-active></div>
          <div class="furinaplayer-jz-trans" data-jz-trans></div>
          <div class="furinaplayer-jz-next" data-jz-next></div>
        </div>
        <div class="furinaplayer-jz-footer">
          <span data-jz-track></span>
          <span data-jz-time>00:00 / 00:00</span>
        </div>
      </div>`;

    const lookBtn = stage.querySelector('[data-jz-look]');
    function applyLook() {
      const lk = JIZURA_LOOKS[ctx.jizuraLookIdx % JIZURA_LOOKS.length];
      stage.style.setProperty('--jz-bg', lk.bg);
      stage.style.setProperty('--jz-fg', lk.fg);
      stage.style.setProperty('--jz-sub', lk.sub);
      stage.style.setProperty('--jz-accent', lk.accent);
      stage.style.setProperty('--jz-accent2', lk.accent2);
      stage.style.setProperty('--jz-dim', lk.dim);
      stage.style.setProperty('--jz-ghost-a', lk.ghostA);
      stage.style.setProperty('--jz-ghost-b', lk.ghostB);
      lookBtn.textContent = `LOOK: ${lk.name}`;
    }
    lookBtn.addEventListener('click', (e) => {
      e.stopPropagation();
      ctx.jizuraLookIdx = (ctx.jizuraLookIdx + 1) % JIZURA_LOOKS.length;
      applyLook();
    });
    applyLook();

    function renderLine(idx) {
      const lines = ctx.timedLines;
      const ga = stage.querySelector('[data-jz-ga]');
      const gb = stage.querySelector('[data-jz-gb]');
      const prevEl = stage.querySelector('[data-jz-prev]');
      const actEl = stage.querySelector('[data-jz-active]');
      const trEl = stage.querySelector('[data-jz-trans]');
      const nextEl = stage.querySelector('[data-jz-next]');
      if (!lines.length) {
        const n = getNoticeText();
        ga.textContent = (ctx.track?.title || 'AFTERGLOW').toUpperCase();
        gb.textContent = (ctx.track?.artist || 'FurinaPlayer').toUpperCase();
        prevEl.textContent = '';
        actEl.textContent = n.title;
        trEl.textContent = n.sub;
        nextEl.textContent = '';
        return;
      }
      const i = idx >= 0 ? idx : 0;
      const cur = lines[i];
      ga.textContent = (cur.text || '').slice(0, 14).toUpperCase();
      gb.textContent = (lines[i + 1]?.text || ctx.track?.title || '').slice(0, 14).toUpperCase();
      prevEl.textContent = lines[i - 1]?.text || '';
      actEl.style.animation = 'none';
      void actEl.offsetWidth;
      actEl.style.animation = '';
      const toks = segmentText(cur.text);
      const keyIdx = Math.floor(toks.length * 0.45);
      actEl.innerHTML = toks.map((tk, k) =>
        k === keyIdx ? `<span class="accent">${escapeHtml(tk)}</span>` : escapeHtml(tk)
      ).join('');
      trEl.textContent = cur.translation || '';
      nextEl.textContent = lines[i + 1]?.text || '';
    }

    function updateMeta() {
      stage.querySelector('[data-jz-track]').textContent = `${ctx.track?.title || 'Unknown'} — ${ctx.track?.artist || 'Artist'}`;
      stage.querySelector('[data-jz-meta]').textContent = `AFTERGLOW // ${String(ctx.activeIndex + 1).padStart(2, '0')}`;
    }
    updateMeta();
    renderLine(ctx.activeIndex);
    return {
      updateTrack: updateMeta,
      updateLyrics() { renderLine(ctx.activeIndex); updateMeta(); },
      onTick(ms, idx, changed, force) {
        if (changed || force) { renderLine(idx); updateMeta(); }
        stage.querySelector('[data-jz-time]').textContent = `${formatMs(ms)} / ${formatMs(ctx.playback.durationSec * 1000)}`;
      }
    };
  }

  // 12. BLOSSOM (Canvas2D Luminous Sky + Horizon Glow + Falling Sakura Petals)
  function mountBlossom(stage) {
    stage.innerHTML = `
      <canvas class="furinaplayer-canvas-layer" data-blossom-canvas></canvas>
      <div class="furinaplayer-mini-header">
        <h3 class="furinaplayer-mini-header__title" data-furinaplayer-title>${escapeHtml(ctx.track?.title || '等待播放歌曲')}</h3>
        <p class="furinaplayer-mini-header__sub" data-furinaplayer-sub>${escapeHtml(ctx.track?.artist || 'FurinaPlayer')}</p>
      </div>
      <div class="furinaplayer-blossom-ui">
        <div class="furinaplayer-blossom-prev" data-bl-prev></div>
        <div class="furinaplayer-blossom-active" data-bl-act></div>
        <div class="furinaplayer-blossom-trans" data-bl-tr></div>
        <div class="furinaplayer-blossom-next" data-bl-next></div>
      </div>`;
    const canvas = stage.querySelector('[data-blossom-canvas]');
    const g = canvas.getContext('2d');
    const rand = seededRand(8801);
    const petals = Array.from({ length: 48 }, () => ({
      x: rand(), y: rand(), size: 6 + rand() * 11, rot: rand() * Math.PI * 2,
      vr: (rand() - 0.5) * 1.4, vx: 0.015 + rand() * 0.028, vy: 0.035 + rand() * 0.045,
      phase: rand() * Math.PI * 2, tint: rand() > 0.35 ? '#ffb7d5' : '#ffe3f1', alpha: 0.45 + rand() * 0.5
    }));

    function drawPetal(x, y, size, rot, stretch) {
      const cos = Math.cos(rot), sin = Math.sin(rot);
      const w = size * 0.44 * stretch;
      const pt = (mx, my) => [x + mx * cos - my * sin, y + mx * sin + my * cos];
      const [hx, hy] = pt(-size * 0.5, 0);
      const [px, py] = pt(size * 0.5, 0);
      const [ux, uy] = pt(0, -w);
      const [gx, gy] = pt(0, w);
      g.beginPath();
      g.moveTo(hx, hy);
      g.quadraticCurveTo(ux, uy, px, py);
      g.quadraticCurveTo(gx, gy, hx, hy);
      g.closePath();
    }

    function renderLine(idx) {
      const lines = ctx.timedLines;
      const pEl = stage.querySelector('[data-bl-prev]');
      const aEl = stage.querySelector('[data-bl-act]');
      const tEl = stage.querySelector('[data-bl-tr]');
      const nEl = stage.querySelector('[data-bl-next]');
      if (!lines.length) {
        const n = getNoticeText();
        pEl.textContent = ''; aEl.textContent = n.title; tEl.textContent = n.sub; nEl.textContent = '';
        return;
      }
      const i = idx >= 0 ? idx : 0;
      pEl.textContent = lines[i - 1]?.text || '';
      aEl.textContent = lines[i]?.text || '';
      tEl.textContent = lines[i]?.translation || '';
      nEl.textContent = lines[i + 1]?.text || '';
    }
    bindCoverPlayClick(stage.querySelector('[data-bl-act]'));
    renderLine(ctx.activeIndex);
    let lastNow = performance.now();

    return {
      updateTrack() {
        stage.querySelector('[data-furinaplayer-title]').textContent = ctx.track?.title || '等待播放歌曲';
        stage.querySelector('[data-furinaplayer-sub]').textContent = ctx.track?.artist || 'FurinaPlayer';
      },
      updateLyrics() { renderLine(ctx.activeIndex); },
      onTick(ms, idx, changed, force, now) {
        if (changed || force) renderLine(idx);
        const dt = Math.min(0.05, Math.max(0.001, (now - lastNow) * 0.001));
        lastNow = now;
        const t = now * 0.001;
        const W = canvas.width = stage.clientWidth || 1280;
        const H = canvas.height = stage.clientHeight || 720;

        // Twilight blossom sky gradient
        const sky = g.createLinearGradient(0, 0, 0, H);
        sky.addColorStop(0, '#140c1e');
        sky.addColorStop(0.58, '#2b1633');
        sky.addColorStop(1, '#4a213d');
        g.fillStyle = sky;
        g.fillRect(0, 0, W, H);

        // Luminous horizon glow + wave ribbons
        g.save();
        g.globalCompositeOperation = 'lighter';
        const hg = g.createRadialGradient(W * 0.65, H * 0.25, 0, W * 0.65, H * 0.25, W * 0.55);
        hg.addColorStop(0, 'rgba(255, 196, 224, 0.26)');
        hg.addColorStop(0.5, 'rgba(244, 114, 182, 0.09)');
        hg.addColorStop(1, 'rgba(0,0,0,0)');
        g.fillStyle = hg;
        g.fillRect(0, 0, W, H);

        for (let band = 0; band < 3; band++) {
          g.beginPath();
          const baseY = H * (0.64 + band * 0.08);
          g.moveTo(0, H);
          for (let x = 0; x <= W; x += 28) {
            const y = baseY + Math.sin(x * 0.005 + t * (0.4 + band * 0.15) + band * 2) * H * 0.035;
            g.lineTo(x, y);
          }
          g.lineTo(W, H);
          g.closePath();
          g.fillStyle = band === 0 ? 'rgba(244,114,182,0.09)' : band === 1 ? 'rgba(255,183,213,0.07)' : 'rgba(192,132,252,0.06)';
          g.fill();
        }
        g.restore();

        // Falling tumbling petals
        const speedMult = ctx.playback.isPlaying ? 1 : 0.22;
        petals.forEach((pt) => {
          pt.x = (pt.x + pt.vx * dt * speedMult) % 1.05;
          pt.y = (pt.y + pt.vy * dt * speedMult) % 1.05;
          pt.rot += pt.vr * dt * speedMult;
          const px = pt.x * W + Math.sin(t * 1.4 + pt.phase) * 14;
          const py = pt.y * H;
          const scale = W / 1280;
          const stretch = 0.55 + 0.45 * Math.abs(Math.sin(t * 1.6 + pt.phase));
          drawPetal(px, py, pt.size * scale, pt.rot, stretch);
          g.fillStyle = pt.tint;
          g.globalAlpha = pt.alpha;
          g.fill();
        });
        g.globalAlpha = 1;
      }
    };
  }

  // 13. CASSETTE (磁带 / Cassette Deck with Progress-Responsive Reels)
  function mountCassette(stage) {
    const cover = getCoverSrc();
    const reelSvg = `
      <svg class="furinaplayer-cas-reel" viewBox="0 0 100 100">
        <circle cx="50" cy="50" r="44" fill="none" stroke="#e5e7eb" stroke-width="5"/>
        <circle cx="50" cy="50" r="24" fill="#d1d5db"/>
        <circle cx="50" cy="50" r="14" fill="#181412"/>
        <rect x="46" y="10" width="8" height="18" rx="2" fill="#f3f4f6"/>
        <rect x="46" y="72" width="8" height="18" rx="2" fill="#f3f4f6"/>
        <rect x="10" y="46" width="18" height="8" rx="2" fill="#f3f4f6"/>
        <rect x="72" y="46" width="18" height="8" rx="2" fill="#f3f4f6"/>
      </svg>`;
    stage.innerHTML = `
      <div class="furinaplayer-cas-skyline"></div>
      <div class="furinaplayer-cas-layout">
        <div class="furinaplayer-cas-deck" title="点击切换播放/暂停">
          <div class="furinaplayer-cas-screw furinaplayer-cas-screw--tl"></div>
          <div class="furinaplayer-cas-screw furinaplayer-cas-screw--tr"></div>
          <div class="furinaplayer-cas-screw furinaplayer-cas-screw--bl"></div>
          <div class="furinaplayer-cas-screw furinaplayer-cas-screw--br"></div>
          <div class="furinaplayer-cas-label">
            <div class="furinaplayer-cas-label-top">
              <div class="furinaplayer-cas-art"><img src="${escapeHtml(cover)}" alt=""></div>
              <div class="furinaplayer-cas-titles">
                <h3 data-cas-title>${escapeHtml(ctx.track?.title || '等待播放歌曲')}</h3>
                <p data-cas-sub>${escapeHtml(ctx.track?.artist || 'FurinaPlayer')}</p>
              </div>
              <div class="furinaplayer-cas-side">SIDE A</div>
            </div>
            <div class="furinaplayer-cas-window">
              <div class="furinaplayer-cas-spool-wrap">
                <div class="furinaplayer-cas-tape-pack" data-cas-lpack></div>
                ${reelSvg}
              </div>
              <div class="furinaplayer-cas-meter"><i></i><i></i><i></i><i></i><i></i></div>
              <div class="furinaplayer-cas-spool-wrap">
                <div class="furinaplayer-cas-tape-pack" data-cas-rpack></div>
                ${reelSvg}
              </div>
            </div>
          </div>
          <div class="furinaplayer-cas-trap"><span></span><span></span><span></span><span></span></div>
        </div>
        <div class="furinaplayer-cas-lyric-box">
          <div class="furinaplayer-cas-lyric-main" data-cas-main></div>
          <div class="furinaplayer-cas-lyric-trans" data-cas-tr></div>
        </div>
      </div>`;
    bindCoverPlayClick(stage.querySelector('.furinaplayer-cas-deck'));
    const lpack = stage.querySelector('[data-cas-lpack]');
    const rpack = stage.querySelector('[data-cas-rpack]');
    const mainEl = stage.querySelector('[data-cas-main]');
    const trEl = stage.querySelector('[data-cas-tr]');

    function renderLine(idx) {
      const lines = ctx.timedLines;
      if (!lines.length) {
        const n = getNoticeText();
        mainEl.textContent = n.title;
        trEl.textContent = n.sub;
        return;
      }
      const cur = lines[idx >= 0 ? idx : 0];
      mainEl.textContent = cur.text || '';
      trEl.textContent = cur.translation || '';
    }
    renderLine(ctx.activeIndex);
    return {
      updateTrack() {
        stage.querySelector('.furinaplayer-cas-art img').src = getCoverSrc();
        stage.querySelector('[data-cas-title]').textContent = ctx.track?.title || '等待播放歌曲';
        stage.querySelector('[data-cas-sub]').textContent = ctx.track?.artist || 'FurinaPlayer';
      },
      updateLyrics() { renderLine(ctx.activeIndex); },
      onTick(ms, idx, changed, force) {
        if (changed || force) renderLine(idx);
        const durMs = Math.max(1000, ctx.playback.durationSec * 1000);
        const ratio = clamp(ms / durMs, 0, 1);
        const leftSize = 8.4 - ratio * 2.8;
        const rightSize = 5.6 + ratio * 2.8;
        lpack.style.width = `${leftSize.toFixed(2)}cqw`;
        lpack.style.height = `${leftSize.toFixed(2)}cqw`;
        rpack.style.width = `${rightSize.toFixed(2)}cqw`;
        rpack.style.height = `${rightSize.toFixed(2)}cqw`;
      }
    };
  }

  // 14. CURTAIN (垂帘 / Curtain - Vertical Calligraphy Columns)
  function mountCurtain(stage) {
    stage.innerHTML = `
      <div class="furinaplayer-bg-cover-blur"></div>
      <div class="furinaplayer-bg-vignette"></div>
      <div class="furinaplayer-mini-header">
        <h3 class="furinaplayer-mini-header__title" data-furinaplayer-title>${escapeHtml(ctx.track?.title || '等待播放歌曲')}</h3>
        <p class="furinaplayer-mini-header__sub" data-furinaplayer-sub>${escapeHtml(ctx.track?.artist || 'FurinaPlayer')}</p>
      </div>
      <div class="furinaplayer-curtain-stage" data-curtain-stage></div>`;
    const bg = stage.querySelector('.furinaplayer-bg-cover-blur');
    bg.style.backgroundImage = `url("${getCoverSrc()}")`;
    const cStage = stage.querySelector('[data-curtain-stage]');
    let cols = [];

    function buildCols() {
      cStage.innerHTML = '';
      cols = [];
      const lines = ctx.timedLines;
      if (!lines.length) {
        const n = getNoticeText();
        cStage.innerHTML = `<div class="furinaplayer-empty-notice"><p>${escapeHtml(n.title)}</p><small>${escapeHtml(n.sub)}</small></div>`;
        return;
      }
      lines.forEach((line, i) => {
        const col = document.createElement('div');
        col.className = 'furinaplayer-curtain-col';
        col.innerHTML = `<div class="furinaplayer-curtain-col__main">${escapeHtml(line.text)}</div>` +
          (line.translation ? `<div class="furinaplayer-curtain-col__trans">${escapeHtml(line.translation)}</div>` : '');
        col.addEventListener('click', (e) => {
          e.stopPropagation();
          ctx.callbacks.onSeek(line.startMs / 1000);
        });
        cStage.appendChild(col);
        cols.push(col);
      });
    }

    function updateCols(idx) {
      const a = idx >= 0 ? idx : 0;
      cols.forEach((col, i) => {
        const d = i - a;
        if (d === 0) col.dataset.pos = '0';
        else if (d === -1) col.dataset.pos = 'p1';
        else if (d === -2) col.dataset.pos = 'p2';
        else if (d === -3) col.dataset.pos = 'p3';
        else if (d === 1) col.dataset.pos = 'n1';
        else if (d === 2) col.dataset.pos = 'n2';
        else if (d === 3) col.dataset.pos = 'n3';
        else col.dataset.pos = 'hidden';
      });
    }

    buildCols();
    updateCols(ctx.activeIndex);
    return {
      updateTrack() {
        bg.style.backgroundImage = `url("${getCoverSrc()}")`;
        stage.querySelector('[data-furinaplayer-title]').textContent = ctx.track?.title || '等待播放歌曲';
        stage.querySelector('[data-furinaplayer-sub]').textContent = ctx.track?.artist || 'FurinaPlayer';
      },
      updateLyrics() { buildCols(); updateCols(ctx.activeIndex); },
      onTick(ms, idx, changed, force) {
        if (changed || force) updateCols(idx);
      }
    };
  }

  // 15. DISC (唱盘 / Disc)
  function mountDisc(stage) {
    const cover = getCoverSrc();
    stage.innerHTML = `
      <div class="furinaplayer-bg-cover-blur"></div>
      <div class="furinaplayer-bg-vignette"></div>
      <div class="furinaplayer-mini-header">
        <h3 class="furinaplayer-mini-header__title" data-furinaplayer-title>${escapeHtml(ctx.track?.title || '等待播放歌曲')}</h3>
        <p class="furinaplayer-mini-header__sub" data-furinaplayer-sub>${escapeHtml(ctx.track?.artist || 'FurinaPlayer')}</p>
      </div>
      <div class="furinaplayer-disc-layout">
        <div class="furinaplayer-disc-unit" title="点击切换播放/暂停">
          <div class="furinaplayer-disc-halo"></div>
          <div class="furinaplayer-disc-spin">
            <img src="${escapeHtml(cover)}" alt="">
            <div class="furinaplayer-disc-grooves"></div>
          </div>
          <div class="furinaplayer-disc-sheen"></div>
          <div class="furinaplayer-disc-hub"></div>
        </div>
        <div class="furinaplayer-scroll furinaplayer-disc-scroll" data-furinaplayer-scroll></div>
        <div class="furinaplayer-disc-rail">
          <button type="button" class="furinaplayer-disc-playbtn" data-disc-play title="播放 / 暂停">▶</button>
          <div class="furinaplayer-disc-track" data-disc-track>
            <div class="furinaplayer-disc-fill" data-disc-fill></div>
          </div>
        </div>
      </div>`;
    const bg = stage.querySelector('.furinaplayer-bg-cover-blur');
    bg.style.backgroundImage = `url("${cover}")`;
    bindCoverPlayClick(stage.querySelector('.furinaplayer-disc-unit'));
    const playBtn = stage.querySelector('[data-disc-play]');
    bindCoverPlayClick(playBtn);
    stage.querySelector('[data-disc-track]').addEventListener('click', (e) => {
      e.stopPropagation();
      const rect = e.currentTarget.getBoundingClientRect();
      const ratio = clamp((e.clientX - rect.left) / Math.max(1, rect.width), 0, 1);
      if (ctx.playback.durationSec > 0) ctx.callbacks.onSeek(ratio * ctx.playback.durationSec);
    });
    const scrollEl = stage.querySelector('[data-furinaplayer-scroll]');
    const fillEl = stage.querySelector('[data-disc-fill]');
    ctx.dom.items = buildScrollList(scrollEl, { wordSweep: false, padTop: '10cqh', padBot: '18cqh' });
    return {
      updateTrack() {
        const c = getCoverSrc();
        bg.style.backgroundImage = `url("${c}")`;
        stage.querySelector('.furinaplayer-disc-spin img').src = c;
        stage.querySelector('[data-furinaplayer-title]').textContent = ctx.track?.title || '等待播放歌曲';
        stage.querySelector('[data-furinaplayer-sub]').textContent = ctx.track?.artist || 'FurinaPlayer';
      },
      updateLyrics() {
        ctx.dom.items = buildScrollList(scrollEl, { wordSweep: false, padTop: '10cqh', padBot: '18cqh' });
        syncScrollItems(scrollEl, ctx.dom.items, ctx.activeIndex, getEffectiveMs(), 0.45, true);
      },
      onTick(ms, idx, changed, force) {
        if (changed || force) syncScrollItems(scrollEl, ctx.dom.items, idx, ms, 0.45, force);
        playBtn.textContent = ctx.playback.isPlaying ? '❚❚' : '▶';
        const pct = ctx.playback.durationSec > 0 ? clamp(ms / (ctx.playback.durationSec * 1000), 0, 1) * 100 : 0;
        fillEl.style.width = `${pct.toFixed(1)}%`;
      }
    };
  }

  // 16. CINEMA (影幕 / Cinema - Widescreen Film Stage + Mirrored Spectrum)
  function mountCinema(stage) {
    const cover = getCoverSrc();
    const barsHtml = Array.from({ length: 24 }, () => '<div class="furinaplayer-cinema-bar"></div>').join('');
    stage.innerHTML = `
      <div class="furinaplayer-bg-cover-blur"></div>
      <div class="furinaplayer-cinema-grade"></div>
      <div class="furinaplayer-cinema-grid">
        <div class="furinaplayer-cinema-left">
          <div class="furinaplayer-cinema-cover" title="点击切换播放/暂停">
            <img src="${escapeHtml(cover)}" alt="">
          </div>
          <div class="furinaplayer-cinema-title">
            <div class="furinaplayer-cinema-eyebrow" data-cin-artist>${escapeHtml(ctx.track?.artist || 'FurinaPlayer')}</div>
            <h2 class="furinaplayer-cinema-name" data-cin-title>${escapeHtml(ctx.track?.title || '等待播放歌曲')}</h2>
            <div class="furinaplayer-cinema-rule"></div>
          </div>
          <div class="furinaplayer-cinema-spec" data-cin-spec>${barsHtml}</div>
        </div>
        <div class="furinaplayer-scroll" data-furinaplayer-scroll></div>
      </div>`;
    const bg = stage.querySelector('.furinaplayer-bg-cover-blur');
    bg.style.backgroundImage = `url("${cover}")`;
    bindCoverPlayClick(stage.querySelector('.furinaplayer-cinema-cover'));
    const bars = Array.from(stage.querySelectorAll('.furinaplayer-cinema-bar'));
    const scrollEl = stage.querySelector('[data-furinaplayer-scroll]');
    ctx.dom.items = buildScrollList(scrollEl, { wordSweep: true });
    return {
      updateTrack() {
        const c = getCoverSrc();
        bg.style.backgroundImage = `url("${c}")`;
        stage.querySelector('.furinaplayer-cinema-cover img').src = c;
        stage.querySelector('[data-cin-artist]').textContent = ctx.track?.artist || 'FurinaPlayer';
        stage.querySelector('[data-cin-title]').textContent = ctx.track?.title || '等待播放歌曲';
      },
      updateLyrics() {
        ctx.dom.items = buildScrollList(scrollEl, { wordSweep: true });
        syncScrollItems(scrollEl, ctx.dom.items, ctx.activeIndex, getEffectiveMs(), 0.48, true);
      },
      onTick(ms, idx, changed, force) {
        if (changed || force) syncScrollItems(scrollEl, ctx.dom.items, idx, ms, 0.48, force);
        else if (idx >= 0 && ctx.dom.items[idx]?.spans) {
          updateWordSpansProgress(ctx.dom.items[idx].spans, ms, true, false);
        }
        for (let i = 0; i < bars.length; i++) {
          const val = clamp(ctx.audio.bands[i] || 0.08, 0.06, 1);
          bars[i].style.height = `${Math.round(val * 100)}%`;
        }
      }
    };
  }

  // 17. KINETIC CHARS (跃动 / Kinetic Type - Swiss Editorial Rail + Rising Characters)
  function mountKineticChars(stage) {
    stage.innerHTML = `
      <div class="furinaplayer-bg-cover-blur"></div>
      <div class="furinaplayer-bg-vignette"></div>
      <div class="furinaplayer-mini-header">
        <h3 class="furinaplayer-mini-header__title" data-furinaplayer-title>${escapeHtml(ctx.track?.title || '等待播放歌曲')}</h3>
        <p class="furinaplayer-mini-header__sub" data-furinaplayer-sub>${escapeHtml(ctx.track?.artist || 'FurinaPlayer')}</p>
      </div>
      <div class="furinaplayer-kc-stage">
        <div class="furinaplayer-kc-rail"></div>
        <div class="furinaplayer-kc-row furinaplayer-kc-row--prev" data-kc-prev-row>
          <span class="furinaplayer-kc-tag">PREV</span>
          <span class="furinaplayer-kc-ghost" data-kc-prev></span>
        </div>
        <div class="furinaplayer-kc-row" data-kc-cur-row>
          <span class="furinaplayer-kc-tag" data-kc-idx>01</span>
          <div>
            <div class="furinaplayer-kc-active-line" data-kc-main></div>
            <div class="furinaplayer-kc-trans" data-kc-trans></div>
          </div>
        </div>
        <div class="furinaplayer-kc-row furinaplayer-kc-row--next" data-kc-next-row>
          <span class="furinaplayer-kc-tag">NEXT</span>
          <span class="furinaplayer-kc-ghost" data-kc-next></span>
        </div>
      </div>`;
    const bg = stage.querySelector('.furinaplayer-bg-cover-blur');
    bg.style.backgroundImage = `url("${getCoverSrc()}")`;
    function renderLine(idx) {
      const lines = ctx.timedLines;
      const pEl = stage.querySelector('[data-kc-prev]');
      const nEl = stage.querySelector('[data-kc-next]');
      const mEl = stage.querySelector('[data-kc-main]');
      const tEl = stage.querySelector('[data-kc-trans]');
      const iEl = stage.querySelector('[data-kc-idx]');
      if (!lines.length) {
        const n = getNoticeText();
        pEl.textContent = ''; nEl.textContent = ''; iEl.textContent = '--';
        mEl.textContent = n.title; tEl.textContent = n.sub;
        return;
      }
      const i = idx >= 0 ? idx : 0;
      const cur = lines[i];
      iEl.textContent = String(i + 1).padStart(2, '0');
      pEl.textContent = lines[i - 1]?.text || '';
      nEl.textContent = lines[i + 1]?.text || '';
      mEl.innerHTML = '';
      segmentText(cur.text).forEach((tk, k) => {
        const sp = document.createElement('span');
        sp.className = 'furinaplayer-kc-char';
        sp.style.setProperty('--ci', String(k));
        sp.textContent = tk;
        mEl.appendChild(sp);
      });
      tEl.textContent = cur.translation || '';
    }
    stage.querySelector('[data-kc-prev-row]').addEventListener('click', (e) => {
      e.stopPropagation();
      const target = ctx.timedLines[Math.max(0, ctx.activeIndex - 1)];
      if (target) ctx.callbacks.onSeek(target.startMs / 1000);
    });
    stage.querySelector('[data-kc-next-row]').addEventListener('click', (e) => {
      e.stopPropagation();
      const target = ctx.timedLines[Math.min(ctx.timedLines.length - 1, ctx.activeIndex + 1)];
      if (target) ctx.callbacks.onSeek(target.startMs / 1000);
    });
    renderLine(ctx.activeIndex);
    return {
      updateTrack() {
        bg.style.backgroundImage = `url("${getCoverSrc()}")`;
        stage.querySelector('[data-furinaplayer-title]').textContent = ctx.track?.title || '等待播放歌曲';
        stage.querySelector('[data-furinaplayer-sub]').textContent = ctx.track?.artist || 'FurinaPlayer';
      },
      updateLyrics() { renderLine(ctx.activeIndex); },
      onTick(ms, idx, changed, force) {
        if (changed || force) renderLine(idx);
      }
    };
  }

  // 18 & 19. HALO ORBIT & HALO WHEEL (Celestial Astrolabe Arc & Radial Clockwork Wheel)
  function buildAstrolabeSvg() {
    let ticks = '';
    for (let deg = 0; deg < 360; deg += 15) {
      const r1 = deg % 45 === 0 ? 92 : 95;
      const a = (deg * Math.PI) / 180;
      ticks += `<line x1="${(Math.cos(a) * r1).toFixed(1)}" y1="${(Math.sin(a) * r1).toFixed(1)}" x2="${(Math.cos(a) * 100).toFixed(1)}" y2="${(Math.sin(a) * 100).toFixed(1)}" stroke="rgba(255,255,255,0.38)" stroke-width="${deg % 45 === 0 ? '1.3' : '0.7'}"/>`;
    }
    let dust = '';
    for (let n = 0; n < 36; n++) {
      const a = n * 2.39996;
      const rad = 52 + (n % 5) * 9;
      dust += `<circle cx="${(Math.cos(a) * rad).toFixed(1)}" cy="${(Math.sin(a) * rad).toFixed(1)}" r="${n % 4 === 0 ? '1.2' : '0.7'}" fill="rgba(255,255,255,${n % 3 === 0 ? '0.65' : '0.32'})"/>`;
    }
    return `
      <svg class="furinaplayer-halo-moon-svg" viewBox="-105 -105 210 210" aria-hidden="true">
        <circle cx="0" cy="0" r="88" fill="none" stroke="rgba(255,255,255,0.12)" stroke-width="0.8"/>
        <circle cx="0" cy="0" r="74" fill="none" stroke="rgba(162,212,255,0.22)" stroke-width="0.9" stroke-dasharray="3 5"/>
        <g class="furinaplayer-halo-dial">${ticks}${dust}</g>
        <path d="M 0 -92 A 92 92 0 1 1 -68 62" fill="none" stroke="rgba(110,168,255,0.65)" stroke-width="1.6" stroke-linecap="round"/>
      </svg>`;
  }

  function mountHalo(stage, styleId) {
    const cover = getCoverSrc();
    stage.innerHTML = `
      <div class="furinaplayer-bg-cover-blur"></div>
      <div class="furinaplayer-bg-vignette"></div>
      <div class="furinaplayer-mini-header">
        <h3 class="furinaplayer-mini-header__title" data-furinaplayer-title>${escapeHtml(ctx.track?.title || '等待播放歌曲')}</h3>
        <p class="furinaplayer-mini-header__sub" data-furinaplayer-sub>${escapeHtml(ctx.track?.artist || 'FurinaPlayer')}</p>
      </div>
      <div class="furinaplayer-halo-stage">
        <div class="furinaplayer-halo-moon">
          ${buildAstrolabeSvg()}
          <div class="furinaplayer-halo-cover" title="点击切换播放/暂停">
            <img src="${escapeHtml(cover)}" alt="">
          </div>
        </div>
        ${styleId === 'haloOrbit' ? '<div class="furinaplayer-halo-orbit-layer" data-halo-orbit></div>' : '<div class="furinaplayer-halo-wheel-lines" data-halo-wheel></div>'}
      </div>`;
    const bg = stage.querySelector('.furinaplayer-bg-cover-blur');
    bg.style.backgroundImage = `url("${cover}")`;
    bindCoverPlayClick(stage.querySelector('.furinaplayer-halo-cover'));

    if (styleId === 'haloOrbit') {
      const orbitEl = stage.querySelector('[data-halo-orbit]');
      let glyphEntries = [];
      function renderOrbit(idx) {
        orbitEl.innerHTML = '';
        glyphEntries = [];
        const lines = ctx.timedLines;
        if (!lines.length) return;
        const i = idx >= 0 ? idx : 0;
        const cur = lines[i];
        const next = lines[i + 1];
        const minDim = Math.min(stage.clientWidth || 1280, stage.clientHeight || 720);
        const radius = minDim * 0.36;

        function placeArc(line, rad, isNext) {
          if (!line || !line.text) return;
          const chars = Array.from(line.text).slice(0, 44);
          const stepDeg = Math.min(8.2, 168 / Math.max(8, chars.length));
          const startDeg = -90 - ((chars.length - 1) * stepDeg) / 2;
          const words = line.words || [];
          chars.forEach((ch, ci) => {
            const deg = startDeg + ci * stepDeg;
            const a = (deg * Math.PI) / 180;
            const gx = Math.cos(a) * rad;
            const gy = Math.sin(a) * rad;
            const sp = document.createElement('span');
            sp.className = isNext ? 'furinaplayer-halo-arc-glyph furinaplayer-halo-arc-glyph--next' : 'furinaplayer-halo-arc-glyph';
            sp.textContent = ch;
            sp.style.transform = `translate(${gx.toFixed(1)}px, ${gy.toFixed(1)}px) rotate(${(deg + 90).toFixed(1)}deg) translate(-50%, -50%)`;
            if (!isNext && words.length) {
              const ratio = ci / Math.max(1, chars.length);
              const litAt = cur.startMs + (cur.endMs - cur.startMs) * ratio;
              glyphEntries.push({ el: sp, litAt });
            }
            orbitEl.appendChild(sp);
          });
        }
        placeArc(cur, radius, false);
        if (next) placeArc(next, radius * 1.18, true);
      }
      renderOrbit(ctx.activeIndex);
      return {
        updateTrack() {
          const c = getCoverSrc();
          bg.style.backgroundImage = `url("${c}")`;
          stage.querySelector('.furinaplayer-halo-cover img').src = c;
          stage.querySelector('[data-furinaplayer-title]').textContent = ctx.track?.title || '等待播放歌曲';
          stage.querySelector('[data-furinaplayer-sub]').textContent = ctx.track?.artist || 'FurinaPlayer';
        },
        updateLyrics() { renderOrbit(ctx.activeIndex); },
        onTick(ms, idx, changed, force) {
          if (changed || force) renderOrbit(idx);
          for (let k = 0; k < glyphEntries.length; k++) {
            const g = glyphEntries[k];
            if (ms >= g.litAt) g.el.setAttribute('data-lit', 'true');
            else g.el.removeAttribute('data-lit');
          }
        }
      };
    }

    // haloWheel
    const wheelEl = stage.querySelector('[data-halo-wheel]');
    let spokes = [];
    function buildWheel() {
      wheelEl.innerHTML = '';
      spokes = [];
      ctx.timedLines.forEach((line, i) => {
        const sp = document.createElement('div');
        sp.className = 'furinaplayer-halo-spoke';
        sp.textContent = line.text;
        sp.addEventListener('click', (e) => {
          e.stopPropagation();
          ctx.callbacks.onSeek(line.startMs / 1000);
        });
        wheelEl.appendChild(sp);
        spokes.push(sp);
      });
    }
    function syncWheel(idx) {
      const a = idx >= 0 ? idx : 0;
      spokes.forEach((sp, i) => {
        const d = i - a;
        const abs = Math.abs(d);
        sp.dataset.active = d === 0 ? 'true' : 'false';
        if (abs > 4) {
          sp.style.opacity = '0';
          sp.style.pointerEvents = 'none';
        } else {
          sp.style.pointerEvents = 'auto';
          sp.style.setProperty('--deg', `${(d * 13).toFixed(1)}deg`);
          sp.style.opacity = d === 0 ? '1' : String(Math.max(0.16, 0.78 - abs * 0.16));
        }
      });
    }
    buildWheel();
    syncWheel(ctx.activeIndex);
    return {
      updateTrack() {
        const c = getCoverSrc();
        bg.style.backgroundImage = `url("${c}")`;
        stage.querySelector('.furinaplayer-halo-cover img').src = c;
        stage.querySelector('[data-furinaplayer-title]').textContent = ctx.track?.title || '等待播放歌曲';
        stage.querySelector('[data-furinaplayer-sub]').textContent = ctx.track?.artist || 'FurinaPlayer';
      },
      updateLyrics() { buildWheel(); syncWheel(ctx.activeIndex); },
      onTick(ms, idx, changed, force) {
        if (changed || force) syncWheel(idx);
      }
    };
  }

  // 20, 21, 22. PV STARS / PV SCATTER / PV SCROLL
  function mountPv(stage, styleId) {
    stage.innerHTML = `
      <div class="furinaplayer-bg-cover-blur" style="opacity:0.22;filter:blur(4cqw)"></div>
      <div class="furinaplayer-mini-header">
        <h3 class="furinaplayer-mini-header__title" data-furinaplayer-title>${escapeHtml(ctx.track?.title || '等待播放歌曲')}</h3>
        <p class="furinaplayer-mini-header__sub" data-furinaplayer-sub>${escapeHtml(ctx.track?.artist || 'FurinaPlayer')}</p>
      </div>
      <div class="furinaplayer-pv-cam" data-pv-cam></div>
      <div class="furinaplayer-pv-translation" data-pv-tr></div>`;
    const cam = stage.querySelector('[data-pv-cam]');
    const trEl = stage.querySelector('[data-pv-tr]');

    function renderPv(idx) {
      cam.innerHTML = '';
      const lines = ctx.timedLines;
      if (!lines.length) {
        const n = getNoticeText();
        cam.innerHTML = `<div class="furinaplayer-empty-notice"><p>${escapeHtml(n.title)}</p></div>`;
        trEl.textContent = n.sub;
        return;
      }
      const i = idx >= 0 ? idx : 0;
      const cur = lines[i];
      trEl.textContent = cur.translation || '';

      if (styleId === 'pvScroll') {
        const wrap = document.createElement('div');
        wrap.className = 'furinaplayer-pv-scroll-wrap';
        const prev = lines[i - 1]?.text || '';
        const next = lines[i + 1]?.text || '';
        wrap.innerHTML =
          `<div style="opacity:0.35;font-size:calc(var(--furinaplayer-u)*2.2)">${escapeHtml(prev)}</div>` +
          `<div class="furinaplayer-pv-scroll-line">${escapeHtml(cur.text)}</div>` +
          `<div style="opacity:0.42;font-size:calc(var(--furinaplayer-u)*2.2)">${escapeHtml(next)}</div>`;
        cam.appendChild(wrap);
        return;
      }

      const rand = seededRand((i + 1) * 7919 + 13);
      const tokens = segmentText(cur.text).slice(0, 24);
      const pts = [];
      const tokenWidth = (tk) => {
        let w = 0;
        for (const ch of tk) w += /[\x20-\x7e]/.test(ch) ? 0.58 : 1.05;
        return Math.max(0.7, w);
      };
      if (styleId === 'pvStars') {
        const widths = tokens.map(tokenWidth);
        const totalW = widths.reduce((a, b) => a + b + 0.5, 0) || 1;
        let curW = 0;
        tokens.forEach((tk, k) => {
          const frac = (curW + widths[k] * 0.5) / totalW;
          curW += widths[k] + 0.5;
          const x = 12 + frac * 76;
          const y = 46 + Math.sin(k * 1.15 + i) * 14 + (rand() - 0.5) * 6;
          pts.push({ tk, x, y, size: k === Math.floor(tokens.length / 2) ? 4.2 : 2.8 + rand() * 1.1, key: k === Math.floor(tokens.length / 2), rot: 0 });
        });
        const svg = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
        svg.setAttribute('class', 'furinaplayer-pv-sky');
        svg.setAttribute('viewBox', '0 0 100 100');
        svg.setAttribute('preserveAspectRatio', 'none');
        for (let k = 1; k < pts.length; k++) {
          const ln = document.createElementNS('http://www.w3.org/2000/svg', 'line');
          ln.setAttribute('x1', pts[k - 1].x.toFixed(2));
          ln.setAttribute('y1', pts[k - 1].y.toFixed(2));
          ln.setAttribute('x2', pts[k].x.toFixed(2));
          ln.setAttribute('y2', pts[k].y.toFixed(2));
          ln.setAttribute('stroke', 'rgba(237, 229, 210, 0.34)');
          ln.setAttribute('stroke-width', '0.18');
          svg.appendChild(ln);
        }
        cam.appendChild(svg);
      } else {
        // pvScatter: width-aware multi-row placement so words never overlap
        const styled = tokens.map((tk) => {
          const isKey = rand() > 0.68 || tk.trim().length > 4;
          const size = isKey ? 4.4 : 3.0 + rand() * 0.8;
          const wCqw = tokenWidth(tk) * size * 0.92 + 2.2;
          return { tk, isKey, size, wCqw, rot: (rand() - 0.5) * 14 };
        });
        const rows = [];
        let curRow = [], curSum = 0;
        const maxRowW = 74;
        for (const item of styled) {
          if (curRow.length > 0 && curSum + item.wCqw > maxRowW) {
            rows.push({ items: curRow, w: curSum });
            curRow = []; curSum = 0;
          }
          curRow.push(item);
          curSum += item.wCqw;
        }
        if (curRow.length) rows.push({ items: curRow, w: curSum });
        rows.forEach((row, ri) => {
          let cursorX = 50 - row.w / 2;
          const baseY = 46 + (ri - (rows.length - 1) / 2) * 18;
          row.items.forEach((it) => {
            const x = cursorX + it.wCqw / 2;
            const y = baseY + (rand() - 0.5) * 4.5;
            cursorX += it.wCqw;
            pts.push({ tk: it.tk, x: clamp(x, 10, 90), y: clamp(y, 18, 78), size: it.size, key: it.isKey, rot: it.rot });
          });
        });
      }

      pts.forEach((pt, k) => {
        if (pt.key || (styleId === 'pvStars' && k % 3 === 0)) {
          const ring = document.createElement('div');
          ring.className = 'furinaplayer-pv-ring';
          ring.style.left = `${pt.x}%`;
          ring.style.top = `${pt.y}%`;
          ring.style.width = `${(pt.size * 1.6).toFixed(2)}cqw`;
          ring.style.height = `${(pt.size * 1.6).toFixed(2)}cqw`;
          cam.appendChild(ring);
        }
        const node = document.createElement('div');
        node.className = `furinaplayer-pv-node${pt.key ? ' furinaplayer-pv-node--key' : ''}`;
        node.style.left = `${pt.x}%`;
        node.style.top = `${pt.y}%`;
        node.style.fontSize = `calc(var(--furinaplayer-u) * ${pt.size.toFixed(2)})`;
        node.style.setProperty('--rot', `${pt.rot.toFixed(1)}deg`);
        node.style.setProperty('--pi', String(k));
        node.textContent = pt.tk;
        cam.appendChild(node);
      });
    }

    renderPv(ctx.activeIndex);
    return {
      updateTrack() {
        stage.querySelector('[data-furinaplayer-title]').textContent = ctx.track?.title || '等待播放歌曲';
        stage.querySelector('[data-furinaplayer-sub]').textContent = ctx.track?.artist || 'FurinaPlayer';
      },
      updateLyrics() { renderPv(ctx.activeIndex); },
      onTick(ms, idx, changed, force, now) {
        if (changed || force) renderPv(idx);
        if (ctx.playback.isPlaying) {
          const deg = Math.sin(now * 0.00035) * 1.4;
          cam.style.transform = `rotate(${deg.toFixed(2)}deg)`;
        }
      }
    };
  }

  // 23. MIST (雾窗 / Misted Glass Canvas2D Condensation + Droplets)
  function mountMist(stage) {
    stage.innerHTML = `
      <div class="furinaplayer-bg-cover-blur" style="filter:blur(2.8cqw) brightness(0.55) saturate(1.25)"></div>
      <canvas class="furinaplayer-canvas-layer" data-mist-canvas></canvas>
      <div class="furinaplayer-mini-header">
        <h3 class="furinaplayer-mini-header__title" data-furinaplayer-title>${escapeHtml(ctx.track?.title || '等待播放歌曲')}</h3>
        <p class="furinaplayer-mini-header__sub" data-furinaplayer-sub>${escapeHtml(ctx.track?.artist || 'FurinaPlayer')}</p>
      </div>
      <div class="furinaplayer-mist-text-layer" data-mist-layer></div>`;
    const bg = stage.querySelector('.furinaplayer-bg-cover-blur');
    bg.style.backgroundImage = `url("${getCoverSrc()}")`;
    const canvas = stage.querySelector('[data-mist-canvas]');
    const g = canvas.getContext('2d');
    const layer = stage.querySelector('[data-mist-layer]');
    const rand = seededRand(404);
    const drops = Array.from({ length: 34 }, () => ({
      x: rand(), y: rand(), r: 2 + rand() * 4.5, vy: 0.008 + rand() * 0.022
    }));
    let activeWords = [];

    function renderLines(idx) {
      layer.innerHTML = '';
      activeWords = [];
      const lines = ctx.timedLines;
      if (!lines.length) {
        const n = getNoticeText();
        layer.innerHTML = `<div class="furinaplayer-empty-notice"><p>${escapeHtml(n.title)}</p><small>${escapeHtml(n.sub)}</small></div>`;
        return;
      }
      const i = idx >= 0 ? idx : 0;
      const pair = [lines[i], lines[i + 1]].filter(Boolean);
      pair.forEach((ln, slot) => {
        const row = document.createElement('div');
        row.className = `furinaplayer-mist-line ${slot % 2 ? 'furinaplayer-mist-line--alt' : 'furinaplayer-mist-line--main'}`;
        if (slot === 0) {
          ln.words.forEach((w) => {
            const sp = document.createElement('span');
            sp.className = 'furinaplayer-mist-word';
            sp.textContent = w.text;
            row.appendChild(sp);
            activeWords.push({ el: sp, startMs: w.startMs });
          });
        } else {
          const sp = document.createElement('span');
          sp.className = 'furinaplayer-mist-word';
          sp.textContent = ln.text;
          row.appendChild(sp);
        }
        if (ln.translation) {
          const tr = document.createElement('div');
          tr.className = 'furinaplayer-mist-trans';
          tr.textContent = ln.translation;
          row.appendChild(tr);
        }
        row.addEventListener('click', (e) => {
          e.stopPropagation();
          ctx.callbacks.onSeek(ln.startMs / 1000);
        });
        layer.appendChild(row);
      });
    }
    renderLines(ctx.activeIndex);
    let lastNow = performance.now();

    return {
      updateTrack() {
        bg.style.backgroundImage = `url("${getCoverSrc()}")`;
        stage.querySelector('[data-furinaplayer-title]').textContent = ctx.track?.title || '等待播放歌曲';
        stage.querySelector('[data-furinaplayer-sub]').textContent = ctx.track?.artist || 'FurinaPlayer';
      },
      updateLyrics() { renderLines(ctx.activeIndex); },
      onTick(ms, idx, changed, force, now) {
        if (changed || force) renderLines(idx);
        activeWords.forEach((w) => {
          if (ms >= w.startMs - 80) w.el.setAttribute('data-clear', 'true');
          else w.el.removeAttribute('data-clear');
        });
        const dt = Math.min(0.05, Math.max(0.001, (now - lastNow) * 0.001));
        lastNow = now;
        const W = canvas.width = stage.clientWidth || 1280;
        const H = canvas.height = stage.clientHeight || 720;
        g.clearRect(0, 0, W, H);
        // Frosted mist veil
        g.fillStyle = 'rgba(205, 224, 242, 0.24)';
        g.fillRect(0, 0, W, H);
        const vig = g.createRadialGradient(W * 0.5, H * 0.48, W * 0.1, W * 0.5, H * 0.5, W * 0.65);
        vig.addColorStop(0, 'rgba(255,255,255,0.03)');
        vig.addColorStop(1, 'rgba(180,205,230,0.34)');
        g.fillStyle = vig;
        g.fillRect(0, 0, W, H);

        const move = ctx.playback.isPlaying ? 1 : 0.15;
        drops.forEach((d) => {
          d.y = (d.y + d.vy * dt * move) % 1.04;
          const x = d.x * W;
          const y = d.y * H;
          g.beginPath();
          g.moveTo(x, y - d.r * 5);
          g.lineTo(x, y);
          g.strokeStyle = 'rgba(230, 244, 255, 0.24)';
          g.lineWidth = Math.max(1, d.r * 0.55);
          g.stroke();
          g.beginPath();
          g.arc(x, y, d.r, 0, Math.PI * 2);
          g.fillStyle = 'rgba(255, 255, 255, 0.42)';
          g.fill();
        });
      }
    };
  }

  // 24. VISUAL NOVEL (视觉小说 / Visual Novel Dialogue + Portrait + Sakura Canvas + Controls)
  function mountVisualNovel(stage) {
    const cover = getCoverSrc();
    stage.innerHTML = `
      <div class="furinaplayer-bg-cover-blur" style="filter:blur(1.4cqw) brightness(0.48) saturate(1.15)"></div>
      <canvas class="furinaplayer-canvas-layer" data-vn-canvas></canvas>
      <div class="furinaplayer-vn-portrait" title="点击切换播放/暂停">
        <img src="${escapeHtml(cover)}" alt="">
      </div>
      <div class="furinaplayer-vn-dialogue">
        <div class="furinaplayer-vn-speaker-row">
          <div class="furinaplayer-vn-speaker">
            <svg viewBox="0 0 24 24" fill="currentColor" width="14" height="14">
              <circle cx="12" cy="12" r="9" opacity="0.28"/><circle cx="12" cy="12" r="4"/>
            </svg>
            <span data-vn-speaker>${escapeHtml(ctx.track?.artist || 'FurinaPlayer')}</span>
          </div>
        </div>
        <div class="furinaplayer-vn-bubble">
          <div class="furinaplayer-vn-line" data-vn-line></div>
          <div class="furinaplayer-vn-trans" data-vn-trans></div>
        </div>
      </div>
      <div class="furinaplayer-vn-footer">
        <div class="furinaplayer-vn-commands">
          <button type="button" class="furinaplayer-vn-btn" data-vn-prev>上一句</button>
          <button type="button" class="furinaplayer-vn-btn" data-vn-play>播放 / 暂停</button>
          <button type="button" class="furinaplayer-vn-btn" data-vn-next>下一句</button>
        </div>
        <div class="furinaplayer-vn-timeline"><div class="furinaplayer-vn-timeline-fill" data-vn-fill></div></div>
      </div>`;
    const bg = stage.querySelector('.furinaplayer-bg-cover-blur');
    bg.style.backgroundImage = `url("${cover}")`;
    bindCoverPlayClick(stage.querySelector('.furinaplayer-vn-portrait'));
    bindCoverPlayClick(stage.querySelector('[data-vn-play]'));
    stage.querySelector('[data-vn-prev]').addEventListener('click', (e) => {
      e.stopPropagation();
      const t = ctx.timedLines[Math.max(0, ctx.activeIndex - 1)];
      if (t) ctx.callbacks.onSeek(t.startMs / 1000);
    });
    stage.querySelector('[data-vn-next]').addEventListener('click', (e) => {
      e.stopPropagation();
      const t = ctx.timedLines[Math.min(ctx.timedLines.length - 1, ctx.activeIndex + 1)];
      if (t) ctx.callbacks.onSeek(t.startMs / 1000);
    });

    const canvas = stage.querySelector('[data-vn-canvas]');
    const g = canvas.getContext('2d');
    const rand = seededRand(9902);
    const specks = Array.from({ length: 24 }, () => ({ x: rand(), y: rand(), r: 3 + rand() * 5, vx: 0.015 + rand() * 0.02, vy: 0.025 + rand() * 0.03 }));
    let wordSpans = [];

    function renderLine(idx) {
      const lineEl = stage.querySelector('[data-vn-line]');
      const trEl = stage.querySelector('[data-vn-trans]');
      const lines = ctx.timedLines;
      if (!lines.length) {
        const n = getNoticeText();
        lineEl.textContent = n.title;
        trEl.textContent = n.sub;
        wordSpans = [];
        return;
      }
      const cur = lines[idx >= 0 ? idx : 0];
      wordSpans = createWordSpans(lineEl, cur, true);
      trEl.textContent = cur.translation || '';
    }
    renderLine(ctx.activeIndex);
    let lastNow = performance.now();

    return {
      updateTrack() {
        const c = getCoverSrc();
        bg.style.backgroundImage = `url("${c}")`;
        stage.querySelector('.furinaplayer-vn-portrait img').src = c;
        stage.querySelector('[data-vn-speaker]').textContent = `${ctx.track?.artist || 'FurinaPlayer'} · ${ctx.track?.title || ''}`;
      },
      updateLyrics() { renderLine(ctx.activeIndex); },
      onTick(ms, idx, changed, force, now) {
        if (changed || force) renderLine(idx);
        updateWordSpansProgress(wordSpans, ms, idx >= 0, false);
        const pct = ctx.playback.durationSec > 0 ? clamp(ms / (ctx.playback.durationSec * 1000), 0, 1) * 100 : 0;
        stage.querySelector('[data-vn-fill]').style.width = `${pct.toFixed(1)}%`;

        const dt = Math.min(0.05, Math.max(0.001, (now - lastNow) * 0.001));
        lastNow = now;
        const W = canvas.width = stage.clientWidth || 1280;
        const H = canvas.height = stage.clientHeight || 720;
        g.clearRect(0, 0, W, H);
        const spd = ctx.playback.isPlaying ? 1 : 0.2;
        specks.forEach((s) => {
          s.x = (s.x + s.vx * dt * spd) % 1.02;
          s.y = (s.y + s.vy * dt * spd) % 1.02;
          g.save();
          g.translate(s.x * W, s.y * H);
          g.rotate(now * 0.001 + s.r);
          g.fillStyle = 'rgba(255, 200, 224, 0.52)';
          g.beginPath();
          g.ellipse(0, 0, s.r, s.r * 0.55, 0, 0, Math.PI * 2);
          g.fill();
          g.restore();
        });
      }
    };
  }

  // ========================================================================
  // 25. WORKSHOP IFRAME STAGES (CatBot:3, Terminal Code, Spectrum Tide)
  // ========================================================================
  function base64FromBytes(bytes) {
    let bin = '';
    const chunk = 2048;
    for (let i = 0; i < bytes.length; i += chunk) {
      bin += String.fromCharCode.apply(null, bytes.subarray(i, i + chunk));
    }
    return btoa(bin);
  }

  function dataUrlToBlobUrl(url) {
    if (!url || typeof url !== 'string') return null;
    if (url.startsWith('blob:')) return url;
    if (url.startsWith('data:')) {
      try {
        const comma = url.indexOf(',');
        if (comma < 0) return null;
        const header = url.slice(5, comma);
        const mime = (header.split(';')[0] || 'image/png').trim();
        const raw = header.includes(';base64')
          ? atob(url.slice(comma + 1))
          : decodeURIComponent(url.slice(comma + 1));
        const arr = new Uint8Array(raw.length);
        for (let i = 0; i < raw.length; i++) arr[i] = raw.charCodeAt(i);
        return URL.createObjectURL(new Blob([arr], { type: mime }));
      } catch {
        return null;
      }
    }
    return null;
  }

  function resampleArray(src, targetLen, minClamp, maxClamp) {
    const out = new Array(targetLen);
    if (!Array.isArray(src) || src.length === 0) return out.fill(minClamp);
    if (src.length === targetLen) {
      for (let i = 0; i < targetLen; i++) {
        const v = Number(src[i]);
        out[i] = Number((Number.isFinite(v) ? clamp(v, minClamp, maxClamp) : minClamp).toFixed(4));
      }
      return out;
    }
    const ratio = (src.length - 1) / Math.max(1, targetLen - 1);
    for (let i = 0; i < targetLen; i++) {
      const pos = i * ratio;
      const lo = Math.floor(pos);
      const hi = Math.min(src.length - 1, lo + 1);
      const t = pos - lo;
      const a = Number(src[lo]) || 0;
      const b = Number(src[hi]) || 0;
      out[i] = Number(clamp(a + (b - a) * t, minClamp, maxClamp).toFixed(4));
    }
    return out;
  }

  const FFT_LUT_SIZE = 8192;
  const FFT_LUT_LO = new Uint8Array(FFT_LUT_SIZE);
  const FFT_LUT_HI = new Uint8Array(FFT_LUT_SIZE);
  const FFT_LUT_FRAC = new Float32Array(FFT_LUT_SIZE);
  for (let i = 0; i < FFT_LUT_SIZE; i++) {
    const bandPos = Math.max(0, Math.min(63, (Math.log2(i + 2) / 13) * 63));
    const bLo = Math.floor(bandPos);
    const bHi = Math.min(63, bLo + 1);
    FFT_LUT_LO[i] = bLo;
    FFT_LUT_HI[i] = bHi;
    FFT_LUT_FRAC[i] = bandPos - bLo;
  }
  const FFT_SCRATCH_BYTES = new Uint8Array(FFT_LUT_SIZE);

  function buildWorkshopProfile(trackId) {
    const hasRealEnv = Array.isArray(ctx.envelope.peaks) && ctx.envelope.peaks.length >= 16 &&
      (!ctx.envelope.trackId || !trackId || String(ctx.envelope.trackId) === String(trackId));
    let rawPeaks;
    let rms;
    let loudness = -11.4;
    let dynamicRange = 8.6;

    if (hasRealEnv) {
      rawPeaks = resampleArray(ctx.envelope.peaks, 1400, 0.002, 1.0);
      rms = Array.isArray(ctx.envelope.rms) && ctx.envelope.rms.length >= 16
        ? resampleArray(ctx.envelope.rms, 480, 0.001, 0.98)
        : resampleArray(rawPeaks.map(v => v * 0.65), 480, 0.001, 0.98);
      let sumSq = 0;
      for (let i = 0; i < rms.length; i++) sumSq += rms[i] * rms[i];
      const meanRms = Math.sqrt(sumSq / Math.max(1, rms.length));
      loudness = Number(clamp(20 * Math.log10(Math.max(1e-4, meanRms)) - 0.6, -42, -3).toFixed(1));
      const sortedPk = rawPeaks.slice().sort((a, b) => a - b);
      const p95 = sortedPk[Math.floor(sortedPk.length * 0.95)] || 0.5;
      const peakDb = 20 * Math.log10(Math.max(1e-4, p95));
      dynamicRange = Number(clamp(peakDb - loudness, 2.5, 24).toFixed(1));
    } else {
      let hash = 2166136261;
      const key = String(trackId || ctx.track?.title || 'track');
      for (let i = 0; i < key.length; i++) {
        hash ^= key.charCodeAt(i);
        hash = Math.imul(hash, 16777619);
      }
      const rand = seededRand(hash);
      rawPeaks = new Array(1400);
      for (let i = 0; i < 1400; i++) {
        const env = Math.sin((i / 1400) * Math.PI);
        const phrase = 0.42 + 0.34 * Math.sin(i * 0.045) + 0.18 * Math.cos(i * 0.13);
        rawPeaks[i] = Number(clamp((0.16 + env * 0.55) * phrase + rand() * 0.24, 0.06, 0.96).toFixed(4));
      }
      rms = new Array(480);
      for (let i = 0; i < 480; i++) {
        const pIdx = Math.min(1399, Math.floor((i / 480) * 1400));
        rms[i] = Number(clamp(rawPeaks[pIdx] * (0.58 + rand() * 0.16), 0.04, 0.72).toFixed(4));
      }
    }

    const peaks = new Array(1400);
    for (let i = 0; i < 1400; i++) {
      const rIdx = Math.min(479, Math.floor((i / 1400) * 480));
      peaks[i] = {
        height: rawPeaks[i],
        rms: rms[rIdx]
      };
    }

    const dur = ctx.playback.durationSec > 0 ? ctx.playback.durationSec : 180;
    const kbps = Math.max(128, Number(ctx.audioMeta.bitrateKbps) || 1256);
    const bytes = Math.round((kbps * 1000 / 8) * dur);
    return {
      trackId: String(trackId || 'ppt-track'),
      status: 'ready',
      peaks,
      rms,
      sampleRate: Number(ctx.audioMeta.sampleRate) || 44100,
      channels: Number(ctx.audioMeta.channels) || 2,
      loudness,
      dynamicRange,
      fileFormat: String(ctx.audioMeta.codec || 'FLAC').toLowerCase(),
      fileSizeBytes: bytes,
      durationSeconds: dur
    };
  }

  function buildWorkshopFftFrames(trackId, startSeconds) {
    const frames = [];
    const baseSec = Math.max(0, Number(startSeconds) || 0);
    const playing = ctx.playback.isPlaying;
    const bands = ctx.audio.bands64 || ctx.audio.bands;
    const hasRealSpec = ctx.realSpectrum.bands && (performance.now() - ctx.realSpectrum.updatedAt < 1200);
    const levelBoost = playing ? clamp((ctx.audio.rmsDb + 60) / 48, 0.22, 1.0) : 0.02;
    const bytes = FFT_SCRATCH_BYTES;
    for (let f = 0; f < 16; f++) {
      const t = baseSec + f * 0.05;
      for (let i = 0; i < FFT_LUT_SIZE; i++) {
        const bLo = FFT_LUT_LO[i];
        const bHi = FFT_LUT_HI[i];
        const frac = FFT_LUT_FRAC[i];
        const bVal = (bands[bLo] || 0) * (1 - frac) + (bands[bHi] || 0) * frac;
        const microMod = hasRealSpec
          ? (0.9 + 0.1 * Math.sin(t * 9.5 + i * 0.023))
          : (0.65 + 0.35 * Math.sin(t * 5.2 + bLo * 0.3));
        const mag = playing ? clamp(bVal * microMod * (hasRealSpec ? 1.0 : levelBoost), 0.02, 1.0) : 0.02;
        bytes[i] = Math.round(mag * 245);
      }
      frames.push(base64FromBytes(bytes));
    }
    return {
      trackId: String(trackId || 'ppt-track'),
      status: 'ready',
      startSeconds: baseSec,
      frameIntervalSeconds: 0.05,
      frames
    };
  }

  function mountWorkshopIframe(stage, config) {
    const iframe = document.createElement('iframe');
    iframe.className = config.bgMode ? 'furinaplayer-workshop-frame furinaplayer-workshop-frame--bg' : 'furinaplayer-workshop-frame';
    iframe.src = config.src;
    iframe.title = config.title || config.id;
    iframe.setAttribute('allow', 'autoplay');
    stage.appendChild(iframe);

    let ready = false;
    let disposed = false;
    let cachedCoverSrc = '';
    let cachedBlobUrl = '';
    let pendingFetchSrc = '';
    let lastStatePushAt = 0;
    let lastClockPushAt = 0;
    let lastTrackKey = '';
    let cachedProfile = null;
    let cachedProfileId = '';
    let cachedProfileFromEnv = false;
    let profilePendingCount = 0;
    let lastAudioSentPaused = false;
    let lastClockGeneration = -1;

    function getTrackId() {
      return String(ctx.track?.id || ctx.track?.title || 'ppt-track-1');
    }

    function getCoverForWorkshop() {
      const raw = ctx.coverUrl || '';
      if (!raw) return null;
      if (/^(furinaplayer-cover:|furinaplayer-workshop:|blob:)/.test(raw)) return raw;
      if (raw === cachedCoverSrc && cachedBlobUrl) return cachedBlobUrl;
      if (raw.startsWith('data:')) {
        if (cachedBlobUrl && cachedBlobUrl.startsWith('blob:')) {
          try { URL.revokeObjectURL(cachedBlobUrl); } catch {}
          cachedBlobUrl = '';
        }
        cachedCoverSrc = raw;
        const b = dataUrlToBlobUrl(raw);
        if (b) cachedBlobUrl = b;
        return b || raw;
      }
      // Async fetch http(s)/custom URL to blob URL so CatBot accepts it
      if (raw !== pendingFetchSrc) {
        pendingFetchSrc = raw;
        fetch(raw).then(r => r.blob()).then((blob) => {
          if (disposed || raw !== ctx.coverUrl) return;
          if (cachedBlobUrl && cachedBlobUrl.startsWith('blob:')) {
            try { URL.revokeObjectURL(cachedBlobUrl); } catch {}
          }
          cachedCoverSrc = raw;
          cachedBlobUrl = URL.createObjectURL(blob);
          lastTrackKey = '';
          syncAll();
        }).catch(() => {});
      }
      return cachedBlobUrl || null;
    }

    function postToChild(payload) {
      try {
        if (iframe.contentWindow) {
          iframe.contentWindow.postMessage({ protocolVersion: 1, ...payload }, '*');
        }
      } catch {}
    }

    function buildClockPayload() {
      const tid = getTrackId();
      return {
        currentTrackId: tid,
        state: ctx.playback.isPlaying ? 'playing' : 'paused',
        positionSeconds: getEffectiveMs() / 1000,
        durationSeconds: ctx.playback.durationSec > 0 ? ctx.playback.durationSec : 180,
        sampledAtMs: Date.now(),
        playbackRate: 1,
        generation: ctx.playback.generation
      };
    }

    function buildTrackPayload() {
      const tid = getTrackId();
      return {
        id: tid,
        title: ctx.track?.title || '等待播放歌曲',
        artist: ctx.track?.artist || 'FurinaPlayer',
        album: ctx.track?.album || '',
        coverUrl: getCoverForWorkshop(),
        sampleRate: Number(ctx.audioMeta.sampleRate) || 44100,
        bitDepth: Number(ctx.audioMeta.bitDepth) || 24,
        bitrate: (Number(ctx.audioMeta.bitrateKbps) || 1256) * 1000,
        source: ctx.track?.source || 'FurinaPlayer'
      };
    }

    function buildLyricsPayload() {
      const tid = getTrackId();
      const lines = ctx.timedLines.map(ln => ({
        timeMs: ln.startMs,
        endMs: ln.endMs,
        text: ln.text,
        translation: ln.translation || undefined,
        words: ln.words.map(w => ({ text: w.text, startMs: w.startMs, endMs: w.endMs }))
      }));
      return {
        trackId: tid,
        revision: ctx.playback.generation,
        lyrics: {
          kind: lines.length ? 'synced' : (ctx.lyrics?.kind === 'instrumental' ? 'instrumental' : 'empty'),
          offsetMs: 0,
          lines
        }
      };
    }

    function buildAudioPayload() {
      const tid = getTrackId();
      const bands32 = Array.from({ length: 32 }, (_, i) => Number((ctx.audio.bands[i] || 0.04).toFixed(4)));
      const bands64 = Array.from({ length: 64 }, (_, i) => Number((ctx.audio.bands64[i] || 0.02).toFixed(4)));
      return {
        trackId: tid,
        audio: {
          codec: ctx.audioMeta.codec || 'FLAC',
          sampleRate: Number(ctx.audioMeta.sampleRate) || 44100,
          bitDepth: Number(ctx.audioMeta.bitDepth) || 24,
          deviceSampleRate: Number(ctx.audioMeta.deviceSampleRate || ctx.audioMeta.sampleRate) || 44100,
          channels: Number(ctx.audioMeta.channels) || 2,
          bitrate: (Number(ctx.audioMeta.bitrateKbps) || 1256) * 1000,
          outputDevice: ctx.audioMeta.outputDevice || 'FurinaPlayer Core Audio',
          outputBackend: ctx.audioMeta.outputBackend || 'WASAPI Shared',
          outputMode: ctx.audioMeta.outputMode || 'Shared',
          replayGainActive: false
        },
        levels: {
          peakDb: Number.isFinite(ctx.audio.peakDb) ? ctx.audio.peakDb : -60,
          rmsDb: Number.isFinite(ctx.audio.rmsDb) ? ctx.audio.rmsDb : -60,
          source: 'native_post_dsp'
        },
        spectrum: {
          state: 'pcm',
          bands: bands32,
          bands64,
          minFreq: 25,
          maxFreq: 20000,
          energy: Number(ctx.audio.energy.toFixed(4)),
          transient: Number(clamp(ctx.audio.energy * 0.72, 0, 1).toFixed(4))
        }
      };
    }

    function syncAll() {
      if (!ready || disposed) return;
      const clk = buildClockPayload();
      const trk = buildTrackPayload();
      const aud = buildAudioPayload();
      postToChild({
        type: 'furinaplayer:stage-ui:state',
        playback: clk,
        currentTrack: trk,
        motion: { frameIntervalMs: 0 },
        spectrum: aud.spectrum
      });
      postToChild({ type: 'furinaplayer:stage-ui:clock', clock: clk, motion: { frameIntervalMs: 0 }, currentTrack: trk });
      postToChild({ type: 'furinaplayer:stage-ui:lyrics', ...buildLyricsPayload() });
      postToChild({ type: 'furinaplayer:stage-ui:audio', ...aud });
      lastAudioSentPaused = !ctx.playback.isPlaying;
      lastClockGeneration = ctx.playback.generation;
      lastTrackKey = `${trk.id}|${trk.title}|${trk.coverUrl || ''}|${ctx.audioMeta.sampleRate}|${ctx.audioMeta.codec}`;
      lastStatePushAt = performance.now();
      lastClockPushAt = lastStatePushAt;
    }

    function isSlideshowMode() {
      return document.body.classList.contains('slideshow-mode');
    }

    function sendAppearanceUpdate() {
      if (!ready || disposed) return;
      const isDark = document.body.classList.contains('tone-dark');
      postToChild({
        type: 'furinaplayer:stage-ui:appearance',
        appearance: {
          tone: isDark ? 'dark' : 'light',
          appBg: isDark ? '#16111e' : '#f7f2f5',
          fullscreen: isSlideshowMode()
        }
      });
    }

    function sendInitAndSync() {
      if (disposed) return;
      ready = true;
      const isDark = document.body.classList.contains('tone-dark');
      postToChild({
        type: 'furinaplayer:stage-ui:init',
        capabilities: ['playback:read', 'playback:control', 'lyrics:read', 'audio:canvas', 'audio:spectrum', 'storage'],
        features: ['lyrics-events', 'audio-events', 'canvas-audio'],
        appearance: {
          tone: isDark ? 'dark' : 'light',
          appBg: isDark ? '#16111e' : '#f7f2f5',
          fullscreen: isSlideshowMode()
        },
        uiContext: { reducedMotion: false }
      });
      syncAll();
    }

    function handleChildMessage(d) {
      if (!d || typeof d !== 'object' || disposed) return;
      if (d.type === 'furinaplayer:stage-ui:ready') {
        sendInitAndSync();
        return;
      }
      if (d.type === 'furinaplayer:stage-ui:ping') {
        postToChild({ type: 'furinaplayer:stage-ui:pong' });
        return;
      }
      if (d.type === 'furinaplayer:stage-ui:interaction' && d.action === 'back') {
        if (isSlideshowMode()) {
          window.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape', code: 'Escape', bubbles: true }));
        }
        return;
      }
      if (d.type === 'furinaplayer:stage-ui:command') {
        if (!ready) sendInitAndSync();
        const reqId = d.requestId;
        const cmd = d.command;
        const pl = d.payload || {};
        const reply = (ok, value, error) => {
          postToChild({ type: 'furinaplayer:stage-ui:result', requestId: reqId, ok, value, error });
        };
        if (cmd === 'playPause') {
          ctx.callbacks.onTogglePlay();
          reply(true, true);
        } else if (cmd === 'seek') {
          if (typeof pl.positionSeconds === 'number') ctx.callbacks.onSeek(pl.positionSeconds);
          reply(true, true);
        } else if (cmd === 'lyrics:get') {
          reply(true, buildLyricsPayload().lyrics);
        } else if (cmd === 'storage:get') {
          let val = null;
          try {
            const raw = localStorage.getItem(`ppt_furinaplayer_ws_${config.id}_${pl.key || 'pref'}`);
            val = raw ? JSON.parse(raw) : null;
          } catch {}
          reply(true, val);
        } else if (cmd === 'storage:set') {
          try {
            localStorage.setItem(`ppt_furinaplayer_ws_${config.id}_${pl.key || 'pref'}`, JSON.stringify(pl.value ?? null));
          } catch {}
          reply(true, true);
        } else if (cmd === 'audio:canvasHeartbeat' || cmd === 'audio:releaseCanvas') {
          reply(true, true);
        } else if (cmd === 'audio:getCanvasProfile') {
          const tid = pl.trackId || getTrackId();
          const hasRealEnv = Array.isArray(ctx.envelope.peaks) && ctx.envelope.peaks.length >= 16;
          if (!hasRealEnv && profilePendingCount < 1 && ctx.playback.isPlaying) {
            profilePendingCount++;
            reply(true, { trackId: String(tid), status: 'pending' });
            return;
          }
          if (cachedProfileId !== tid || !cachedProfile || (hasRealEnv && !cachedProfileFromEnv)) {
            cachedProfileId = tid;
            cachedProfileFromEnv = hasRealEnv;
            cachedProfile = buildWorkshopProfile(tid);
          }
          reply(true, cachedProfile);
        } else if (cmd === 'audio:getCanvasSpectrum') {
          const tid = pl.trackId || getTrackId();
          reply(true, buildWorkshopFftFrames(tid, pl.positionSeconds ?? (getEffectiveMs() / 1000)));
        } else {
          reply(false, null, 'unsupported');
        }
      }
    }

    function onWindowMessage(ev) {
      if (ev.source !== iframe.contentWindow) return;
      handleChildMessage(ev.data);
    }

    global.__dispatchFurinaPlayerStageMessage = handleChildMessage;
    if (Array.isArray(global.__pendingFurinaPlayerStageMessages) && global.__pendingFurinaPlayerStageMessages.length) {
      const queued = global.__pendingFurinaPlayerStageMessages.splice(0);
      queued.forEach(handleChildMessage);
    }
    let lastBodyClassSig = `${document.body.classList.contains('slideshow-mode')}|${document.body.classList.contains('tone-dark')}`;
    const bodyObserver = typeof MutationObserver !== 'undefined'
      ? new MutationObserver(() => {
          if (disposed) return;
          const sig = `${document.body.classList.contains('slideshow-mode')}|${document.body.classList.contains('tone-dark')}`;
          if (sig !== lastBodyClassSig) {
            lastBodyClassSig = sig;
            sendAppearanceUpdate();
          }
        })
      : null;
    if (bodyObserver) {
      bodyObserver.observe(document.body, { attributes: true, attributeFilter: ['class'] });
    }
    window.addEventListener('message', onWindowMessage);
    iframe.addEventListener('load', () => {
      setTimeout(() => {
        if (!ready && !disposed) sendInitAndSync();
      }, 220);
    });

    return {
      updateTrack() {
        cachedProfile = null;
        cachedProfileFromEnv = false;
        profilePendingCount = 0;
        syncAll();
      },
      updateLyrics() { syncAll(); },
      onTick(ms, idx, changed, force, now) {
        if (!ready || disposed) return;
        const trkKey = `${getTrackId()}|${ctx.track?.title || ''}|${ctx.coverUrl || ''}|${ctx.audioMeta.sampleRate}|${ctx.audioMeta.codec}`;
        if (trkKey !== lastTrackKey || force) {
          syncAll();
          return;
        }
        if (now - lastStatePushAt >= 33) {
          lastStatePushAt = now;
          const isPlaying = ctx.playback.isPlaying;
          if (config.id === 'catbot') {
            if (isPlaying || !lastAudioSentPaused) {
              postToChild({ type: 'furinaplayer:stage-ui:audio', ...buildAudioPayload() });
              lastAudioSentPaused = !isPlaying;
            }
          } else {
            lastAudioSentPaused = !isPlaying;
            const aud = buildAudioPayload();
            const clk = buildClockPayload();
            postToChild({
              type: 'furinaplayer:stage-ui:state',
              playback: clk,
              motion: { frameIntervalMs: 0 },
              spectrum: aud.spectrum
            });
            postToChild({ type: 'furinaplayer:stage-ui:audio', ...aud });
          }
        }
        if (changed || ctx.playback.generation !== lastClockGeneration || now - lastClockPushAt >= 900) {
          lastClockPushAt = now;
          lastClockGeneration = ctx.playback.generation;
          postToChild({
            type: 'furinaplayer:stage-ui:clock',
            clock: buildClockPayload(),
            motion: { frameIntervalMs: 0 }
          });
        }
      },
      dispose() {
        disposed = true;
        if (bodyObserver) {
          bodyObserver.disconnect();
        }
        if (global.__dispatchFurinaPlayerStageMessage === handleChildMessage) {
          global.__dispatchFurinaPlayerStageMessage = null;
        }
        window.removeEventListener('message', onWindowMessage);
        if (cachedBlobUrl && cachedBlobUrl.startsWith('blob:')) {
          try { URL.revokeObjectURL(cachedBlobUrl); } catch {}
          cachedBlobUrl = '';
        }
      }
    };
  }

  function mountSpectrumTide(stage) {
    const wsCtrl = mountWorkshopIframe(stage, {
      id: 'spectrumTide',
      src: 'workshop/spectrum-tide/index.html',
      title: 'Spectrum Tide',
      bgMode: true
    });
    const cover = getCoverSrc();
    const title = escapeHtml(ctx.track?.title || '等待播放歌曲');
    const artist = escapeHtml(ctx.track?.artist || 'FurinaPlayer');
    const album = escapeHtml(ctx.track?.album || '');

    const veil = document.createElement('div');
    veil.className = 'furinaplayer-tide-veil';
    stage.appendChild(veil);

    const layer = document.createElement('div');
    layer.className = 'furinaplayer-tide-layout';
    layer.innerHTML = `
      <div class="furinaplayer-tide-left">
        <div class="furinaplayer-tide-cover" title="点击切换播放/暂停"><img src="${escapeHtml(cover)}" alt=""></div>
        <div class="furinaplayer-tide-meta">
          <h2 data-furinaplayer-title>${title}</h2>
          <p data-furinaplayer-sub>${artist}${album ? ` · ${album}` : ''}</p>
        </div>
      </div>
      <div class="furinaplayer-scroll" data-furinaplayer-scroll></div>`;
    stage.appendChild(layer);

    bindCoverPlayClick(layer.querySelector('.furinaplayer-tide-cover'));
    const scrollEl = layer.querySelector('[data-furinaplayer-scroll]');
    ctx.dom.items = buildScrollList(scrollEl, { wordSweep: true });

    return {
      updateTrack() {
        wsCtrl.updateTrack();
        const img = layer.querySelector('.furinaplayer-tide-cover img');
        if (img) img.src = getCoverSrc();
        layer.querySelector('[data-furinaplayer-title]').textContent = ctx.track?.title || '等待播放歌曲';
        layer.querySelector('[data-furinaplayer-sub]').textContent = `${ctx.track?.artist || 'FurinaPlayer'}${ctx.track?.album ? ` · ${ctx.track.album}` : ''}`;
      },
      updateLyrics() {
        wsCtrl.updateLyrics();
        ctx.dom.items = buildScrollList(scrollEl, { wordSweep: true });
        syncScrollItems(scrollEl, ctx.dom.items, ctx.activeIndex, getEffectiveMs(), 0.48, true);
      },
      onTick(ms, idx, changed, force, now) {
        wsCtrl.onTick(ms, idx, changed, force, now);
        if (changed || force) syncScrollItems(scrollEl, ctx.dom.items, idx, ms, 0.48, force);
        else if (idx >= 0 && ctx.dom.items[idx]?.spans) {
          updateWordSpansProgress(ctx.dom.items[idx].spans, ms, true, false);
        }
      },
      dispose() {
        wsCtrl.dispose();
      }
    };
  }

  // ========================================================================
  // Mount Dispatcher & Unified 60fps Frame Loop
  // ========================================================================
  let activeCtrl = null;
  let lastLoggedStyle = '';

  function tickLoop(now) {
    if (!ctx.container || ctx.styleId === 'none') {
      ctx.rafId = 0;
      return;
    }
    const stage = ctx.container.querySelector('.furinaplayer-stage');
    if (stage) {
      stage.dataset.playing = ctx.playback.isPlaying ? 'true' : 'false';
    }

    // Smooth energy & spectrum: prioritize live host FFT spectrum, else synthesize from RMS level
    const normEnergy = ctx.playback.isPlaying ? clamp((ctx.audio.rmsDb + 58) / 48, 0.14, 1) : 0.04;
    const hasRealSpec = ctx.playback.isPlaying && Array.isArray(ctx.realSpectrum.bands) && ctx.realSpectrum.bands.length > 0 && (now - ctx.realSpectrum.updatedAt < 1200);
    ctx.audio.energy += ((hasRealSpec ? clamp(ctx.realSpectrum.energy || normEnergy, 0.12, 1) : normEnergy) - ctx.audio.energy) * 0.28;
    const t = now * 0.001;
    if (hasRealSpec) {
      const src = ctx.realSpectrum.bands;
      for (let i = 0; i < 32; i++) {
        const sPos = (i / 31) * (src.length - 1);
        const lo = Math.floor(sPos);
        const hi = Math.min(src.length - 1, lo + 1);
        const f = sPos - lo;
        const v = (Number(src[lo]) || 0) * (1 - f) + (Number(src[hi]) || 0) * f;
        const target = clamp(v, 0.04, 1);
        ctx.audio.bands[i] += (target - ctx.audio.bands[i]) * 0.42;
      }
      if (src.length === 64) {
        for (let i = 0; i < 64; i++) {
          const target = clamp(Number(src[i]) || 0, 0.02, 1);
          ctx.audio.bands64[i] += (target - ctx.audio.bands64[i]) * 0.55;
        }
      } else {
        for (let i = 0; i < 64; i++) {
          const sPos = (i / 63) * (src.length - 1);
          const lo = Math.floor(sPos);
          const hi = Math.min(src.length - 1, lo + 1);
          const f = sPos - lo;
          const v = (Number(src[lo]) || 0) * (1 - f) + (Number(src[hi]) || 0) * f;
          const target = clamp(v, 0.02, 1);
          ctx.audio.bands64[i] += (target - ctx.audio.bands64[i]) * 0.55;
        }
      }
    } else {
      for (let i = 0; i < ctx.audio.bands.length; i++) {
        const wave = ctx.playback.isPlaying
          ? 0.35 + 0.35 * Math.sin(t * 4.8 + i * 0.55) + 0.3 * Math.cos(t * 7.3 - i * 0.32)
          : 0.04;
        const target = clamp(ctx.audio.energy * (0.45 + wave * 0.75), 0.04, 1);
        ctx.audio.bands[i] += (target - ctx.audio.bands[i]) * 0.25;
      }
      for (let i = 0; i < ctx.audio.bands64.length; i++) {
        const wave = ctx.playback.isPlaying
          ? 0.35 + 0.35 * Math.sin(t * 4.8 + i * 0.28) + 0.3 * Math.cos(t * 7.3 - i * 0.16)
          : 0.02;
        const target = ctx.playback.isPlaying
          ? clamp(ctx.audio.energy * (0.45 + wave * 0.75), 0.02, 1)
          : 0.02;
        ctx.audio.bands64[i] += (target - ctx.audio.bands64[i]) * 0.3;
      }
    }

    const ms = getEffectiveMs();
    const newIdx = computeActiveIndex(ms);
    const changed = newIdx !== ctx.activeIndex;
    if (changed) ctx.activeIndex = newIdx;

    if (activeCtrl && typeof activeCtrl.onTick === 'function') {
      activeCtrl.onTick(ms, ctx.activeIndex, changed, false, now);
    }

    ctx.rafId = requestAnimationFrame(tickLoop);
  }

  function mount(container, styleId, callbacks) {
    unmount();
    const sid = normalizeStyleId(styleId);
    if (!container || sid === 'none' || sid.startsWith('none:')) return;

    ctx.container = container;
    ctx.styleId = sid;
    if (callbacks) ctx.callbacks = callbacks;

    const stage = document.createElement('div');
    stage.className = 'furinaplayer-stage';
    stage.dataset.style = sid;
    stage.dataset.playing = ctx.playback.isPlaying ? 'true' : 'false';
    applyPaletteVars(stage);
    container.appendChild(stage);

    if (['default', 'afterglowCover', 'seamlessCover', 'luminous', 'folded', 'roseVinyl', 'coverStage', 'coverOnly'].includes(sid)) {
      activeCtrl = mountScrollFamily(stage, sid);
    } else if (sid === 'afterglow') {
      activeCtrl = mountAfterglow(stage);
    } else if (sid === 'kineticPoster') {
      activeCtrl = mountKineticPoster(stage);
    } else if (sid === 'jizura') {
      activeCtrl = mountJizura(stage);
    } else if (sid === 'blossom') {
      activeCtrl = mountBlossom(stage);
    } else if (sid === 'cassette') {
      activeCtrl = mountCassette(stage);
    } else if (sid === 'curtain') {
      activeCtrl = mountCurtain(stage);
    } else if (sid === 'disc') {
      activeCtrl = mountDisc(stage);
    } else if (sid === 'cinema') {
      activeCtrl = mountCinema(stage);
    } else if (sid === 'kineticChars') {
      activeCtrl = mountKineticChars(stage);
    } else if (sid === 'haloOrbit' || sid === 'haloWheel') {
      activeCtrl = mountHalo(stage, sid);
    } else if (sid === 'pvStars' || sid === 'pvScatter' || sid === 'pvScroll') {
      activeCtrl = mountPv(stage, sid);
    } else if (sid === 'mist') {
      activeCtrl = mountMist(stage);
    } else if (sid === 'visualNovel') {
      activeCtrl = mountVisualNovel(stage);
    } else if (sid === 'catbot') {
      activeCtrl = mountWorkshopIframe(stage, {
        id: 'catbot',
        src: 'workshop/catbot/index.html',
        title: 'CatBot:3 · Audio Visualizer'
      });
    } else if (sid === 'spectrumTide') {
      activeCtrl = mountSpectrumTide(stage);
    } else if (sid === 'terminalCode') {
      activeCtrl = mountWorkshopIframe(stage, {
        id: 'terminalCode',
        src: 'workshop/terminal-code/index.html',
        title: 'Terminal Code · Terminal Lyrics'
      });
    } else {
      activeCtrl = mountScrollFamily(stage, 'default');
    }

    lastLoggedStyle = sid;
    const ms = getEffectiveMs();
    ctx.activeIndex = computeActiveIndex(ms);
    if (activeCtrl && typeof activeCtrl.onTick === 'function') {
      activeCtrl.onTick(ms, ctx.activeIndex, true, true, performance.now());
      requestAnimationFrame(() => {
        if (activeCtrl && typeof activeCtrl.onTick === 'function') {
          activeCtrl.onTick(getEffectiveMs(), ctx.activeIndex, true, true, performance.now());
        }
      });
    }
    ctx.rafId = requestAnimationFrame(tickLoop);
  }

  function unmount() {
    if (ctx.rafId) {
      cancelAnimationFrame(ctx.rafId);
      ctx.rafId = 0;
    }
    if (activeCtrl && typeof activeCtrl.dispose === 'function') {
      try { activeCtrl.dispose(); } catch {}
    }
    activeCtrl = null;
    ctx.dom = {};
    ctx.styleId = 'none';
    if (ctx.container) {
      ctx.container.innerHTML = '';
      ctx.container = null;
    }
  }

  function setTrack(track, coverUrl, palette) {
    if (track) {
      if (track.id !== ctx.track?.id || track.title !== ctx.track?.title) {
        ctx.playback.generation++;
        ctx.envelope = { trackId: track.id || null, peaks: null, rms: null, sampleRate: 44100 };
      }
      ctx.track = { ...ctx.track, ...track };
      if (typeof track.durationSeconds === 'number' && Number.isFinite(track.durationSeconds) && track.durationSeconds > 0) {
        ctx.playback.durationSec = track.durationSeconds;
      }
    }
    if (coverUrl !== undefined) ctx.coverUrl = coverUrl || '';
    if (palette !== undefined) ctx.palette = palette;
    const stage = ctx.container?.querySelector('.furinaplayer-stage');
    if (stage) applyPaletteVars(stage);
    if (activeCtrl && typeof activeCtrl.updateTrack === 'function') {
      activeCtrl.updateTrack();
    }
  }

  function setPalette(palette) {
    ctx.palette = palette;
    const stage = ctx.container?.querySelector('.furinaplayer-stage');
    if (stage) applyPaletteVars(stage);
  }

  function setLyrics(lyricsData) {
    if (!lyricsData) return;
    ctx.playback.generation++;
    ctx.lyrics = lyricsData;
    prepareTimedLines();
    ctx.activeIndex = computeActiveIndex(getEffectiveMs());
    if (activeCtrl && typeof activeCtrl.updateLyrics === 'function') {
      activeCtrl.updateLyrics();
    }
  }

  function setPlayback(playback) {
    if (!playback) return;
    const wasPlaying = ctx.playback.isPlaying;
    const nextPlaying = playback.state === 'playing';
    if (wasPlaying !== nextPlaying) ctx.playback.generation++;
    ctx.playback.isPlaying = nextPlaying;
    if (typeof playback.positionSeconds === 'number' && !Number.isNaN(playback.positionSeconds)) {
      if (Math.abs(playback.positionSeconds - ctx.playback.positionSec) > 1.2) {
        ctx.playback.generation++;
      }
      ctx.playback.positionSec = playback.positionSeconds;
      ctx.playback.anchoredAt = performance.now();
    }
    if (typeof playback.durationSeconds === 'number' && !Number.isNaN(playback.durationSeconds)) {
      ctx.playback.durationSec = playback.durationSeconds;
      if (ctx.timedLines.length) prepareTimedLines();
    }
  }

  function setAudioLevel(peakDb, rmsDb) {
    if (typeof peakDb === 'number' && !Number.isNaN(peakDb)) ctx.audio.peakDb = peakDb;
    if (typeof rmsDb === 'number' && !Number.isNaN(rmsDb)) ctx.audio.rmsDb = rmsDb;
  }

  function setAudioMeta(meta) {
    if (!meta || typeof meta !== 'object') return;
    for (const [k, v] of Object.entries(meta)) {
      if (v === undefined || v === null || v === '') continue;
      if (typeof v === 'number' && !Number.isFinite(v)) continue;
      ctx.audioMeta[k] = v;
    }
  }

  function setSpectrum(bands, energy) {
    if (!Array.isArray(bands) || bands.length === 0) return;
    ctx.realSpectrum.bands = bands;
    if (typeof energy === 'number' && Number.isFinite(energy)) {
      ctx.realSpectrum.energy = clamp(energy, 0, 1);
    }
    ctx.realSpectrum.updatedAt = performance.now();
  }

  function setEnvelope(env) {
    if (!env || typeof env !== 'object') return;
    const p = env.p || env.peaks;
    const r = env.r || env.rms;
    if (Array.isArray(p) && p.length >= 16) {
      ctx.envelope = {
        trackId: env.trackId || ctx.track?.id || null,
        peaks: p,
        rms: Array.isArray(r) ? r : null,
        sampleRate: env.sampleRate || 44100
      };
    }
  }

  function syncTime(currentMs, activeIdx, force) {
    if (typeof currentMs === 'number' && !Number.isNaN(currentMs)) {
      ctx.playback.positionSec = currentMs / 1000;
      ctx.playback.anchoredAt = performance.now();
    }
    const nextIdx = typeof activeIdx === 'number' && activeIdx >= 0 ? activeIdx : computeActiveIndex(getEffectiveMs());
    const changed = nextIdx !== ctx.activeIndex;
    ctx.activeIndex = nextIdx;
    if (activeCtrl && typeof activeCtrl.onTick === 'function') {
      activeCtrl.onTick(getEffectiveMs(), ctx.activeIndex, changed, Boolean(force), performance.now());
    }
  }

  global.FurinaPlayerLyricsStage = {
    STYLES,
    normalizeStyleId,
    mount,
    unmount,
    setTrack,
    setPalette,
    setLyrics,
    setPlayback,
    setAudioLevel,
    setAudioMeta,
    setSpectrum,
    setEnvelope,
    syncTime
  };
})(window);
