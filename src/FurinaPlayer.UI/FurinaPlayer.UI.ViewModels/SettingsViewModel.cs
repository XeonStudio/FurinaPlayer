using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using FurinaPlayer.UI.Controls;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using FurinaPlayer.Audio.Output;
using FurinaPlayer.Core.Models;
using FurinaPlayer.Core.Services;
using WinRT;

namespace FurinaPlayer.UI.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(SettingsViewModelWinRTTypeDetails))]
public class SettingsViewModel : ObservableObject
{
	private readonly SettingsService _settingsService;

	private readonly DeviceManager _deviceManager = new DeviceManager();

	private readonly AlbumArtService? _albumArt;

	private readonly DispatcherQueue? _uiDispatcher;

	private DispatcherQueueTimer? _cooldownTimer;

	private AppSettings _settings = new AppSettings();

	[ObservableProperty]
	private ObservableCollection<AudioDeviceInfo> wasapiDevices = new ObservableCollection<AudioDeviceInfo>();

	[ObservableProperty]
	private ObservableCollection<AudioDeviceInfo> asioDevices = new ObservableCollection<AudioDeviceInfo>();

	[ObservableProperty]
	private string outputModeText = Loc.T("软件解码");

	[ObservableProperty]
	private string themeText = Loc.T("跟随系统");

	[ObservableProperty]
	private string materialText = "Mica";

	[ObservableProperty]
	private string wallpaperText = Loc.T("Bing 每日壁纸");

	[ObservableProperty]
	private string musicFoldersText = string.Empty;

	[ObservableProperty]
	[NotifyPropertyChangedFor("WallpaperLocalVisibility")]
	private string localWallpaperPath = string.Empty;

	[ObservableProperty]
	private string lyricFontFamily = string.Empty;

	[ObservableProperty]
	private string lyricFontFilePath = string.Empty;

	[ObservableProperty]
	private string albumArtStatus = Loc.T("未执行（手动触发，每分钟最多 2 次）");

	[ObservableProperty]
	[NotifyPropertyChangedFor("CanFetchAlbumArt")]
	private bool isFetchingAlbumArt;

	[ObservableProperty]
	[NotifyPropertyChangedFor("CanFetchAlbumArt")]
	[NotifyPropertyChangedFor("AlbumArtCooldownText")]
	private int albumArtCooldownSeconds;

	[ObservableProperty]
	private string selectedWasapiDeviceId = string.Empty;

	[ObservableProperty]
	private string selectedAsioDriver = string.Empty;

	[ObservableProperty]
	private int bufferMs = 200;

	[ObservableProperty]
	private bool volumeNormalization;

	[ObservableProperty]
	private bool gaplessPlayback = true;

	[ObservableProperty]
	private bool crossfadeEnabled;

	[ObservableProperty]
	private int crossfadeSeconds = 3;

	[ObservableProperty]
	private string eqPresetName = Loc.T("平坦");
	private double uiScale = 1.0;
	public double UiScale
	{
		get => uiScale;
		set
		{
			if (Math.Abs(uiScale - value) > 0.001)
			{
				uiScale = value;
				OnPropertyChanged(nameof(UiScale));
			}
		}
	}

	private bool closeToTray = true;
	public bool CloseToTray
	{
		get => closeToTray;
		set
		{
			if (closeToTray != value)
			{
				closeToTray = value;
				OnPropertyChanged(nameof(CloseToTray));
			}
		}
	}

	private bool rememberWindowState = true;
	public bool RememberWindowState
	{
		get => rememberWindowState;
		set
		{
			if (rememberWindowState != value)
			{
				rememberWindowState = value;
				OnPropertyChanged(nameof(RememberWindowState));
			}
		}
	}

	private bool preventSystemSleep = true;
	public bool PreventSystemSleep
	{
		get => preventSystemSleep;
		set
		{
			if (preventSystemSleep != value)
			{
				preventSystemSleep = value;
				OnPropertyChanged(nameof(PreventSystemSleep));
			}
		}
	}

	private bool rememberPlaybackProgress = true;
	public bool RememberPlaybackProgress
	{
		get => rememberPlaybackProgress;
		set
		{
			if (rememberPlaybackProgress != value)
			{
				rememberPlaybackProgress = value;
				OnPropertyChanged(nameof(RememberPlaybackProgress));
			}
		}
	}

	private bool autoFallbackExclusiveToShared = true;
	public bool AutoFallbackExclusiveToShared
	{
		get => autoFallbackExclusiveToShared;
		set
		{
			if (autoFallbackExclusiveToShared != value)
			{
				autoFallbackExclusiveToShared = value;
				OnPropertyChanged(nameof(AutoFallbackExclusiveToShared));
			}
		}
	}

