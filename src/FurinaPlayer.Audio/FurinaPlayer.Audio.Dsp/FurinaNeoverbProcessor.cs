using System;
using System.Collections.Generic;
using System.Text.Json;

namespace FurinaPlayer.Audio.Dsp;

public enum NeoverbHallFlavor
{
	Hall = 0,
	Room = 1,
	Chamber = 2
}

public enum NeoverbTailOneType
{
	Plate = 0,
	Room = 1,
	MediumChamber = 2
}

public enum NeoverbTailTwoType
{
	Hall = 0,
	LargeChamber = 1
}

public enum NeoverbModMode
{
	Sine = 0,
	Random = 1
}

public enum NeoverbEqShape
{
	LowShelf = 0,
	HighPass = 1,
	Bell = 2,
	HighShelf = 3,
	LowPass = 4
}

public sealed class NeoverbPreset
{
	public string Name { get; init; } = "Default";
	public string Category { get; init; } = "All Purpose";
	public double BlendX { get; init; } = 0.5;
	public double BlendY { get; init; } = 0.45;
	public double ReflectionsSpace { get; init; } = 31.0;
	public double PlateSpace { get; init; } = 1.10;
	public double HallSpace { get; init; } = 2.50;
	public NeoverbHallFlavor HallFlavor { get; init; } = NeoverbHallFlavor.Hall;
	public NeoverbTailOneType TailOneType { get; init; } = NeoverbTailOneType.Plate;
	public NeoverbTailTwoType TailTwoType { get; init; } = NeoverbTailTwoType.Hall;
	public NeoverbModMode ModMode { get; init; } = NeoverbModMode.Sine;
	public double ModRateHz { get; init; } = 0.48;
	public double ModDepthPct { get; init; } = 25.0;
	public double PreDelayMs { get; init; } = 20.0;
	public double SmoothPct { get; init; } = 100.0;
	public double DryWetPct { get; init; } = 32.0;
	public double LevelDb { get; init; } = 0.0;
	public bool AutoCutEnabled { get; init; } = true;
	public bool UnmaskEnabled { get; init; }
	public double ReflectionsTimeMs { get; init; } = 31.0;
	public double ReflectionsSize { get; init; } = 5.0;
	public double ReflectionsDiffusion { get; init; } = 100.0;
	public double ReflectionsAngle { get; init; } = 40.0;
	public double ReflectionsLowpassHz { get; init; } = 4150.0;
	public double TailOneSize { get; init; } = 7.0;
	public double TailOneDiffusion { get; init; } = 40.0;
	public double TailOneAttackPct { get; init; } = 25.0;
	public double TailOneCrossoverHz { get; init; } = 400.0;
	public double TailOneHiLoBalance { get; init; } = 0.4;
	public double TailOneDampingHz { get; init; } = 4020.0;
	public double TailTwoSize { get; init; } = 11.0;
	public double TailTwoDiffusion { get; init; } = 30.0;
	public double TailTwoAttackPct { get; init; } = 43.0;
	public double TailTwoCrossoverHz { get; init; } = 600.0;
	public double TailTwoHiLoBalance { get; init; } = 0.6;
	public double TailTwoDampingHz { get; init; } = 7840.0;
	public double[]? PreEqFreqs { get; init; }
	public double[]? PreEqGainsDb { get; init; }
	public double[]? PreEqQs { get; init; }
	public NeoverbEqShape[]? PreEqShapes { get; init; }
	public double[]? ReverbEqFreqs { get; init; }
	public double[]? ReverbEqGainsDb { get; init; }
	public double[]? ReverbEqQs { get; init; }
	public NeoverbEqShape[]? ReverbEqShapes { get; init; }
}

public sealed class NeoverbStateSnapshot
{
	public string Label { get; init; } = "Snapshot";
	public DateTime Timestamp { get; init; } = DateTime.Now;
	public bool Enabled { get; init; }
	public double BlendX { get; init; }
	public double BlendY { get; init; }
	public double ReflectionsSpace { get; init; }
	public double PlateSpace { get; init; }
	public double HallSpace { get; init; }
	public NeoverbHallFlavor HallFlavor { get; init; }
	public NeoverbTailOneType TailOneType { get; init; }
	public NeoverbTailTwoType TailTwoType { get; init; }
	public bool ReflectionsBypass { get; init; }
	public bool TailOneBypass { get; init; }
	public bool TailTwoBypass { get; init; }
	public double ReflectionsTimeMs { get; init; }
	public double ReflectionsSize { get; init; }
	public double ReflectionsDiffusion { get; init; }
	public double ReflectionsAngle { get; init; }
	public double ReflectionsLowpassHz { get; init; }
	public bool TailOneSyncTempo { get; init; }
	public string TailOneSyncNote { get; init; } = "1/2";
	public double TailOneSize { get; init; }
	public double TailOneDiffusion { get; init; }
	public double TailOneAttackPct { get; init; }
	public double TailOneCrossoverHz { get; init; }
	public double TailOneHiLoBalance { get; init; }
	public double TailOneDampingHz { get; init; }
	public int TailOneDampingSlope { get; init; } = 6;
	public bool TailTwoSyncTempo { get; init; }
	public string TailTwoSyncNote { get; init; } = "1/2";
	public double TailTwoSize { get; init; }
	public double TailTwoDiffusion { get; init; }
	public double TailTwoAttackPct { get; init; }
	public double TailTwoCrossoverHz { get; init; }
	public double TailTwoHiLoBalance { get; init; }
	public double TailTwoDampingHz { get; init; }
	public int TailTwoDampingSlope { get; init; } = 6;
	public NeoverbModMode ModMode { get; init; }
	public double ModRateHz { get; init; }
	public double ModDepthPct { get; init; }
	public bool PreDelaySyncTempo { get; init; }
	public string PreDelaySyncNote { get; init; } = "1/32";
	public double PreDelayMs { get; init; }
	public bool SmoothEnabled { get; init; }
	public double SmoothPct { get; init; }
	public double DryWetPct { get; init; }
	public double LevelDb { get; init; }
	public double HostBpm { get; init; }
	public bool PreEqEnabled { get; init; }
	public bool ReverbEqEnabled { get; init; }
	public bool AutoCutEnabled { get; init; }
	public double AutoCutAmountPct { get; init; }
	public bool UnmaskEnabled { get; init; }
	public double UnmaskAmountPct { get; init; }
	public bool MaskingMeterEnabled { get; init; }
	public double[] PreEqFreqs { get; init; } = new double[3];
	public double[] PreEqGainsDb { get; init; } = new double[3];
	public double[] PreEqQs { get; init; } = new double[3];
	public NeoverbEqShape[] PreEqShapes { get; init; } = new NeoverbEqShape[3];
	public double[] ReverbEqFreqs { get; init; } = new double[3];
	public double[] ReverbEqGainsDb { get; init; } = new double[3];
	public double[] ReverbEqQs { get; init; } = new double[3];
	public NeoverbEqShape[] ReverbEqShapes { get; init; } = new NeoverbEqShape[3];
}

/// <summary>
/// FurinaPlayer Neoverb Pro — 三引擎混响工作台处理器。
/// 复刻 iZotope Neoverb Pro 核心架构：Early Reflections + Tail 1 (Plate/Room/M.Chamber) +
/// Tail 2 (Hall/L.Chamber) 三角混合垫、完整高级面板参数、Pre-Delay/Tempo Sync、Smooth、
/// Mod 调制、Pre EQ (含 Auto Cut) 与 Reverb EQ (含 Unmask / Masking Meter)。
/// </summary>
public sealed class FurinaNeoverbProcessor
{
	private const int NumFdnLines = 4;
	private static readonly int[] ReflTapsL = { 131, 277, 439, 613, 829, 1061, 1327, 1609 };
	private static readonly int[] ReflTapsR = { 157, 311, 479, 659, 881, 1109, 1381, 1667 };
	private static readonly int[] PlatePrimeSamples = { 1493, 1877, 2269, 2713 };
	private static readonly int[] HallPrimeSamples = { 2111, 2659, 3251, 3917 };

	public static readonly string[] SyncNoteOptions = { "1/64", "1/32", "1/16", "1/8", "1/4", "1/2", "1/1", "2/1" };
	public static readonly string[] PresetCategories =
	{
		"All Purpose", "Vocals", "Spaces", "Instrumental", "Guitar", "Percussion", "Experimental"
	};

	private double _sampleRate = 44100.0;
	private readonly object _lock = new();

	public bool Enabled { get; set; }
	public double BlendX { get; set; } = 0.50; // 0=Tail1(BL), 1=Tail2(BR), 0.5&Y=0 => Reflections(Top)
	public double BlendY { get; set; } = 0.45; // 0=Top(Reflections), 1=Bottom(Tail1/Tail2)

	private double _reflectionsSpace = 31.0;
	public double ReflectionsSpace
	{
		get => _reflectionsSpace;
		set
		{
			_reflectionsSpace = Math.Clamp(value, 0.0, 100.0);
			_reflectionsTimeMs = Math.Clamp(value * 1.4 + 2.0, 1.0, 200.0);
		}
	}

	public double PlateSpace { get; set; } = 1.10; // 0.2..6.0 s
	public double HallSpace { get; set; } = 2.50; // 0.4..12.0 s

	private NeoverbHallFlavor _hallFlavor = NeoverbHallFlavor.Hall;
	public NeoverbHallFlavor HallFlavor
	{
		get => _hallFlavor;
		set
		{
			_hallFlavor = value;
			_tailTwoType = value == NeoverbHallFlavor.Chamber ? NeoverbTailTwoType.LargeChamber : NeoverbTailTwoType.Hall;
		}
	}

	public NeoverbTailOneType TailOneType { get; set; } = NeoverbTailOneType.Plate;

	private NeoverbTailTwoType _tailTwoType = NeoverbTailTwoType.Hall;
	public NeoverbTailTwoType TailTwoType
	{
		get => _tailTwoType;
		set
		{
			_tailTwoType = value;
			_hallFlavor = value == NeoverbTailTwoType.LargeChamber ? NeoverbHallFlavor.Chamber : NeoverbHallFlavor.Hall;
		}
	}

	// Engine 1: Reflections advanced controls
	public bool ReflectionsBypass { get; set; }
	private double _reflectionsTimeMs = 31.0;
	public double ReflectionsTimeMs
	{
		get => _reflectionsTimeMs;
		set
		{
			_reflectionsTimeMs = Math.Clamp(value, 1.0, 200.0);
			_reflectionsSpace = Math.Clamp((_reflectionsTimeMs - 2.0) / 1.4, 0.0, 100.0);
		}
	}
	public double ReflectionsSize { get; set; } = 5.0; // 1..100
	public double ReflectionsDiffusion { get; set; } = 100.0; // 0..100
	public double ReflectionsAngle { get; set; } = 40.0; // 0..100
	public double ReflectionsLowpassHz { get; set; } = 4150.0; // 100..20000

	// Engine 2: Tail One advanced controls
	public bool TailOneBypass { get; set; }
	public bool TailOneSyncTempo { get; set; }
	public string TailOneSyncNote { get; set; } = "1/2";
	public double TailOneSize { get; set; } = 7.0; // 1..100
	public double TailOneDiffusion { get; set; } = 40.0; // 0..100
	public double TailOneAttackPct { get; set; } = 25.0; // 0..100
	public double TailOneCrossoverHz { get; set; } = 400.0; // 80..4000
	public double TailOneHiLoBalance { get; set; } = 0.4; // 0.1..2.0
	public double TailOneDampingHz { get; set; } = 4020.0; // 200..20000
	public int TailOneDampingSlope { get; set; } = 6; // 6 or 12 dB/oct

