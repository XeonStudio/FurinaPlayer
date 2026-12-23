using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using LibVLCSharp.Shared;
using FurinaPlayer.Audio.Dsp;

namespace FurinaPlayer.Audio.Decoders;

public sealed class LibVLCDecoder : IDisposable
{
	private LibVLC? _libVlc;

	private MediaPlayer? _player;

	private Media? _media;

	private double[]? _lastEqGains;

	public bool IsAvailable
	{
		get
		{
			if (_player != null) return true;
			return ResolveLibVlcDirectory() != null;
		}
	}

	public TimeSpan Position
	{
		get
		{
			long ms = _player?.Time ?? 0;
			return ms > 0 ? TimeSpan.FromMilliseconds(ms) : TimeSpan.Zero;
		}
	}

	public TimeSpan Duration
	{
		get
		{
			long ms = _player?.Length ?? 0;
			return ms > 0 ? TimeSpan.FromMilliseconds(ms) : TimeSpan.Zero;
		}
	}

	public int Volume
	{
		get
		{
			return _player?.Volume ?? 100;
		}
		set
		{
			if (_player != null)
			{
				_player.Volume = Math.Clamp(value, 0, 200);
			}
		}
	}

	public double Speed
	{
		get
		{
			return ((double?)_player?.Rate) ?? 1.0;
		}
		set
		{
			if (_player != null)
			{
				_player.SetRate((float)Math.Clamp(value, 0.5, 3.0));
			}
		}
	}

	public bool IsPlaying => _player?.IsPlaying ?? false;

	public event Action? EndReached;

	public event Action? EncounteredError;

	public bool Initialize(string? extraArgs = null)
	{
		try
		{
			string text = ResolveLibVlcDirectory();
			if (text != null)
			{
				LibVLCSharp.Shared.Core.Initialize(text);
			}
			else
			{
				LibVLCSharp.Shared.Core.Initialize();
			}
			string[] options = new string[4]
			{
				"--no-video",
				"--quiet",
				"--audio-time-stretch",
				extraArgs ?? string.Empty
			};
			_libVlc = new LibVLC(options);
			_player = new MediaPlayer(_libVlc);
			_player.EndReached += (object? _, EventArgs _) =>
			{
				EndReached?.Invoke();
			};
			_player.EncounteredError += (object? _, EventArgs _) =>
			{
				EncounteredError?.Invoke();
			};
			return true;
		}
		catch
		{
			_player?.Dispose();
			_player = null;
			_libVlc?.Dispose();
			_libVlc = null;
			return false;
		}
	}

	private static string? ResolveLibVlcDirectory()
	{
		string baseDirectory = AppContext.BaseDirectory;
		var candidates = new List<string>
		{
			Path.Combine(baseDirectory, "libvlc", "win-x64"),
			Path.Combine(baseDirectory, "libvlc", "win-x86"),
			Path.Combine(baseDirectory, "libvlc"),
			baseDirectory
		};

		// Also check parent directories if running from bin/Release/net8.0/...
		string? current = baseDirectory;
		for (int i = 0; i < 8 && current != null; i++)
		{
			candidates.Add(Path.Combine(current, "libvlc", "win-x64"));
			candidates.Add(Path.Combine(current, "libvlc"));
			current = Directory.GetParent(current)?.FullName;
		}
		try
		{
			string cwd = Environment.CurrentDirectory;
			if (!string.IsNullOrWhiteSpace(cwd))
			{
				candidates.Add(Path.Combine(cwd, "libvlc", "win-x64"));
				candidates.Add(Path.Combine(cwd, "libvlc"));
			}
		}
		catch
		{
		}

		foreach (string text in candidates)
		{
			try
			{
				if (File.Exists(Path.Combine(text, "libvlc.dll")))
				{
					return text;
				}
			}
			catch
			{
			}
		}
		return null;
	}

	public bool Open(string filePath, bool startPaused = false)
	{
		if ((_libVlc == null || _player == null) && !Initialize())
		{
			return false;
		}
		if (_libVlc == null || _player == null)
		{
			return false;
		}
		try
		{
			_media?.Dispose();
			bool isNetworkUrl = Uri.TryCreate(filePath, UriKind.Absolute, out Uri? uri) 
				&& (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == "rtsp" || uri.Scheme == "rtmp");
			FromType fromType = isNetworkUrl ? FromType.FromLocation : FromType.FromPath;
			_media = new Media(_libVlc, filePath, fromType);
			if (isNetworkUrl)
			{
				_media.AddOption(":network-caching=1200");
			}
			if (_lastEqGains != null)
			{
				SetEqGains(_lastEqGains);
			}
			_player.Play(_media);
			if (startPaused)
			{
				WaitUntilPlaying();
				_player.Pause();
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	public bool WaitUntilPlaying(int timeoutMs = 2000, CancellationToken cancellationToken = default)
	{
		if (_player == null || cancellationToken.IsCancellationRequested)
		{
			return false;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (stopwatch.ElapsedMilliseconds < timeoutMs && !cancellationToken.IsCancellationRequested)
		{
			try
			{
				if (_player.IsPlaying || _player.Time > 0)
				{
					return true;
				}
			}
			catch
			{
				return false;
			}
			if (cancellationToken.CanBeCanceled)
			{
				if (cancellationToken.WaitHandle.WaitOne(20))
				{
					return false;
				}
			}
			else
			{
				Thread.Sleep(20);
			}
		}
		if (cancellationToken.IsCancellationRequested)
		{
			return false;
		}
		try
		{
			return _player.Time > 0;
		}
		catch
		{
			return false;
		}
	}

	public void Play()
	{
		_player?.Play();
	}

	public void Pause()
	{
		if (_player != null && _player.IsPlaying)
		{
			_player.Pause();
		}
	}

	public void Stop()
	{
		_player?.Stop();
		_media?.Dispose();
		_media = null;
	}

	public bool Seek(TimeSpan position)
	{
		try
		{
			_player?.SeekTo(TimeSpan.FromMilliseconds(position.TotalMilliseconds));
			return true;
		}
		catch
		{
			return false;
		}
	}

	public void SetEqGains(double[] gains)
	{
		_lastEqGains = gains;
		if (_player == null || _libVlc == null)
		{
			return;
		}
		try
		{
			using var equalizer = new LibVLCSharp.Shared.Equalizer();
			equalizer.SetPreamp(0f);
			uint bandCount = equalizer.BandCount;
			for (uint num = 0u; num < bandCount; num++)
			{
				double num2 = equalizer.BandFrequency(num);
				double value = 0.0;
				double num3 = double.MaxValue;
				for (int i = 0; i < FurinaPlayer.Audio.Dsp.Equalizer.BandFrequencies.Length; i++)
				{
					double num4 = Math.Abs(FurinaPlayer.Audio.Dsp.Equalizer.BandFrequencies[i] - num2);
					if (num4 < num3)
					{
						num3 = num4;
						value = ((i < gains.Length) ? gains[i] : 0.0);
					}
				}
				equalizer.SetAmp((float)Math.Clamp(value, -12.0, 12.0), num);
			}
			_player.SetEqualizer(equalizer);
		}
		catch
		{
		}
	}

	public void Dispose()
	{
		_player?.Stop();
		_player?.Dispose();
		_player = null;
		_media?.Dispose();
		_media = null;
		_libVlc?.Dispose();
		_libVlc = null;
	}
}
