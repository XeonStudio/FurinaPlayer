using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace FurinaPlayer.Audio.Vst3;

[ComVisible(true)]
[ClassInterface(ClassInterfaceType.None)]
internal sealed class Vst3AttributeListImpl : IAttributeListCom, IDisposable
{
	private readonly Dictionary<string, object> _data = new Dictionary<string, object>(StringComparer.Ordinal);
	private readonly Dictionary<string, GCHandle> _pinnedHandles = new Dictionary<string, GCHandle>(StringComparer.Ordinal);

	~Vst3AttributeListImpl()
	{
		DisposeInternal();
	}

	public void Dispose()
	{
		DisposeInternal();
		GC.SuppressFinalize(this);
	}

	private void DisposeInternal()
	{
		lock (_data)
		{
			foreach (GCHandle handle in _pinnedHandles.Values)
			{
				if (handle.IsAllocated)
				{
					try { handle.Free(); } catch { }
				}
			}
			_pinnedHandles.Clear();
			_data.Clear();
		}
	}

	private void FreePinnedHandleLocked(string key)
	{
		if (_pinnedHandles.Remove(key, out GCHandle handle) && handle.IsAllocated)
		{
			try { handle.Free(); } catch { }
		}
	}

	public int SetInt(nint id, long value)
	{
		string key = ReadId(id);
		lock (_data)
		{
			FreePinnedHandleLocked(key);
			_data[key] = value;
		}
		return 0;
	}

	public int GetInt(nint id, out long value)
	{
		lock (_data)
		{
			if (_data.TryGetValue(ReadId(id), out object value2) && value2 is long num)
			{
				value = num;
				return 0;
			}
		}
		value = 0L;
		return 1;
	}

	public int SetFloat(nint id, double value)
	{
		string key = ReadId(id);
		lock (_data)
		{
			FreePinnedHandleLocked(key);
			_data[key] = value;
		}
		return 0;
	}

	public int GetFloat(nint id, out double value)
	{
		lock (_data)
		{
			if (_data.TryGetValue(ReadId(id), out object value2) && value2 is double num)
			{
				value = num;
				return 0;
			}
		}
		value = 0.0;
		return 1;
	}

	public int SetString(nint id, nint str)
	{
		try
		{
			List<char> list = new List<char>();
			for (int i = 0; i < 511; i++)
			{
				char c = (char)Marshal.ReadInt16(str, i * 2);
				if (c == '\0')
				{
					break;
				}
				list.Add(c);
			}
			string key = ReadId(id);
			lock (_data)
			{
				FreePinnedHandleLocked(key);
				_data[key] = new string(list.ToArray());
			}
		}
		catch
		{
		}
		return 0;
	}

	public int GetString(nint id, nint str, uint sizeInBytes)
	{
		try
		{
			string s;
			lock (_data)
			{
				if (!_data.TryGetValue(ReadId(id), out object value) || !(value is string text))
				{
					return 1;
				}
				s = text;
			}
			byte[] array = Encoding.Unicode.GetBytes(s);
			int num = (int)(sizeInBytes - 2);
			if (array.Length > num)
			{
				array = array[..num];
			}
			Marshal.Copy(array, 0, str, array.Length);
			Marshal.WriteInt16(str, array.Length, 0);
			return 0;
		}
		catch
		{
			return 1;
		}
	}

	public int SetBinary(nint id, nint data, uint sizeInBytes)
	{
		try
		{
			byte[] array = new byte[sizeInBytes];
			Marshal.Copy(data, array, 0, (int)sizeInBytes);
			string key = ReadId(id);
			lock (_data)
			{
				FreePinnedHandleLocked(key);
				_data[key] = array;
			}
			return 0;
		}
		catch
		{
			return 1;
		}
	}

	public int GetBinary(nint id, out nint data, out uint sizeInBytes)
	{
		data = IntPtr.Zero;
		sizeInBytes = 0u;
		string key = ReadId(id);
		lock (_data)
		{
			if (_data.TryGetValue(key, out object value) && value is byte[] array)
			{
				if (_pinnedHandles.TryGetValue(key, out GCHandle existing) && existing.IsAllocated)
				{
					data = existing.AddrOfPinnedObject();
				}
				else
				{
					GCHandle handle = GCHandle.Alloc(array, GCHandleType.Pinned);
					_pinnedHandles[key] = handle;
					data = handle.AddrOfPinnedObject();
				}
				sizeInBytes = (uint)array.Length;
			}
		}
		return (data == IntPtr.Zero) ? 1 : 0;
	}

	private static string ReadId(nint id)
	{
		List<byte> list = new List<byte>();
		for (int i = 0; i < 127; i++)
		{
			byte b = Marshal.ReadByte(id, i);
			if (b == 0)
			{
				break;
			}
			list.Add(b);
		}
		return Encoding.ASCII.GetString(list.ToArray());
	}
}