	// Engine 3: Tail Two advanced controls
	public bool TailTwoBypass { get; set; }
	public bool TailTwoSyncTempo { get; set; }
	public string TailTwoSyncNote { get; set; } = "1/2";
	public double TailTwoSize { get; set; } = 11.0; // 1..100
	public double TailTwoDiffusion { get; set; } = 30.0; // 0..100
	public double TailTwoAttackPct { get; set; } = 43.0; // 0..100
	public double TailTwoCrossoverHz { get; set; } = 600.0; // 80..4000
	public double TailTwoHiLoBalance { get; set; } = 0.6; // 0.1..2.0
	public double TailTwoDampingHz { get; set; } = 7840.0; // 200..20000
	public int TailTwoDampingSlope { get; set; } = 6; // 6 or 12 dB/oct

	// Mod / Pre-Delay / Smooth / Output
	public NeoverbModMode ModMode { get; set; } = NeoverbModMode.Sine;
	public double ModRateHz { get; set; } = 0.48;
	public double ModDepthPct { get; set; } = 25.0;
	public bool PreDelaySyncTempo { get; set; }
	public string PreDelaySyncNote { get; set; } = "1/32";
	public double PreDelayMs { get; set; } = 20.0; // 0..250 ms
	public bool SmoothEnabled { get; set; } = true;
	public double SmoothPct { get; set; } = 100.0; // 0..100 %
	public double DryWetPct { get; set; } = 32.0; // 0..100 %
	public double LevelDb { get; set; } = 0.0; // -24..+6 dB
	public double HostBpm { get; set; } = 120.0;

	// EQ & Intelligent controls
	public bool PreEqEnabled { get; set; } = true;
	public bool ReverbEqEnabled { get; set; } = true;
	public bool AutoCutEnabled { get; set; } = true;
	public double AutoCutAmountPct { get; set; } = 100.0;
	public bool UnmaskEnabled { get; set; }
	public double UnmaskAmountPct { get; set; } = 100.0;
	public bool MaskingMeterEnabled { get; set; } = true;

	// 3-band Pre EQ & 3-band Reverb EQ: [Low, Mid, High]
	public double[] PreEqFreqs { get; } = { 100.0, 1500.0, 9500.0 };
	public double[] PreEqGainsDb { get; } = { 0.0, 0.0, 0.0 };
	public double[] PreEqQs { get; } = { 0.7, 0.8, 0.7 };
	public NeoverbEqShape[] PreEqShapes { get; } = { NeoverbEqShape.LowShelf, NeoverbEqShape.Bell, NeoverbEqShape.HighShelf };

	public double[] ReverbEqFreqs { get; } = { 140.0, 1800.0, 8200.0 };
	public double[] ReverbEqGainsDb { get; } = { -2.0, 0.0, -1.5 };
	public double[] ReverbEqQs { get; } = { 0.7, 0.8, 0.7 };
	public NeoverbEqShape[] ReverbEqShapes { get; } = { NeoverbEqShape.LowShelf, NeoverbEqShape.Bell, NeoverbEqShape.HighShelf };

	private readonly FurinaPlayerBiquadFilter[] _preEqFilters = new FurinaPlayerBiquadFilter[3];
	private readonly FurinaPlayerBiquadFilter[] _revEqFilters = new FurinaPlayerBiquadFilter[3];
	private readonly FurinaPlayerBiquadFilter _autoCutFilter = new();
	private readonly FurinaPlayerBiquadFilter _unmaskFilter = new();
	private readonly FurinaPlayerBiquadFilter _smoothLpFilter = new();
	private readonly FurinaPlayerBiquadFilter _reflLpFilter = new();

	private float[] _preDelayBufL = new float[16384];
	private float[] _preDelayBufR = new float[16384];
	private int _preDelayPos;

	private float[] _reflBufL = new float[16384];
	private float[] _reflBufR = new float[16384];
	private int _reflPos;

	private readonly float[][] _plateBuf = new float[NumFdnLines][];
	private readonly int[] _platePos = new int[NumFdnLines];
	private readonly float[] _plateLpState = new float[NumFdnLines];
	private readonly float[] _plateLoState = new float[NumFdnLines];

	private readonly float[][] _hallBuf = new float[NumFdnLines][];
	private readonly int[] _hallPos = new int[NumFdnLines];
	private readonly float[] _hallLpState = new float[NumFdnLines];
	private readonly float[] _hallLoState = new float[NumFdnLines];

	private double _lfoPhase;
	private double _modRandTarget = 1.0;
	private double _modRandCurr = 1.0;
	private uint _rng = 0x5A17C391u;
	private float _envAttackState;
	private float _tailOneEnv;
	private float _tailTwoEnv;
	private bool _eqDirty = true;

	// Live telemetry for studio UI meters, spectrum analyzer, and masking overlay
	private float _lastOutPeakL;
	private float _lastOutPeakR;
	private readonly float[] _drySpectrumDb = new float[32];
	private readonly float[] _wetSpectrumDb = new float[32];
	private readonly float[] _maskingEnergy = new float[32];
	private float _bandLpStateDry;
	private float _bandBpStateDry;
	private float _bandLpStateWet;
	private float _bandBpStateWet;

	public float LastOutPeakL => _lastOutPeakL;
	public float LastOutPeakR => _lastOutPeakR;
	public IReadOnlyList<float> DrySpectrumDb => _drySpectrumDb;
	public IReadOnlyList<float> WetSpectrumDb => _wetSpectrumDb;
	public IReadOnlyList<float> MaskingEnergy => _maskingEnergy;

	public static IReadOnlyList<NeoverbPreset> Presets { get; } = new[]
	{
		new NeoverbPreset { Name = "Neoverb 默认平衡", Category = "All Purpose", BlendX = 0.50, BlendY = 0.45, ReflectionsSpace = 31, PlateSpace = 1.10, HallSpace = 2.50, ModRateHz = 0.48, ModDepthPct = 25, PreDelayMs = 20, SmoothPct = 80, DryWetPct = 30, AutoCutEnabled = true },
		new NeoverbPreset { Name = "Add Texture", Category = "All Purpose", BlendX = 0.34, BlendY = 0.52, ReflectionsSpace = 28, PlateSpace = 0.95, HallSpace = 1.40, TailOneType = NeoverbTailOneType.Room, ModRateHz = 0.42, ModDepthPct = 22, PreDelayMs = 14, SmoothPct = 70, DryWetPct = 26, AutoCutEnabled = true },
		new NeoverbPreset { Name = "Dark and Spacious", Category = "All Purpose", BlendX = 0.62, BlendY = 0.78, ReflectionsSpace = 46, PlateSpace = 1.00, HallSpace = 2.10, TailOneType = NeoverbTailOneType.Room, TailTwoType = NeoverbTailTwoType.LargeChamber, ReflectionsLowpassHz = 3475, TailOneDampingHz = 1200, TailTwoDampingHz = 1524, ModRateHz = 0.25, ModDepthPct = 18, PreDelayMs = 18, SmoothPct = 85, DryWetPct = 34, AutoCutEnabled = true },
		new NeoverbPreset { Name = "Fresh Air", Category = "All Purpose", BlendX = 0.28, BlendY = 0.64, ReflectionsSpace = 22, PlateSpace = 1.25, HallSpace = 1.85, ReflectionsLowpassHz = 12500, TailOneDampingHz = 11200, TailTwoDampingHz = 13500, ModRateHz = 0.52, ModDepthPct = 28, PreDelayMs = 24, SmoothPct = 78, DryWetPct = 24, AutoCutEnabled = true },
		new NeoverbPreset { Name = "清澈人声 Plate", Category = "Vocals", BlendX = 0.25, BlendY = 0.78, ReflectionsSpace = 24, PlateSpace = 1.45, HallSpace = 1.80, ModRateHz = 0.65, ModDepthPct = 32, PreDelayMs = 28, SmoothPct = 85, DryWetPct = 26, AutoCutEnabled = true, UnmaskEnabled = true },
		new NeoverbPreset { Name = "Lead Vocal Sheen", Category = "Vocals", BlendX = 0.22, BlendY = 0.82, ReflectionsSpace = 18, PlateSpace = 1.65, HallSpace = 2.10, TailOneDampingHz = 8600, ModRateHz = 0.58, ModDepthPct = 35, PreDelayMs = 34, SmoothPct = 90, DryWetPct = 24, AutoCutEnabled = true, UnmaskEnabled = true },
		new NeoverbPreset { Name = "Warm Ballad Chamber", Category = "Vocals", BlendX = 0.46, BlendY = 0.68, ReflectionsSpace = 34, PlateSpace = 1.20, HallSpace = 2.40, TailOneType = NeoverbTailOneType.MediumChamber, TailTwoType = NeoverbTailTwoType.LargeChamber, TailTwoDampingHz = 5200, ModRateHz = 0.36, ModDepthPct = 24, PreDelayMs = 26, SmoothPct = 88, DryWetPct = 29, AutoCutEnabled = true },
		new NeoverbPreset { Name = "温润录音室 Room", Category = "Spaces", BlendX = 0.55, BlendY = 0.25, ReflectionsSpace = 45, PlateSpace = 0.75, HallSpace = 0.95, HallFlavor = NeoverbHallFlavor.Room, TailOneType = NeoverbTailOneType.Room, ModRateHz = 0.30, ModDepthPct = 15, PreDelayMs = 10, SmoothPct = 60, DryWetPct = 22, AutoCutEnabled = true },
		new NeoverbPreset { Name = "金色音乐厅 Hall", Category = "Spaces", BlendX = 0.78, BlendY = 0.82, ReflectionsSpace = 52, PlateSpace = 1.60, HallSpace = 3.40, HallFlavor = NeoverbHallFlavor.Hall, ModRateHz = 0.42, ModDepthPct = 38, PreDelayMs = 35, SmoothPct = 90, DryWetPct = 36, AutoCutEnabled = true },
		new NeoverbPreset { Name = "枫丹水殿穹顶", Category = "Spaces", BlendX = 0.66, BlendY = 0.72, ReflectionsSpace = 68, PlateSpace = 2.20, HallSpace = 5.80, HallFlavor = NeoverbHallFlavor.Hall, ModRateHz = 0.55, ModDepthPct = 48, PreDelayMs = 45, SmoothPct = 95, DryWetPct = 42, AutoCutEnabled = true },
		new NeoverbPreset { Name = "近场桌面自然声场", Category = "Spaces", BlendX = 0.48, BlendY = 0.18, ReflectionsSpace = 22, PlateSpace = 0.55, HallSpace = 0.70, HallFlavor = NeoverbHallFlavor.Room, TailOneType = NeoverbTailOneType.Room, ModRateHz = 0.25, ModDepthPct = 12, PreDelayMs = 6, SmoothPct = 65, DryWetPct = 18, AutoCutEnabled = true },
		new NeoverbPreset { Name = "复古木质室内乐 Chamber", Category = "Instrumental", BlendX = 0.62, BlendY = 0.58, ReflectionsSpace = 38, PlateSpace = 1.05, HallSpace = 1.65, HallFlavor = NeoverbHallFlavor.Chamber, TailTwoType = NeoverbTailTwoType.LargeChamber, ModRateHz = 0.35, ModDepthPct = 22, PreDelayMs = 16, SmoothPct = 70, DryWetPct = 28, AutoCutEnabled = true },
		new NeoverbPreset { Name = "Orchestral Score Stage", Category = "Instrumental", BlendX = 0.72, BlendY = 0.74, ReflectionsSpace = 58, PlateSpace = 1.50, HallSpace = 3.80, TailOneType = NeoverbTailOneType.MediumChamber, TailTwoType = NeoverbTailTwoType.Hall, ModRateHz = 0.38, ModDepthPct = 26, PreDelayMs = 28, SmoothPct = 85, DryWetPct = 32, AutoCutEnabled = true },
		new NeoverbPreset { Name = "Acoustic Fingerpick Air", Category = "Guitar", BlendX = 0.42, BlendY = 0.50, ReflectionsSpace = 30, PlateSpace = 0.90, HallSpace = 1.35, TailOneType = NeoverbTailOneType.Room, ModRateHz = 0.34, ModDepthPct = 18, PreDelayMs = 15, SmoothPct = 72, DryWetPct = 24, AutoCutEnabled = true },
		new NeoverbPreset { Name = "Shimmer Clean Amp", Category = "Guitar", BlendX = 0.32, BlendY = 0.84, ReflectionsSpace = 24, PlateSpace = 1.95, HallSpace = 3.10, ModRateHz = 0.68, ModDepthPct = 44, PreDelayMs = 22, SmoothPct = 88, DryWetPct = 35, AutoCutEnabled = true },
		new NeoverbPreset { Name = "Tight Studio Kit", Category = "Percussion", BlendX = 0.52, BlendY = 0.28, ReflectionsSpace = 36, PlateSpace = 0.62, HallSpace = 0.85, TailOneType = NeoverbTailOneType.Room, TailTwoType = NeoverbTailTwoType.LargeChamber, ModRateHz = 0.22, ModDepthPct = 10, PreDelayMs = 8, SmoothPct = 55, DryWetPct = 21, AutoCutEnabled = true },
		new NeoverbPreset { Name = "80s Gated Snare Plate", Category = "Percussion", BlendX = 0.14, BlendY = 0.92, ReflectionsSpace = 18, PlateSpace = 1.30, HallSpace = 1.60, TailOneAttackPct = 5, TailOneDampingHz = 9400, ModRateHz = 0.45, ModDepthPct = 20, PreDelayMs = 16, SmoothPct = 40, DryWetPct = 38, AutoCutEnabled = true },
		new NeoverbPreset { Name = "氛围云海 Ambient Pad", Category = "Experimental", BlendX = 0.50, BlendY = 0.92, ReflectionsSpace = 80, PlateSpace = 3.60, HallSpace = 7.50, HallFlavor = NeoverbHallFlavor.Hall, ModRateHz = 0.75, ModDepthPct = 65, PreDelayMs = 60, SmoothPct = 100, DryWetPct = 55, AutoCutEnabled = true },
		new NeoverbPreset { Name = "Ethereal Space", Category = "Experimental", BlendX = 0.64, BlendY = 0.95, ReflectionsSpace = 72, PlateSpace = 4.20, HallSpace = 8.90, TailTwoType = NeoverbTailTwoType.LargeChamber, ModMode = NeoverbModMode.Random, ModRateHz = 0.92, ModDepthPct = 74, PreDelayMs = 54, SmoothPct = 100, DryWetPct = 58, AutoCutEnabled = true },
		new NeoverbPreset { Name = "The Abyss", Category = "Experimental", BlendX = 0.82, BlendY = 0.94, ReflectionsSpace = 88, PlateSpace = 4.50, HallSpace = 10.50, TailTwoDampingHz = 2600, ModRateHz = 0.35, ModDepthPct = 58, PreDelayMs = 75, SmoothPct = 100, DryWetPct = 62, AutoCutEnabled = true }
	};

