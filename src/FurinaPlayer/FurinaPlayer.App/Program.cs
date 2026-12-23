using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using System.Threading;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using WinRT;

namespace FurinaPlayer.App;

public static class Program
{
	[ModuleInitializer]
	internal static void InitializeDllProbing()
	{
		string dllDir = Path.Combine(AppContext.BaseDirectory, "dlls");
		if (Directory.Exists(dllDir))
		{
			AssemblyLoadContext.Default.Resolving += (_, assemblyName) =>
			{
				if (string.IsNullOrEmpty(assemblyName.Name)) return null;
				string candidate = Path.Combine(dllDir, assemblyName.Name + ".dll");
				if (File.Exists(candidate))
					return AssemblyLoadContext.Default.LoadFromAssemblyPath(candidate);
				string rootCandidate = Path.Combine(AppContext.BaseDirectory, assemblyName.Name + ".dll");
				return File.Exists(rootCandidate) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(rootCandidate) : null;
			};

			AssemblyLoadContext.Default.ResolvingUnmanagedDll += (_, unmanagedDllName) =>
			{
				if (string.IsNullOrEmpty(unmanagedDllName)) return IntPtr.Zero;
				string fileName = unmanagedDllName.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)
					? unmanagedDllName
					: unmanagedDllName + ".dll";
				string candidate = Path.Combine(dllDir, fileName);
				if (File.Exists(candidate) && NativeLibrary.TryLoad(candidate, out IntPtr handle))
					return handle;
				return IntPtr.Zero;
			};
		}
	}

	private const string SingleInstanceMutexName = @"Local\FurinaPlayer_SingleInstance_Mutex_XeonStudio";
	private const int SW_RESTORE = 9;

	[DllImport("user32.dll")]
	private static extern bool SetForegroundWindow(IntPtr hWnd);

	[DllImport("user32.dll")]
	private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

	[DllImport("user32.dll")]
	private static extern bool IsIconic(IntPtr hWnd);

	private static void ActivateExistingInstance()
	{
		try
		{
			int currentPid = Environment.ProcessId;
			using var currentProc = Process.GetCurrentProcess();
			foreach (var proc in Process.GetProcessesByName(currentProc.ProcessName))
			{
				using (proc)
				{
					if (proc.Id == currentPid) continue;
					IntPtr hwnd = proc.MainWindowHandle;
					if (hwnd != IntPtr.Zero)
					{
						if (IsIconic(hwnd))
						{
							ShowWindow(hwnd, SW_RESTORE);
						}
						SetForegroundWindow(hwnd);
						break;
					}
				}
			}
		}
		catch
		{
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2409")]
	[DebuggerNonUserCode]
	[STAThread]
	private static void Main(string[] args)
	{
		using var singleInstanceMutex = new Mutex(initiallyOwned: true, SingleInstanceMutexName, out bool createdNew);
		if (!createdNew)
		{
			ActivateExistingInstance();
			return;
		}

		ComWrappersSupport.InitializeComWrappers();
		Application.Start((ApplicationInitializationCallbackParams p) =>
		{
			SynchronizationContext.SetSynchronizationContext(new DispatcherQueueSynchronizationContext(DispatcherQueue.GetForCurrentThread()));
			new App();
		});
		GC.KeepAlive(singleInstanceMutex);
	}
}
