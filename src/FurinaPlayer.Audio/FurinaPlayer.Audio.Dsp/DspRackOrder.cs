using System;
using System.Collections.Generic;
using System.Linq;
using FurinaPlayer.Core.Services;

namespace FurinaPlayer.Audio.Dsp;

public enum DspRackModuleId
{
	Equalizer = 0,
	Convolution = 1,
	ReplayGain = 2,
	Compressor = 3,
	Crossfeed = 4,
	StereoField = 5,
	ChannelMatrix = 6,
	Headroom = 7,
	Resampler = 8,
	SdmModulator = 9,
	MultibandCompressor = 10,
	DeEsser = 11,
	Limiter = 12,
	VirtualStage = 13
}

public sealed class DspRackOrder
{
	public static readonly DspRackModuleId[] DefaultOrder =
	{
		DspRackModuleId.ReplayGain,
		DspRackModuleId.Equalizer,
		DspRackModuleId.Convolution,
		DspRackModuleId.Compressor,
		DspRackModuleId.MultibandCompressor,
		DspRackModuleId.Crossfeed,
		DspRackModuleId.StereoField,
		DspRackModuleId.ChannelMatrix,
		DspRackModuleId.Headroom,
		DspRackModuleId.Resampler,
		DspRackModuleId.SdmModulator,
		DspRackModuleId.DeEsser,
		DspRackModuleId.Limiter,
		DspRackModuleId.VirtualStage
	};

	private readonly List<DspRackModuleId> _order = new();
	private readonly Dictionary<DspRackModuleId, bool> _bypassed = new();
	private readonly object _lock = new();

	public IReadOnlyList<DspRackModuleId> Order
	{
		get
		{
			lock (_lock) return _order.ToList();
		}
	}

	public DspRackOrder()
	{
		ResetToDefault();
	}

	public void ResetToDefault()
	{
		lock (_lock)
		{
			_order.Clear();
			_order.AddRange(DefaultOrder);
			foreach (var mod in DefaultOrder)
			{
				_bypassed[mod] = false;
			}
		}
	}

	public void SetOrder(IEnumerable<DspRackModuleId> order)
	{
		if (order == null) return;
		lock (_lock)
		{
			var list = order.Distinct().ToList();
			// Add any missing modules at the end
			foreach (var mod in DefaultOrder)
			{
				if (!list.Contains(mod))
				{
					list.Add(mod);
				}
			}
			_order.Clear();
			_order.AddRange(list);
		}
	}

	public void SetBypassed(DspRackModuleId module, bool bypassed)
	{
		lock (_lock)
		{
			_bypassed[module] = bypassed;
		}
	}

	public bool IsBypassed(DspRackModuleId module)
	{
		lock (_lock)
		{
			return _bypassed.TryGetValue(module, out bool b) && b;
		}
	}

	public static string GetModuleName(DspRackModuleId module) => module switch
	{
		DspRackModuleId.Equalizer => Loc.T("EQ 均衡器 (10段/双二阶)"),
		DspRackModuleId.Convolution => Loc.T("房间校正 / 耳机 FIR 卷积"),
		DspRackModuleId.ReplayGain => Loc.T("ReplayGain 回放增益"),
		DspRackModuleId.Compressor => Loc.T("动态压缩器 (Soft-Knee)"),
		DspRackModuleId.Crossfeed => Loc.T("Crossfeed 双耳互馈 (Bauer)"),
		DspRackModuleId.StereoField => Loc.T("声场扩展 / M/S 平衡"),
		DspRackModuleId.ChannelMatrix => Loc.T("声道矩阵 (2x2 路由)"),
		DspRackModuleId.Headroom => Loc.T("Headroom 余量衰减"),
		DspRackModuleId.Resampler => Loc.T("升频采样转换 (最高 384kHz)"),
		DspRackModuleId.SdmModulator => Loc.T("PCM 转 DSD 调制器 (SDM)"),
		DspRackModuleId.MultibandCompressor => Loc.T("三频段动态压缩器 (FurinaPlayer Multiband)"),
		DspRackModuleId.DeEsser => Loc.T("动态去齿音 (FurinaPlayer De-Esser)"),
		DspRackModuleId.Limiter => Loc.T("安全真峰值限幅 (FurinaPlayer Limiter)"),
		DspRackModuleId.VirtualStage => Loc.T("虚拟声场与模拟音箱 (FurinaPlayer Virtual Stage)"),
		_ => module.ToString()
	};
}