	public FurinaNeoverbProcessor()
	{
		for (int i = 0; i < 3; i++)
		{
			_preEqFilters[i] = new FurinaPlayerBiquadFilter { Enabled = true };
			_revEqFilters[i] = new FurinaPlayerBiquadFilter { Enabled = true };
		}
		for (int i = 0; i < NumFdnLines; i++)
		{
			_plateBuf[i] = new float[32768];
			_hallBuf[i] = new float[65536];
		}
		Array.Fill(_drySpectrumDb, -72f);
		Array.Fill(_wetSpectrumDb, -72f);
		Prepare(44100.0);
	}

	public void Prepare(double sampleRate)
	{
		lock (_lock)
		{
			_sampleRate = Math.Max(8000.0, sampleRate);
			int maxPre = Math.Max(2048, (int)(_sampleRate * 1.25) + 64);
			if (_preDelayBufL.Length < maxPre)
			{
				_preDelayBufL = new float[maxPre];
				_preDelayBufR = new float[maxPre];
			}
			int maxRefl = Math.Max(4096, (int)(_sampleRate * 0.28) + 256);
			if (_reflBufL.Length < maxRefl)
			{
				_reflBufL = new float[maxRefl];
				_reflBufR = new float[maxRefl];
			}
			_eqDirty = true;
			RefreshFiltersLocked();
		}
	}

	public void Reset()
	{
		lock (_lock)
		{
			Array.Clear(_preDelayBufL, 0, _preDelayBufL.Length);
			Array.Clear(_preDelayBufR, 0, _preDelayBufR.Length);
			Array.Clear(_reflBufL, 0, _reflBufL.Length);
			Array.Clear(_reflBufR, 0, _reflBufR.Length);
			for (int i = 0; i < NumFdnLines; i++)
			{
				Array.Clear(_plateBuf[i], 0, _plateBuf[i].Length);
				Array.Clear(_hallBuf[i], 0, _hallBuf[i].Length);
				_plateLpState[i] = 0f;
				_plateLoState[i] = 0f;
				_hallLpState[i] = 0f;
				_hallLoState[i] = 0f;
			}
			_preDelayPos = 0;
			_reflPos = 0;
			_envAttackState = 0f;
			_tailOneEnv = 0f;
			_tailTwoEnv = 0f;
			_lastOutPeakL = 0f;
			_lastOutPeakR = 0f;
			for (int i = 0; i < 3; i++)
			{
				_preEqFilters[i].Reset();
				_revEqFilters[i].Reset();
			}
			_autoCutFilter.Reset();
			_unmaskFilter.Reset();
			_smoothLpFilter.Reset();
			_reflLpFilter.Reset();
		}
	}

	public void MarkEqDirty() => _eqDirty = true;

	public static double ResolveSyncNoteSeconds(string? note, double bpm)
	{
		double safeBpm = Math.Clamp(bpm, 30.0, 300.0);
		double wholeNoteSec = 240.0 / safeBpm;
		return (note ?? "1/2").Trim() switch
		{
			"1/64" => wholeNoteSec / 64.0,
			"1/32" => wholeNoteSec / 32.0,
			"1/16" => wholeNoteSec / 16.0,
			"1/8" => wholeNoteSec / 8.0,
			"1/4" => wholeNoteSec / 4.0,
			"1/2" => wholeNoteSec / 2.0,
			"1/1" => wholeNoteSec,
			"2/1" => wholeNoteSec * 2.0,
			_ => wholeNoteSec / 2.0
		};
	}

	public void ApplyPreset(NeoverbPreset preset)
	{
		if (preset == null) return;
		BlendX = preset.BlendX;
		BlendY = preset.BlendY;
		ReflectionsSpace = preset.ReflectionsSpace;
		PlateSpace = preset.PlateSpace;
		HallSpace = preset.HallSpace;
		HallFlavor = preset.HallFlavor;
		TailOneType = preset.TailOneType;
		TailTwoType = preset.TailTwoType;
		ModMode = preset.ModMode;
		ModRateHz = preset.ModRateHz;
		ModDepthPct = preset.ModDepthPct;
		PreDelayMs = preset.PreDelayMs;
		SmoothPct = preset.SmoothPct;
		DryWetPct = preset.DryWetPct;
		LevelDb = preset.LevelDb;
		AutoCutEnabled = preset.AutoCutEnabled;
		UnmaskEnabled = preset.UnmaskEnabled;
		ReflectionsBypass = false;
		TailOneBypass = false;
		TailTwoBypass = false;
		if (preset.ReflectionsTimeMs > 0) ReflectionsTimeMs = preset.ReflectionsTimeMs;
		ReflectionsSize = preset.ReflectionsSize;
		ReflectionsDiffusion = preset.ReflectionsDiffusion;
		ReflectionsAngle = preset.ReflectionsAngle;
		ReflectionsLowpassHz = preset.ReflectionsLowpassHz;
		TailOneSize = preset.TailOneSize;
		TailOneDiffusion = preset.TailOneDiffusion;
		TailOneAttackPct = preset.TailOneAttackPct;
		TailOneCrossoverHz = preset.TailOneCrossoverHz;
		TailOneHiLoBalance = preset.TailOneHiLoBalance;
		TailOneDampingHz = preset.TailOneDampingHz;
		TailTwoSize = preset.TailTwoSize;
		TailTwoDiffusion = preset.TailTwoDiffusion;
		TailTwoAttackPct = preset.TailTwoAttackPct;
		TailTwoCrossoverHz = preset.TailTwoCrossoverHz;
		TailTwoHiLoBalance = preset.TailTwoHiLoBalance;
		TailTwoDampingHz = preset.TailTwoDampingHz;

		if (preset.PreEqFreqs is { Length: 3 }) Array.Copy(preset.PreEqFreqs, PreEqFreqs, 3);
		if (preset.PreEqGainsDb is { Length: 3 }) Array.Copy(preset.PreEqGainsDb, PreEqGainsDb, 3);
		if (preset.PreEqQs is { Length: 3 }) Array.Copy(preset.PreEqQs, PreEqQs, 3);
		if (preset.PreEqShapes is { Length: 3 }) Array.Copy(preset.PreEqShapes, PreEqShapes, 3);
		if (preset.ReverbEqFreqs is { Length: 3 }) Array.Copy(preset.ReverbEqFreqs, ReverbEqFreqs, 3);
		if (preset.ReverbEqGainsDb is { Length: 3 }) Array.Copy(preset.ReverbEqGainsDb, ReverbEqGainsDb, 3);
		if (preset.ReverbEqQs is { Length: 3 }) Array.Copy(preset.ReverbEqQs, ReverbEqQs, 3);
		if (preset.ReverbEqShapes is { Length: 3 }) Array.Copy(preset.ReverbEqShapes, ReverbEqShapes, 3);
		_eqDirty = true;
	}

