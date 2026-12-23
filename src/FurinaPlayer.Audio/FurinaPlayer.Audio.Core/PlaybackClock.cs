using System;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("FurinaPlayerDspTests")]

namespace FurinaPlayer.Audio.Core;

internal sealed class PlaybackClock
{
	private static readonly TimeSpan BackwardBlipTolerance = TimeSpan.FromSeconds(2.0);

	private readonly object _lock = new object();

	private TimeSpan _lastPosition;

	private bool _hasBaseline;

	private int _lowerStreakCount;

	private TimeSpan _lowerStreakFirstRaw;

	private TimeSpan _lowerStreakLastRaw;

	public TimeSpan LastPosition
	{
		get
		{
			lock (_lock)
			{
				return _lastPosition;
			}
		}
	}

	public void Reset(TimeSpan position)
	{
		lock (_lock)
		{
			_lastPosition = ((position < TimeSpan.Zero) ? TimeSpan.Zero : position);
			_hasBaseline = true;
			ResetLowerStreakLocked();
		}
	}

	public void Rebase(TimeSpan position)
	{
		lock (_lock)
		{
			_lastPosition = ((position < TimeSpan.Zero) ? TimeSpan.Zero : position);
			_hasBaseline = true;
			ResetLowerStreakLocked();
		}
	}

	public TimeSpan Guard(TimeSpan raw, bool seekPending)
	{
		if (raw < TimeSpan.Zero)
		{
			raw = TimeSpan.Zero;
		}
		lock (_lock)
		{
			if (!_hasBaseline)
			{
				_lastPosition = raw;
				_hasBaseline = true;
				ResetLowerStreakLocked();
				return raw;
			}
			if (seekPending)
			{
				_lastPosition = raw;
				ResetLowerStreakLocked();
				return raw;
			}
			if (raw < _lastPosition - BackwardBlipTolerance)
			{
				if (_lowerStreakCount == 0)
				{
					_lowerStreakFirstRaw = raw;
					_lowerStreakLastRaw = raw;
					_lowerStreakCount = 1;
					return _lastPosition;
				}
				_lowerStreakCount++;
				if (raw >= _lowerStreakLastRaw)
				{
					_lowerStreakLastRaw = raw;
				}
				if ((_lowerStreakCount >= 4 && raw > _lowerStreakFirstRaw) || _lowerStreakCount >= 6)
				{
					_lastPosition = raw;
					ResetLowerStreakLocked();
					return raw;
				}
				return _lastPosition;
			}
			_lastPosition = raw;
			ResetLowerStreakLocked();
			return raw;
		}
	}

	private void ResetLowerStreakLocked()
	{
		_lowerStreakCount = 0;
		_lowerStreakFirstRaw = TimeSpan.Zero;
		_lowerStreakLastRaw = TimeSpan.Zero;
	}
}
