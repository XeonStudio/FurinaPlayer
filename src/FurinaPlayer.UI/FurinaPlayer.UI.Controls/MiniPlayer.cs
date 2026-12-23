using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using FurinaPlayer.UI.Pages;
using FurinaPlayer.UI.ViewModels;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using SkiaSharp;
using SkiaSharp.Views.Windows;
using FurinaPlayer.Core.Models;
using FurinaPlayer.Core.Services;
using WinRT;
using Windows.Foundation;
using Windows.UI;

namespace FurinaPlayer.UI.Controls;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(MiniPlayerWinRTTypeDetails))]
public sealed class MiniPlayer : UserControl, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2409")]
	private Button RecentButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2409")]
	private ListView RecentList;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2409")]
	private bool _contentLoaded;

	private Slider? _seekSlider;
	private TextBlock? _positionText;
	private TextBlock? _durationText;
	private UIElement? _trackInfoPanel;
	private UIElement? _coverBorder;
	private bool _isDraggingSlider;
	private NowPlayingViewModel? _currentVm;
	private SKXamlCanvas? _glassCanvas;
	private Point _pointerNorm = new Point(0.25, 0.2);
	private bool _isPointerOver;
	private bool _pointerEventsHooked;
	private Button? _modeButton;
	private bool _extraControlsAdded;
	private Slider? _volumeSlider;
	private TextBlock? _volumeText;
	private Button? _muteBtn;
	private bool _suppressVolumeSync;
	private int _volumeBeforeMute = 80;
	private Button? _moreMenuButton;
	private Slider? _radiusSpeedSlider;
	private Slider? _radiusPitchSlider;
	private TextBlock? _sleepStatusText;
	private Microsoft.UI.Dispatching.DispatcherQueueTimer? _sleepTimer;
	private DateTime? _sleepDeadlineUtc;
	private FurinaPlayer.Audio.AudioEngine? _subscribedVolumeEngine;

	public static event Action? OpenNowPlayingRequested;
	public event Action? NavigateToPlayingRequested;

	private NowPlayingViewModel? ViewModel => DataContext as NowPlayingViewModel;

	public MiniPlayer()
	{
		InitializeComponent();
		Loaded += OnLoaded;
		Unloaded += OnUnloaded;
		DataContextChanged += OnDataContextChanged;
		ActualThemeChanged += (FrameworkElement _, object _) => ApplyFloatingCapsuleLiquidGlass();
	}

	public void RequestOpenNowPlaying()
	{
		NavigateToPlayingRequested?.Invoke();
	}

	private void AttachOpenNowPlayingGesture(UIElement? element)
	{
		if (element == null) return;
		try
		{
			var prop = typeof(UIElement).GetProperty("ProtectedCursor", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
			prop?.SetValue(element, Microsoft.UI.Input.InputSystemCursor.Create(Microsoft.UI.Input.InputSystemCursorShape.Hand));
		}
		catch { }

		element.Tapped -= OnTrackInfoTapped;
		element.Tapped += OnTrackInfoTapped;
	}

	private void OnTrackInfoTapped(object sender, TappedRoutedEventArgs e)
	{
		e.Handled = true;
		RequestOpenNowPlaying();
	}

	private static UIElement? FindElementByName(DependencyObject? parent, string name)
	{
		if (parent == null) return null;
		int count = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChildrenCount(parent);
		for (int i = 0; i < count; i++)
		{
			var child = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChild(parent, i);
			if (child is FrameworkElement fe && fe.Name == name)
			{
				return fe;
			}
			var result = FindElementByName(child, name);
			if (result != null) return result;
		}
		return null;
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		Loc.LanguageChanged -= OnLanguageChanged;
		Loc.LanguageChanged += OnLanguageChanged;
		HookViewModel(ViewModel);
		EnsureMiniPlayerExtraControls();
		SubscribeVolumeEngine();
		ApplyFloatingCapsuleLiquidGlass();
		FluentIconFactory.UpgradeButtonsInVisualTree(this);
		UpdateModeButtonFluentIcon();
		UpdateTimes();
		AttachOpenNowPlayingGesture(_trackInfoPanel ?? FindName("TrackInfoPanel") as UIElement ?? FindElementByName(this, "TrackInfoPanel"));
		AttachOpenNowPlayingGesture(_coverBorder ?? FindName("CoverBorder") as UIElement ?? FindElementByName(this, "CoverBorder"));
		if (_sleepDeadlineUtc.HasValue && _sleepDeadlineUtc.Value > DateTime.UtcNow)
		{
			_sleepTimer?.Start();
		}
	}

	private void ApplyFloatingCapsuleLiquidGlass()
	{
		try
		{
			bool isDark = LiquidGlassEngine.IsElementDarkTheme(this);
			FrameworkElement? rootContainer = Content as FrameworkElement;
			if (rootContainer == null && VisualTreeHelper.GetChildrenCount(this) > 0)
			{
				rootContainer = VisualTreeHelper.GetChild(this, 0) as FrameworkElement;
			}

			Border? rootBorder = rootContainer as Border;
			Grid? rootGrid = rootContainer as Grid ?? (rootBorder?.Child as Grid);

			if (rootBorder != null)
			{
				rootBorder.CornerRadius = new CornerRadius(18);
				rootBorder.BorderThickness = new Thickness(1);
				rootBorder.Background = LiquidGlassEngine.CreateSurfaceBrush(LiquidGlassVariant.FloatingBar, isDark, _isPointerOver ? 1.04 : 1.0, _pointerNorm);
				rootBorder.BorderBrush = LiquidGlassEngine.CreateSpecularRimBrush(LiquidGlassVariant.FloatingBar, isDark, _isPointerOver, false, _pointerNorm);
				LiquidGlassEngine.AttachInteractiveLiquidGlass(rootBorder, LiquidGlassVariant.FloatingBar, isDark, enablePointerTracking: false);
			}
			else if (rootGrid != null)
			{
				rootGrid.CornerRadius = new CornerRadius(18);
				rootGrid.BorderThickness = new Thickness(1);
				rootGrid.Background = LiquidGlassEngine.CreateSurfaceBrush(LiquidGlassVariant.FloatingBar, isDark, _isPointerOver ? 1.04 : 1.0, _pointerNorm);
				rootGrid.BorderBrush = LiquidGlassEngine.CreateSpecularRimBrush(LiquidGlassVariant.FloatingBar, isDark, _isPointerOver, false, _pointerNorm);
				LiquidGlassEngine.AttachInteractiveLiquidGlass(rootGrid, LiquidGlassVariant.FloatingBar, isDark, enablePointerTracking: false);
			}

			if (rootGrid != null && _glassCanvas == null)
			{
				_glassCanvas = new SKXamlCanvas
				{
					IsHitTestVisible = false,
					HorizontalAlignment = HorizontalAlignment.Stretch,
					VerticalAlignment = VerticalAlignment.Stretch
				};
				Grid.SetRowSpan(_glassCanvas, 8);
				Grid.SetColumnSpan(_glassCanvas, 8);
				_glassCanvas.PaintSurface += OnMiniPlayerGlassPaint;
				rootGrid.Children.Insert(0, _glassCanvas);
			}

			if (!_pointerEventsHooked)
			{
				_pointerEventsHooked = true;
				PointerEntered += OnBarPointerEntered;
				// 移除 PointerMoved 中的无效高频 Invalidate 与画刷重置，保持平滑稳定的毛玻璃背景
				PointerExited += OnBarPointerExited;
			}

			LiquidGlassEngine.UpgradeVisualTreeToLiquidGlass(this, isDark);
			_glassCanvas?.Invalidate();
		}
		catch (Exception ex)
		{
			Debug.WriteLine($"ApplyFloatingCapsuleLiquidGlass error: {ex.Message}");
		}
	}

	private void UpdateRootBarBrushes()
	{
		bool isDark = LiquidGlassEngine.IsElementDarkTheme(this);
		bool useBackdropBar = LiquidGlassEngine.ActiveThemeMode is "liquid-glass" or "acrylic";
		Brush barBrush = useBackdropBar
			? LiquidGlassEngine.CreateBackdropGlassBrush(LiquidGlassVariant.FloatingBar, isDark, _isPointerOver ? 0.90 : 0.80)
			: LiquidGlassEngine.CreateSurfaceBrush(LiquidGlassVariant.FloatingBar, isDark, _isPointerOver ? 1.04 : 1.0, _pointerNorm);
		Brush rimBrush = LiquidGlassEngine.CreateSpecularRimBrush(LiquidGlassVariant.FloatingBar, isDark, _isPointerOver, false, _pointerNorm);
		FrameworkElement? rootContainer = Content as FrameworkElement;
		if (rootContainer is Border rootBorder)
		{
			rootBorder.Background = barBrush;
			rootBorder.BorderBrush = rimBrush;
		}
		else if (rootContainer is Grid rootGrid)
		{
			rootGrid.Background = barBrush;
			rootGrid.BorderBrush = rimBrush;
		}
	}

	private void OnBarPointerEntered(object sender, PointerRoutedEventArgs e)
	{
		_isPointerOver = true;
		if (ActualWidth > 0 && ActualHeight > 0)
		{
			var pt = e.GetCurrentPoint(this).Position;
			_pointerNorm = new Point(
				Math.Clamp(pt.X / ActualWidth, 0.0, 1.0),
				Math.Clamp(pt.Y / ActualHeight, 0.0, 1.0));
		}
		UpdateRootBarBrushes();
		_glassCanvas?.Invalidate();
	}

	private void OnBarPointerMoved(object sender, PointerRoutedEventArgs e)
	{
		// 移除 PointerMoved 中的无效高频 Invalidate 与画刷重置，保持平滑稳定的毛玻璃背景，子元素禁用 PointerMoved 重绘，彻底消除闪烁
	}

	private void OnBarPointerExited(object sender, PointerRoutedEventArgs e)
	{
		_isPointerOver = false;
		_pointerNorm = new Point(0.25, 0.2);
		UpdateRootBarBrushes();
		_glassCanvas?.Invalidate();
	}

	private void OnMiniPlayerGlassPaint(object? sender, SKPaintSurfaceEventArgs e)
	{
		var canvas = e.Surface.Canvas;
		canvas.Clear(SKColors.Transparent);
		float w = e.Info.Width;
		float h = e.Info.Height;
		if (w <= 4f || h <= 4f) return;

		bool isDark = LiquidGlassEngine.IsElementDarkTheme(this);
		float px = (float)_pointerNorm.X * w;
		float py = (float)_pointerNorm.Y * h;

		// 1. 胶囊顶部镜面折射高光弧线 (Top Specular Lensing Arc)
		using (var topArcShader = SKShader.CreateLinearGradient(
			new SKPoint(0, 0),
			new SKPoint(w, 0),
			new SKColor[]
			{
				new SKColor(255, 255, 255, 0),
				new SKColor(255, 255, 255, isDark ? (byte)110 : (byte)230),
				new SKColor(165, 215, 255, isDark ? (byte)125 : (byte)240),
				new SKColor(255, 255, 255, 0)
			},
			new float[] { 0f, 0.22f, 0.78f, 1f },
			SKShaderTileMode.Clamp))
		using (var topArcPaint = new SKPaint
		{
			Shader = topArcShader,
			IsAntialias = true,
			Style = SKPaintStyle.Stroke,
			StrokeWidth = 1.5f
		})
		{
			canvas.DrawLine(18f, 1f, w - 18f, 1f, topArcPaint);
		}

		// 2. 指针跟随流体聚光折射晕 (Interactive Pointer Specular Glint)
		float glintRadius = Math.Max(w * 0.28f, 160f);
		byte glintAlpha = _isPointerOver ? (isDark ? (byte)42 : (byte)95) : (isDark ? (byte)18 : (byte)45);
		using (var glintShader = SKShader.CreateRadialGradient(
			new SKPoint(px, py),
			glintRadius,
			new SKColor[]
			{
				isDark ? new SKColor(125, 211, 252, glintAlpha) : new SKColor(255, 255, 255, glintAlpha),
				isDark ? new SKColor(99, 102, 241, (byte)(glintAlpha / 3)) : new SKColor(186, 230, 253, (byte)(glintAlpha / 2)),
				SKColors.Transparent
			},
			new float[] { 0f, 0.5f, 1f },
			SKShaderTileMode.Clamp))
		using (var glintPaint = new SKPaint
		{
			Shader = glintShader,
			IsAntialias = true
		})
		{
			canvas.DrawCircle(px, py, glintRadius, glintPaint);
		}
	}

	private void OnUnloaded(object sender, RoutedEventArgs e)
	{
		Loc.LanguageChanged -= OnLanguageChanged;
		UnsubscribeVolumeEngine();
		_sleepTimer?.Stop();
		UnhookViewModel(_currentVm);
	}

	private void OnLanguageChanged(string _)
	{
		if (DispatcherQueue is { } dq)
		{
			dq.TryEnqueue(() =>
			{
				UpdateModeButtonFluentIcon();
				if (_muteBtn != null) ToolTipService.SetToolTip(_muteBtn, Loc.T("静音 / 取消静音"));
				if (_moreMenuButton != null) ToolTipService.SetToolTip(_moreMenuButton, Loc.T("更多"));
				if (_moreMenuButton?.Flyout is Flyout flyout)
				{
					RebuildMoreFlyoutContent(flyout);
				}
			});
		}
	}

	private void SubscribeVolumeEngine()
	{
		var engine = FurinaPlayer.Audio.AudioEngine.Instance;
		if (ReferenceEquals(_subscribedVolumeEngine, engine)) return;
		UnsubscribeVolumeEngine();
		if (engine != null)
		{
			_subscribedVolumeEngine = engine;
			_subscribedVolumeEngine.VolumeChanged += OnEngineVolumeChanged;
		}
	}

	private void UnsubscribeVolumeEngine()
	{
		if (_subscribedVolumeEngine != null)
		{
			_subscribedVolumeEngine.VolumeChanged -= OnEngineVolumeChanged;
			_subscribedVolumeEngine = null;
		}
	}

	private void OnEngineVolumeChanged(int v)
	{
		DispatcherQueue?.TryEnqueue(() =>
		{
			if (_volumeSlider != null && (int)Math.Round(_volumeSlider.Value) != v)
			{
				_suppressVolumeSync = true;
				_volumeSlider.Value = v;
				_suppressVolumeSync = false;
			}
		});
	}

	private void OnDataContextChanged(FrameworkElement sender, DataContextChangedEventArgs args)
	{
		HookViewModel(args.NewValue as NowPlayingViewModel);
	}

	private void HookViewModel(NowPlayingViewModel? vm)
	{
		if (_currentVm != null)
		{
			_currentVm.PropertyChanged -= OnVmPropertyChanged;
		}
		_currentVm = vm;
		if (_currentVm != null)
		{
			_currentVm.PropertyChanged += OnVmPropertyChanged;
			UpdateSlider();
			UpdateTimes();
		}
	}

	private void UnhookViewModel(NowPlayingViewModel? vm)
	{
		if (vm != null)
		{
			vm.PropertyChanged -= OnVmPropertyChanged;
		}
		_currentVm = null;
	}

	private void OnVmPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
	{
		if (e.PropertyName == nameof(NowPlayingViewModel.Position) ||
		    e.PropertyName == nameof(NowPlayingViewModel.PositionPercent) ||
		    e.PropertyName == nameof(NowPlayingViewModel.Duration))
		{
			UpdateSlider();
			if (!_isDraggingSlider)
			{
				UpdateTimes();
			}
		}
		else if (e.PropertyName == nameof(NowPlayingViewModel.ModeText))
		{
			UpdateModeButtonFluentIcon();
		}
	}

	private void UpdateModeButtonFluentIcon()
	{
		try
		{
			string rawModeText = _currentVm?.ModeText ?? "顺序播放";
			if (_modeButton != null)
			{
				UpdateModeButton(_modeButton, rawModeText);
				return;
			}
			FindAndUpdateModeButton(this, rawModeText);
		}
		catch
		{
		}
	}

	private static void UpdateModeButton(Button btn, string rawModeText)
	{
		FluentIconFactory.SetButtonFluentIcon(btn, FluentIconFactory.ResolvePlayModeKind(rawModeText), Loc.T(rawModeText), 18);
		ToolTipService.SetToolTip(btn, Loc.T("播放模式"));
	}

	private void FindAndUpdateModeButton(DependencyObject? root, string rawModeText)
	{
		if (root == null) return;
		int count = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChildrenCount(root);
		for (int i = 0; i < count; i++)
		{
			var child = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChild(root, i);
			if (child is Button btn && ToolTipService.GetToolTip(btn) is string tt &&
			    (tt.Contains("播放模式") || tt == Loc.T("播放模式")))
			{
				_modeButton = btn;
				UpdateModeButton(btn, rawModeText);
				return;
			}
			FindAndUpdateModeButton(child, rawModeText);
		}
	}

	private void UpdateSlider()
	{
		if (!_isDraggingSlider && _seekSlider != null && _currentVm != null)
		{
			_seekSlider.Value = _currentVm.PositionPercent;
		}
	}

	private void UpdateTimes()
	{
		if (_currentVm != null)
		{
			if (_positionText != null)
			{
				_positionText.Text = NowPlayingPage.FormatTime(_currentVm.Position);
			}
			if (_durationText != null)
			{
				_durationText.Text = NowPlayingPage.FormatTime(_currentVm.Duration);
			}
		}
	}

	private async void OnRecentFlyoutOpening(object sender, object e)
	{
		if (ViewModel != null)
		{
			await ViewModel.LoadRecentAsync();
		}
	}

	private void OnSeekPointerPressed(object sender, PointerRoutedEventArgs e)
	{
		_isDraggingSlider = true;
		ViewModel?.BeginSeek();
	}

	private void OnSeekPointerReleased(object sender, PointerRoutedEventArgs e)
	{
		if (!_isDraggingSlider)
		{
			return;
		}
		_isDraggingSlider = false;
		NowPlayingViewModel viewModel = ViewModel;
		if (viewModel != null && sender is Slider slider)
		{
			viewModel.SeekToPercent(slider.Value);
			UpdateTimes();
		}
	}

	private void OnSeekPointerCaptureLost(object sender, PointerRoutedEventArgs e)
	{
		if (!_isDraggingSlider)
		{
			return;
		}
		_isDraggingSlider = false;
		NowPlayingViewModel viewModel = ViewModel;
		if (viewModel != null && sender is Slider slider)
		{
			viewModel.SeekToPercent(slider.Value);
			UpdateTimes();
		}
	}

	private void OnSeekPointerMoved(object sender, PointerRoutedEventArgs e)
	{
		NowPlayingViewModel viewModel = ViewModel;
		if (viewModel != null && !(viewModel.Duration.TotalSeconds <= 0.0) && sender is Slider { ActualWidth: not (<=0.0) } slider)
		{
			TimeSpan t = TimeSpan.FromSeconds(Math.Clamp(e.GetCurrentPoint(slider).Position.X / slider.ActualWidth, 0.0, 1.0) * viewModel.Duration.TotalSeconds);
			ToolTipService.SetToolTip(slider, NowPlayingPage.FormatTime(t) + " / " + NowPlayingPage.FormatTime(viewModel.Duration));
			if (_isDraggingSlider && _positionText != null)
			{
				_positionText.Text = NowPlayingPage.FormatTime(t);
			}
		}
	}

	private void OnSeekPointerExited(object sender, PointerRoutedEventArgs e)
	{
		if (sender is Slider element)
		{
			ToolTipService.SetToolTip(element, null);
		}
	}

	private void OnRecentItemClick(object sender, ItemClickEventArgs e)
	{
		if (e.ClickedItem is Track parameter)
		{
			ViewModel?.PlayRecentCommand?.Execute(parameter);
		}
	}

	private void EnsureMiniPlayerExtraControls()
	{
		if (_extraControlsAdded || RecentButton == null) return;
		if (RecentButton.Parent is not Panel rightPanel) return;

		_extraControlsAdded = true;
		var engine = FurinaPlayer.Audio.AudioEngine.Instance;
		int initVol = engine?.Volume ?? 80;

		// 1. Volume Control (Mute Button + Compact Slider + Percentage)
		var volStack = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 6,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(4, 0, 4, 0)
		};

		_muteBtn = new Button
		{
			Padding = new Thickness(6),
			CornerRadius = new CornerRadius(8),
			Background = new SolidColorBrush(Colors.Transparent),
			BorderThickness = new Thickness(0),
			Content = new FontIcon { Glyph = "\uE767", FontSize = 14 }
		};
		ToolTipService.SetToolTip(_muteBtn, Loc.T("静音 / 取消静音"));
		_muteBtn.Click += (_, _) =>
		{
			var eng = FurinaPlayer.Audio.AudioEngine.Instance;
			if (eng == null || _volumeSlider == null) return;
			if (eng.Volume > 0)
			{
				_volumeBeforeMute = eng.Volume;
				_volumeSlider.Value = 0;
			}
			else
			{
				_volumeSlider.Value = Math.Max(10, _volumeBeforeMute);
			}
		};
		volStack.Children.Add(_muteBtn);

		_volumeSlider = new Slider
		{
			Width = 88,
			Minimum = 0,
			Maximum = 100,
			StepFrequency = 1,
			Value = initVol,
			VerticalAlignment = VerticalAlignment.Center
		};
		_volumeText = new TextBlock
		{
			Text = $"{initVol}%",
			FontSize = 11.5,
			Width = 34,
			Opacity = 0.8,
			VerticalAlignment = VerticalAlignment.Center
		};
		_volumeSlider.ValueChanged += (_, e) =>
		{
			int v = (int)Math.Round(e.NewValue);
			if (_volumeText != null) _volumeText.Text = $"{v}%";
			if (_muteBtn?.Content is FontIcon fi)
			{
				fi.Glyph = v <= 0 ? "\uE74F" : (v < 45 ? "\uE993" : "\uE767");
			}
			if (!_suppressVolumeSync && FurinaPlayer.Audio.AudioEngine.Instance != null)
			{
				FurinaPlayer.Audio.AudioEngine.Instance.Volume = v;
			}
		};
		SubscribeVolumeEngine();
		volStack.Children.Add(_volumeSlider);
		volStack.Children.Add(_volumeText);

		int recentIdx = rightPanel.Children.IndexOf(RecentButton);
		rightPanel.Children.Insert(Math.Max(0, recentIdx), volStack);

		// 2. "更多" Ellipsis Button + Secondary Flyout Menu (Radius Speed, Radius Pitch, Sleep Timer)
		_moreMenuButton = new Button
		{
			Padding = new Thickness(7, 6, 7, 6),
			CornerRadius = new CornerRadius(9),
			Background = new SolidColorBrush(Colors.Transparent),
			BorderThickness = new Thickness(0),
			Content = new FontIcon { Glyph = "\uE712", FontSize = 15 }
		};
		ToolTipService.SetToolTip(_moreMenuButton, Loc.T("更多"));

		var flyout = new Flyout { Placement = Microsoft.UI.Xaml.Controls.Primitives.FlyoutPlacementMode.TopEdgeAlignedRight };
		RebuildMoreFlyoutContent(flyout);
		_moreMenuButton.Flyout = flyout;
		rightPanel.Children.Add(_moreMenuButton);
	}

	private void RebuildMoreFlyoutContent(Flyout flyout)
	{
		double curSpeed = _radiusSpeedSlider?.Value ?? 1.00;
		double curPitch = _radiusPitchSlider?.Value ?? 0.0;
		string curSleepText = _sleepDeadlineUtc.HasValue && _sleepDeadlineUtc.Value > DateTime.UtcNow
			? _sleepStatusText?.Text ?? Loc.T("未开启")
			: Loc.T("未开启");

		var flyStack = new StackPanel { Spacing = 12, Width = 300, Padding = new Thickness(4) };

		flyStack.Children.Add(new TextBlock
		{
			Text = Loc.T("更多播放控制 · iZotope Radius 引擎"),
			FontSize = 13.5,
			FontWeight = Microsoft.UI.Text.FontWeights.SemiBold
		});

		// Radius Speed Slider
		var speedValTb = new TextBlock { Text = $"{curSpeed:F2}x", FontSize = 12, FontWeight = Microsoft.UI.Text.FontWeights.SemiBold };
		var speedHdr = new Grid();
		speedHdr.Children.Add(new TextBlock { Text = Loc.T("播放倍速 (Radius 保调变速)"), FontSize = 12.5 });
		speedValTb.HorizontalAlignment = HorizontalAlignment.Right;
		speedHdr.Children.Add(speedValTb);
		flyStack.Children.Add(speedHdr);

		_radiusSpeedSlider = new Slider { Minimum = 0.50, Maximum = 2.00, StepFrequency = 0.05, Value = curSpeed };
		_radiusSpeedSlider.ValueChanged += (_, e) =>
		{
			speedValTb.Text = $"{e.NewValue:F2}x";
			FurinaPlayer.Audio.AudioEngine.Instance?.SetPlaybackSpeed(e.NewValue);
		};
		flyStack.Children.Add(_radiusSpeedSlider);

		var speedChips = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
		foreach (double spd in new[] { 0.75, 1.00, 1.25, 1.50 })
		{
			double captured = spd;
			var cb = new Button { Content = $"{spd:0.##}x", FontSize = 11.5, Padding = new Thickness(8, 3, 8, 3), CornerRadius = new CornerRadius(6) };
			cb.Click += (_, _) => { if (_radiusSpeedSlider != null) _radiusSpeedSlider.Value = captured; };
			speedChips.Children.Add(cb);
		}
		flyStack.Children.Add(speedChips);

		// Radius Pitch Slider
		var pitchValTb = new TextBlock { Text = $"{curPitch:+0.0;-0.0;0.0} st", FontSize = 12, FontWeight = Microsoft.UI.Text.FontWeights.SemiBold };
		var pitchHdr = new Grid();
		pitchHdr.Children.Add(new TextBlock { Text = Loc.T("变调移调 (Radius 保速半音)"), FontSize = 12.5 });
		pitchValTb.HorizontalAlignment = HorizontalAlignment.Right;
		pitchHdr.Children.Add(pitchValTb);
		flyStack.Children.Add(pitchHdr);

		_radiusPitchSlider = new Slider { Minimum = -12.0, Maximum = 12.0, StepFrequency = 0.5, Value = curPitch };
		_radiusPitchSlider.ValueChanged += (_, e) =>
		{
			pitchValTb.Text = $"{e.NewValue:+0.0;-0.0;0.0} st";
			FurinaPlayer.Audio.AudioEngine.Instance?.SetPitchShiftSemitones(e.NewValue);
		};
		flyStack.Children.Add(_radiusPitchSlider);

		var pitchChips = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
		foreach (double st in new[] { -2.0, 0.0, 2.0, 4.0 })
		{
			double captured = st;
			var cb = new Button { Content = st == 0 ? Loc.T("原调") : $"{st:+0;-0} st", FontSize = 11.5, Padding = new Thickness(8, 3, 8, 3), CornerRadius = new CornerRadius(6) };
			cb.Click += (_, _) => { if (_radiusPitchSlider != null) _radiusPitchSlider.Value = captured; };
			pitchChips.Children.Add(cb);
		}
		flyStack.Children.Add(pitchChips);

		// Sleep Timer
		flyStack.Children.Add(new MenuFlyoutSeparator());
		var sleepHdr = new Grid();
		sleepHdr.Children.Add(new TextBlock { Text = Loc.T("自定义播放定时器 (睡眠模式)"), FontSize = 12.5, FontWeight = Microsoft.UI.Text.FontWeights.SemiBold });
		_sleepStatusText = new TextBlock { Text = curSleepText, FontSize = 11.5, Opacity = 0.75, HorizontalAlignment = HorizontalAlignment.Right };
		sleepHdr.Children.Add(_sleepStatusText);
		flyStack.Children.Add(sleepHdr);

		var timerRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
		foreach (int mins in new[] { 0, 15, 30, 60 })
		{
			int m = mins;
			var tb = new Button
			{
				Content = m == 0 ? Loc.T("关闭") : Loc.F("{0}分", m),
				FontSize = 11.5,
				Padding = new Thickness(8, 4, 8, 4),
				CornerRadius = new CornerRadius(6)
			};
			tb.Click += (_, _) => StartSleepTimerMinutes(m);
			timerRow.Children.Add(tb);
		}
		flyStack.Children.Add(timerRow);

		var customTimerRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
		var customMinsBox = new NumberBox { Minimum = 1, Maximum = 360, Value = 20, Width = 110, SpinButtonPlacementMode = NumberBoxSpinButtonPlacementMode.Compact };
		var applyCustomBtn = new Button { Content = Loc.T("启动定时"), CornerRadius = new CornerRadius(7), Padding = new Thickness(10, 5, 10, 5) };
		applyCustomBtn.Click += (_, _) => StartSleepTimerMinutes((int)Math.Clamp(customMinsBox.Value, 1, 360));
		customTimerRow.Children.Add(customMinsBox);
		customTimerRow.Children.Add(applyCustomBtn);
		flyStack.Children.Add(customTimerRow);

		flyout.Content = flyStack;
	}

	private void StartSleepTimerMinutes(int minutes)
	{
		if (minutes <= 0)
		{
			_sleepDeadlineUtc = null;
			_sleepTimer?.Stop();
			if (_sleepStatusText != null) _sleepStatusText.Text = Loc.T("未开启");
			return;
		}

		_sleepDeadlineUtc = DateTime.UtcNow.AddMinutes(minutes);
		if (_sleepTimer == null && DispatcherQueue != null)
		{
			_sleepTimer = DispatcherQueue.CreateTimer();
			_sleepTimer.Interval = TimeSpan.FromSeconds(1);
			_sleepTimer.Tick += (_, _) =>
			{
				if (_sleepDeadlineUtc == null)
				{
					_sleepTimer.Stop();
					return;
				}
				var rem = _sleepDeadlineUtc.Value - DateTime.UtcNow;
				if (rem <= TimeSpan.Zero)
				{
					_sleepDeadlineUtc = null;
					_sleepTimer.Stop();
					if (_sleepStatusText != null) _sleepStatusText.Text = Loc.T("已到时暂停");
					FurinaPlayer.Audio.AudioEngine.Instance?.Pause();
					return;
				}
				if (_sleepStatusText != null)
				{
					_sleepStatusText.Text = $"{(int)rem.TotalMinutes:D2}:{rem.Seconds:D2}";
				}
			};
		}
		if (_sleepStatusText != null) _sleepStatusText.Text = $"{minutes:D2}:00";
		_sleepTimer?.Start();
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2409")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///FurinaPlayer.UI/Controls/MiniPlayer.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Nested);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2409")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 4:
			RecentButton = target.As<Button>();
			break;
		case 5:
			target.As<Flyout>().Opening += OnRecentFlyoutOpening;
			break;
		case 6:
			RecentList = target.As<ListView>();
			RecentList.ItemClick += OnRecentItemClick;
			break;
		case 7:
		{
			Slider slider = target.As<Slider>();
			_seekSlider = slider;
			slider.AddHandler(UIElement.PointerPressedEvent, new PointerEventHandler(OnSeekPointerPressed), true);
			slider.AddHandler(UIElement.PointerReleasedEvent, new PointerEventHandler(OnSeekPointerReleased), true);
			slider.AddHandler(UIElement.PointerCaptureLostEvent, new PointerEventHandler(OnSeekPointerCaptureLost), true);
			slider.PointerMoved += OnSeekPointerMoved;
			slider.PointerExited += OnSeekPointerExited;
			UpdateSlider();
			break;
		}
		case 8:
			_positionText = target.As<TextBlock>();
			UpdateTimes();
			break;
		case 9:
			_durationText = target.As<TextBlock>();
			UpdateTimes();
			break;
		case 10:
			_trackInfoPanel = target as UIElement ?? (target is IWinRTObject ? target.As<UIElement>() : null);
			AttachOpenNowPlayingGesture(_trackInfoPanel);
			break;
		case 11:
			_coverBorder = target as UIElement ?? (target is IWinRTObject ? target.As<UIElement>() : null);
			AttachOpenNowPlayingGesture(_coverBorder);
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2409")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		return null;
	}
}