	public NeoverbStateSnapshot CreateSnapshot(string label = "Edit")
	{
		return new NeoverbStateSnapshot
		{
			Label = label,
			Timestamp = DateTime.Now,
			Enabled = Enabled,
			BlendX = BlendX,
			BlendY = BlendY,
			ReflectionsSpace = ReflectionsSpace,
			PlateSpace = PlateSpace,
			HallSpace = HallSpace,
			HallFlavor = HallFlavor,
			TailOneType = TailOneType,
			TailTwoType = TailTwoType,
			ReflectionsBypass = ReflectionsBypass,
			TailOneBypass = TailOneBypass,
			TailTwoBypass = TailTwoBypass,
			ReflectionsTimeMs = ReflectionsTimeMs,
			ReflectionsSize = ReflectionsSize,
			ReflectionsDiffusion = ReflectionsDiffusion,
			ReflectionsAngle = ReflectionsAngle,
			ReflectionsLowpassHz = ReflectionsLowpassHz,
			TailOneSyncTempo = TailOneSyncTempo,
			TailOneSyncNote = TailOneSyncNote,
			TailOneSize = TailOneSize,
			TailOneDiffusion = TailOneDiffusion,
			TailOneAttackPct = TailOneAttackPct,
			TailOneCrossoverHz = TailOneCrossoverHz,
			TailOneHiLoBalance = TailOneHiLoBalance,
			TailOneDampingHz = TailOneDampingHz,
			TailOneDampingSlope = TailOneDampingSlope,
			TailTwoSyncTempo = TailTwoSyncTempo,
			TailTwoSyncNote = TailTwoSyncNote,
			TailTwoSize = TailTwoSize,
			TailTwoDiffusion = TailTwoDiffusion,
			TailTwoAttackPct = TailTwoAttackPct,
			TailTwoCrossoverHz = TailTwoCrossoverHz,
			TailTwoHiLoBalance = TailTwoHiLoBalance,
			TailTwoDampingHz = TailTwoDampingHz,
			TailTwoDampingSlope = TailTwoDampingSlope,
			ModMode = ModMode,
			ModRateHz = ModRateHz,
			ModDepthPct = ModDepthPct,
			PreDelaySyncTempo = PreDelaySyncTempo,
			PreDelaySyncNote = PreDelaySyncNote,
			PreDelayMs = PreDelayMs,
			SmoothEnabled = SmoothEnabled,
			SmoothPct = SmoothPct,
			DryWetPct = DryWetPct,
			LevelDb = LevelDb,
			HostBpm = HostBpm,
			PreEqEnabled = PreEqEnabled,
			ReverbEqEnabled = ReverbEqEnabled,
			AutoCutEnabled = AutoCutEnabled,
			AutoCutAmountPct = AutoCutAmountPct,
			UnmaskEnabled = UnmaskEnabled,
			UnmaskAmountPct = UnmaskAmountPct,
			MaskingMeterEnabled = MaskingMeterEnabled,
			PreEqFreqs = (double[])PreEqFreqs.Clone(),
			PreEqGainsDb = (double[])PreEqGainsDb.Clone(),
			PreEqQs = (double[])PreEqQs.Clone(),
			PreEqShapes = (NeoverbEqShape[])PreEqShapes.Clone(),
			ReverbEqFreqs = (double[])ReverbEqFreqs.Clone(),
			ReverbEqGainsDb = (double[])ReverbEqGainsDb.Clone(),
			ReverbEqQs = (double[])ReverbEqQs.Clone(),
			ReverbEqShapes = (NeoverbEqShape[])ReverbEqShapes.Clone()
		};
	}

	public void RestoreSnapshot(NeoverbStateSnapshot s)
	{
		if (s == null) return;
		Enabled = s.Enabled;
		BlendX = s.BlendX;
		BlendY = s.BlendY;
		ReflectionsSpace = s.ReflectionsSpace;
		PlateSpace = s.PlateSpace;
		HallSpace = s.HallSpace;
		HallFlavor = s.HallFlavor;
		TailOneType = s.TailOneType;
		TailTwoType = s.TailTwoType;
		ReflectionsBypass = s.ReflectionsBypass;
		TailOneBypass = s.TailOneBypass;
		TailTwoBypass = s.TailTwoBypass;
		ReflectionsTimeMs = s.ReflectionsTimeMs;
		ReflectionsSize = s.ReflectionsSize;
		ReflectionsDiffusion = s.ReflectionsDiffusion;
		ReflectionsAngle = s.ReflectionsAngle;
		ReflectionsLowpassHz = s.ReflectionsLowpassHz;
		TailOneSyncTempo = s.TailOneSyncTempo;
		TailOneSyncNote = s.TailOneSyncNote;
		TailOneSize = s.TailOneSize;
		TailOneDiffusion = s.TailOneDiffusion;
		TailOneAttackPct = s.TailOneAttackPct;
		TailOneCrossoverHz = s.TailOneCrossoverHz;
		TailOneHiLoBalance = s.TailOneHiLoBalance;
		TailOneDampingHz = s.TailOneDampingHz;
		TailOneDampingSlope = s.TailOneDampingSlope;
		TailTwoSyncTempo = s.TailTwoSyncTempo;
		TailTwoSyncNote = s.TailTwoSyncNote;
		TailTwoSize = s.TailTwoSize;
		TailTwoDiffusion = s.TailTwoDiffusion;
		TailTwoAttackPct = s.TailTwoAttackPct;
		TailTwoCrossoverHz = s.TailTwoCrossoverHz;
		TailTwoHiLoBalance = s.TailTwoHiLoBalance;
		TailTwoDampingHz = s.TailTwoDampingHz;
		TailTwoDampingSlope = s.TailTwoDampingSlope;
		ModMode = s.ModMode;
		ModRateHz = s.ModRateHz;
		ModDepthPct = s.ModDepthPct;
		PreDelaySyncTempo = s.PreDelaySyncTempo;
		PreDelaySyncNote = s.PreDelaySyncNote;
		PreDelayMs = s.PreDelayMs;
		SmoothEnabled = s.SmoothEnabled;
		SmoothPct = s.SmoothPct;
		DryWetPct = s.DryWetPct;
		LevelDb = s.LevelDb;
		HostBpm = s.HostBpm;
		PreEqEnabled = s.PreEqEnabled;
		ReverbEqEnabled = s.ReverbEqEnabled;
		AutoCutEnabled = s.AutoCutEnabled;
		AutoCutAmountPct = s.AutoCutAmountPct;
		UnmaskEnabled = s.UnmaskEnabled;
		UnmaskAmountPct = s.UnmaskAmountPct;
		MaskingMeterEnabled = s.MaskingMeterEnabled;
		if (s.PreEqFreqs.Length == 3) Array.Copy(s.PreEqFreqs, PreEqFreqs, 3);
		if (s.PreEqGainsDb.Length == 3) Array.Copy(s.PreEqGainsDb, PreEqGainsDb, 3);
		if (s.PreEqQs.Length == 3) Array.Copy(s.PreEqQs, PreEqQs, 3);
		if (s.PreEqShapes.Length == 3) Array.Copy(s.PreEqShapes, PreEqShapes, 3);
		if (s.ReverbEqFreqs.Length == 3) Array.Copy(s.ReverbEqFreqs, ReverbEqFreqs, 3);
		if (s.ReverbEqGainsDb.Length == 3) Array.Copy(s.ReverbEqGainsDb, ReverbEqGainsDb, 3);
		if (s.ReverbEqQs.Length == 3) Array.Copy(s.ReverbEqQs, ReverbEqQs, 3);
		if (s.ReverbEqShapes.Length == 3) Array.Copy(s.ReverbEqShapes, ReverbEqShapes, 3);
		_eqDirty = true;
	}