	private bool autoPlayOnStartup;
	public bool AutoPlayOnStartup
	{
		get => autoPlayOnStartup;
		set
		{
			if (autoPlayOnStartup != value)
			{
				autoPlayOnStartup = value;
				OnPropertyChanged(nameof(AutoPlayOnStartup));
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? refreshDevicesCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? restoreDefaultsCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? saveCommand;

	public Visibility WallpaperLocalVisibility
	{
		get
		{
			if (_settings.WallpaperSource != WallpaperSource.LocalImage)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public bool CanFetchAlbumArt
	{
		get
		{
			if (!IsFetchingAlbumArt)
			{
				return AlbumArtCooldownSeconds <= 0;
			}
			return false;
		}
	}

	public string AlbumArtCooldownText
	{
		get
		{
			if (AlbumArtCooldownSeconds <= 0)
			{
				return string.Empty;
			}
			return Loc.F("下次可刷新：{0} 秒后", AlbumArtCooldownSeconds);
		}
	}

	public AppSettings Settings => _settings;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<AudioDeviceInfo> WasapiDevices
	{
		get
		{
			return wasapiDevices;
		}
		[MemberNotNull("wasapiDevices")]
		set
		{
			if (!EqualityComparer<ObservableCollection<AudioDeviceInfo>>.Default.Equals(wasapiDevices, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WasapiDevices);
				wasapiDevices = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WasapiDevices);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public ObservableCollection<AudioDeviceInfo> AsioDevices
	{
		get
		{
			return asioDevices;
		}
		[MemberNotNull("asioDevices")]
		set
		{
			if (!EqualityComparer<ObservableCollection<AudioDeviceInfo>>.Default.Equals(asioDevices, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AsioDevices);
				asioDevices = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AsioDevices);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string OutputModeText
	{
		get
		{
			return outputModeText;
		}
		[MemberNotNull("outputModeText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(outputModeText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OutputModeText);
				outputModeText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OutputModeText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string ThemeText
	{
		get
		{
			return themeText;
		}
		[MemberNotNull("themeText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(themeText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ThemeText);
				themeText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ThemeText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string MaterialText
	{
		get
		{
			return materialText;
		}
		[MemberNotNull("materialText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(materialText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MaterialText);
				materialText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MaterialText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string WallpaperText
	{
		get
		{
			return wallpaperText;
		}
		[MemberNotNull("wallpaperText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(wallpaperText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WallpaperText);
				wallpaperText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WallpaperText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string MusicFoldersText
	{
		get
		{
			return musicFoldersText;
		}
		[MemberNotNull("musicFoldersText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(musicFoldersText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MusicFoldersText);
				musicFoldersText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MusicFoldersText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string LocalWallpaperPath
	{
		get
		{
			return localWallpaperPath;
		}
		[MemberNotNull("localWallpaperPath")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(localWallpaperPath, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LocalWallpaperPath);
				localWallpaperPath = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LocalWallpaperPath);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WallpaperLocalVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string LyricFontFamily
	{
		get
		{
			return lyricFontFamily;
		}
		[MemberNotNull("lyricFontFamily")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(lyricFontFamily, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LyricFontFamily);
				lyricFontFamily = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LyricFontFamily);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string LyricFontFilePath
	{
		get
		{
			return lyricFontFilePath;
		}
		[MemberNotNull("lyricFontFilePath")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(lyricFontFilePath, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LyricFontFilePath);
				lyricFontFilePath = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LyricFontFilePath);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string AlbumArtStatus
	{
		get
		{
			return albumArtStatus;
		}
		[MemberNotNull("albumArtStatus")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(albumArtStatus, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AlbumArtStatus);
				albumArtStatus = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AlbumArtStatus);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsFetchingAlbumArt
	{
		get
		{
			return isFetchingAlbumArt;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(isFetchingAlbumArt, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsFetchingAlbumArt);
				isFetchingAlbumArt = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsFetchingAlbumArt);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanFetchAlbumArt);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int AlbumArtCooldownSeconds
	{
		get
		{
			return albumArtCooldownSeconds;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(albumArtCooldownSeconds, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AlbumArtCooldownSeconds);
				albumArtCooldownSeconds = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AlbumArtCooldownSeconds);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanFetchAlbumArt);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AlbumArtCooldownText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string SelectedWasapiDeviceId
	{
		get
		{
			return selectedWasapiDeviceId;
		}
		[MemberNotNull("selectedWasapiDeviceId")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(selectedWasapiDeviceId, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedWasapiDeviceId);
				selectedWasapiDeviceId = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedWasapiDeviceId);
				ApplyAndNotifyOutputSettings();
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string SelectedAsioDriver
	{
		get
		{
			return selectedAsioDriver;
		}
		[MemberNotNull("selectedAsioDriver")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(selectedAsioDriver, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedAsioDriver);
				selectedAsioDriver = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedAsioDriver);
				ApplyAndNotifyOutputSettings();
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int BufferMs
	{
		get
		{
			return bufferMs;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(bufferMs, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.BufferMs);
				bufferMs = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.BufferMs);
				ApplyAndNotifyOutputSettings();
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool VolumeNormalization
	{
		get
		{
			return volumeNormalization;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(volumeNormalization, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.VolumeNormalization);
				volumeNormalization = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.VolumeNormalization);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool GaplessPlayback
	{
		get
		{
			return gaplessPlayback;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(gaplessPlayback, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GaplessPlayback);
				gaplessPlayback = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GaplessPlayback);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool CrossfadeEnabled
	{
		get
		{
			return crossfadeEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(crossfadeEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CrossfadeEnabled);
				crossfadeEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CrossfadeEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int CrossfadeSeconds
	{
		get
		{
			return crossfadeSeconds;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(crossfadeSeconds, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CrossfadeSeconds);
				crossfadeSeconds = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CrossfadeSeconds);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string EqPresetName
	{
		get
		{
			return eqPresetName;
		}
		[MemberNotNull("eqPresetName")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(eqPresetName, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EqPresetName);
				eqPresetName = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EqPresetName);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand RefreshDevicesCommand => refreshDevicesCommand ?? (refreshDevicesCommand = new RelayCommand(RefreshDevices));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand RestoreDefaultsCommand => restoreDefaultsCommand ?? (restoreDefaultsCommand = new RelayCommand(RestoreDefaults));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand SaveCommand => saveCommand ?? (saveCommand = new RelayCommand(Save));

	public event Action<ThemeMode>? ThemeChanged;

	public event Action? DefaultsRestored;

	public event Action? SettingsImported;

	public event Action<BackgroundMaterial>? MaterialChanged;

	public event Action? AlbumCoverUpdated;
	public event Action<double>? UiScaleChanged;
	public event Action<bool>? CloseToTrayChanged;
	public event Action<bool>? PreventSystemSleepChanged;
	public event Action<bool>? AutoFallbackExclusiveToSharedChanged;
	public event Action? AppearanceChanged;

	public event Action<bool>? PetVisibilityChanged;
	public event Action<int>? PetScaleChanged;
	public event Action? PetPositionResetRequested;
	public event Action<string, string?>? PetCustomGifChanged;
	public event Action<bool>? PetLyricsChanged;
	public event Action<int>? PetGifSpeedChanged;
	public event Action<int>? PetBubbleScaleChanged;
	public event Action<string>? PetBubbleStyleChanged;
	public event Action<int>? PetAssetStyleChanged;
	public event Action<string>? PetPreviewStateRequested;
	public event Action? DynamicWallpaperChanged;
	public event Action? PetLyricStyleChanged;
	public event Action<OutputMode, string?, string?, int>? OutputSettingsChanged;
	private bool _suppressOutputChanged;

	public SettingsService SettingsServiceInstance => _settingsService;
	public AppSettings CurrentAppSettings => _settings;

	public void SyncFromAudioRepair()
	{
		bool prev = _suppressOutputChanged;
		_suppressOutputChanged = true;
		try
		{
			Load();
			RefreshDevices();
		}
		finally
		{
			_suppressOutputChanged = prev;
		}
	}

	public string FurinaPlayerThemeMode => _settings.FurinaPlayerThemeMode ?? "liquid-glass";
	public bool AcrylicKeepTranslucentWhenUnfocused => _settings.AcrylicKeepTranslucentWhenUnfocused;
	public int AcrylicOpacityPercent => Math.Clamp(_settings.AcrylicOpacityPercent, 0, 100);
	public bool ScheduledDarkModeEnabled => _settings.ScheduledDarkModeEnabled;
	public string ScheduledDarkStartTime => string.IsNullOrWhiteSpace(_settings.ScheduledDarkStartTime) ? "19:00" : _settings.ScheduledDarkStartTime;
	public string ScheduledDarkEndTime => string.IsNullOrWhiteSpace(_settings.ScheduledDarkEndTime) ? "07:00" : _settings.ScheduledDarkEndTime;
	public bool RainbowModeEnabled => _settings.RainbowModeEnabled;
	public bool InvertModeEnabled => _settings.InvertModeEnabled;
	public string SelectedThemePresetId => string.IsNullOrWhiteSpace(_settings.SelectedThemePresetId) ? "classic" : _settings.SelectedThemePresetId;
	public string SelectedThemeCategory => string.IsNullOrWhiteSpace(_settings.SelectedThemeCategory) ? "全部" : _settings.SelectedThemeCategory;
	public bool ThemePresetsExpanded => _settings.ThemePresetsExpanded;

	public SettingsViewModel(SettingsService settingsService, AlbumArtService? albumArt = null)
	{
		try
		{
			_uiDispatcher = DispatcherQueue.GetForCurrentThread();
		}
		catch
		{
		}
		_settingsService = settingsService;
		_albumArt = albumArt;
		Load();
	}

	public async Task FetchMissingAlbumCoverAsync()
	{
		if (IsFetchingAlbumArt || _albumArt == null)
		{
			return;
		}
		IsFetchingAlbumArt = true;
		try
		{
			Track track = await _albumArt.FindMissingCoverTrackAsync();
			if (track == null)
			{
				AlbumArtStatus = Loc.T("曲库中没有缺少封面的歌曲");
				return;
			}
			AlbumArtStatus = Loc.F("正在为《{0}》搜索封面…", track.DisplayTitle);
			if (!(await AlbumArtService.WaitForSlotAsync(TimeSpan.FromSeconds(3.0))))
			{
				AlbumArtStatus = Loc.F("已达限流上限，请稍后再试：{0}", AlbumArtService.RateStatusText());
				return;
			}
			(bool, string, Track) tuple = await _albumArt.FetchAndApplyCoverAsync(track);
			bool item = tuple.Item1;
			string item2 = tuple.Item2;
			AlbumArtStatus = (item ? Loc.F("封面已添加：《{0}》", track.DisplayTitle) : item2);
			if (item)
			{
				AlbumCoverUpdated?.Invoke();
			}
		}
		catch (Exception ex)
		{
			AlbumArtStatus = Loc.F("操作异常：{0}", ex.Message);
		}
		finally
		{
			IsFetchingAlbumArt = false;
			StartAlbumArtCooldown();
		}
	}

	private System.Threading.CancellationTokenSource? _integrityCts;

	private bool _isCheckingLibraryIntegrity;
	public bool IsCheckingLibraryIntegrity
	{
		get => _isCheckingLibraryIntegrity;
		private set => SetProperty(ref _isCheckingLibraryIntegrity, value);
	}

	private double _libraryIntegrityProgress;
	public double LibraryIntegrityProgress
	{
		get => _libraryIntegrityProgress;
		private set => SetProperty(ref _libraryIntegrityProgress, value);
	}

	private string _libraryIntegrityStatus = Loc.T("尚未扫描（多线程并行检查元数据、内嵌歌词与专辑封面）");
	public string LibraryIntegrityStatus
	{
		get => _libraryIntegrityStatus;
		private set => SetProperty(ref _libraryIntegrityStatus, value);
	}

	public void CancelLibraryIntegrityScan()
	{
		_integrityCts?.Cancel();
	}

	public async Task ScanLibraryIntegrityAsync()
	{
		if (IsCheckingLibraryIntegrity || _albumArt == null)
		{
			return;
		}
		_integrityCts?.Dispose();
		_integrityCts = new System.Threading.CancellationTokenSource();
		var ct = _integrityCts.Token;

		IsCheckingLibraryIntegrity = true;
		LibraryIntegrityProgress = 0;
		LibraryIntegrityStatus = Loc.T("正在多线程检查曲库文件完整性…");

		try
		{
			var integritySvc = new LibraryIntegrityService(_albumArt.Library);
			var progress = new Progress<LibraryIntegrityProgress>(p =>
			{
				void UpdateUi()
				{
					LibraryIntegrityProgress = p.Percent;
					LibraryIntegrityStatus = Loc.F(
						"进度 {0}/{1} ({2:0}%) · 正在检查：{3} | 补齐 元数据:{4} 歌词:{5} 封面:{6}",
						p.ProcessedCount,
						p.TotalCount,
						p.Percent,
						p.CurrentTrackTitle,
						p.RepairedMetadataCount,
						p.RepairedLyricsCount,
						p.RepairedCoverCount);
				}

				if (_uiDispatcher != null) _uiDispatcher.TryEnqueue(UpdateUi);
				else UpdateUi();
			});

			LibraryIntegrityReport report = await integritySvc.CheckAndRepairLibraryAsync(progress, maxConcurrency: 4, ct);
			if (report.TotalCount == 0)
			{
				LibraryIntegrityStatus = Loc.T("曲库内暂无可检查的音乐文件");
			}
			else if (report.Cancelled)
			{
				LibraryIntegrityStatus = Loc.F(
					"完整性检查已取消（已处理 {0}/{1} 首，补齐 元数据 {2} / 歌词 {3} / 封面 {4}）",
					report.ProcessedCount,
					report.TotalCount,
					report.RepairedMetadataCount,
					report.RepairedLyricsCount,
					report.RepairedCoverCount);
			}
			else
			{
				LibraryIntegrityProgress = 100.0;
				LibraryIntegrityStatus = Loc.F(
					"完整性检查完成（共 {0} 首）：完整 {1} 首，补齐 元数据 {2} / 歌词 {3} / 封面 {4}，失败 {5} 首",
					report.TotalCount,
					report.AlreadyCompleteCount,
					report.RepairedMetadataCount,
					report.RepairedLyricsCount,
					report.RepairedCoverCount,
					report.FailedCount);
			}

			if (report.RepairedCoverCount > 0 || report.RepairedMetadataCount > 0)
			{
				AlbumCoverUpdated?.Invoke();
			}
		}
		catch (Exception ex)
		{
			LibraryIntegrityStatus = Loc.F("操作异常：{0}", ex.Message);
		}
		finally
		{
			IsCheckingLibraryIntegrity = false;
		}
	}
	private void StartAlbumArtCooldown()
	{
		try
		{
			_cooldownTimer?.Stop();
			TimeSpan timeSpan = AlbumArtRateLimit.NextWait(DateTime.UtcNow);
			if (timeSpan <= TimeSpan.Zero)
			{
				AlbumArtCooldownSeconds = 0;
				return;
			}
			AlbumArtCooldownSeconds = Math.Max(1, (int)Math.Ceiling(timeSpan.TotalSeconds));
			if (_uiDispatcher == null)
			{
				return;
			}
			if (_cooldownTimer == null)
			{
				_cooldownTimer = _uiDispatcher.CreateTimer();
				_cooldownTimer.Interval = TimeSpan.FromSeconds(1.0);
				_cooldownTimer.Tick += (DispatcherQueueTimer _, object _) =>
				{
					AlbumArtCooldownSeconds = Math.Max(0, AlbumArtCooldownSeconds - 1);
					if (AlbumArtCooldownSeconds <= 0)
					{
						_cooldownTimer.Stop();
						AlbumArtStatus = AlbumArtService.RateStatusText();
					}
				};
			}
			_cooldownTimer.Start();
		}
		catch
		{
			AlbumArtCooldownSeconds = 0;
		}
	}

	public BackgroundMaterial Material => _settings.BackgroundMaterial;

	public void Load()
	{
		_suppressOutputChanged = true;
		try
		{
			LoadCore();
		}
		finally
		{
			_suppressOutputChanged = false;
		}
	}

	private void LoadCore()
	{
		_settings = _settingsService.Load();
		BufferMs = _settings.BufferMilliseconds;
		VolumeNormalization = _settings.VolumeNormalization;
		GaplessPlayback = _settings.GaplessPlayback;
		CrossfadeEnabled = _settings.CrossfadeEnabled;
		CrossfadeSeconds = _settings.CrossfadeSeconds;
		MusicFoldersText = string.Join("\n", _settings.MusicFolders);
		OutputModeText = _settings.OutputMode switch
		{
			OutputMode.WasapiShared => Loc.T("WASAPI 共享"), 
			OutputMode.WasapiExclusive => Loc.T("WASAPI 独占"), 
			OutputMode.Asio => "ASIO", 
			_ => Loc.T("软件解码"), 
		};
		ThemeText = _settings.Theme switch
		{
			ThemeMode.Dark => Loc.T("深色"), 
			ThemeMode.Light => Loc.T("浅色"), 
			_ => Loc.T("跟随系统"), 
		};
		MaterialText = _settings.BackgroundMaterial switch
		{
			BackgroundMaterial.MicaAlt => "Mica Alt", 
			BackgroundMaterial.Acrylic => Loc.T("亚克力"), 
			BackgroundMaterial.LiquidGlass => Loc.T("液态玻璃"), 
			BackgroundMaterial.LiquidGlassDwm => Loc.T("液态玻璃（新版·重启生效）"), 
			_ => "Mica", 
		};
		WallpaperText = _settings.WallpaperSource switch
		{
			WallpaperSource.LocalImage => Loc.T("本地图片"), 
			WallpaperSource.SolidColor => Loc.T("纯色"), 
			_ => Loc.T("Bing 每日壁纸"), 
		};
		LocalWallpaperPath = _settings.LocalWallpaperPath ?? string.Empty;
		LyricFontFamily = _settings.LyricFontFamily ?? string.Empty;
		LyricFontFilePath = _settings.LyricFontFilePath ?? string.Empty;
		SelectedWasapiDeviceId = _settings.OutputDeviceId ?? string.Empty;
		SelectedAsioDriver = _settings.OutputDeviceId ?? string.Empty;
		if (_settings.EqGains.All((double g) => g == 0.0))
		{
			EqPresetName = Loc.T("平坦");
		}
		else
		{
			EqPresetName = Loc.T("自定义");
		}
		UiScale = _settings.UiScale > 0.5 ? _settings.UiScale : 1.0;
		CloseToTray = _settings.CloseToTray;
		RememberWindowState = _settings.RememberWindowState;
		PreventSystemSleep = _settings.PreventSystemSleep;
		RememberPlaybackProgress = _settings.RememberPlaybackProgress;
		AutoFallbackExclusiveToShared = _settings.AutoFallbackExclusiveToShared;
		AutoPlayOnStartup = _settings.AutoPlayOnStartup;
		OnPropertyChanged(nameof(DynamicWallpaperEnabled));
		OnPropertyChanged(nameof(DynamicWallpaperPath));
		OnPropertyChanged(nameof(DynamicWallpaperFps));
		OnPropertyChanged(nameof(DynamicWallpaperResolution));
		OnPropertyChanged(nameof(PetLyricFontFamily));
		OnPropertyChanged(nameof(PetLyricFontFilePath));
		OnPropertyChanged(nameof(PetLyricOpacityPercent));
		OnPropertyChanged(nameof(PetLyricColorHex));
		OnPropertyChanged(nameof(PetLyricGradientEnabled));
		OnPropertyChanged(nameof(PetLyricGradientEndColorHex));
		OnPropertyChanged(nameof(PetLyricHighlightCurrent));
		OnPropertyChanged(nameof(PetLyricHighlightColorHex));
		OnPropertyChanged(nameof(PetAssetStyle));
		OnPropertyChanged(nameof(AutoBackupEnabled));
		OnPropertyChanged(nameof(AutoBackupMode));
		OnPropertyChanged(nameof(AutoBackupPeriodDays));
		OnPropertyChanged(nameof(AutoBackupLaunchInterval));
		SyncLiquidGlassEngineFromSettings();
	}

	[RelayCommand]
	private void RefreshDevices()
	{
		bool prevSuppress = _suppressOutputChanged;
		_suppressOutputChanged = true;
		try
		{
		WasapiDevices = new ObservableCollection<AudioDeviceInfo>(_deviceManager.EnumerateWasapiDevices());
		AsioDevices = new ObservableCollection<AudioDeviceInfo>(_deviceManager.EnumerateAsioDevices());
		if (string.IsNullOrEmpty(SelectedWasapiDeviceId) && WasapiDevices.Count > 0)
		{
			SelectedWasapiDeviceId = WasapiDevices.FirstOrDefault((AudioDeviceInfo d) => d.IsDefault)?.Id ?? WasapiDevices[0].Id;
		}
		if (string.IsNullOrEmpty(SelectedAsioDriver) && AsioDevices.Count > 0)
		{
			SelectedAsioDriver = AsioDevices[0].Id;
		}
		}
		finally
		{
			_suppressOutputChanged = prevSuppress;
		}
	}

	public async System.Threading.Tasks.Task RefreshDevicesAsync()
	{
		var (wasapiList, asioList) = await System.Threading.Tasks.Task.Run(() =>
		{
			var w = _deviceManager.EnumerateWasapiDevices();
			var a = _deviceManager.EnumerateAsioDevices();
			return (w, a);
		});

		bool prevSuppress = _suppressOutputChanged;
		_suppressOutputChanged = true;
		try
		{
			WasapiDevices = new ObservableCollection<AudioDeviceInfo>(wasapiList);
			AsioDevices = new ObservableCollection<AudioDeviceInfo>(asioList);
			if (string.IsNullOrEmpty(SelectedWasapiDeviceId) && WasapiDevices.Count > 0)
			{
				SelectedWasapiDeviceId = WasapiDevices.FirstOrDefault((AudioDeviceInfo d) => d.IsDefault)?.Id ?? WasapiDevices[0].Id;
			}
			if (string.IsNullOrEmpty(SelectedAsioDriver) && AsioDevices.Count > 0)
			{
				SelectedAsioDriver = AsioDevices[0].Id;
			}
		}
		finally
		{
			_suppressOutputChanged = prevSuppress;
		}
	}

	private void ApplyAndNotifyOutputSettings(bool saveSettings = true)
	{
		if (_suppressOutputChanged) return;
		var mode = _settings.OutputMode;
		string? devId = mode == OutputMode.Asio || string.IsNullOrWhiteSpace(SelectedWasapiDeviceId) ? null : SelectedWasapiDeviceId;
		string? asio = mode == OutputMode.Asio && !string.IsNullOrWhiteSpace(SelectedAsioDriver) ? SelectedAsioDriver : null;
		_settings.OutputDeviceId = mode == OutputMode.Asio ? (asio ?? string.Empty) : (devId ?? string.Empty);
		_settings.BufferMilliseconds = BufferMs;
		if (saveSettings)
		{
			_settingsService.Save(_settings);
		}
		OutputSettingsChanged?.Invoke(mode, devId, asio, BufferMs);
	}

	public void SetOutputMode(OutputMode mode)
	{
		_settings.OutputMode = mode;
		OutputModeText = mode switch
		{
			OutputMode.WasapiShared => Loc.T("WASAPI 共享"),
			OutputMode.WasapiExclusive => Loc.T("WASAPI 独占"),
			OutputMode.Asio => "ASIO",
			_ => Loc.T("软件解码"),
		};
		_settingsService.Save(_settings);
		ApplyAndNotifyOutputSettings(saveSettings: false);
	}

	public void SetTheme(ThemeMode theme)
	{
		_settings.Theme = theme;
		_settings.Theme = theme;
		_settings.FurinaPlayerThemeMode = theme switch
		{
			ThemeMode.Dark => "dark",
			ThemeMode.Light => "light",
			_ => "system"
		};
		LiquidGlassEngine.ActiveThemeMode = _settings.FurinaPlayerThemeMode;
		_settingsService.Save(_settings);
		ThemeChanged?.Invoke(theme);
		AppearanceChanged?.Invoke();
	}

	public void SetMaterial(BackgroundMaterial material)
	{
		_settings.BackgroundMaterial = material;
		MaterialText = material switch
		{
			BackgroundMaterial.MicaAlt => "Mica Alt", 
			BackgroundMaterial.Acrylic => Loc.T("亚克力"), 
			BackgroundMaterial.LiquidGlass => Loc.T("液态玻璃"), 
			BackgroundMaterial.LiquidGlassDwm => Loc.T("液态玻璃（新版）"), 
			_ => "Mica", 
		};
		_settingsService.Save(_settings);
		if (material == BackgroundMaterial.Acrylic)
		{
			_settings.FurinaPlayerThemeMode = "acrylic";
		}
		else if (material == BackgroundMaterial.LiquidGlass || material == BackgroundMaterial.LiquidGlassDwm)
		{
			_settings.FurinaPlayerThemeMode = "liquid-glass";
		}
		LiquidGlassEngine.ActiveThemeMode = _settings.FurinaPlayerThemeMode;
		_settingsService.Save(_settings);
		MaterialChanged?.Invoke(material);
		AppearanceChanged?.Invoke();
	}

	public void SetLyricFont(string? familyName, string? filePath)
	{
		_settings.LyricFontFamily = familyName ?? string.Empty;
		_settings.LyricFontFilePath = filePath;
		LyricFontFamily = _settings.LyricFontFamily;
		LyricFontFilePath = _settings.LyricFontFilePath ?? string.Empty;
		_settingsService.Save(_settings);
	}

	public void ResetLyricFont()
	{
		_settings.LyricFontFamily = string.Empty;
		_settings.LyricFontFilePath = null;
		LyricFontFamily = string.Empty;
		LyricFontFilePath = string.Empty;
		_settingsService.Save(_settings);
	}

	public void SetWallpaperSource(WallpaperSource source)
	{
		_settings.WallpaperSource = source;
		_settingsService.Save(_settings);
		OnPropertyChanged("WallpaperLocalVisibility");
	}

	public void SetLocalWallpaperPath(string path)
	{
		_settings.LocalWallpaperPath = path;
		_settings.LocalWallpaperPath = path;
		LocalWallpaperPath = path;
		_settingsService.Save(_settings);
	}

	public void AddMusicFolder(string folder)
	{
		if (!_settings.MusicFolders.Contains(folder))
		{
			_settings.MusicFolders.Add(folder);
			_settingsService.Save(_settings);
		}
		MusicFoldersText = string.Join("\n", _settings.MusicFolders);
	}

	public void RemoveMusicFolder(string folder)
	{
		_settings.MusicFolders.Remove(folder);
		MusicFoldersText = string.Join("\n", _settings.MusicFolders);
		_settingsService.Save(_settings);
		MusicFoldersText = string.Join("\n", _settings.MusicFolders);
	}

	[RelayCommand]
	private void RestoreDefaults()
	{
		AppSettings appSettings = new AppSettings();
		appSettings.MusicFolders = _settings.MusicFolders ?? new List<string>();
		_settingsService.Save(appSettings);
		Load();
		DynamicWallpaperChanged?.Invoke();
		PetLyricStyleChanged?.Invoke();
		DefaultsRestored?.Invoke();
	}

	[RelayCommand]
	private void Save()
	{
		_settings.BufferMilliseconds = BufferMs;
		_settings.VolumeNormalization = VolumeNormalization;
		_settings.GaplessPlayback = GaplessPlayback;
		_settings.CrossfadeEnabled = CrossfadeEnabled;
		_settings.CrossfadeSeconds = CrossfadeSeconds;
		_settings.OutputDeviceId = _settings.OutputMode == OutputMode.Asio ? SelectedAsioDriver : SelectedWasapiDeviceId;
		_settingsService.Save(_settings);
	}

	public void UpdateSettings(Action<AppSettings> mutate)
	{
		try
		{
			mutate(_settings);
			_settingsService.Save(_settings);
		}
		catch
		{
		}
	}

	public void Dispose()
	{
		_deviceManager.Dispose();
	}

	public string Language => Loc.NormalizeLanguage(_settings.Language);

	public void SetLanguage(string languageCode)
	{
		string norm = Loc.NormalizeLanguage(languageCode);
		_settings.Language = norm;
		_settingsService.Save(_settings);
		OnPropertyChanged(nameof(Language));
		Loc.CurrentLanguage = norm;
	}

	public void SetUiScale(double scale)
	{
		UiScale = scale;
		_settings.UiScale = scale;
		_settingsService.Save(_settings);
		UiScaleChanged?.Invoke(scale);
	}

	public void SetCloseToTray(bool enabled)
	{
		CloseToTray = enabled;
		_settings.CloseToTray = enabled;
		_settingsService.Save(_settings);
		CloseToTrayChanged?.Invoke(enabled);
	}

	public void SetRememberWindowState(bool enabled)
	{
		RememberWindowState = enabled;
		_settings.RememberWindowState = enabled;
		_settingsService.Save(_settings);
	}

	public void SetPreventSystemSleep(bool enabled)
	{
		PreventSystemSleep = enabled;
		_settings.PreventSystemSleep = enabled;
		_settingsService.Save(_settings);
		PreventSystemSleepChanged?.Invoke(enabled);
	}

	public void SetRememberPlaybackProgress(bool enabled)
	{
		RememberPlaybackProgress = enabled;
		_settings.RememberPlaybackProgress = enabled;
		_settingsService.Save(_settings);
	}

	public void SetAutoFallbackExclusiveToShared(bool enabled)
	{
		AutoFallbackExclusiveToShared = enabled;
		_settings.AutoFallbackExclusiveToShared = enabled;
		_settingsService.Save(_settings);
		AutoFallbackExclusiveToSharedChanged?.Invoke(enabled);
	}

	public void SetAutoPlayOnStartup(bool enabled)
	{
		AutoPlayOnStartup = enabled;
		_settings.AutoPlayOnStartup = enabled;
		_settingsService.Save(_settings);
	}

	public void SetCrossfadeEnabled(bool enabled)
	{
		CrossfadeEnabled = enabled;
		_settings.CrossfadeEnabled = enabled;
		_settingsService.Save(_settings);
	}

	// ── Dynamic Wallpaper (Experimental) ──
	public bool DynamicWallpaperEnabled
	{
		get => _settings.DynamicWallpaperEnabled;
		set
		{
			if (_settings.DynamicWallpaperEnabled == value) return;
			_settings.DynamicWallpaperEnabled = value;
			_settingsService.Save(_settings);
			OnPropertyChanged(nameof(DynamicWallpaperEnabled));
			DynamicWallpaperChanged?.Invoke();
		}
	}

	public string DynamicWallpaperPath
	{
		get => _settings.DynamicWallpaperPath;
		set
		{
			string norm = value ?? string.Empty;
			if (string.Equals(_settings.DynamicWallpaperPath, norm, StringComparison.Ordinal)) return;
			_settings.DynamicWallpaperPath = norm;
			_settingsService.Save(_settings);
			OnPropertyChanged(nameof(DynamicWallpaperPath));
			DynamicWallpaperChanged?.Invoke();
		}
	}

	public int DynamicWallpaperFps
	{
		get => _settings.DynamicWallpaperFps;
		set
		{
			int clamped = Math.Clamp(value, 10, 60);
			if (_settings.DynamicWallpaperFps == clamped) return;
			_settings.DynamicWallpaperFps = clamped;
			_settingsService.Save(_settings);
			OnPropertyChanged(nameof(DynamicWallpaperFps));
			DynamicWallpaperChanged?.Invoke();
		}
	}

	public string DynamicWallpaperResolution
	{
		get => _settings.DynamicWallpaperResolution;
		set
		{
			string norm = string.IsNullOrWhiteSpace(value) ? "1080p" : value;
			if (string.Equals(_settings.DynamicWallpaperResolution, norm, StringComparison.OrdinalIgnoreCase)) return;
			_settings.DynamicWallpaperResolution = norm;
			_settingsService.Save(_settings);
			OnPropertyChanged(nameof(DynamicWallpaperResolution));
			DynamicWallpaperChanged?.Invoke();
		}
	}

	// ── Desktop Pet Lyric Appearance ──
	public string PetLyricFontFamily
	{
		get => _settings.PetLyricFontFamily;
		set
		{
			string norm = string.IsNullOrWhiteSpace(value) ? "Microsoft YaHei UI" : value.Trim();
			if (string.Equals(_settings.PetLyricFontFamily, norm, StringComparison.Ordinal)) return;
			_settings.PetLyricFontFamily = norm;
			_settingsService.Save(_settings);
			OnPropertyChanged(nameof(PetLyricFontFamily));
			PetLyricStyleChanged?.Invoke();
		}
	}

	public string PetLyricFontFilePath
	{
		get => _settings.PetLyricFontFilePath;
		set
		{
			string norm = value ?? string.Empty;
			if (string.Equals(_settings.PetLyricFontFilePath, norm, StringComparison.Ordinal)) return;
			_settings.PetLyricFontFilePath = norm;
			_settingsService.Save(_settings);
			OnPropertyChanged(nameof(PetLyricFontFilePath));
			PetLyricStyleChanged?.Invoke();
		}
	}

	public int PetLyricOpacityPercent
	{
		get => _settings.PetLyricOpacityPercent;
		set
		{
			int clamped = Math.Clamp(value, 20, 100);
			if (_settings.PetLyricOpacityPercent == clamped) return;
			_settings.PetLyricOpacityPercent = clamped;
			_settingsService.Save(_settings);
			OnPropertyChanged(nameof(PetLyricOpacityPercent));
			PetLyricStyleChanged?.Invoke();
		}
	}

	public string PetLyricColorHex
	{
		get => _settings.PetLyricColorHex;
		set
		{
			string norm = string.IsNullOrWhiteSpace(value) ? "#232B5C" : value.Trim();
			if (string.Equals(_settings.PetLyricColorHex, norm, StringComparison.OrdinalIgnoreCase)) return;
			_settings.PetLyricColorHex = norm;
			_settingsService.Save(_settings);
			OnPropertyChanged(nameof(PetLyricColorHex));
			PetLyricStyleChanged?.Invoke();
		}
	}

	public bool PetLyricGradientEnabled
	{
		get => _settings.PetLyricGradientEnabled;
		set
		{
			if (_settings.PetLyricGradientEnabled == value) return;
			_settings.PetLyricGradientEnabled = value;
			_settingsService.Save(_settings);
			OnPropertyChanged(nameof(PetLyricGradientEnabled));
			PetLyricStyleChanged?.Invoke();
		}
	}

	public string PetLyricGradientEndColorHex
	{
		get => _settings.PetLyricGradientEndColorHex;
		set
		{
			string norm = string.IsNullOrWhiteSpace(value) ? "#6366F1" : value.Trim();
			if (string.Equals(_settings.PetLyricGradientEndColorHex, norm, StringComparison.OrdinalIgnoreCase)) return;
			_settings.PetLyricGradientEndColorHex = norm;
			_settingsService.Save(_settings);
			OnPropertyChanged(nameof(PetLyricGradientEndColorHex));
			PetLyricStyleChanged?.Invoke();
		}
	}

	public bool PetLyricHighlightCurrent
	{
		get => _settings.PetLyricHighlightCurrent;
		set
		{
			if (_settings.PetLyricHighlightCurrent == value) return;
			_settings.PetLyricHighlightCurrent = value;
			_settingsService.Save(_settings);
			OnPropertyChanged(nameof(PetLyricHighlightCurrent));
			PetLyricStyleChanged?.Invoke();
		}
	}

	public string PetLyricHighlightColorHex
	{
		get => _settings.PetLyricHighlightColorHex;
		set
		{
			string norm = string.IsNullOrWhiteSpace(value) ? "#2563EB" : value.Trim();
			if (string.Equals(_settings.PetLyricHighlightColorHex, norm, StringComparison.OrdinalIgnoreCase)) return;
			_settings.PetLyricHighlightColorHex = norm;
			_settingsService.Save(_settings);
			OnPropertyChanged(nameof(PetLyricHighlightColorHex));
			PetLyricStyleChanged?.Invoke();
		}
	}

	// ── Auto Backup & Library Cache ──
	public bool AutoBackupEnabled
	{
		get => _settings.AutoBackupEnabled;
		set
		{
			if (_settings.AutoBackupEnabled == value) return;
			_settings.AutoBackupEnabled = value;
			_settingsService.Save(_settings);
			OnPropertyChanged(nameof(AutoBackupEnabled));
		}
	}

	public string AutoBackupMode
	{
		get => _settings.AutoBackupMode;
		set
		{
			string norm = string.Equals(value, "launch_count", StringComparison.OrdinalIgnoreCase) ? "launch_count" : "periodic";
			if (string.Equals(_settings.AutoBackupMode, norm, StringComparison.OrdinalIgnoreCase)) return;
			_settings.AutoBackupMode = norm;
			_settingsService.Save(_settings);
			OnPropertyChanged(nameof(AutoBackupMode));
		}
	}

	public int AutoBackupPeriodDays
	{
		get => _settings.AutoBackupPeriodDays;
		set
		{
			int clamped = Math.Clamp(value, 1, 90);
			if (_settings.AutoBackupPeriodDays == clamped) return;
			_settings.AutoBackupPeriodDays = clamped;
			_settingsService.Save(_settings);
			OnPropertyChanged(nameof(AutoBackupPeriodDays));
		}
	}

	public int AutoBackupLaunchInterval
	{
		get => _settings.AutoBackupLaunchInterval;
		set
		{
			int clamped = Math.Clamp(value, 1, 100);
			if (_settings.AutoBackupLaunchInterval == clamped) return;
			_settings.AutoBackupLaunchInterval = clamped;
			_settingsService.Save(_settings);
			OnPropertyChanged(nameof(AutoBackupLaunchInterval));
		}
	}

	public void ExportSettingsBackup(string destPath)
	{
		_settingsService.ExportBackupToFile(destPath);
	}

	public void ImportSettingsBackup(string sourcePath, bool sanitizeForNewDevice = true)
	{
		_settingsService.ImportBackupFromFile(sourcePath, sanitizeForNewDevice);
		Load();
		DynamicWallpaperChanged?.Invoke();
		PetLyricStyleChanged?.Invoke();
		SettingsImported?.Invoke();
	}

	public async Task<(int RemovedMissingTracks, int ClearedCoverFiles, long FreedBytes)> ClearLibraryCacheAsync()
	{
		string dbPath = System.IO.Path.Combine(
			Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
			"FurinaPlayer",
			"library.db");
		using var svc = new LibraryService(dbPath);
		return await svc.ClearLibraryCacheAsync();
	}

	public void SyncLiquidGlassEngineFromSettings()
	{
		if (string.IsNullOrWhiteSpace(_settings.FurinaPlayerThemeMode))
		{
			_settings.FurinaPlayerThemeMode = _settings.BackgroundMaterial switch
			{
				BackgroundMaterial.Acrylic => "acrylic",
				BackgroundMaterial.LiquidGlass or BackgroundMaterial.LiquidGlassDwm => "liquid-glass",
				_ => _settings.Theme switch
				{
					ThemeMode.Dark => "dark",
					ThemeMode.Light => "light",
					_ => "liquid-glass"
				}
			};
		}
		LiquidGlassEngine.LoadCustomPresetsFromJson(_settings.CustomThemePresetsJson);
		LiquidGlassEngine.ActiveThemeMode = _settings.FurinaPlayerThemeMode;
		LiquidGlassEngine.AcrylicOpacityScale = Math.Clamp(_settings.AcrylicOpacityPercent / 100.0, 0.0, 1.0);
		LiquidGlassEngine.KeepTranslucentWhenUnfocused = _settings.AcrylicKeepTranslucentWhenUnfocused;
		LiquidGlassEngine.RainbowModeEnabled = _settings.RainbowModeEnabled;
		LiquidGlassEngine.InvertModeEnabled = _settings.InvertModeEnabled;
		LiquidGlassEngine.SelectPreset(_settings.SelectedThemePresetId);
	}

	public void SetFurinaPlayerThemeMode(string mode)
	{
		if (string.IsNullOrWhiteSpace(mode)) mode = "liquid-glass";
		_settings.FurinaPlayerThemeMode = mode;
		LiquidGlassEngine.ActiveThemeMode = mode;

		switch (mode)
		{
			case "light":
				_settings.Theme = ThemeMode.Light;
				_settings.BackgroundMaterial = BackgroundMaterial.Mica;
				break;
			case "dark":
				_settings.Theme = ThemeMode.Dark;
				_settings.BackgroundMaterial = BackgroundMaterial.Mica;
				break;
			case "system":
				_settings.Theme = ThemeMode.System;
				_settings.BackgroundMaterial = BackgroundMaterial.Mica;
				break;
			case "ambient":
				_settings.BackgroundMaterial = BackgroundMaterial.LiquidGlass;
				_settings.Theme = LiquidGlassEngine.ActivePreset.IsDark ? ThemeMode.Dark : ThemeMode.Light;
				break;
			case "acrylic":
				_settings.BackgroundMaterial = BackgroundMaterial.Acrylic;
				_settings.Theme = LiquidGlassEngine.ActivePreset.IsDark ? ThemeMode.Dark : ThemeMode.Light;
				break;
			case "liquid-glass":
			default:
				_settings.BackgroundMaterial = BackgroundMaterial.LiquidGlass;
				_settings.Theme = LiquidGlassEngine.ActivePreset.IsDark ? ThemeMode.Dark : ThemeMode.Light;
				break;
		}

		_settingsService.Save(_settings);
		ThemeChanged?.Invoke(_settings.Theme);
		MaterialChanged?.Invoke(_settings.BackgroundMaterial);
		AppearanceChanged?.Invoke();
	}

	public void SetAcrylicKeepTranslucentWhenUnfocused(bool keep)
	{
		_settings.AcrylicKeepTranslucentWhenUnfocused = keep;
		LiquidGlassEngine.KeepTranslucentWhenUnfocused = keep;
		_settingsService.Save(_settings);
		AppearanceChanged?.Invoke();
	}

	public void SetAcrylicOpacityPercent(int percent)
	{
		int clamped = Math.Clamp(percent, 0, 100);
		_settings.AcrylicOpacityPercent = clamped;
		LiquidGlassEngine.AcrylicOpacityScale = clamped / 100.0;
		_settingsService.Save(_settings);
		AppearanceChanged?.Invoke();
	}

	public void SetScheduledDarkMode(bool enabled, string? startTime = null, string? endTime = null)
	{
		_settings.ScheduledDarkModeEnabled = enabled;
		if (!string.IsNullOrWhiteSpace(startTime))
		{
			_settings.ScheduledDarkStartTime = startTime.Trim();
		}
		if (!string.IsNullOrWhiteSpace(endTime))
		{
			_settings.ScheduledDarkEndTime = endTime.Trim();
		}
		_settingsService.Save(_settings);
		AppearanceChanged?.Invoke();
	}

	public void SetRainbowMode(bool enabled)
	{
		_settings.RainbowModeEnabled = enabled;
		LiquidGlassEngine.RainbowModeEnabled = enabled;
		if (!enabled)
		{
			LiquidGlassEngine.RainbowHueDegrees = 0f;
		}
		_settingsService.Save(_settings);
		AppearanceChanged?.Invoke();
	}

	public void SetInvertMode(bool enabled)
	{
		_settings.InvertModeEnabled = enabled;
		LiquidGlassEngine.InvertModeEnabled = enabled;
		_settingsService.Save(_settings);
		AppearanceChanged?.Invoke();
	}

	public void SelectThemePreset(string presetId)
	{
		LiquidGlassEngine.SelectPreset(presetId);
		var preset = LiquidGlassEngine.ActivePreset;
		_settings.SelectedThemePresetId = preset.Id;
		if (_settings.FurinaPlayerThemeMode == "ambient" || _settings.FurinaPlayerThemeMode == "acrylic" || _settings.FurinaPlayerThemeMode == "liquid-glass")
		{
			_settings.Theme = preset.IsDark ? ThemeMode.Dark : ThemeMode.Light;
		}
		else if (preset.IsDark && _settings.FurinaPlayerThemeMode == "light")
		{
			_settings.FurinaPlayerThemeMode = "dark";
			_settings.Theme = ThemeMode.Dark;
			LiquidGlassEngine.ActiveThemeMode = "dark";
		}
		else if (!preset.IsDark && _settings.FurinaPlayerThemeMode == "dark")
		{
			_settings.FurinaPlayerThemeMode = "light";
			_settings.Theme = ThemeMode.Light;
			LiquidGlassEngine.ActiveThemeMode = "light";
		}
		_settingsService.Save(_settings);
		ThemeChanged?.Invoke(_settings.Theme);
		AppearanceChanged?.Invoke();
	}

	public FurinaPlayerThemePreset GenerateAndApplyRandomPreset()
	{
		bool preferDark = _settings.Theme == ThemeMode.Dark || LiquidGlassEngine.ActivePreset.IsDark;
		var preset = LiquidGlassEngine.GenerateRandomPreset(preferDark);
		_settings.SelectedThemePresetId = preset.Id;
		_settingsService.Save(_settings);
		AppearanceChanged?.Invoke();
		return preset;
	}

	public FurinaPlayerThemePreset CreateCustomThemePreset(string name, string stageTopHex, string stageMidHex, string accentHex, bool isDark)
	{
		var preset = LiquidGlassEngine.AddCustomPreset(name, stageTopHex, stageMidHex, accentHex, isDark);
		_settings.CustomThemePresetsJson = LiquidGlassEngine.SerializeCustomPresets();
		_settings.SelectedThemePresetId = preset.Id;
		if (_settings.FurinaPlayerThemeMode == "ambient" || _settings.FurinaPlayerThemeMode == "acrylic" || _settings.FurinaPlayerThemeMode == "liquid-glass")
		{
			_settings.Theme = preset.IsDark ? ThemeMode.Dark : ThemeMode.Light;
		}
		_settingsService.Save(_settings);
		ThemeChanged?.Invoke(_settings.Theme);
		AppearanceChanged?.Invoke();
		return preset;
	}

	public bool ImportCustomThemePresetJson(string json)
	{
		try
		{
			LiquidGlassEngine.LoadCustomPresetsFromJson(json);
			if (LiquidGlassEngine.CustomPresets.Count > 0)
			{
				var first = LiquidGlassEngine.CustomPresets[0];
				LiquidGlassEngine.SelectPreset(first);
				_settings.CustomThemePresetsJson = LiquidGlassEngine.SerializeCustomPresets();
				_settings.SelectedThemePresetId = first.Id;
				_settingsService.Save(_settings);
				AppearanceChanged?.Invoke();
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public void SetSelectedThemeCategory(string category)
	{
		_settings.SelectedThemeCategory = string.IsNullOrWhiteSpace(category) ? "全部" : category;
		_settingsService.Save(_settings);
	}

	public void SetThemePresetsExpanded(bool expanded)
	{
		_settings.ThemePresetsExpanded = expanded;
		_settingsService.Save(_settings);
	}

	public bool PetEnabled
	{
		get => _settings.PetEnabled;
		set
		{
			if (_settings.PetEnabled != value)
			{
				_settings.PetEnabled = value;
				OnPropertyChanged(nameof(PetEnabled));
				OnPropertyChanged(nameof(PetStatusText));
				_settingsService.Save(_settings);
				PetVisibilityChanged?.Invoke(value);
			}
		}
	}

	public int PetScalePercent
	{
		get => Math.Clamp(_settings.PetScalePercent, 60, 180);
		set
		{
			int clamped = Math.Clamp(value, 60, 180);
			if (_settings.PetScalePercent != clamped)
			{
				_settings.PetScalePercent = clamped;
				OnPropertyChanged(nameof(PetScalePercent));
				_settingsService.Save(_settings);
				PetScaleChanged?.Invoke(clamped);
			}
		}
	}

	public string PetStatusText => PetEnabled ? Loc.T("已显示") : Loc.T("已隐藏");

	public string? PetCustomIdleGifPath => _settings.PetCustomIdleGifPath;
	public string? PetCustomGrooveGifPath => _settings.PetCustomGrooveGifPath;
	public string? PetCustomClickGifPath => _settings.PetCustomClickGifPath;

	public void TogglePetVisibility()
	{
		PetEnabled = !PetEnabled;
	}

	public bool PetLyricsEnabled
	{
		get => _settings.PetLyricsEnabled;
		set
		{
			if (_settings.PetLyricsEnabled != value)
			{
				_settings.PetLyricsEnabled = value;
				OnPropertyChanged(nameof(PetLyricsEnabled));
				_settingsService.Save(_settings);
				PetLyricsChanged?.Invoke(value);
			}
		}
	}

	public void TogglePetLyrics()
	{
		PetLyricsEnabled = !PetLyricsEnabled;
	}

	public int PetGifSpeedPercent
	{
		get => Math.Clamp(_settings.PetGifSpeedPercent, 50, 200);
		set
		{
			int clamped = Math.Clamp(value, 50, 200);
			if (_settings.PetGifSpeedPercent != clamped)
			{
				_settings.PetGifSpeedPercent = clamped;
				OnPropertyChanged(nameof(PetGifSpeedPercent));
				_settingsService.Save(_settings);
				PetGifSpeedChanged?.Invoke(clamped);
			}
		}
	}

	public int PetBubbleScalePercent
	{
		get => Math.Clamp(_settings.PetBubbleScalePercent, 60, 180);
		set
		{
			int clamped = Math.Clamp(value, 60, 180);
			if (_settings.PetBubbleScalePercent != clamped)
			{
				_settings.PetBubbleScalePercent = clamped;
				OnPropertyChanged(nameof(PetBubbleScalePercent));
				_settingsService.Save(_settings);
				PetBubbleScaleChanged?.Invoke(clamped);
			}
		}
	}

	public static readonly string[] PetBubbleStyleOrder = { "classic", "crown", "ice", "umbrella", "angel" };

	public int PetAssetStyle
	{
		get => Math.Clamp(_settings.PetAssetStyle, 1, 6);
		set
		{
			int norm = Math.Clamp(value, 1, 6);
			if (_settings.PetAssetStyle != norm)
			{
				_settings.PetAssetStyle = norm;
				OnPropertyChanged(nameof(PetAssetStyle));
				_settingsService.Save(_settings);
				PetAssetStyleChanged?.Invoke(norm);
			}
		}
	}

	public void RequestPetPreviewState(string state) => PetPreviewStateRequested?.Invoke(state);

	public string PetBubbleStyle
	{
		get => string.IsNullOrWhiteSpace(_settings.PetBubbleStyle) ? "classic" : _settings.PetBubbleStyle;
		set
		{
			string norm = Array.IndexOf(PetBubbleStyleOrder, value) >= 0 ? value : "classic";
			if (!string.Equals(_settings.PetBubbleStyle, norm, StringComparison.Ordinal))
			{
				_settings.PetBubbleStyle = norm;
				OnPropertyChanged(nameof(PetBubbleStyle));
				_settingsService.Save(_settings);
				PetBubbleStyleChanged?.Invoke(norm);
			}
		}
	}

	public void CyclePetBubbleStyle()
	{
		int idx = Array.IndexOf(PetBubbleStyleOrder, PetBubbleStyle);
		int next = (idx + 1) % PetBubbleStyleOrder.Length;
		PetBubbleStyle = PetBubbleStyleOrder[next];
	}

	public void ResetPetPosition()
	{
		_settings.PetLeft = null;
		_settings.PetTop = null;
		_settingsService.Save(_settings);
		PetPositionResetRequested?.Invoke();
	}

	public void SavePetPosition(int left, int top)
	{
		if (_settings.PetLeft == left && _settings.PetTop == top)
			return;
		_settings.PetLeft = left;
		_settings.PetTop = top;
		_settingsService.Save(_settings);
	}

	public void SetCustomPetGif(string kind, string? path)
	{
		string normalizedPath = string.IsNullOrWhiteSpace(path) ? string.Empty : path.Trim();
		string? finalPath = string.IsNullOrEmpty(normalizedPath) ? null : normalizedPath;
		string key = (kind ?? string.Empty).Trim().ToLowerInvariant();
		switch (key)
		{
			case "idle":
				_settings.PetCustomIdleGifPath = finalPath;
				OnPropertyChanged(nameof(PetCustomIdleGifPath));
				break;
			case "groove":
				_settings.PetCustomGrooveGifPath = finalPath;
				OnPropertyChanged(nameof(PetCustomGrooveGifPath));
				break;
			case "click":
				_settings.PetCustomClickGifPath = finalPath;
				OnPropertyChanged(nameof(PetCustomClickGifPath));
				break;
			default:
				return;
		}
		_settingsService.Save(_settings);
		PetCustomGifChanged?.Invoke(key, finalPath);
	}
}
