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

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2409")]
	[DebuggerNonUserCode]
	[STAThread]
	private static void Main(string[] args)
	{
		ComWrappersSupport.InitializeComWrappers();
		Application.Start((ApplicationInitializationCallbackParams p) =>
		{
			SynchronizationContext.SetSynchronizationContext(new DispatcherQueueSynchronizationContext(DispatcherQueue.GetForCurrentThread()));
			new App();
		});
	}
}