	/// <summary>
	/// 解析原生 iZotope Neoverb Pro .preset JSON 字典格式并映射至 FurinaNeoverbProcessor 参数模型。
	/// </summary>
	public static NeoverbPreset? TryParseIzotopePresetJson(string json, string name, string category = "Imported")
	{
		if (string.IsNullOrWhiteSpace(json)) return null;
		try
		{
			using var doc = JsonDocument.Parse(json);
			if (!doc.RootElement.TryGetProperty("data", out var dataEl) ||
			    !dataEl.TryGetProperty("Value", out var valEl))
			{
				return null;
			}

			double GetFloat(string key, double def)
			{
				if (valEl.TryGetProperty(key, out var p) && p.TryGetProperty("Value", out var v) && v.TryGetDouble(out var d))
					return d;
				return def;
			}
			string GetStr(string key, string def)
			{
				if (valEl.TryGetProperty(key, out var p) && p.TryGetProperty("Value", out var v) && v.ValueKind == JsonValueKind.String)
					return v.GetString() ?? def;
				return def;
			}
			NeoverbEqShape ParseShape(string s, NeoverbEqShape def) => s switch
			{
				"Low Shelf" => NeoverbEqShape.LowShelf,
				"High Pass" => NeoverbEqShape.HighPass,
				"Bell" => NeoverbEqShape.Bell,
				"High Shelf" => NeoverbEqShape.HighShelf,
				"Low Pass" => NeoverbEqShape.LowPass,
				_ => def
			};

			double earlyLvl = Math.Pow(10.0, GetFloat("dsp.Reverb.ReverbEarlyOneEarlyLevel", -6.0) / 20.0);
			double t1Lvl = Math.Pow(10.0, GetFloat("dsp.Reverb.ReverbTailOneReverbLevel", -3.0) / 20.0);
			double t2Lvl = Math.Pow(10.0, GetFloat("dsp.Reverb.ReverbTailTwoReverbLevel", -6.0) / 20.0);
			double tot = Math.Max(1e-5, earlyLvl + t1Lvl + t2Lvl);
			double wEarly = earlyLvl / tot;
			double wT2 = t2Lvl / tot;
			double blendY = Math.Clamp(1.0 - wEarly, 0.0, 1.0);
			double blendX = blendY > 0.02 ? Math.Clamp(wT2 / blendY, 0.0, 1.0) : 0.5;

			string t1Str = GetStr("dsp.Reverb.ReverbTailOneReverbType", "Plate");
			var t1Type = t1Str switch
			{
				"Room" => NeoverbTailOneType.Room,
				"M. Chamber" => NeoverbTailOneType.MediumChamber,
				_ => NeoverbTailOneType.Plate
			};
			string t2Str = GetStr("dsp.Reverb.ReverbTailTwoReverbType", "Hall");
			var t2Type = t2Str == "L. Chamber" ? NeoverbTailTwoType.LargeChamber : NeoverbTailTwoType.Hall;

			return new NeoverbPreset
			{
				Name = name,
				Category = category,
				BlendX = blendX,
				BlendY = blendY,
				ReflectionsTimeMs = Math.Clamp(GetFloat("dsp.Reverb.ReverbEarlyOneEarlyTime", 31.0), 1.0, 200.0),
				ReflectionsSpace = Math.Clamp((GetFloat("dsp.Reverb.ReverbEarlyOneEarlyTime", 31.0) - 2.0) / 1.4, 0.0, 100.0),
				ReflectionsSize = Math.Clamp(GetFloat("dsp.Reverb.ReverbEarlyOneReverbSize", 12.0), 1.0, 100.0),
				ReflectionsDiffusion = Math.Clamp(GetFloat("dsp.Reverb.ReverbEarlyOneDiffusionAmount", 80.0), 0.0, 100.0),
				ReflectionsAngle = Math.Clamp(GetFloat("dsp.Reverb.ReverbEarlyOneEarlyAttack", 40.0), 0.0, 100.0),
				ReflectionsLowpassHz = Math.Clamp(GetFloat("dsp.Reverb.ReverbEarlyOneEarlySlope", 4150.0), 100.0, 20000.0),
				TailOneType = t1Type,
				PlateSpace = Math.Clamp(GetFloat("dsp.Reverb.ReverbTailOneReverbTime", 1.1), 0.2, 6.0),
				TailOneSize = Math.Clamp(GetFloat("dsp.Reverb.ReverbTailOneReverbSize", 10.0), 1.0, 100.0),
				TailOneDiffusion = Math.Clamp(GetFloat("dsp.Reverb.ReverbTailOneDiffusionAmount", 60.0), 0.0, 100.0),
				TailOneAttackPct = Math.Clamp(GetFloat("dsp.Reverb.ReverbTailOneEnvelopeTime", 0.5) * 40.0, 0.0, 100.0),
				TailOneCrossoverHz = Math.Clamp(GetFloat("dsp.Reverb.ReverbTailOneLowCrossover", 500.0), 80.0, 4000.0),
				TailOneHiLoBalance = Math.Clamp(GetFloat("dsp.Reverb.ReverbTailOneHiLoBalance", 0.5), 0.1, 2.0),
				TailOneDampingHz = Math.Clamp(GetFloat("dsp.Reverb.ReverbTailOneDampingFrequency", 4020.0), 200.0, 20000.0),
				TailTwoType = t2Type,
				HallFlavor = t2Type == NeoverbTailTwoType.LargeChamber ? NeoverbHallFlavor.Chamber : NeoverbHallFlavor.Hall,
				HallSpace = Math.Clamp(GetFloat("dsp.Reverb.ReverbTailTwoReverbTime", 2.5), 0.4, 12.0),
				TailTwoSize = Math.Clamp(GetFloat("dsp.Reverb.ReverbTailTwoReverbSize", 14.0), 1.0, 100.0),
				TailTwoDiffusion = Math.Clamp(GetFloat("dsp.Reverb.ReverbTailTwoDiffusionAmount", 55.0), 0.0, 100.0),
				TailTwoAttackPct = Math.Clamp(GetFloat("dsp.Reverb.ReverbTailTwoEnvelopeTime", 0.6) * 35.0, 0.0, 100.0),
				TailTwoCrossoverHz = Math.Clamp(GetFloat("dsp.Reverb.ReverbTailTwoLowCrossover", 600.0), 80.0, 4000.0),
				TailTwoHiLoBalance = Math.Clamp(GetFloat("dsp.Reverb.ReverbTailTwoHiLoBalance", 0.6), 0.1, 2.0),
				TailTwoDampingHz = Math.Clamp(GetFloat("dsp.Reverb.ReverbTailTwoDampingFrequency", 7840.0), 200.0, 20000.0),
				ModMode = GetStr("dsp.Reverb.ChorusType", "RandomFat") == "Pitch" ? NeoverbModMode.Sine : NeoverbModMode.Random,
				ModRateHz = Math.Clamp(GetFloat("dsp.Reverb.ChorusRate", 0.48), 0.05, 5.0),
				ModDepthPct = Math.Clamp(GetFloat("dsp.Reverb.ChorusDepth", 25.0), 0.0, 100.0),
				PreDelayMs = Math.Clamp(GetFloat("dsp.Reverb.PreDelay", 20.0), 0.0, 250.0),
				SmoothPct = Math.Clamp(GetFloat("dsp.Shaper.Amount", 80.0), 0.0, 100.0),
				DryWetPct = 32.0,
				PreEqFreqs = new[]
				{
					Math.Clamp(GetFloat("dsp.PreEqualizer.User Band 0 Frequency", 100.0), 20.0, 20000.0),
					Math.Clamp(GetFloat("dsp.PreEqualizer.User Band 1 Frequency", 1500.0), 20.0, 20000.0),
					Math.Clamp(GetFloat("dsp.PreEqualizer.User Band 2 Frequency", 9500.0), 20.0, 20000.0)
				},
				PreEqGainsDb = new[]
				{
					Math.Clamp(GetFloat("dsp.PreEqualizer.User Band 0 Gain", 0.0), -24.0, 12.0),
					Math.Clamp(GetFloat("dsp.PreEqualizer.User Band 1 Gain", 0.0), -24.0, 12.0),
					Math.Clamp(GetFloat("dsp.PreEqualizer.User Band 2 Gain", 0.0), -24.0, 12.0)
				},
				PreEqQs = new[]
				{
					Math.Clamp(GetFloat("dsp.PreEqualizer.User Band 0 Q", 0.7), 0.25, 8.0),
					Math.Clamp(GetFloat("dsp.PreEqualizer.User Band 1 Q", 0.8), 0.25, 8.0),
					Math.Clamp(GetFloat("dsp.PreEqualizer.User Band 2 Q", 0.7), 0.25, 8.0)
				},
				PreEqShapes = new[]
				{
					ParseShape(GetStr("dsp.PreEqualizer.User Band 0 Shape", "Low Shelf"), NeoverbEqShape.LowShelf),
					ParseShape(GetStr("dsp.PreEqualizer.User Band 1 Shape", "Bell"), NeoverbEqShape.Bell),
					ParseShape(GetStr("dsp.PreEqualizer.User Band 2 Shape", "High Shelf"), NeoverbEqShape.HighShelf)
				},
				ReverbEqFreqs = new[]
				{
					Math.Clamp(GetFloat("dsp.PostEqualizer.User Band 0 Frequency", 140.0), 20.0, 20000.0),
					Math.Clamp(GetFloat("dsp.PostEqualizer.User Band 1 Frequency", 1800.0), 20.0, 20000.0),
					Math.Clamp(GetFloat("dsp.PostEqualizer.User Band 2 Frequency", 8200.0), 20.0, 20000.0)
				},
				ReverbEqGainsDb = new[]
				{
					Math.Clamp(GetFloat("dsp.PostEqualizer.User Band 0 Gain", -2.0), -24.0, 12.0),
					Math.Clamp(GetFloat("dsp.PostEqualizer.User Band 1 Gain", 0.0), -24.0, 12.0),
					Math.Clamp(GetFloat("dsp.PostEqualizer.User Band 2 Gain", -1.5), -24.0, 12.0)
				},
				ReverbEqQs = new[]
				{
					Math.Clamp(GetFloat("dsp.PostEqualizer.User Band 0 Q", 0.7), 0.25, 8.0),
					Math.Clamp(GetFloat("dsp.PostEqualizer.User Band 1 Q", 0.8), 0.25, 8.0),
					Math.Clamp(GetFloat("dsp.PostEqualizer.User Band 2 Q", 0.7), 0.25, 8.0)
				},
				ReverbEqShapes = new[]
				{
					ParseShape(GetStr("dsp.PostEqualizer.User Band 0 Shape", "Low Shelf"), NeoverbEqShape.LowShelf),
					ParseShape(GetStr("dsp.PostEqualizer.User Band 1 Shape", "Bell"), NeoverbEqShape.Bell),
					ParseShape(GetStr("dsp.PostEqualizer.User Band 2 Shape", "High Shelf"), NeoverbEqShape.HighShelf)
				}
			};
		}
		catch
		{
			return null;
		}
	}

	/// <summary>
	/// Reverb Assistant 智能辅助建议：根据风格（Vocal / Acoustic / Hall / Ambient / Tight）自动计算混合权重、衰减与 EQ。
	/// </summary>
	public void ApplyReverbAssistant(string styleKey, string sizeKey = "medium", string toneKey = "clean")
	{
		switch ((styleKey ?? "vocal").Trim().ToLowerInvariant())
		{
			case "vocal":
				BlendX = 0.30; BlendY = 0.72; ReflectionsSpace = 26; PlateSpace = 1.35; HallSpace = 1.9;
				PreDelayMs = 26; SmoothPct = 85; AutoCutEnabled = true;
				ReverbEqGainsDb[0] = -3.5; ReverbEqGainsDb[1] = -0.5; ReverbEqGainsDb[2] = -1.5;
				break;
			case "acoustic":
				BlendX = 0.56; BlendY = 0.42; ReflectionsSpace = 40; PlateSpace = 0.95; HallSpace = 1.45;
				HallFlavor = NeoverbHallFlavor.Room; PreDelayMs = 14; SmoothPct = 70; AutoCutEnabled = true;
				ReverbEqGainsDb[0] = -2.0; ReverbEqGainsDb[1] = 0.0; ReverbEqGainsDb[2] = 0.5;
				break;
			case "ambient":
				BlendX = 0.52; BlendY = 0.90; ReflectionsSpace = 75; PlateSpace = 3.20; HallSpace = 6.80;
				HallFlavor = NeoverbHallFlavor.Hall; PreDelayMs = 45; SmoothPct = 100; AutoCutEnabled = true;
				ReverbEqGainsDb[0] = -4.0; ReverbEqGainsDb[1] = 0.0; ReverbEqGainsDb[2] = 1.2;
				break;
			case "tight":
				BlendX = 0.48; BlendY = 0.16; ReflectionsSpace = 20; PlateSpace = 0.50; HallSpace = 0.65;
				HallFlavor = NeoverbHallFlavor.Room; PreDelayMs = 6; SmoothPct = 55; AutoCutEnabled = true;
				ReverbEqGainsDb[0] = -2.5; ReverbEqGainsDb[1] = 0.0; ReverbEqGainsDb[2] = -2.0;
				break;
			default: // concert / hall
				BlendX = 0.74; BlendY = 0.80; ReflectionsSpace = 50; PlateSpace = 1.55; HallSpace = 3.10;
				HallFlavor = NeoverbHallFlavor.Hall; PreDelayMs = 30; SmoothPct = 88; AutoCutEnabled = true;
				ReverbEqGainsDb[0] = -3.0; ReverbEqGainsDb[1] = -0.5; ReverbEqGainsDb[2] = -1.0;
				break;
		}

		double sizeMult = (sizeKey ?? "medium").ToLowerInvariant() switch
		{
			"small" => 0.65,
			"large" => 1.45,
			_ => 1.0
		};
		PlateSpace = Math.Clamp(PlateSpace * sizeMult, 0.25, 6.0);
		HallSpace = Math.Clamp(HallSpace * sizeMult, 0.45, 12.0);
		DryWetPct = sizeKey == "large" ? 36.0 : (sizeKey == "small" ? 20.0 : 28.0);

		if (string.Equals(toneKey, "warm", StringComparison.OrdinalIgnoreCase))
		{
			ReverbEqGainsDb[0] += 1.0;
			ReverbEqGainsDb[2] -= 3.5;
		}
		else if (string.Equals(toneKey, "bright", StringComparison.OrdinalIgnoreCase))
		{
			ReverbEqGainsDb[0] -= 1.5;
			ReverbEqGainsDb[2] += 2.5;
		}

		Enabled = true;
		_eqDirty = true;
	}

	/// <summary>
	/// Neoverb Pro 三步向导式 Reverb Assistant (Style 0..1 Realistic↔Dramatic, Size XS..XL, Tone Clean/Dark/Bright/Airy)。
	/// </summary>
	public void ApplyReverbAssistantWizard(double style01, int sizeStep0to4, double dryWetPct, string toneKey, bool runAutoCut = true, bool runUnmask = true)
	{
		double s = Math.Clamp(style01, 0.0, 1.0);
		int sizeIdx = Math.Clamp(sizeStep0to4, 0, 4);
		double sizeMult = sizeIdx switch { 0 => 0.50, 1 => 0.75, 2 => 1.0, 3 => 1.45, _ => 2.10 };

		// Realistic -> higher early reflections & natural room/hall; Dramatic -> lusher plate/hall tail
		BlendY = Math.Clamp(0.28 + s * 0.64, 0.12, 0.95);
		BlendX = Math.Clamp(0.55 - s * 0.18 + (sizeIdx >= 3 ? 0.12 : 0.0), 0.12, 0.88);
		ReflectionsSpace = Math.Clamp(22.0 + s * 42.0, 8.0, 95.0);
		PlateSpace = Math.Clamp((0.75 + s * 1.45) * sizeMult, 0.25, 6.0);
		HallSpace = Math.Clamp((1.10 + s * 2.50) * sizeMult, 0.45, 12.0);
		TailOneType = s < 0.35 ? NeoverbTailOneType.Room : NeoverbTailOneType.Plate;
		TailTwoType = sizeIdx >= 3 ? NeoverbTailTwoType.Hall : NeoverbTailTwoType.LargeChamber;
		PreDelayMs = Math.Clamp(8.0 + sizeIdx * 7.0 + s * 12.0, 0.0, 250.0);
		SmoothPct = Math.Clamp(62.0 + s * 32.0, 0.0, 100.0);
		DryWetPct = Math.Clamp(dryWetPct, 0.0, 100.0);
		ModRateHz = Math.Clamp(0.28 + s * 0.40, 0.05, 5.0);
		ModDepthPct = Math.Clamp(12.0 + s * 36.0, 0.0, 100.0);

		switch ((toneKey ?? "clean").Trim().ToLowerInvariant())
		{
			case "dark":
				ReflectionsLowpassHz = 2600.0;
				TailOneDampingHz = 2400.0;
				TailTwoDampingHz = 2800.0;
				ReverbEqGainsDb[0] = -1.5; ReverbEqGainsDb[1] = -1.0; ReverbEqGainsDb[2] = -5.5;
				break;
			case "bright":
				ReflectionsLowpassHz = 11500.0;
				TailOneDampingHz = 9800.0;
				TailTwoDampingHz = 11200.0;
				ReverbEqGainsDb[0] = -4.0; ReverbEqGainsDb[1] = 0.5; ReverbEqGainsDb[2] = 2.0;
				break;
			case "airy":
				ReflectionsLowpassHz = 16500.0;
				TailOneDampingHz = 13500.0;
				TailTwoDampingHz = 15200.0;
				ReverbEqGainsDb[0] = -3.5; ReverbEqGainsDb[1] = -0.5; ReverbEqGainsDb[2] = 4.0;
				break;
			default: // clean
				ReflectionsLowpassHz = 6800.0;
				TailOneDampingHz = 5600.0;
				TailTwoDampingHz = 7400.0;
				ReverbEqGainsDb[0] = -2.5; ReverbEqGainsDb[1] = 0.0; ReverbEqGainsDb[2] = -1.0;
				break;
		}

		if (runAutoCut) RunAutoCutAnalysis();
		if (runUnmask) RunUnmaskAnalysis();
		Enabled = true;
		_eqDirty = true;
	}

	public void RunAutoCutAnalysis()
	{
		// Find dominant low/mid resonance in dry spectrum or apply clean acoustic mud reduction
		int peakIdx = 6;
		float peakVal = -120f;
		for (int i = 3; i < 16; i++)
		{
			if (_drySpectrumDb[i] > peakVal)
			{
				peakVal = _drySpectrumDb[i];
				peakIdx = i;
			}
		}
		bool hasAudio = peakVal > -58f;
		double cutFreq = hasAudio ? 20.0 * Math.Pow(1000.0, peakIdx / 31.0) : 285.0;
		PreEqEnabled = true;
		AutoCutEnabled = true;
		PreEqShapes[0] = NeoverbEqShape.HighPass;
		PreEqFreqs[0] = Math.Clamp(hasAudio ? Math.Max(75.0, cutFreq * 0.45) : 95.0, 20.0, 320.0);
		PreEqGainsDb[0] = 0.0;
		PreEqShapes[1] = NeoverbEqShape.Bell;
		PreEqFreqs[1] = Math.Clamp(cutFreq, 140.0, 900.0);
		PreEqGainsDb[1] = hasAudio ? -4.5 : -3.5;
		PreEqQs[1] = 1.4;
		_eqDirty = true;
	}

	public void RunUnmaskAnalysis()
	{
		// Find highest dry-vs-wet masking band in 250Hz..4kHz or apply vocal-presence unmasking dip
		int peakIdx = 14;
		float maxMask = 0f;
		for (int i = 10; i < 24; i++)
		{
			if (_maskingEnergy[i] > maxMask)
			{
				maxMask = _maskingEnergy[i];
				peakIdx = i;
			}
		}
		bool hasMask = maxMask > 0.05f;
		double maskFreq = hasMask ? 20.0 * Math.Pow(1000.0, peakIdx / 31.0) : 1450.0;
		ReverbEqEnabled = true;
		UnmaskEnabled = true;
		ReverbEqShapes[0] = NeoverbEqShape.LowShelf;
		ReverbEqFreqs[0] = 180.0;
		ReverbEqGainsDb[0] = -3.5;
		ReverbEqShapes[1] = NeoverbEqShape.Bell;
		ReverbEqFreqs[1] = Math.Clamp(maskFreq, 300.0, 4200.0);
		ReverbEqGainsDb[1] = hasMask ? -4.0 : -2.8;
		ReverbEqQs[1] = 1.1;
		_eqDirty = true;
	}

	/// <summary>
	/// 计算三角混合垫三个顶点（Top: Reflections, BottomLeft: Tail 1, BottomRight: Tail 2）的归一化权重。
	/// </summary>
	public (double ReflWeight, double PlateWeight, double HallWeight) GetBlendWeights()
	{
		double y = Math.Clamp(BlendY, 0.0, 1.0);
		double x = Math.Clamp(BlendX, 0.0, 1.0);
		double wRefl = ReflectionsBypass ? 0.0 : Math.Clamp(1.0 - y, 0.0, 1.0);
		double bottomSpan = y;
		double wHall = TailTwoBypass ? 0.0 : Math.Clamp(bottomSpan * x, 0.0, 1.0);
		double wPlate = TailOneBypass ? 0.0 : Math.Clamp(bottomSpan * (1.0 - x), 0.0, 1.0);
		double sum = wRefl + wPlate + wHall;
		if (sum <= 1e-6) return (0.0, 0.0, 0.0);
		return (wRefl / sum, wPlate / sum, wHall / sum);
	}

	private static FurinaPlayerFilterType MapShape(NeoverbEqShape shape) => shape switch
	{
		NeoverbEqShape.HighPass => FurinaPlayerFilterType.HighPass,
		NeoverbEqShape.Bell => FurinaPlayerFilterType.Peaking,
		NeoverbEqShape.HighShelf => FurinaPlayerFilterType.HighShelf,
		NeoverbEqShape.LowPass => FurinaPlayerFilterType.LowPass,
		_ => FurinaPlayerFilterType.LowShelf
	};

	/// <summary>
	/// 计算 Pre EQ 或 Reverb EQ 在指定频率 (Hz) 的总合成幅频响应 (dB)，供工作室级 EQ 曲线绘制使用。
	/// </summary>
	public double EvaluateEqMagnitudeDb(bool isReverbEq, double freqHz)
	{
		double sr = Math.Max(8000.0, _sampleRate);
		double f = Math.Clamp(freqHz, 15.0, sr * 0.48);
		double totalDb = 0.0;
		var freqs = isReverbEq ? ReverbEqFreqs : PreEqFreqs;
		var gains = isReverbEq ? ReverbEqGainsDb : PreEqGainsDb;
		var qs = isReverbEq ? ReverbEqQs : PreEqQs;
		var shapes = isReverbEq ? ReverbEqShapes : PreEqShapes;
		bool eqOn = isReverbEq ? ReverbEqEnabled : PreEqEnabled;

		if (eqOn)
		{
			for (int i = 0; i < 3; i++)
			{
				totalDb += ComputeBiquadMagDb(MapShape(shapes[i]), freqs[i], gains[i], qs[i], f, sr);
			}
		}

		if (!isReverbEq && AutoCutEnabled && AutoCutAmountPct > 0.5)
		{
			double cutGain = -4.2 * Math.Clamp(AutoCutAmountPct / 100.0, 0.0, 1.0);
			totalDb += ComputeBiquadMagDb(FurinaPlayerFilterType.Peaking, 310.0, cutGain, 1.15, f, sr);
		}
		else if (isReverbEq && UnmaskEnabled && UnmaskAmountPct > 0.5)
		{
			double umGain = -3.8 * Math.Clamp(UnmaskAmountPct / 100.0, 0.0, 1.0);
			totalDb += ComputeBiquadMagDb(FurinaPlayerFilterType.Peaking, 1600.0, umGain, 0.95, f, sr);
		}

		return Math.Clamp(totalDb, -28.0, 14.0);
	}

	private static double ComputeBiquadMagDb(FurinaPlayerFilterType type, double f0, double gainDb, double q, double evalHz, double sr)
	{
		double cf = Math.Clamp(f0, 10.0, sr * 0.48);
		double safeQ = Math.Max(0.1, q);
		double g = Math.Clamp(gainDb, -24.0, 12.0);
		double w0 = 2.0 * Math.PI * cf / sr;
		double cosW0 = Math.Cos(w0);
		double sinW0 = Math.Sin(w0);
		double alpha = sinW0 / (2.0 * safeQ);
		double aLin = Math.Pow(10.0, g / 40.0);

		double b0, b1, b2, a0, a1, a2;
		switch (type)
		{
			case FurinaPlayerFilterType.LowPass:
				b0 = (1.0 - cosW0) * 0.5; b1 = 1.0 - cosW0; b2 = b0;
				a0 = 1.0 + alpha; a1 = -2.0 * cosW0; a2 = 1.0 - alpha;
				break;
			case FurinaPlayerFilterType.HighPass:
				b0 = (1.0 + cosW0) * 0.5; b1 = -(1.0 + cosW0); b2 = b0;
				a0 = 1.0 + alpha; a1 = -2.0 * cosW0; a2 = 1.0 - alpha;
				break;
			case FurinaPlayerFilterType.LowShelf:
			{
				double sq = 2.0 * Math.Sqrt(aLin) * alpha;
				b0 = aLin * ((aLin + 1.0) - (aLin - 1.0) * cosW0 + sq);
				b1 = 2.0 * aLin * ((aLin - 1.0) - (aLin + 1.0) * cosW0);
				b2 = aLin * ((aLin + 1.0) - (aLin - 1.0) * cosW0 - sq);
				a0 = (aLin + 1.0) + (aLin - 1.0) * cosW0 + sq;
				a1 = -2.0 * ((aLin - 1.0) + (aLin + 1.0) * cosW0);
				a2 = (aLin + 1.0) + (aLin - 1.0) * cosW0 - sq;
				break;
			}
			case FurinaPlayerFilterType.HighShelf:
			{
				double sq = 2.0 * Math.Sqrt(aLin) * alpha;
				b0 = aLin * ((aLin + 1.0) + (aLin - 1.0) * cosW0 + sq);
				b1 = -2.0 * aLin * ((aLin - 1.0) + (aLin + 1.0) * cosW0);
				b2 = aLin * ((aLin + 1.0) + (aLin - 1.0) * cosW0 - sq);
				a0 = (aLin + 1.0) - (aLin - 1.0) * cosW0 + sq;
				a1 = 2.0 * ((aLin - 1.0) - (aLin + 1.0) * cosW0);
				a2 = (aLin + 1.0) - (aLin - 1.0) * cosW0 - sq;
				break;
			}
			default: // Peaking
				b0 = 1.0 + alpha * aLin; b1 = -2.0 * cosW0; b2 = 1.0 - alpha * aLin;
				a0 = 1.0 + alpha / aLin; a1 = -2.0 * cosW0; a2 = 1.0 - alpha / aLin;
				break;
		}

		double w = 2.0 * Math.PI * evalHz / sr;
		double cosW = Math.Cos(w);
		double sinW = Math.Sin(w);
		double cos2W = Math.Cos(2.0 * w);
		double sin2W = Math.Sin(2.0 * w);

		double numRe = b0 + b1 * cosW + b2 * cos2W;
		double numIm = -(b1 * sinW + b2 * sin2W);
		double denRe = a0 + a1 * cosW + a2 * cos2W;
		double denIm = -(a1 * sinW + a2 * sin2W);

		double magSq = (numRe * numRe + numIm * numIm) / Math.Max(1e-18, denRe * denRe + denIm * denIm);
		return 10.0 * Math.Log10(Math.Max(1e-12, magSq));
	}

	private void RefreshFiltersLocked()
	{
		for (int i = 0; i < 3; i++)
		{
			_preEqFilters[i].FilterType = MapShape(PreEqShapes[i]);
			_preEqFilters[i].FrequencyHz = Math.Clamp(PreEqFreqs[i], 20.0, _sampleRate * 0.45);
			_preEqFilters[i].GainDb = Math.Clamp(PreEqGainsDb[i], -24.0, 12.0);
			_preEqFilters[i].Q = Math.Clamp(PreEqQs[i], 0.25, 8.0);
			_preEqFilters[i].UpdateCoefficients(_sampleRate);

			_revEqFilters[i].FilterType = MapShape(ReverbEqShapes[i]);
			_revEqFilters[i].FrequencyHz = Math.Clamp(ReverbEqFreqs[i], 20.0, _sampleRate * 0.45);
			_revEqFilters[i].GainDb = Math.Clamp(ReverbEqGainsDb[i], -24.0, 12.0);
			_revEqFilters[i].Q = Math.Clamp(ReverbEqQs[i], 0.25, 8.0);
			_revEqFilters[i].UpdateCoefficients(_sampleRate);
		}

		_autoCutFilter.FilterType = FurinaPlayerFilterType.Peaking;
		_autoCutFilter.FrequencyHz = 310.0;
		_autoCutFilter.GainDb = -4.2 * Math.Clamp(AutoCutAmountPct / 100.0, 0.0, 1.0);
		_autoCutFilter.Q = 1.15;
		_autoCutFilter.Enabled = true;
		_autoCutFilter.UpdateCoefficients(_sampleRate);

		_unmaskFilter.FilterType = FurinaPlayerFilterType.Peaking;
		_unmaskFilter.FrequencyHz = 1600.0;
		_unmaskFilter.GainDb = -3.8 * Math.Clamp(UnmaskAmountPct / 100.0, 0.0, 1.0);
		_unmaskFilter.Q = 0.95;
		_unmaskFilter.Enabled = true;
		_unmaskFilter.UpdateCoefficients(_sampleRate);

		double smoothNorm = Math.Clamp(SmoothPct / 100.0, 0.0, 1.0);
		_smoothLpFilter.FilterType = FurinaPlayerFilterType.LowPass;
		_smoothLpFilter.FrequencyHz = 14000.0 - smoothNorm * 7500.0;
		_smoothLpFilter.Q = 0.707;
		_smoothLpFilter.Enabled = true;
		_smoothLpFilter.UpdateCoefficients(_sampleRate);

		_reflLpFilter.FilterType = FurinaPlayerFilterType.LowPass;
		_reflLpFilter.FrequencyHz = Math.Clamp(ReflectionsLowpassHz, 100.0, _sampleRate * 0.47);
		_reflLpFilter.Q = 0.707;
		_reflLpFilter.Enabled = true;
		_reflLpFilter.UpdateCoefficients(_sampleRate);

		_eqDirty = false;
	}

	public void ProcessInterleaved(float[] buffer, int offset, int count, int channels)
	{
		if (!Enabled || count <= 0 || channels <= 0) return;

		lock (_lock)
		{
			if (_eqDirty) RefreshFiltersLocked();

			double wet = Math.Clamp(DryWetPct / 100.0, 0.0, 1.0);
			if (wet <= 0.0005) return;
			double dry = 1.0 - wet * 0.55;
			double levelGain = Math.Pow(10.0, Math.Clamp(LevelDb, -24.0, 6.0) / 20.0);

			var (wRefl, wPlate, wHall) = GetBlendWeights();

			double srRatio = _sampleRate / 44100.0;
			double effectivePreDelayMs = PreDelaySyncTempo
				? ResolveSyncNoteSeconds(PreDelaySyncNote, HostBpm) * 1000.0
				: PreDelayMs;
			int preDelaySamples = Math.Clamp((int)(effectivePreDelayMs * 0.001 * _sampleRate), 0, _preDelayBufL.Length - 2);

			double reflScale = 0.35 + (Math.Clamp(_reflectionsTimeMs, 1.0, 200.0) / 140.0) * 1.1 + (Math.Clamp(ReflectionsSize, 1.0, 100.0) / 100.0) * 0.45;
			double reflDiff = Math.Clamp(ReflectionsDiffusion / 100.0, 0.0, 1.0);
			double reflAngleCross = Math.Clamp(ReflectionsAngle / 100.0, 0.0, 1.0) * 0.35;

			double tailOneFlavorScale = TailOneType switch
			{
				NeoverbTailOneType.Room => 0.72,
				NeoverbTailOneType.MediumChamber => 0.90,
				_ => 1.0
			};
			double plateDecay = TailOneSyncTempo
				? Math.Clamp(ResolveSyncNoteSeconds(TailOneSyncNote, HostBpm), 0.2, 6.0)
				: Math.Clamp(PlateSpace, 0.2, 6.0);
			double plateSizeMult = 0.78 + Math.Clamp(TailOneSize / 100.0, 0.01, 1.0) * 0.55;

			double hallFlavorScale = TailTwoType == NeoverbTailTwoType.LargeChamber ? 0.84 : 1.05;
			double hallDecay = TailTwoSyncTempo
				? Math.Clamp(ResolveSyncNoteSeconds(TailTwoSyncNote, HostBpm), 0.4, 12.0)
				: Math.Clamp(HallSpace, 0.4, 12.0);
			double hallSizeMult = 0.80 + Math.Clamp(TailTwoSize / 100.0, 0.01, 1.0) * 0.55;

			double avgPlateLen = 2088.0 * srRatio * tailOneFlavorScale * plateSizeMult;
			float plateFb = (float)Math.Clamp(Math.Pow(0.001, avgPlateLen / (plateDecay * _sampleRate)), 0.35, 0.968);
			double avgHallLen = 2984.0 * srRatio * hallFlavorScale * hallSizeMult;
			float hallFb = (float)Math.Clamp(Math.Pow(0.001, avgHallLen / (hallDecay * _sampleRate)), 0.40, 0.978);

			float plateDamp = (float)Math.Clamp(1.0 - (TailOneDampingHz / 20000.0) * 0.78, 0.06, 0.82);
			float hallDamp = (float)Math.Clamp(1.0 - (TailTwoDampingHz / 20000.0) * 0.78, 0.06, 0.82);
			float plateDiffMix = (float)(0.25 + 0.75 * Math.Clamp(TailOneDiffusion / 100.0, 0.0, 1.0));
			float hallDiffMix = (float)(0.25 + 0.75 * Math.Clamp(TailTwoDiffusion / 100.0, 0.0, 1.0));
			float plateAtkAlpha = (float)(1.0 / Math.Max(1.0, (TailOneAttackPct * 0.004 * _sampleRate) + 1.0));
			float hallAtkAlpha = (float)(1.0 / Math.Max(1.0, (TailTwoAttackPct * 0.006 * _sampleRate) + 1.0));

			double modDepth = Math.Clamp(ModDepthPct / 100.0, 0.0, 1.0) * 14.0 * srRatio;
			double modInc = 2.0 * Math.PI * Math.Clamp(ModRateHz, 0.05, 5.0) / _sampleRate;
			double smoothNorm = SmoothEnabled ? Math.Clamp(SmoothPct / 100.0, 0.0, 1.0) : 0.0;

			int preLen = _preDelayBufL.Length;
			int reflLen = _reflBufL.Length;
			float peakL = 0f, peakR = 0f;
			float dryLowAcc = 0f, dryMidAcc = 0f, dryHighAcc = 0f;
			float wetLowAcc = 0f, wetMidAcc = 0f, wetHighAcc = 0f;
			int frameCount = 0;

			for (int i = offset; i < offset + count; i += channels)
			{
				float inL = buffer[i];
				float inR = channels > 1 && i + 1 < offset + count ? buffer[i + 1] : inL;

				// 1. Pre EQ + Auto Cut on reverb send
				float sendL = inL;
				float sendR = inR;
				if (PreEqEnabled)
				{
					for (int b = 0; b < 3; b++)
					{
						sendL = _preEqFilters[b].ProcessSample(sendL, 0);
						sendR = _preEqFilters[b].ProcessSample(sendR, 1);
					}
				}
				if (AutoCutEnabled && AutoCutAmountPct > 0.5)
				{
					sendL = _autoCutFilter.ProcessSample(sendL, 0);
					sendR = _autoCutFilter.ProcessSample(sendR, 1);
				}

				// 2. Smooth transient ducking/softening on reverb input
				if (smoothNorm > 0.01)
				{
					float peak = Math.Max(Math.Abs(sendL), Math.Abs(sendR));
					_envAttackState = _envAttackState * 0.992f + peak * 0.008f;
					float crest = peak / Math.Max(0.002f, _envAttackState);
					if (crest > 2.2f)
					{
						float soft = 1.0f / (1.0f + (float)smoothNorm * 0.35f * (crest - 2.2f));
						sendL *= soft;
						sendR *= soft;
					}
					sendL = _smoothLpFilter.ProcessSample(sendL, 0);
					sendR = _smoothLpFilter.ProcessSample(sendR, 1);
				}

				// 3. Pre-Delay
				_preDelayBufL[_preDelayPos] = sendL;
				_preDelayBufR[_preDelayPos] = sendR;
				int readPd = _preDelayPos - preDelaySamples;
				if (readPd < 0) readPd += preLen;
				float pdL = _preDelayBufL[readPd];
				float pdR = _preDelayBufR[readPd];
				_preDelayPos = (_preDelayPos + 1) % preLen;

				// Modulation LFO
				_lfoPhase += modInc;
				if (_lfoPhase >= 2.0 * Math.PI)
				{
					_lfoPhase -= 2.0 * Math.PI;
					_rng ^= _rng << 13;
					_rng ^= _rng >> 17;
					_rng ^= _rng << 5;
					_modRandTarget = ((_rng & 0xFFFF) / 32768.0) - 1.0;
				}
				_modRandCurr = _modRandCurr * 0.9992 + _modRandTarget * 0.0008;
				double lfoVal = ModMode == NeoverbModMode.Sine ? Math.Sin(_lfoPhase) : _modRandCurr;

				// 4. Engine A: Early Reflections (multi-tap + angle cross + LP tone)
				float reflOutL = 0f, reflOutR = 0f;
				_reflBufL[_reflPos] = pdL;
				_reflBufR[_reflPos] = pdR;
				if (!ReflectionsBypass && wRefl > 0.0001)
				{
					int activeTaps = Math.Clamp(3 + (int)(reflDiff * 5.0), 3, ReflTapsL.Length);
					for (int t = 0; t < activeTaps; t++)
					{
						int offL = (int)(ReflTapsL[t] * srRatio * reflScale);
						int offR = (int)(ReflTapsR[t] * srRatio * reflScale);
						int idxL = (_reflPos - offL) % reflLen; if (idxL < 0) idxL += reflLen;
						int idxR = (_reflPos - offR) % reflLen; if (idxR < 0) idxR += reflLen;
						float g = 0.24f / (1f + t * 0.28f);
						reflOutL += _reflBufL[idxL] * g;
						reflOutR += _reflBufR[idxR] * g;
					}
					float crossL = (float)(reflOutL * (1.0 - reflAngleCross) + reflOutR * reflAngleCross);
					float crossR = (float)(reflOutR * (1.0 - reflAngleCross) + reflOutL * reflAngleCross);
					reflOutL = _reflLpFilter.ProcessSample(crossL, 0);
					reflOutR = _reflLpFilter.ProcessSample(crossR, 1);
				}
				_reflPos = (_reflPos + 1) % reflLen;

				// 5. Engine B: Tail One 4x4 Hadamard FDN
				float plateOutL = 0f, plateOutR = 0f;
				if (!TailOneBypass && wPlate > 0.0001)
				{
					float pMul = (float)(srRatio * tailOneFlavorScale * plateSizeMult);
					float plateTap0 = ReadFdnLine(_plateBuf[0], _platePos[0], (int)(PlatePrimeSamples[0] * pMul));
					float plateTap1 = ReadFdnLine(_plateBuf[1], _platePos[1], (int)(PlatePrimeSamples[1] * pMul));
					float plateTap2 = ReadFdnLine(_plateBuf[2], _platePos[2], (int)(PlatePrimeSamples[2] * pMul + lfoVal * modDepth * 0.6));
					float plateTap3 = ReadFdnLine(_plateBuf[3], _platePos[3], (int)(PlatePrimeSamples[3] * pMul - lfoVal * modDepth * 0.6));
					HadamardMix(pdL * 0.35f, pdR * 0.35f, plateFb, plateDamp, plateDiffMix,
						ref plateTap0, ref plateTap1, ref plateTap2, ref plateTap3,
						_plateBuf, _platePos, _plateLpState);
					_tailOneEnv += (1f - _tailOneEnv) * plateAtkAlpha;
					plateOutL = (plateTap0 + plateTap2) * 0.52f * _tailOneEnv;
					plateOutR = (plateTap1 + plateTap3) * 0.52f * _tailOneEnv;
				}

				// 6. Engine C: Tail Two 4x4 Hadamard FDN
				float hallOutL = 0f, hallOutR = 0f;
				if (!TailTwoBypass && wHall > 0.0001)
				{
					float hMul = (float)(srRatio * hallFlavorScale * hallSizeMult);
					float hallTap0 = ReadFdnLine(_hallBuf[0], _hallPos[0], (int)(HallPrimeSamples[0] * hMul + lfoVal * modDepth));
					float hallTap1 = ReadFdnLine(_hallBuf[1], _hallPos[1], (int)(HallPrimeSamples[1] * hMul - lfoVal * modDepth * 0.8));
					float hallTap2 = ReadFdnLine(_hallBuf[2], _hallPos[2], (int)(HallPrimeSamples[2] * hMul));
					float hallTap3 = ReadFdnLine(_hallBuf[3], _hallPos[3], (int)(HallPrimeSamples[3] * hMul + lfoVal * modDepth * 0.5));
					HadamardMix(pdL * 0.35f, pdR * 0.35f, hallFb, hallDamp, hallDiffMix,
						ref hallTap0, ref hallTap1, ref hallTap2, ref hallTap3,
						_hallBuf, _hallPos, _hallLpState);
					_tailTwoEnv += (1f - _tailTwoEnv) * hallAtkAlpha;
					hallOutL = (hallTap0 - hallTap3) * 0.52f * _tailTwoEnv;
					hallOutR = (hallTap1 + hallTap2) * 0.52f * _tailTwoEnv;
				}

				// 7. Triangular Blend Pad mix
				float wetL = (float)(reflOutL * wRefl + plateOutL * wPlate + hallOutL * wHall);
				float wetR = (float)(reflOutR * wRefl + plateOutR * wPlate + hallOutR * wHall);

				// 8. Reverb EQ + Unmask shaping on wet signal
				if (ReverbEqEnabled)
				{
					for (int b = 0; b < 3; b++)
					{
						wetL = _revEqFilters[b].ProcessSample(wetL, 0);
						wetR = _revEqFilters[b].ProcessSample(wetR, 1);
					}
					if (UnmaskEnabled && UnmaskAmountPct > 0.5)
					{
						wetL = _unmaskFilter.ProcessSample(wetL, 0);
						wetR = _unmaskFilter.ProcessSample(wetR, 1);
					}
				}

				float outL = (float)((inL * dry + wetL * wet) * levelGain);
				float outR = (float)((inR * dry + wetR * wet) * levelGain);
				float clampedL = Math.Clamp(outL, -1.5f, 1.5f);
				float clampedR = Math.Clamp(outR, -1.5f, 1.5f);
				buffer[i] = clampedL;
				if (channels > 1 && i + 1 < offset + count)
				{
					buffer[i + 1] = clampedR;
				}

				peakL = Math.Max(peakL, Math.Abs(clampedL));
				peakR = Math.Max(peakR, Math.Abs(clampedR));

				// Lightweight 3-band energy tracking for live EQ spectrum & masking visualizer
				float dryM = 0.5f * (inL + inR);
				float wetM = 0.5f * (wetL + wetR) * (float)wet;
				_bandLpStateDry = _bandLpStateDry * 0.96f + dryM * 0.04f;
				_bandBpStateDry = _bandBpStateDry * 0.80f + (dryM - _bandLpStateDry) * 0.20f;
				float dryHi = dryM - _bandLpStateDry - _bandBpStateDry;
				dryLowAcc += _bandLpStateDry * _bandLpStateDry;
				dryMidAcc += _bandBpStateDry * _bandBpStateDry;
				dryHighAcc += dryHi * dryHi;

				_bandLpStateWet = _bandLpStateWet * 0.96f + wetM * 0.04f;
				_bandBpStateWet = _bandBpStateWet * 0.80f + (wetM - _bandLpStateWet) * 0.20f;
				float wetHi = wetM - _bandLpStateWet - _bandBpStateWet;
				wetLowAcc += _bandLpStateWet * _bandLpStateWet;
				wetMidAcc += _bandBpStateWet * _bandBpStateWet;
				wetHighAcc += wetHi * wetHi;
				frameCount++;
			}

			_lastOutPeakL = _lastOutPeakL * 0.72f + peakL * 0.28f;
			_lastOutPeakR = _lastOutPeakR * 0.72f + peakR * 0.28f;
			if (frameCount > 0)
			{
				float inv = 1f / frameCount;
				float dLo = (float)(10.0 * Math.Log10(Math.Max(1e-8f, dryLowAcc * inv)));
				float dMd = (float)(10.0 * Math.Log10(Math.Max(1e-8f, dryMidAcc * inv)));
				float dHi = (float)(10.0 * Math.Log10(Math.Max(1e-8f, dryHighAcc * inv)));
				float wLo = (float)(10.0 * Math.Log10(Math.Max(1e-8f, wetLowAcc * inv)));
				float wMd = (float)(10.0 * Math.Log10(Math.Max(1e-8f, wetMidAcc * inv)));
				float wHi = (float)(10.0 * Math.Log10(Math.Max(1e-8f, wetHighAcc * inv)));

				for (int k = 0; k < 32; k++)
				{
					float t = k / 31f;
					float dDb = t < 0.35f
						? dLo + (dMd - dLo) * (t / 0.35f)
						: dMd + (dHi - dMd) * ((t - 0.35f) / 0.65f);
					float wDb = t < 0.35f
						? wLo + (wMd - wLo) * (t / 0.35f)
						: wMd + (wHi - wMd) * ((t - 0.35f) / 0.65f);
					_drySpectrumDb[k] = _drySpectrumDb[k] * 0.7f + Math.Clamp(dDb, -72f, 0f) * 0.3f;
					_wetSpectrumDb[k] = _wetSpectrumDb[k] * 0.7f + Math.Clamp(wDb, -72f, 0f) * 0.3f;
					float diff = Math.Max(0f, 1f - Math.Abs(_drySpectrumDb[k] - _wetSpectrumDb[k]) / 18f);
					float levelGate = _wetSpectrumDb[k] > -50f && _drySpectrumDb[k] > -50f ? 1f : 0f;
					_maskingEnergy[k] = _maskingEnergy[k] * 0.75f + (diff * levelGate) * 0.25f;
				}
			}
		}
	}

	private static float ReadFdnLine(float[] line, int writePos, int delaySamples)
	{
		int len = line.Length;
		int d = Math.Clamp(delaySamples, 8, len - 2);
		int r = writePos - d;
		if (r < 0) r += len;
		return line[r];
	}

	private static void HadamardMix(
		float inL, float inR, float fb, float damp, float diffMix,
		ref float t0, ref float t1, ref float t2, ref float t3,
		float[][] bufs, int[] pos, float[] lp)
	{
		lp[0] = lp[0] * damp + t0 * (1f - damp);
		lp[1] = lp[1] * damp + t1 * (1f - damp);
		lp[2] = lp[2] * damp + t2 * (1f - damp);
		lp[3] = lp[3] * damp + t3 * (1f - damp);

		float x0 = lp[0], x1 = lp[1], x2 = lp[2], x3 = lp[3];
		const float inv2 = 0.5f;
		float m0 = (x0 + x1 + x2 + x3) * inv2 * fb;
		float m1 = (x0 - x1 + x2 - x3) * inv2 * fb;
		float m2 = (x0 + x1 - x2 - x3) * inv2 * fb;
		float m3 = (x0 - x1 - x2 + x3) * inv2 * fb;

		float d = diffMix;
		float o0 = m0 * d + x0 * fb * (1f - d);
		float o1 = m1 * d + x1 * fb * (1f - d);
		float o2 = m2 * d + x2 * fb * (1f - d);
		float o3 = m3 * d + x3 * fb * (1f - d);

		WriteLine(bufs[0], ref pos[0], o0 + inL);
		WriteLine(bufs[1], ref pos[1], o1 + inR);
		WriteLine(bufs[2], ref pos[2], o2 + inL);
		WriteLine(bufs[3], ref pos[3], o3 + inR);
	}

	private static void WriteLine(float[] line, ref int pos, float val)
	{
		line[pos] = Math.Clamp(val, -2f, 2f);
		pos = (pos + 1) % line.Length;
	}
}
