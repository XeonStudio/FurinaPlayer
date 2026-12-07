using System;
using System.Collections.Generic;
using System.Linq;
using FurinaPlayer.Audio.Dsp;
using FurinaPlayer.Core.Services;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using SkiaSharp;
using SkiaSharp.Views.Windows;
using Windows.Foundation;
using Windows.UI;

namespace FurinaPlayer.UI.Controls;

/// <summary>
/// iZotope Neoverb Pro-faithful Studio Space &amp; Reverb Workbench Control.
/// Supports Collapsed Blend Pad view, Expanded 3-Row Advanced Matrix view,
/// Mod XY Pad, Pre-Delay/Smooth/Output Faders, Interactive 3-Band Pre/Reverb EQ
/// with Auto Cut / Unmask / Masking Meter, and 5 Secondary Overlays.
/// </summary>
public sealed partial class NeoverbWorkbenchControl : UserControl
{
	private static readonly Color BgStudio = Color.FromArgb(255, 22, 24, 29);
	private static readonly Color BgHeader = Color.FromArgb(255, 34, 37, 44);
	private static readonly Color BgCell = Color.FromArgb(255, 29, 32, 38);
	private static readonly Color BgCardDeep = Color.FromArgb(255, 19, 21, 26);
	private static readonly Color BorderSubtle = Color.FromArgb(255, 50, 55, 66);
	private static readonly Color TextPrimary = Color.FromArgb(255, 236, 240, 248);
	private static readonly Color TextSecondary = Color.FromArgb(255, 156, 165, 181);
	private static readonly Color CyanAccent = Color.FromArgb(255, 14, 165, 233);
	private static readonly Color MagentaAccent = Color.FromArgb(255, 217, 70, 239);
	private static readonly Color CoralAccent = Color.FromArgb(255, 244, 63, 94);

	private sealed class KnobHandle
	{
		public Grid Container = null!;
		public SKXamlCanvas Canvas = null!;
		public Action Refresh = null!;
	}

	private sealed class ToneBoxHandle
	{
		public StackPanel Container = null!;
		public SKXamlCanvas Canvas = null!;
		public Slider? SubSlider;
		public Action Refresh = null!;
	}

	private sealed class FaderHandle
	{
		public StackPanel Container = null!;
		public SKXamlCanvas Canvas = null!;
		public Action Refresh = null!;
	}

	private FurinaNeoverbProcessor? _processor;
	private bool _suppressEvents;
	private bool _isAdvancedPanelOpen;
	private bool _isDirtyPreset;
	private string _currentPresetName = "Neoverb 默认平衡";
	private int _activeEqTab; // 0=Pre EQ, 1=Reverb EQ
	private int _selectedEqBand = 1;
	private bool _showTooltips = true;
	private bool _showSpectrum = true;
	private DispatcherTimer? _telemetryTimer;

	private readonly List<NeoverbPreset> _allPresets = new();
	private readonly List<NeoverbPreset> _userPresets = new();
	private readonly List<NeoverbStateSnapshot> _undoHistory = new();
	private readonly List<Action> _syncActions = new();

	// Shell containers
	private Grid _studioRoot = null!;
	private Grid _overlayLayer = null!;
	private TextBox _instanceNameBox = null!;
	private TextBlock _instanceNameTb = null!;
	private Button _presetHeaderBtn = null!;
	private TextBlock _presetHeaderTb = null!;
	private ToggleButton _powerBtn = null!;
	private FontIcon _powerIcon = null!;
	private TextBlock _powerLabel = null!;

	// Center collapsed vs expanded host
	private Grid _collapsedBlendHost = null!;
	private Grid _expandedAdvHost = null!;
	private TextBlock _expandArrowTb = null!;
	private TextBlock _collapseArrowTb = null!;

	// Blend pad & collapsed strip
	private SKXamlCanvas _blendPadCanvas = null!;
	private TextBlock _reflDbText = null!;
	private TextBlock _plateDbText = null!;
	private TextBlock _hallDbText = null!;
	private TextBlock _tailOneStripLabel = null!;
	private TextBlock _tailTwoStripLabel = null!;
	private Button _reflMuteStripBtn = null!;
	private Button _t1MuteStripBtn = null!;
	private Button _t2MuteStripBtn = null!;
	private KnobHandle _knobCollapsedRefl = null!;
	private KnobHandle _knobCollapsedT1 = null!;
	private KnobHandle _knobCollapsedT2 = null!;

	// Advanced panel controls
	private TextBlock _advTailOneLabel = null!;
	private TextBlock _advTailTwoLabel = null!;
	private Button _advReflMuteBtn = null!;
	private Button _advT1MuteBtn = null!;
	private Button _advT2MuteBtn = null!;
	private ToggleButton _t1SyncBtn = null!;
	private ComboBox _t1SyncNoteCombo = null!;
	private ToggleButton _t2SyncBtn = null!;
	private ComboBox _t2SyncNoteCombo = null!;
	private KnobHandle _knobAdvReflSpace = null!;
	private KnobHandle _knobAdvReflTime = null!;
	private KnobHandle _knobAdvReflSize = null!;
	private KnobHandle _knobAdvReflDiff = null!;
	private KnobHandle _knobAdvReflAngle = null!;
	private ToneBoxHandle _toneReflLp = null!;
	private KnobHandle _knobAdvT1Space = null!;
	private KnobHandle _knobAdvT1Time = null!;
	private KnobHandle _knobAdvT1Size = null!;
	private KnobHandle _knobAdvT1Diff = null!;
	private KnobHandle _knobAdvT1Atk = null!;
	private ToneBoxHandle _toneT1Cross = null!;
	private ToneBoxHandle _toneT1Damp = null!;
	private KnobHandle _knobAdvT2Space = null!;
	private KnobHandle _knobAdvT2Time = null!;
	private KnobHandle _knobAdvT2Size = null!;
	private KnobHandle _knobAdvT2Diff = null!;
	private KnobHandle _knobAdvT2Atk = null!;
	private ToneBoxHandle _toneT2Cross = null!;
	private ToneBoxHandle _toneT2Damp = null!;

	// Right sidebar (Mod, Pre-Delay, Smooth, Output)
	private ToggleButton _modPitchBtn = null!;
	private ToggleButton _modMatrixBtn = null!;
	private TextBlock _modRateValTb = null!;
	private TextBlock _modDepthValTb = null!;
	private SKXamlCanvas _modPadCanvas = null!;
	private ToggleButton _pdSyncBtn = null!;
	private ComboBox _pdSyncNoteCombo = null!;
	private KnobHandle _knobPreDelay = null!;
	private ToggleButton _smoothPowerBtn = null!;
	private KnobHandle _knobSmooth = null!;
	private FaderHandle _faderDryWet = null!;
	private FaderHandle _faderLevel = null!;

	// Bottom EQ section
	private StackPanel _maskingPanel = null!;
	private ComboBox _maskingCombo = null!;
	private Button _btnPreEqTab = null!;
	private Button _btnRevEqTab = null!;
	private ToggleButton _preEqPowerBtn = null!;
	private ToggleButton _revEqPowerBtn = null!;
	private ToggleButton _eqAssistBtn = null!;
	private TextBlock _eqAssistText = null!;
	private StackPanel _eqAmountHost = null!;
	private Slider _eqAmountSlider = null!;
	private SKXamlCanvas _eqCanvas = null!;
	private Button _shapeLowShelfBtn = null!;
	private Button _shapeHighPassBtn = null!;
	private Button _shapeBellBtn = null!;
	private Button _shapeHighShelfBtn = null!;
	private Button _shapeLowPassBtn = null!;
	private TextBlock _eqFreqReadout = null!;
	private TextBlock _eqGainReadout = null!;
	private TextBlock _eqQReadout = null!;

	private bool _draggingPad;
	private bool _draggingMod;
	private int _draggingEqBand = -1;

	public event Action? ParametersChanged;

	public bool IsAdvancedPanelOpen
	{
		get => _isAdvancedPanelOpen;
		set
		{
			_isAdvancedPanelOpen = value;
			UpdateAdvancedPanelVisibility();
		}
	}

	public NeoverbWorkbenchControl()
	{
		RequestedTheme = ElementTheme.Dark;
		LoadPresetCatalog();
		BuildUi();
		Loaded += OnControlLoaded;
		Unloaded += OnControlUnloaded;
	}

	private void OnControlLoaded(object sender, RoutedEventArgs e)
	{
		StartTelemetryTimer();
		SyncFromProcessor();
	}

	private void OnControlUnloaded(object sender, RoutedEventArgs e)
	{
		StopTelemetryTimer();
	}

	private void StartTelemetryTimer()
	{
		if (_telemetryTimer != null) return;
		_telemetryTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
		_telemetryTimer.Tick += (_, _) =>
		{
			if (_processor == null || !_processor.Enabled) return;
			_faderLevel?.Canvas?.Invalidate();
			if (_showSpectrum || _processor.MaskingMeterEnabled)
			{
				_eqCanvas?.Invalidate();
			}
		};
		_telemetryTimer.Start();
	}

	private void StopTelemetryTimer()
	{
		if (_telemetryTimer == null) return;
		_telemetryTimer.Stop();
		_telemetryTimer = null;
	}

	public void BindProcessor(FurinaNeoverbProcessor processor)
	{
		_processor = processor;
		if (_undoHistory.Count == 0 && _processor != null)
		{
			_undoHistory.Add(_processor.CreateSnapshot("Initial State"));
		}
		SyncFromProcessor();
	}

	public void SyncFromProcessor()
	{
		if (_processor == null) return;
		_suppressEvents = true;
		try
		{
			UpdatePowerHeaderVisuals();
			UpdateEngineTypeLabels();
			UpdateModModeButtons();
			UpdateTempoSyncButtons();
			UpdateWeightReadouts();
			UpdateEqTabAndShapeVisuals();

			foreach (var act in _syncActions)
			{
				act();
			}

			_blendPadCanvas?.Invalidate();
			_modPadCanvas?.Invalidate();
			_eqCanvas?.Invalidate();
		}
		finally
		{
			_suppressEvents = false;
		}
	}

	private void NotifyChanged(string snapshotLabel = "Adjust Parameter", bool markDirty = true)
	{
		if (_suppressEvents) return;
		if (markDirty && !_isDirtyPreset)
		{
			_isDirtyPreset = true;
			UpdatePresetHeaderLabel();
		}
		if (_processor != null)
		{
			_processor.MarkEqDirty();
			if (_undoHistory.Count == 0 || !string.Equals(_undoHistory[^1].Label, snapshotLabel, StringComparison.Ordinal) || (DateTime.Now - _undoHistory[^1].Timestamp).TotalSeconds > 1.2)
			{
				_undoHistory.Add(_processor.CreateSnapshot(snapshotLabel));
				if (_undoHistory.Count > 30) _undoHistory.RemoveAt(0);
			}
		}
		ParametersChanged?.Invoke();
	}

	private void BuildUi()
	{
		_studioRoot = new Grid
		{
			Background = new SolidColorBrush(BgStudio),
			CornerRadius = new CornerRadius(12),
			BorderBrush = new SolidColorBrush(BorderSubtle),
			BorderThickness = new Thickness(1)
		};

		var mainLayout = new Grid();
		mainLayout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Header
		mainLayout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Middle Deck
		mainLayout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Bottom EQ Deck

		var header = BuildTopHeaderBar();
		Grid.SetRow(header, 0);
		mainLayout.Children.Add(header);

		var middle = BuildMiddleStudioDeck();
		Grid.SetRow(middle, 1);
		mainLayout.Children.Add(middle);

		var eqDeck = BuildBottomEqDeck();
		Grid.SetRow(eqDeck, 2);
		mainLayout.Children.Add(eqDeck);

		_studioRoot.Children.Add(mainLayout);

		// Secondary modal/drawer overlay host
		_overlayLayer = new Grid
		{
			Visibility = Visibility.Collapsed,
			Background = new SolidColorBrush(Color.FromArgb(195, 10, 12, 16))
		};
		_studioRoot.Children.Add(_overlayLayer);

		Content = _studioRoot;
		UpdateAdvancedPanelVisibility();
	}

	private FrameworkElement BuildTopHeaderBar()
	{
		var bar = new Border
		{
			Background = new SolidColorBrush(BgHeader),
			BorderBrush = new SolidColorBrush(BorderSubtle),
			BorderThickness = new Thickness(0, 0, 0, 1),
			Padding = new Thickness(12, 8, 12, 8)
		};

		var grid = new Grid { ColumnSpacing = 10 };
		grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // Logo + Neoverb + Instance pill + Power
		grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // Spacer
		grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // Assistant + Presets + < >
		grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // Undo + Gear + Help + Adv

		// Left branding & instance pill
		var left = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, VerticalAlignment = VerticalAlignment.Center };
		var logoCanvas = new SKXamlCanvas { Width = 34, Height = 34 };
		logoCanvas.PaintSurface += PaintOrbitalBadge;
		left.Children.Add(logoCanvas);

		left.Children.Add(new TextBlock
		{
			Text = "Neoverb",
			FontSize = 20,
			FontWeight = FontWeights.SemiBold,
			Foreground = new SolidColorBrush(Color.FromArgb(255, 200, 206, 218)),
			VerticalAlignment = VerticalAlignment.Center
		});

		var instanceBorder = new Border
		{
			Background = new SolidColorBrush(BgCardDeep),
			BorderBrush = new SolidColorBrush(BorderSubtle),
			BorderThickness = new Thickness(1),
			CornerRadius = new CornerRadius(4),
			Padding = new Thickness(10, 4, 8, 4),
			MinWidth = 115,
			VerticalAlignment = VerticalAlignment.Center
		};
		var instGrid = new Grid { ColumnSpacing = 8 };
		instGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		instGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		_instanceNameTb = new TextBlock { Text = "Neoverb", FontSize = 12.5, Foreground = new SolidColorBrush(TextPrimary), VerticalAlignment = VerticalAlignment.Center };
		_instanceNameBox = new TextBox { Text = "Neoverb", FontSize = 12, Visibility = Visibility.Collapsed, MinWidth = 90, Padding = new Thickness(4, 2, 4, 2) };
		_instanceNameBox.LostFocus += (_, _) =>
		{
			_instanceNameTb.Text = string.IsNullOrWhiteSpace(_instanceNameBox.Text) ? "Neoverb" : _instanceNameBox.Text.Trim();
			_instanceNameBox.Visibility = Visibility.Collapsed;
			_instanceNameTb.Visibility = Visibility.Visible;
		};
		var editBtn = new Button
		{
			Content = new FontIcon { Glyph = "\uE70F", FontSize = 11, Foreground = new SolidColorBrush(TextSecondary) },
			Background = new SolidColorBrush(Colors.Transparent),
			BorderThickness = new Thickness(0),
			Padding = new Thickness(3)
		};
		editBtn.Click += (_, _) =>
		{
			_instanceNameBox.Text = _instanceNameTb.Text;
			_instanceNameTb.Visibility = Visibility.Collapsed;
			_instanceNameBox.Visibility = Visibility.Visible;
			_instanceNameBox.Focus(FocusState.Programmatic);
		};
		Grid.SetColumn(_instanceNameTb, 0);
		Grid.SetColumn(_instanceNameBox, 0);
		Grid.SetColumn(editBtn, 1);
		instGrid.Children.Add(_instanceNameTb);
		instGrid.Children.Add(_instanceNameBox);
		instGrid.Children.Add(editBtn);
		instanceBorder.Child = instGrid;
		left.Children.Add(instanceBorder);

		_powerIcon = new FontIcon { Glyph = "\uE7E8", FontSize = 13 };
		_powerLabel = new TextBlock { Text = Loc.T("开启"), FontSize = 12, FontWeight = FontWeights.SemiBold };
		_powerBtn = new ToggleButton
		{
			CornerRadius = new CornerRadius(6),
			Padding = new Thickness(10, 5, 10, 5),
			BorderThickness = new Thickness(1),
			Content = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 5, Children = { _powerIcon, _powerLabel } }
		};
		_powerBtn.Click += (_, _) =>
		{
			if (_processor == null) return;
			_processor.Enabled = !_processor.Enabled;
			UpdatePowerHeaderVisuals();
			NotifyChanged(_processor.Enabled ? "Enable Neoverb" : "Bypass Neoverb", markDirty: false);
		};
		left.Children.Add(_powerBtn);
		Grid.SetColumn(left, 0);
		grid.Children.Add(left);

		// Center-right: Reverb Assistant + Presets bar + Prev/Next
		var centerGroup = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 0, VerticalAlignment = VerticalAlignment.Center };
		var assistBtn = new Button
		{
			Content = Loc.T("Reverb Assistant"),
			Background = new SolidColorBrush(Color.FromArgb(255, 62, 68, 80)),
			Foreground = new SolidColorBrush(TextPrimary),
			BorderBrush = new SolidColorBrush(Color.FromArgb(255, 92, 100, 116)),
			BorderThickness = new Thickness(1),
			CornerRadius = new CornerRadius(4, 0, 0, 4),
			Padding = new Thickness(12, 6, 12, 6),
			FontSize = 12.5,
			FontWeight = FontWeights.Medium
		};
		assistBtn.Click += (_, _) => ShowReverbAssistantOverlay();
		centerGroup.Children.Add(assistBtn);

		_presetHeaderTb = new TextBlock { Text = Loc.T(_currentPresetName), FontSize = 12.5, Foreground = new SolidColorBrush(TextPrimary), TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = 175 };
		_presetHeaderBtn = new Button
		{
			Background = new SolidColorBrush(Color.FromArgb(255, 38, 42, 50)),
			BorderBrush = new SolidColorBrush(Color.FromArgb(255, 92, 100, 116)),
			BorderThickness = new Thickness(0, 1, 1, 1),
			CornerRadius = new CornerRadius(0),
			Padding = new Thickness(10, 6, 14, 6),
			Content = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Spacing = 7,
				Children =
				{
					new FontIcon { Glyph = "\uE8FD", FontSize = 12, Foreground = new SolidColorBrush(TextSecondary) },
					_presetHeaderTb
				}
			}
		};
		_presetHeaderBtn.Click += (_, _) => ShowPresetsOverlay();
		centerGroup.Children.Add(_presetHeaderBtn);

		var prevBtn = new Button
		{
			Content = new FontIcon { Glyph = "\uE76B", FontSize = 11, Foreground = new SolidColorBrush(TextPrimary) },
			Background = new SolidColorBrush(Color.FromArgb(255, 50, 55, 66)),
			BorderBrush = new SolidColorBrush(Color.FromArgb(255, 92, 100, 116)),
			BorderThickness = new Thickness(0, 1, 1, 1),
			CornerRadius = new CornerRadius(0),
			Padding = new Thickness(8, 7, 8, 7)
		};
		prevBtn.Click += (_, _) => StepPreset(-1);
		centerGroup.Children.Add(prevBtn);

		var nextBtn = new Button
		{
			Content = new FontIcon { Glyph = "\uE76C", FontSize = 11, Foreground = new SolidColorBrush(TextPrimary) },
			Background = new SolidColorBrush(Color.FromArgb(255, 50, 55, 66)),
			BorderBrush = new SolidColorBrush(Color.FromArgb(255, 92, 100, 116)),
			BorderThickness = new Thickness(0, 1, 1, 1),
			CornerRadius = new CornerRadius(0, 4, 4, 0),
			Padding = new Thickness(8, 7, 8, 7)
		};
		nextBtn.Click += (_, _) => StepPreset(1);
		centerGroup.Children.Add(nextBtn);

		Grid.SetColumn(centerGroup, 2);
		grid.Children.Add(centerGroup);

		// Right utility icons (Undo History, Options Gear, Help ?)
		var rightIcons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, VerticalAlignment = VerticalAlignment.Center };
		rightIcons.Children.Add(MakeHeaderIconButton("\uE81C", Loc.T("撤销历史 (Undo History)"), ShowHistoryOverlay));
		rightIcons.Children.Add(MakeHeaderIconButton("\uE713", Loc.T("选项 (Options)"), ShowOptionsOverlay));
		rightIcons.Children.Add(MakeHeaderIconButton("\uE897", Loc.T("帮助 (Help)"), ShowHelpOverlay));
		Grid.SetColumn(rightIcons, 3);
		grid.Children.Add(rightIcons);

		bar.Child = grid;
		return bar;
	}

	private Button MakeHeaderIconButton(string glyph, string tooltip, Action onClick)
	{
		var b = new Button
		{
			Width = 30,
			Height = 30,
			Padding = new Thickness(0),
			CornerRadius = new CornerRadius(15),
			Background = new SolidColorBrush(Color.FromArgb(255, 44, 49, 58)),
			BorderBrush = new SolidColorBrush(Color.FromArgb(255, 80, 88, 102)),
			BorderThickness = new Thickness(1),
			Content = new FontIcon { Glyph = glyph, FontSize = 13, Foreground = new SolidColorBrush(TextPrimary) }
		};
		ToolTipService.SetToolTip(b, tooltip);
		b.Click += (_, _) => onClick();
		return b;
	}

	private FrameworkElement BuildMiddleStudioDeck()
	{
		var outer = new Grid();
		outer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // Left+Center (Collapsed Blend or Expanded Advanced)
		outer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(246, GridUnitType.Pixel) }); // Right Sidebar (Mod + PreDelay/Smooth + Dry/Wet & Level)

		// 1A. Collapsed Mode: 3-Row Engine Strip + Expand Bar + Blend Pad
		_collapsedBlendHost = new Grid();
		_collapsedBlendHost.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(176, GridUnitType.Pixel) });
		_collapsedBlendHost.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20, GridUnitType.Pixel) });
		_collapsedBlendHost.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

		var stripCol = BuildCollapsedEngineStrip();
		Grid.SetColumn(stripCol, 0);
		_collapsedBlendHost.Children.Add(stripCol);

		var expandStrip = BuildAdvToggleStrip(isExpand: true);
		Grid.SetColumn(expandStrip, 1);
		_collapsedBlendHost.Children.Add(expandStrip);

		var blendHost = BuildBlendPadArea();
		Grid.SetColumn(blendHost, 2);
		_collapsedBlendHost.Children.Add(blendHost);

		Grid.SetColumn(_collapsedBlendHost, 0);
		outer.Children.Add(_collapsedBlendHost);

		// 1B. Expanded Advanced Panel Mode: Full 3-Row Matrix + Collapse Bar
		_expandedAdvHost = BuildExpandedAdvancedPanel();
		Grid.SetColumn(_expandedAdvHost, 0);
		outer.Children.Add(_expandedAdvHost);

		// 2. Right Sidebar (Mod + Pre-Delay/Smooth + Dry/Wet & Level)
		var rightCol = BuildRightSidebar();
		Grid.SetColumn(rightCol, 1);
		outer.Children.Add(rightCol);

		return outer;
	}

	private FrameworkElement BuildCollapsedEngineStrip()
	{
		var grid = new Grid();
		grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
		grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
		grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

		_knobCollapsedRefl = CreateArcKnob("Space", 0, 100, 31, CyanAccent,
			() => _processor?.ReflectionsSpace ?? 31,
			v => { if (_processor != null) _processor.ReflectionsSpace = v; NotifyChanged("Reflections Space"); },
			v => $"{v:0}");

		_knobCollapsedT1 = CreateArcKnob("Space", 0.2, 6.0, 1.10, MagentaAccent,
			() => _processor?.PlateSpace ?? 1.10,
			v => { if (_processor != null) _processor.PlateSpace = v; NotifyChanged("Tail 1 Space"); },
			v => $"{v:0.00}", step: 0.05);

		_knobCollapsedT2 = CreateArcKnob("Space", 0.4, 12.0, 2.50, CoralAccent,
			() => _processor?.HallSpace ?? 2.50,
			v => { if (_processor != null) _processor.HallSpace = v; NotifyChanged("Tail 2 Space"); },
			v => $"{v:0.00}", step: 0.05);

		// Row 0: Reflections
		var r0 = BuildEngineIdentityCell(0, CyanAccent, "Reflections", null, null, out _reflMuteStripBtn, _knobCollapsedRefl);
		Grid.SetRow(r0, 0);
		grid.Children.Add(r0);

		// Row 1: Tail 1
		var r1 = BuildEngineIdentityCell(1, MagentaAccent, "Plate", out _tailOneStripLabel,
			() => CycleTailOneType(-1), () => CycleTailOneType(1), out _t1MuteStripBtn, _knobCollapsedT1);
		Grid.SetRow(r1, 1);
		grid.Children.Add(r1);

		// Row 2: Tail 2
		var r2 = BuildEngineIdentityCell(2, CoralAccent, "Hall", out _tailTwoStripLabel,
			() => CycleTailTwoType(-1), () => CycleTailTwoType(1), out _t2MuteStripBtn, _knobCollapsedT2);
		Grid.SetRow(r2, 2);
		grid.Children.Add(r2);

		return grid;
	}

	private Border BuildEngineIdentityCell(
		int engineIndex,
		Color accent,
		string title,
		out TextBlock labelTb,
		Action? prevType,
		Action? nextType,
		out Button muteBtn,
		KnobHandle spaceKnob)
	{
		var box = new Border
		{
			Background = new SolidColorBrush(BgCell),
			BorderBrush = new SolidColorBrush(BorderSubtle),
			BorderThickness = new Thickness(0, 0, 1, 1),
			Padding = new Thickness(8, 10, 8, 10)
		};

		var g = new Grid { ColumnSpacing = 4 };
		g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

		var idStack = new StackPanel { Spacing = 3, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
		muteBtn = new Button
		{
			Background = new SolidColorBrush(Colors.Transparent),
			BorderThickness = new Thickness(0),
			Padding = new Thickness(4),
			HorizontalAlignment = HorizontalAlignment.Center,
			Content = new FontIcon
			{
				Glyph = engineIndex == 0 ? "\uEA80" : (engineIndex == 1 ? "\uE945" : "\uE995"),
				FontSize = 18,
				Foreground = new SolidColorBrush(accent)
			}
		};
		ToolTipService.SetToolTip(muteBtn, Loc.T("点击静音 / 启用该混响引擎"));
		muteBtn.Click += (_, _) =>
		{
			if (_processor == null) return;
			if (engineIndex == 0) _processor.ReflectionsBypass = !_processor.ReflectionsBypass;
			else if (engineIndex == 1) _processor.TailOneBypass = !_processor.TailOneBypass;
			else _processor.TailTwoBypass = !_processor.TailTwoBypass;
			SyncFromProcessor();
			NotifyChanged("Toggle Engine Bypass");
		};
		idStack.Children.Add(muteBtn);

		labelTb = new TextBlock
		{
			Text = title,
			FontSize = 11.5,
			FontWeight = FontWeights.SemiBold,
			Foreground = new SolidColorBrush(accent),
			HorizontalAlignment = HorizontalAlignment.Center
		};
		idStack.Children.Add(labelTb);

		if (prevType != null && nextType != null)
		{
			var arrows = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, HorizontalAlignment = HorizontalAlignment.Center };
			var bl = MakeMiniArrowButton("\uE76B", prevType);
			var br = MakeMiniArrowButton("\uE76C", nextType);
			arrows.Children.Add(bl);
			arrows.Children.Add(br);
			idStack.Children.Add(arrows);
		}

		Grid.SetColumn(idStack, 0);
		g.Children.Add(idStack);
		Grid.SetColumn(spaceKnob.Container, 1);
		g.Children.Add(spaceKnob.Container);

		box.Child = g;
		return box;
	}

	private Border BuildEngineIdentityCell(
		int engineIndex,
		Color accent,
		string title,
		Action? prevType,
		Action? nextType,
		out Button muteBtn,
		KnobHandle spaceKnob)
	{
		return BuildEngineIdentityCell(engineIndex, accent, title, out _, prevType, nextType, out muteBtn, spaceKnob);
	}

	private static Button MakeMiniArrowButton(string glyph, Action onClick)
	{
		var b = new Button
		{
			Padding = new Thickness(3, 1, 3, 1),
			Background = new SolidColorBrush(Colors.Transparent),
			BorderThickness = new Thickness(0),
			Content = new FontIcon { Glyph = glyph, FontSize = 9, Foreground = new SolidColorBrush(TextSecondary) }
		};
		b.Click += (_, _) => onClick();
		return b;
	}

	private Border BuildAdvToggleStrip(bool isExpand)
	{
		var strip = new Border
		{
			Background = new SolidColorBrush(Color.FromArgb(255, 34, 38, 46)),
			BorderBrush = new SolidColorBrush(BorderSubtle),
			BorderThickness = new Thickness(0, 0, 1, 1)
		};
		var arrow = new TextBlock
		{
			Text = isExpand ? "▶" : "◀",
			FontSize = 10,
			Foreground = new SolidColorBrush(TextSecondary),
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		if (isExpand) _expandArrowTb = arrow;
		else _collapseArrowTb = arrow;

		var btn = new Button
		{
			HorizontalAlignment = HorizontalAlignment.Stretch,
			VerticalAlignment = VerticalAlignment.Stretch,
			Padding = new Thickness(0),
			Background = new SolidColorBrush(Colors.Transparent),
			BorderThickness = new Thickness(0),
			Content = arrow
		};
		ToolTipService.SetToolTip(btn, isExpand ? Loc.T("展开高级参数矩阵 (Advanced Panel)") : Loc.T("收起至三角混合面板 (Blend Pad)"));
		btn.Click += (_, _) => IsAdvancedPanelOpen = !IsAdvancedPanelOpen;
		strip.Child = btn;
		return strip;
	}

	private FrameworkElement BuildBlendPadArea()
	{
		var border = new Border
		{
			Background = new SolidColorBrush(Color.FromArgb(255, 16, 18, 22)),
			BorderBrush = new SolidColorBrush(BorderSubtle),
			BorderThickness = new Thickness(0, 0, 1, 1),
			Padding = new Thickness(12, 10, 12, 10),
			MinHeight = 310
		};

		var g = new Grid();
		g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
		g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

		_reflDbText = new TextBlock
		{
			Text = "Reflections -3.0 dB",
			FontSize = 12,
			FontWeight = FontWeights.SemiBold,
			Foreground = new SolidColorBrush(CyanAccent),
			HorizontalAlignment = HorizontalAlignment.Center
		};
		Grid.SetRow(_reflDbText, 0);
		g.Children.Add(_reflDbText);

		_blendPadCanvas = new SKXamlCanvas { MinHeight = 240 };
		_blendPadCanvas.PaintSurface += OnBlendPadPaint;
		_blendPadCanvas.PointerPressed += OnBlendPadPointerPressed;
		_blendPadCanvas.PointerMoved += OnBlendPadPointerMoved;
		_blendPadCanvas.PointerReleased += OnBlendPadPointerReleased;
		Grid.SetRow(_blendPadCanvas, 1);
		g.Children.Add(_blendPadCanvas);

		var bottomLabels = new Grid();
		bottomLabels.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		bottomLabels.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		_plateDbText = new TextBlock { Text = "Plate -3.0 dB", FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush(MagentaAccent), HorizontalAlignment = HorizontalAlignment.Left };
		_hallDbText = new TextBlock { Text = "Hall -3.0 dB", FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush(CoralAccent), HorizontalAlignment = HorizontalAlignment.Right };
		Grid.SetColumn(_plateDbText, 0);
		Grid.SetColumn(_hallDbText, 1);
		bottomLabels.Children.Add(_plateDbText);
		bottomLabels.Children.Add(_hallDbText);
		Grid.SetRow(bottomLabels, 2);
		g.Children.Add(bottomLabels);

		border.Child = g;
		return border;
	}

	private Grid BuildExpandedAdvancedPanel()
	{
		var host = new Grid { Visibility = Visibility.Collapsed };
		host.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		host.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20, GridUnitType.Pixel) });

		var rowsGrid = new Grid();
		rowsGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
		rowsGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
		rowsGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

		// Create all Advanced Panel knobs & tone boxes
		_knobAdvReflSpace = CreateArcKnob("Space", 0, 100, 31, CyanAccent, () => _processor?.ReflectionsSpace ?? 31, v => { if (_processor != null) _processor.ReflectionsSpace = v; NotifyChanged("Reflections Space"); }, v => $"{v:0}");
		_knobAdvReflTime = CreateArcKnob("Time", 1, 200, 31, CyanAccent, () => _processor?.ReflectionsTimeMs ?? 31, v => { if (_processor != null) _processor.ReflectionsTimeMs = v; NotifyChanged("Reflections Time"); }, v => $"{v:0}");
		_knobAdvReflSize = CreateArcKnob("Size", 1, 100, 5, CyanAccent, () => _processor?.ReflectionsSize ?? 5, v => { if (_processor != null) _processor.ReflectionsSize = v; NotifyChanged("Reflections Size"); }, v => $"{v:0}");
		_knobAdvReflDiff = CreateArcKnob("Diffusion", 0, 100, 100, CyanAccent, () => _processor?.ReflectionsDiffusion ?? 100, v => { if (_processor != null) _processor.ReflectionsDiffusion = v; NotifyChanged("Reflections Diffusion"); }, v => $"{v:0}");
		_knobAdvReflAngle = CreateArcKnob("Angle", 0, 100, 40, CyanAccent, () => _processor?.ReflectionsAngle ?? 40, v => { if (_processor != null) _processor.ReflectionsAngle = v; NotifyChanged("Reflections Angle"); }, v => $"{v:0}");
		_toneReflLp = CreateToneCurveBox("Lowpass", CyanAccent, 100, 20000, 4150, withSubSlider: false,
			() => _processor?.ReflectionsLowpassHz ?? 4150,
			v => { if (_processor != null) _processor.ReflectionsLowpassHz = v; NotifyChanged("Reflections Lowpass"); },
			FormatHzCompact, isLowpass: true);

		_knobAdvT1Space = CreateArcKnob("Space", 0.2, 6.0, 1.10, MagentaAccent, () => _processor?.PlateSpace ?? 1.10, v => { if (_processor != null) _processor.PlateSpace = v; NotifyChanged("Tail 1 Space"); }, v => $"{v:0.00}", step: 0.05);
		_knobAdvT1Time = CreateArcKnob("Time", 0.2, 6.0, 1.10, MagentaAccent, () => _processor?.PlateSpace ?? 1.10, v => { if (_processor != null) _processor.PlateSpace = v; NotifyChanged("Tail 1 Time"); },
			v => _processor?.TailOneSyncTempo == true ? _processor.TailOneSyncNote : $"{v:0.00}", step: 0.05);
		_knobAdvT1Size = CreateArcKnob("Size", 1, 100, 7, MagentaAccent, () => _processor?.TailOneSize ?? 7, v => { if (_processor != null) _processor.TailOneSize = v; NotifyChanged("Tail 1 Size"); }, v => $"{v:0}");
		_knobAdvT1Diff = CreateArcKnob("Diffusion", 0, 100, 40, MagentaAccent, () => _processor?.TailOneDiffusion ?? 40, v => { if (_processor != null) _processor.TailOneDiffusion = v; NotifyChanged("Tail 1 Diffusion"); }, v => $"{v:0}");
		_knobAdvT1Atk = CreateArcKnob("Attack", 0, 100, 25, MagentaAccent, () => _processor?.TailOneAttackPct ?? 25, v => { if (_processor != null) _processor.TailOneAttackPct = v; NotifyChanged("Tail 1 Attack"); }, v => $"{v:0}");
		_toneT1Cross = CreateToneCurveBox("Crossover", MagentaAccent, 0.1, 2.0, 0.4, withSubSlider: true,
			() => _processor?.TailOneHiLoBalance ?? 0.4,
			v => { if (_processor != null) _processor.TailOneHiLoBalance = v; NotifyChanged("Tail 1 Crossover"); },
			v => $"{v:0.0}", isLowpass: false);
		_toneT1Damp = CreateToneCurveBox("Damping", MagentaAccent, 200, 20000, 4020, withSubSlider: true,
			() => _processor?.TailOneDampingHz ?? 4020,
			v => { if (_processor != null) _processor.TailOneDampingHz = v; NotifyChanged("Tail 1 Damping"); },
			FormatHzCompact, isLowpass: true);

		_knobAdvT2Space = CreateArcKnob("Space", 0.4, 12.0, 2.50, CoralAccent, () => _processor?.HallSpace ?? 2.50, v => { if (_processor != null) _processor.HallSpace = v; NotifyChanged("Tail 2 Space"); }, v => $"{v:0.00}", step: 0.05);
		_knobAdvT2Time = CreateArcKnob("Time", 0.4, 12.0, 2.50, CoralAccent, () => _processor?.HallSpace ?? 2.50, v => { if (_processor != null) _processor.HallSpace = v; NotifyChanged("Tail 2 Time"); },
			v => _processor?.TailTwoSyncTempo == true ? _processor.TailTwoSyncNote : $"{v:0.00}", step: 0.05);
		_knobAdvT2Size = CreateArcKnob("Size", 1, 100, 11, CoralAccent, () => _processor?.TailTwoSize ?? 11, v => { if (_processor != null) _processor.TailTwoSize = v; NotifyChanged("Tail 2 Size"); }, v => $"{v:0}");
		_knobAdvT2Diff = CreateArcKnob("Diffusion", 0, 100, 30, CoralAccent, () => _processor?.TailTwoDiffusion ?? 30, v => { if (_processor != null) _processor.TailTwoDiffusion = v; NotifyChanged("Tail 2 Diffusion"); }, v => $"{v:0}");
		_knobAdvT2Atk = CreateArcKnob("Attack", 0, 100, 43, CoralAccent, () => _processor?.TailTwoAttackPct ?? 43, v => { if (_processor != null) _processor.TailTwoAttackPct = v; NotifyChanged("Tail 2 Attack"); }, v => $"{v:0}");
		_toneT2Cross = CreateToneCurveBox("Crossover", CoralAccent, 0.1, 2.0, 0.6, withSubSlider: true,
			() => _processor?.TailTwoHiLoBalance ?? 0.6,
			v => { if (_processor != null) _processor.TailTwoHiLoBalance = v; NotifyChanged("Tail 2 Crossover"); },
			v => $"{v:0.0}", isLowpass: false);
		_toneT2Damp = CreateToneCurveBox("Damping", CoralAccent, 200, 20000, 7840, withSubSlider: true,
			() => _processor?.TailTwoDampingHz ?? 7840,
			v => { if (_processor != null) _processor.TailTwoDampingHz = v; NotifyChanged("Tail 2 Damping"); },
			FormatHzCompact, isLowpass: true);

		// Build Row 0 (Reflections)
		var r0 = BuildAdvancedEngineRow(0, CyanAccent, "Reflections", "EARLY", out _, null, null, out _advReflMuteBtn,
			_knobAdvReflSpace, null, null,
			new[] { _knobAdvReflTime, _knobAdvReflSize, _knobAdvReflDiff, _knobAdvReflAngle },
			new[] { _toneReflLp });
		Grid.SetRow(r0, 0);
		rowsGrid.Children.Add(r0);

		// Build Row 1 (Tail 1)
		_t1SyncBtn = MakeSyncNoteToggle(() =>
		{
			if (_processor == null) return;
			_processor.TailOneSyncTempo = _t1SyncBtn.IsChecked == true;
			UpdateTempoSyncButtons();
			_knobAdvT1Time.Refresh();
			NotifyChanged("Tail 1 Tempo Sync");
		});
		_t1SyncNoteCombo = MakeSyncNoteCombo(note =>
		{
			if (_processor != null) _processor.TailOneSyncNote = note;
			_knobAdvT1Time.Refresh();
			NotifyChanged("Tail 1 Sync Note");
		});
		var r1 = BuildAdvancedEngineRow(1, MagentaAccent, "Plate", "TAIL", out _advTailOneLabel,
			() => CycleTailOneType(-1), () => CycleTailOneType(1), out _advT1MuteBtn,
			_knobAdvT1Space, _t1SyncBtn, _t1SyncNoteCombo,
			new[] { _knobAdvT1Time, _knobAdvT1Size, _knobAdvT1Diff, _knobAdvT1Atk },
			new[] { _toneT1Cross, _toneT1Damp });
		Grid.SetRow(r1, 1);
		rowsGrid.Children.Add(r1);

		// Build Row 2 (Tail 2)
		_t2SyncBtn = MakeSyncNoteToggle(() =>
		{
			if (_processor == null) return;
			_processor.TailTwoSyncTempo = _t2SyncBtn.IsChecked == true;
			UpdateTempoSyncButtons();
			_knobAdvT2Time.Refresh();
			NotifyChanged("Tail 2 Tempo Sync");
		});
		_t2SyncNoteCombo = MakeSyncNoteCombo(note =>
		{
			if (_processor != null) _processor.TailTwoSyncNote = note;
			_knobAdvT2Time.Refresh();
			NotifyChanged("Tail 2 Sync Note");
		});
		var r2 = BuildAdvancedEngineRow(2, CoralAccent, "Hall", "TAIL", out _advTailTwoLabel,
			() => CycleTailTwoType(-1), () => CycleTailTwoType(1), out _advT2MuteBtn,
			_knobAdvT2Space, _t2SyncBtn, _t2SyncNoteCombo,
			new[] { _knobAdvT2Time, _knobAdvT2Size, _knobAdvT2Diff, _knobAdvT2Atk },
			new[] { _toneT2Cross, _toneT2Damp });
		Grid.SetRow(r2, 2);
		rowsGrid.Children.Add(r2);

		Grid.SetColumn(rowsGrid, 0);
		host.Children.Add(rowsGrid);

		var collapseStrip = BuildAdvToggleStrip(isExpand: false);
		Grid.SetColumn(collapseStrip, 1);
		host.Children.Add(collapseStrip);

		return host;
	}

	private Grid BuildAdvancedEngineRow(
		int engineIndex,
		Color accent,
		string title,
		string midHeader,
		out TextBlock labelTb,
		Action? prevType,
		Action? nextType,
		out Button muteBtn,
		KnobHandle spaceKnob,
		ToggleButton? syncBtn,
		ComboBox? syncCombo,
		KnobHandle[] midKnobs,
		ToneBoxHandle[] toneBoxes)
	{
		var rowGrid = new Grid();
		rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(176, GridUnitType.Pixel) });
		rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.45, GridUnitType.Star) });
		rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });

		var idCell = BuildEngineIdentityCell(engineIndex, accent, title, out labelTb, prevType, nextType, out muteBtn, spaceKnob);
		Grid.SetColumn(idCell, 0);
		rowGrid.Children.Add(idCell);

		// Middle section (EARLY / TAIL)
		var midBorder = new Border
		{
			Background = new SolidColorBrush(BgCell),
			BorderBrush = new SolidColorBrush(BorderSubtle),
			BorderThickness = new Thickness(0, 0, 1, 1),
			Padding = new Thickness(10, 6, 10, 6)
		};
		var midStack = new StackPanel { Spacing = 4 };
		var midTop = new Grid();
		midTop.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		midTop.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		if (syncBtn != null && syncCombo != null)
		{
			var syncSp = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, VerticalAlignment = VerticalAlignment.Center };
			syncSp.Children.Add(syncBtn);
			syncSp.Children.Add(syncCombo);
			Grid.SetColumn(syncSp, 0);
			midTop.Children.Add(syncSp);
		}
		var headerTb = new TextBlock
		{
			Text = midHeader,
			FontSize = 10.5,
			FontWeight = FontWeights.SemiBold,
			Foreground = new SolidColorBrush(TextSecondary),
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(headerTb, 1);
		midTop.Children.Add(headerTb);
		midStack.Children.Add(midTop);

		var knobsGrid = new Grid { ColumnSpacing = 6 };
		for (int k = 0; k < midKnobs.Length; k++)
		{
			knobsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
			Grid.SetColumn(midKnobs[k].Container, k);
			knobsGrid.Children.Add(midKnobs[k].Container);
		}
		midStack.Children.Add(knobsGrid);
		midBorder.Child = midStack;
		Grid.SetColumn(midBorder, 1);
		rowGrid.Children.Add(midBorder);

		// Right section (TONE)
		var toneBorder = new Border
		{
			Background = new SolidColorBrush(BgCell),
			BorderBrush = new SolidColorBrush(BorderSubtle),
			BorderThickness = new Thickness(0, 0, 1, 1),
			Padding = new Thickness(10, 6, 10, 6)
		};
		var toneStack = new StackPanel { Spacing = 6 };
		toneStack.Children.Add(new TextBlock
		{
			Text = "TONE",
			FontSize = 10.5,
			FontWeight = FontWeights.SemiBold,
			Foreground = new SolidColorBrush(TextSecondary),
			HorizontalAlignment = HorizontalAlignment.Center
		});
		var toneGrid = new Grid { ColumnSpacing = 12 };
		for (int t = 0; t < toneBoxes.Length; t++)
		{
			toneGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
			Grid.SetColumn(toneBoxes[t].Container, t);
			toneGrid.Children.Add(toneBoxes[t].Container);
		}
		toneStack.Children.Add(toneGrid);
		toneBorder.Child = toneStack;
		Grid.SetColumn(toneBorder, 2);
		rowGrid.Children.Add(toneBorder);

		return rowGrid;
	}

	private FrameworkElement BuildRightSidebar()
	{
		var sidebar = new Grid();
		sidebar.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Mod
		sidebar.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Pre-Delay + Smooth
		sidebar.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Dry/Wet & Level faders

		// 1. Mod Section
		var modBorder = new Border
		{
			Background = new SolidColorBrush(BgCell),
			BorderBrush = new SolidColorBrush(BorderSubtle),
			BorderThickness = new Thickness(0, 0, 0, 1),
			Padding = new Thickness(10, 8, 10, 8)
		};
		var modGrid = new Grid { ColumnSpacing = 10 };
		modGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		modGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

		var modLeft = new StackPanel { Spacing = 6, VerticalAlignment = VerticalAlignment.Center };
		modLeft.Children.Add(new TextBlock { Text = "Mod", FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush(TextPrimary), HorizontalAlignment = HorizontalAlignment.Center });

		var modeToggleRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2, HorizontalAlignment = HorizontalAlignment.Center };
		_modPitchBtn = new ToggleButton { Content = "⊓", FontSize = 11, Padding = new Thickness(7, 2, 7, 2), CornerRadius = new CornerRadius(4, 0, 0, 4) };
		_modMatrixBtn = new ToggleButton { Content = "∿", FontSize = 12, Padding = new Thickness(7, 2, 7, 2), CornerRadius = new CornerRadius(0, 4, 4, 0) };
		_modPitchBtn.Click += (_, _) =>
		{
			if (_processor != null) _processor.ModMode = NeoverbModMode.Random;
			UpdateModModeButtons();
			NotifyChanged("Mod Mode Pitch/Random");
		};
		_modMatrixBtn.Click += (_, _) =>
		{
			if (_processor != null) _processor.ModMode = NeoverbModMode.Sine;
			UpdateModModeButtons();
			NotifyChanged("Mod Mode Matrix/Sine");
		};
		modeToggleRow.Children.Add(_modPitchBtn);
		modeToggleRow.Children.Add(_modMatrixBtn);
		modLeft.Children.Add(modeToggleRow);

		modLeft.Children.Add(new TextBlock { Text = "Rate", FontSize = 10.5, Foreground = new SolidColorBrush(TextSecondary) });
		_modRateValTb = new TextBlock { Text = "0.48 Hz", FontSize = 11.5, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush(TextPrimary) };
		modLeft.Children.Add(_modRateValTb);
		modLeft.Children.Add(new TextBlock { Text = "Depth", FontSize = 10.5, Foreground = new SolidColorBrush(TextSecondary) });
		_modDepthValTb = new TextBlock { Text = "25 %", FontSize = 11.5, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush(TextPrimary) };
		modLeft.Children.Add(_modDepthValTb);
		Grid.SetColumn(modLeft, 0);
		modGrid.Children.Add(modLeft);

		_modPadCanvas = new SKXamlCanvas { Height = 108, MinWidth = 112 };
		_modPadCanvas.PaintSurface += OnModPadPaint;
		_modPadCanvas.PointerPressed += OnModPadPointerPressed;
		_modPadCanvas.PointerMoved += OnModPadPointerMoved;
		_modPadCanvas.PointerReleased += OnModPadPointerReleased;
		var modPadBox = new Border
		{
			Background = new SolidColorBrush(BgCardDeep),
			BorderBrush = new SolidColorBrush(BorderSubtle),
			BorderThickness = new Thickness(1),
			CornerRadius = new CornerRadius(4),
			Child = _modPadCanvas
		};
		Grid.SetColumn(modPadBox, 1);
		modGrid.Children.Add(modPadBox);
		modBorder.Child = modGrid;
		Grid.SetRow(modBorder, 0);
		sidebar.Children.Add(modBorder);

		// 2. Pre-Delay + Smooth Row
		var midBorder = new Border
		{
			Background = new SolidColorBrush(BgCell),
			BorderBrush = new SolidColorBrush(BorderSubtle),
			BorderThickness = new Thickness(0, 0, 0, 1),
			Padding = new Thickness(10, 8, 10, 8)
		};
		var midGrid = new Grid { ColumnSpacing = 8 };
		midGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		midGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

		_pdSyncBtn = MakeSyncNoteToggle(() =>
		{
			if (_processor == null) return;
			_processor.PreDelaySyncTempo = _pdSyncBtn.IsChecked == true;
			UpdateTempoSyncButtons();
			_knobPreDelay.Refresh();
			NotifyChanged("Pre-Delay Tempo Sync");
		});
		_pdSyncNoteCombo = MakeSyncNoteCombo(note =>
		{
			if (_processor != null) _processor.PreDelaySyncNote = note;
			_knobPreDelay.Refresh();
			NotifyChanged("Pre-Delay Sync Note");
		});
		_knobPreDelay = CreateArcKnob("Pre-Delay", 0, 250, 20, Color.FromArgb(255, 226, 232, 240),
			() => _processor?.PreDelayMs ?? 20,
			v => { if (_processor != null) _processor.PreDelayMs = v; NotifyChanged("Pre-Delay"); },
			v => _processor?.PreDelaySyncTempo == true ? _processor.PreDelaySyncNote : $"{v:0}");

		var pdCell = new StackPanel { Spacing = 2, HorizontalAlignment = HorizontalAlignment.Center };
		pdCell.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, HorizontalAlignment = HorizontalAlignment.Left, Children = { _pdSyncBtn, _pdSyncNoteCombo } });
		pdCell.Children.Add(_knobPreDelay.Container);
		Grid.SetColumn(pdCell, 0);
		midGrid.Children.Add(pdCell);

		_smoothPowerBtn = new ToggleButton
		{
			IsChecked = true,
			Width = 22,
			Height = 22,
			Padding = new Thickness(0),
			CornerRadius = new CornerRadius(11),
			Content = new FontIcon { Glyph = "\uE7E8", FontSize = 10, Foreground = new SolidColorBrush(TextPrimary) }
		};
		_smoothPowerBtn.Click += (_, _) =>
		{
			if (_processor != null) _processor.SmoothEnabled = _smoothPowerBtn.IsChecked == true;
			NotifyChanged("Toggle Smooth");
		};
		_knobSmooth = CreateArcKnob("Smooth", 0, 100, 100, Color.FromArgb(255, 226, 232, 240),
			() => _processor?.SmoothPct ?? 100,
			v => { if (_processor != null) _processor.SmoothPct = v; NotifyChanged("Smooth"); },
			v => $"{v:0}");
		var smCell = new StackPanel { Spacing = 2, HorizontalAlignment = HorizontalAlignment.Center };
		smCell.Children.Add(new Border { HorizontalAlignment = HorizontalAlignment.Left, Child = _smoothPowerBtn });
		smCell.Children.Add(_knobSmooth.Container);
		Grid.SetColumn(smCell, 1);
		midGrid.Children.Add(smCell);

		midBorder.Child = midGrid;
		Grid.SetRow(midBorder, 1);
		sidebar.Children.Add(midBorder);

		// 3. Output Vertical Faders (Dry/Wet & Level)
		var outBorder = new Border
		{
			Background = new SolidColorBrush(BgCell),
			Padding = new Thickness(10, 10, 10, 8)
		};
		var outGrid = new Grid { ColumnSpacing = 8 };
		outGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		outGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

		_faderDryWet = CreateVerticalFader("Dry/Wet", 0, 100, 32, isLevelMeter: false,
			() => _processor?.DryWetPct ?? 32,
			v => { if (_processor != null) _processor.DryWetPct = v; NotifyChanged("Dry/Wet"); },
			v => $"{v:0}%");
		_faderLevel = CreateVerticalFader("Level", -24, 6, 0, isLevelMeter: true,
			() => _processor?.LevelDb ?? 0,
			v => { if (_processor != null) _processor.LevelDb = v; NotifyChanged("Output Level"); },
			v => $"{v:+0.0;-0.0;0.0} dB");

		Grid.SetColumn(_faderDryWet.Container, 0);
		Grid.SetColumn(_faderLevel.Container, 1);
		outGrid.Children.Add(_faderDryWet.Container);
		outGrid.Children.Add(_faderLevel.Container);
		outBorder.Child = outGrid;
		Grid.SetRow(outBorder, 2);
		sidebar.Children.Add(outBorder);

		return sidebar;
	}

	private FrameworkElement BuildBottomEqDeck()
	{
		var eqBorder = new Border
		{
			Background = new SolidColorBrush(BgCardDeep),
			BorderBrush = new SolidColorBrush(BorderSubtle),
			BorderThickness = new Thickness(0, 1, 0, 0)
		};

		var stack = new StackPanel { Spacing = 0 };

		// 1. Tab & Assist Header Row
		var topBar = new Grid
		{
			Background = new SolidColorBrush(Color.FromArgb(255, 25, 28, 34)),
			Padding = new Thickness(12, 6, 12, 0)
		};
		topBar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		topBar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		topBar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

		// Left Masking source selector (active on Reverb EQ)
		_maskingPanel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, VerticalAlignment = VerticalAlignment.Center, Visibility = Visibility.Collapsed };
		_maskingPanel.Children.Add(new TextBlock { Text = "Masking:", FontSize = 11.5, Foreground = new SolidColorBrush(TextSecondary), VerticalAlignment = VerticalAlignment.Center });
		_maskingCombo = new ComboBox { MinWidth = 128, FontSize = 11.5, SelectedIndex = 0 };
		_maskingCombo.Items.Add(new ComboBoxItem { Content = "Dry vs. Wet", Tag = "drywet" });
		_maskingCombo.Items.Add(new ComboBoxItem { Content = "Off", Tag = "off" });
		_maskingCombo.SelectionChanged += (_, _) =>
		{
			if (_processor == null) return;
			_processor.MaskingMeterEnabled = _maskingCombo.SelectedIndex == 0;
			_eqCanvas?.Invalidate();
		};
		_maskingPanel.Children.Add(_maskingCombo);
		Grid.SetColumn(_maskingPanel, 0);
		topBar.Children.Add(_maskingPanel);

		// Center Tabs: Pre EQ | Reverb EQ with independent power buttons
		var tabsRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2, HorizontalAlignment = HorizontalAlignment.Center };
		_preEqPowerBtn = MakeMiniEqPowerBtn(() =>
		{
			if (_processor != null) _processor.PreEqEnabled = _preEqPowerBtn.IsChecked == true;
			_eqCanvas?.Invalidate();
			NotifyChanged("Pre EQ Power");
		});
		_btnPreEqTab = new Button
		{
			CornerRadius = new CornerRadius(6, 0, 0, 0),
			Padding = new Thickness(14, 6, 16, 6),
			BorderThickness = new Thickness(1, 1, 0, 0),
			Content = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Children = { _preEqPowerBtn, new TextBlock { Text = "Pre EQ", FontSize = 12.5, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center } } }
		};
		_btnPreEqTab.Click += (_, _) => { _activeEqTab = 0; UpdateEqTabAndShapeVisuals(); _eqCanvas?.Invalidate(); };

		_revEqPowerBtn = MakeMiniEqPowerBtn(() =>
		{
			if (_processor != null) _processor.ReverbEqEnabled = _revEqPowerBtn.IsChecked == true;
			_eqCanvas?.Invalidate();
			NotifyChanged("Reverb EQ Power");
		});
		_btnRevEqTab = new Button
		{
			CornerRadius = new CornerRadius(0, 6, 0, 0),
			Padding = new Thickness(14, 6, 16, 6),
			BorderThickness = new Thickness(1, 1, 1, 0),
			Content = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Children = { _revEqPowerBtn, new TextBlock { Text = "Reverb EQ", FontSize = 12.5, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center } } }
		};
		_btnRevEqTab.Click += (_, _) => { _activeEqTab = 1; UpdateEqTabAndShapeVisuals(); _eqCanvas?.Invalidate(); };

		tabsRow.Children.Add(_btnPreEqTab);
		tabsRow.Children.Add(_btnRevEqTab);
		Grid.SetColumn(tabsRow, 1);
		topBar.Children.Add(tabsRow);

		// Right: Auto Cut / Unmask + inline Amount slider + X reset
		var rightAssist = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 0, 4) };
		_eqAmountHost = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, VerticalAlignment = VerticalAlignment.Center };
		_eqAmountHost.Children.Add(new TextBlock { Text = "Amount", FontSize = 11, Foreground = new SolidColorBrush(TextSecondary), VerticalAlignment = VerticalAlignment.Center });
		_eqAmountSlider = new Slider { Minimum = 0, Maximum = 100, Value = 100, Width = 86, VerticalAlignment = VerticalAlignment.Center };
		_eqAmountSlider.ValueChanged += (_, e) =>
		{
			if (_suppressEvents || _processor == null) return;
			if (_activeEqTab == 0) _processor.AutoCutAmountPct = e.NewValue;
			else _processor.UnmaskAmountPct = e.NewValue;
			_eqCanvas?.Invalidate();
			NotifyChanged("EQ Assist Amount");
		};
		var resetAssistBtn = new Button
		{
			Content = "✕",
			FontSize = 10,
			Width = 20,
			Height = 20,
			Padding = new Thickness(0),
			CornerRadius = new CornerRadius(10),
			Background = new SolidColorBrush(Color.FromArgb(255, 48, 52, 62))
		};
		resetAssistBtn.Click += (_, _) =>
		{
			if (_processor == null) return;
			if (_activeEqTab == 0) _processor.AutoCutEnabled = false;
			else _processor.UnmaskEnabled = false;
			UpdateEqTabAndShapeVisuals();
			_eqCanvas?.Invalidate();
			NotifyChanged("Reset EQ Assist");
		};
		_eqAmountHost.Children.Add(_eqAmountSlider);
		_eqAmountHost.Children.Add(resetAssistBtn);
		rightAssist.Children.Add(_eqAmountHost);

		_eqAssistText = new TextBlock { Text = "Auto Cut", FontSize = 12, VerticalAlignment = VerticalAlignment.Center };
		_eqAssistBtn = new ToggleButton
		{
			CornerRadius = new CornerRadius(14),
			Padding = new Thickness(14, 4, 14, 4),
			BorderThickness = new Thickness(1),
			Content = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Spacing = 6,
				Children =
				{
					new FontIcon { Glyph = "\uE8C6", FontSize = 12 },
					_eqAssistText
				}
			}
		};
		_eqAssistBtn.Click += (_, _) =>
		{
			if (_processor == null) return;
			if (_activeEqTab == 0)
			{
				_processor.AutoCutEnabled = _eqAssistBtn.IsChecked == true;
				if (_processor.AutoCutEnabled) _processor.RunAutoCutAnalysis();
			}
			else
			{
				_processor.UnmaskEnabled = _eqAssistBtn.IsChecked == true;
				if (_processor.UnmaskEnabled) _processor.RunUnmaskAnalysis();
			}
			UpdateEqTabAndShapeVisuals();
			_eqCanvas?.Invalidate();
			NotifyChanged(_activeEqTab == 0 ? "Auto Cut" : "Unmask");
		};
		rightAssist.Children.Add(_eqAssistBtn);
		Grid.SetColumn(rightAssist, 2);
		topBar.Children.Add(rightAssist);
		stack.Children.Add(topBar);

		// 2. Interactive 3-Band Parametric EQ Canvas
		_eqCanvas = new SKXamlCanvas { Height = 152, Margin = new Thickness(4, 0, 4, 0) };
		_eqCanvas.PaintSurface += OnEqCanvasPaint;
		_eqCanvas.PointerPressed += OnEqPointerPressed;
		_eqCanvas.PointerMoved += OnEqPointerMoved;
		_eqCanvas.PointerReleased += OnEqPointerReleased;
		_eqCanvas.PointerWheelChanged += OnEqPointerWheelChanged;
		_eqCanvas.DoubleTapped += OnEqDoubleTapped;
		stack.Children.Add(_eqCanvas);

		// 3. Bottom Selected-Band Inspector Strip (Filter Shape Icons + Freq / Gain / Q)
		var inspector = new Border
		{
			Background = new SolidColorBrush(Color.FromArgb(255, 32, 35, 42)),
			BorderBrush = new SolidColorBrush(BorderSubtle),
			BorderThickness = new Thickness(0, 1, 0, 0),
			Padding = new Thickness(12, 5, 12, 6)
		};
		var inspRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 18, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };

		var shapeRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2 };
		_shapeLowShelfBtn = MakeShapeBtn("LS", Loc.T("低搁架 (Low Shelf)"), () => SetSelectedBandShape(NeoverbEqShape.LowShelf));
		_shapeHighPassBtn = MakeShapeBtn("HP", Loc.T("高通切频 (High Pass / Low Cut)"), () => SetSelectedBandShape(NeoverbEqShape.HighPass));
		_shapeBellBtn = MakeShapeBtn("Bell", Loc.T("峰值钟形 (Bell)"), () => SetSelectedBandShape(NeoverbEqShape.Bell));
		_shapeHighShelfBtn = MakeShapeBtn("HS", Loc.T("高搁架 (High Shelf)"), () => SetSelectedBandShape(NeoverbEqShape.HighShelf));
		_shapeLowPassBtn = MakeShapeBtn("LP", Loc.T("低通切频 (Low Pass / High Cut)"), () => SetSelectedBandShape(NeoverbEqShape.LowPass));
		shapeRow.Children.Add(_shapeLowShelfBtn);
		shapeRow.Children.Add(_shapeHighPassBtn);
		shapeRow.Children.Add(_shapeBellBtn);
		shapeRow.Children.Add(_shapeHighShelfBtn);
		shapeRow.Children.Add(_shapeLowPassBtn);
		inspRow.Children.Add(shapeRow);

		_eqFreqReadout = new TextBlock { FontSize = 12, Foreground = new SolidColorBrush(TextPrimary), VerticalAlignment = VerticalAlignment.Center };
		_eqGainReadout = new TextBlock { FontSize = 12, Foreground = new SolidColorBrush(TextPrimary), VerticalAlignment = VerticalAlignment.Center };
		_eqQReadout = new TextBlock { FontSize = 12, Foreground = new SolidColorBrush(TextPrimary), VerticalAlignment = VerticalAlignment.Center };
		inspRow.Children.Add(MakeReadoutGroup("Freq", _eqFreqReadout));
		inspRow.Children.Add(MakeReadoutGroup("Gain", _eqGainReadout));
		inspRow.Children.Add(MakeReadoutGroup("Q", _eqQReadout));

		inspector.Child = inspRow;
		stack.Children.Add(inspector);

		eqBorder.Child = stack;
		return eqBorder;
	}

	private static StackPanel MakeReadoutGroup(string label, TextBlock valTb) => new StackPanel
	{
		Orientation = Orientation.Horizontal,
		Spacing = 6,
		VerticalAlignment = VerticalAlignment.Center,
		Children =
		{
			new TextBlock { Text = label, FontSize = 11.5, Foreground = new SolidColorBrush(TextSecondary), VerticalAlignment = VerticalAlignment.Center },
			valTb
		}
	};

	private static ToggleButton MakeMiniEqPowerBtn(Action onClick)
	{
		var b = new ToggleButton
		{
			IsChecked = true,
			Width = 20,
			Height = 20,
			Padding = new Thickness(0),
			CornerRadius = new CornerRadius(10),
			Content = new FontIcon { Glyph = "\uE7E8", FontSize = 9.5, Foreground = new SolidColorBrush(TextPrimary) }
		};
		b.Click += (_, _) => onClick();
		return b;
	}

	private static Button MakeShapeBtn(string label, string tip, Action onClick)
	{
		var b = new Button
		{
			Content = label,
			FontSize = 11,
			Padding = new Thickness(8, 2, 8, 2),
			BorderThickness = new Thickness(1),
			CornerRadius = new CornerRadius(4)
		};
		ToolTipService.SetToolTip(b, tip);
		b.Click += (_, _) => onClick();
		return b;
	}

	private ToggleButton MakeSyncNoteToggle(Action onClick)
	{
		var b = new ToggleButton
		{
			Content = "♪",
			FontSize = 11,
			Width = 22,
			Height = 22,
			Padding = new Thickness(0),
			CornerRadius = new CornerRadius(11),
			Foreground = new SolidColorBrush(TextPrimary)
		};
		ToolTipService.SetToolTip(b, Loc.T("节拍同步 (Tempo Sync)"));
		b.Click += (_, _) => onClick();
		return b;
	}

	private ComboBox MakeSyncNoteCombo(Action<string> onChanged)
	{
		var cb = new ComboBox { FontSize = 10.5, Padding = new Thickness(6, 2, 6, 2), MinWidth = 56, Visibility = Visibility.Collapsed };
		foreach (var n in FurinaNeoverbProcessor.SyncNoteOptions)
		{
			cb.Items.Add(n);
		}
		cb.SelectedIndex = 5; // 1/2
		cb.SelectionChanged += (_, _) =>
		{
			if (_suppressEvents) return;
			if (cb.SelectedItem is string s) onChanged(s);
		};
		return cb;
	}

	private void SetSelectedBandShape(NeoverbEqShape shape)
	{
		if (_processor == null) return;
		var shapes = _activeEqTab == 0 ? _processor.PreEqShapes : _processor.ReverbEqShapes;
		shapes[_selectedEqBand] = shape;
		UpdateEqTabAndShapeVisuals();
		_eqCanvas?.Invalidate();
		NotifyChanged("EQ Band Shape");
	}

	private void UpdateAdvancedPanelVisibility()
	{
		if (_collapsedBlendHost != null)
		{
			_collapsedBlendHost.Visibility = _isAdvancedPanelOpen ? Visibility.Collapsed : Visibility.Visible;
		}
		if (_expandedAdvHost != null)
		{
			_expandedAdvHost.Visibility = _isAdvancedPanelOpen ? Visibility.Visible : Visibility.Collapsed;
		}
	}

	private void CycleTailOneType(int delta)
	{
		if (_processor == null) return;
		int next = ((int)_processor.TailOneType + delta + 3) % 3;
		_processor.TailOneType = (NeoverbTailOneType)next;
		UpdateEngineTypeLabels();
		NotifyChanged("Tail 1 Type");
	}

	private void CycleTailTwoType(int delta)
	{
		if (_processor == null) return;
		int next = ((int)_processor.TailTwoType + delta + 2) % 2;
		_processor.TailTwoType = (NeoverbTailTwoType)next;
		UpdateEngineTypeLabels();
		NotifyChanged("Tail 2 Type");
	}

	private void StepPreset(int delta)
	{
		if (_allPresets.Count == 0 || _processor == null) return;
		int idx = _allPresets.FindIndex(p => string.Equals(p.Name, _currentPresetName, StringComparison.Ordinal));
		int next = idx < 0 ? 0 : (idx + delta + _allPresets.Count) % _allPresets.Count;
		ApplyCatalogPreset(_allPresets[next]);
	}

	private void ApplyCatalogPreset(NeoverbPreset preset)
	{
		if (_processor == null) return;
		_processor.ApplyPreset(preset);
		_processor.Enabled = true;
		_currentPresetName = preset.Name;
		_isDirtyPreset = false;
		UpdatePresetHeaderLabel();
		SyncFromProcessor();
		ParametersChanged?.Invoke();
	}

	private void UpdatePresetHeaderLabel()
	{
		if (_presetHeaderTb == null) return;
		_presetHeaderTb.Text = _isDirtyPreset ? $"* {Loc.T(_currentPresetName)}" : Loc.T(_currentPresetName);
		_presetHeaderTb.FontStyle = _isDirtyPreset ? Windows.UI.Text.FontStyle.Italic : Windows.UI.Text.FontStyle.Normal;
	}

	private void UpdatePowerHeaderVisuals()
	{
		bool on = _processor?.Enabled ?? false;
		if (_powerBtn != null)
		{
			_powerBtn.IsChecked = on;
			_powerBtn.Background = new SolidColorBrush(on ? Color.FromArgb(255, 37, 99, 235) : Color.FromArgb(255, 44, 48, 58));
			_powerBtn.BorderBrush = new SolidColorBrush(on ? Color.FromArgb(255, 96, 165, 250) : BorderSubtle);
		}
		if (_powerLabel != null)
		{
			_powerLabel.Text = on ? Loc.T("开启") : Loc.T("旁路");
			_powerLabel.Foreground = new SolidColorBrush(on ? Colors.White : TextSecondary);
		}
		if (_powerIcon != null)
		{
			_powerIcon.Foreground = new SolidColorBrush(on ? Colors.White : TextSecondary);
		}
	}

	private void UpdateEngineTypeLabels()
	{
		if (_processor == null) return;
		string t1 = _processor.TailOneType switch
		{
			NeoverbTailOneType.Room => "Room",
			NeoverbTailOneType.MediumChamber => "M. Chamber",
			_ => "Plate"
		};
		string t2 = _processor.TailTwoType == NeoverbTailTwoType.LargeChamber ? "L. Chamber" : "Hall";
		if (_tailOneStripLabel != null) _tailOneStripLabel.Text = t1;
		if (_advTailOneLabel != null) _advTailOneLabel.Text = t1;
		if (_tailTwoStripLabel != null) _tailTwoStripLabel.Text = t2;
		if (_advTailTwoLabel != null) _advTailTwoLabel.Text = t2;

		static void SetMuteOpacity(Button? b, bool muted)
		{
			if (b != null) b.Opacity = muted ? 0.35 : 1.0;
		}
		SetMuteOpacity(_reflMuteStripBtn, _processor.ReflectionsBypass);
		SetMuteOpacity(_advReflMuteBtn, _processor.ReflectionsBypass);
		SetMuteOpacity(_t1MuteStripBtn, _processor.TailOneBypass);
		SetMuteOpacity(_advT1MuteBtn, _processor.TailOneBypass);
		SetMuteOpacity(_t2MuteStripBtn, _processor.TailTwoBypass);
		SetMuteOpacity(_advT2MuteBtn, _processor.TailTwoBypass);
	}

	private void UpdateModModeButtons()
	{
		bool isSine = (_processor?.ModMode ?? NeoverbModMode.Sine) == NeoverbModMode.Sine;
		if (_modPitchBtn != null)
		{
			_modPitchBtn.IsChecked = !isSine;
			_modPitchBtn.Background = new SolidColorBrush(!isSine ? Color.FromArgb(255, 76, 84, 102) : BgCardDeep);
		}
		if (_modMatrixBtn != null)
		{
			_modMatrixBtn.IsChecked = isSine;
			_modMatrixBtn.Background = new SolidColorBrush(isSine ? Color.FromArgb(255, 76, 84, 102) : BgCardDeep);
		}
		if (_modRateValTb != null) _modRateValTb.Text = $"{_processor?.ModRateHz ?? 0.48:0.00} Hz";
		if (_modDepthValTb != null) _modDepthValTb.Text = $"{_processor?.ModDepthPct ?? 25:0} %";
	}

	private void UpdateTempoSyncButtons()
	{
		if (_processor == null) return;
		if (_t1SyncBtn != null) _t1SyncBtn.IsChecked = _processor.TailOneSyncTempo;
		if (_t1SyncNoteCombo != null)
		{
			_t1SyncNoteCombo.Visibility = _processor.TailOneSyncTempo ? Visibility.Visible : Visibility.Collapsed;
			_t1SyncNoteCombo.SelectedItem = _processor.TailOneSyncNote;
		}
		if (_t2SyncBtn != null) _t2SyncBtn.IsChecked = _processor.TailTwoSyncTempo;
		if (_t2SyncNoteCombo != null)
		{
			_t2SyncNoteCombo.Visibility = _processor.TailTwoSyncTempo ? Visibility.Visible : Visibility.Collapsed;
			_t2SyncNoteCombo.SelectedItem = _processor.TailTwoSyncNote;
		}
		if (_pdSyncBtn != null) _pdSyncBtn.IsChecked = _processor.PreDelaySyncTempo;
		if (_pdSyncNoteCombo != null)
		{
			_pdSyncNoteCombo.Visibility = _processor.PreDelaySyncTempo ? Visibility.Visible : Visibility.Collapsed;
			_pdSyncNoteCombo.SelectedItem = _processor.PreDelaySyncNote;
		}
		if (_smoothPowerBtn != null) _smoothPowerBtn.IsChecked = _processor.SmoothEnabled;
	}

	private void UpdateWeightReadouts()
	{
		if (_processor == null) return;
		var (wR, wP, wH) = _processor.GetBlendWeights();
		static string ToDbText(string name, double w)
		{
			double db = w <= 0.01 ? -36.0 : Math.Max(-36.0, 20.0 * Math.Log10(w));
			return $"{name} {db:F1} dB";
		}
		if (_reflDbText != null) _reflDbText.Text = ToDbText("Reflections", wR);
		if (_plateDbText != null) _plateDbText.Text = ToDbText(_tailOneStripLabel?.Text ?? "Plate", wP);
		if (_hallDbText != null) _hallDbText.Text = ToDbText(_tailTwoStripLabel?.Text ?? "Hall", wH);
	}

	private void UpdateEqTabAndShapeVisuals()
	{
		bool isRev = _activeEqTab == 1;
		if (_maskingPanel != null) _maskingPanel.Visibility = isRev ? Visibility.Visible : Visibility.Collapsed;
		if (_btnPreEqTab != null) _btnPreEqTab.Background = new SolidColorBrush(!isRev ? Color.FromArgb(255, 56, 62, 74) : Color.FromArgb(255, 30, 34, 42));
		if (_btnRevEqTab != null) _btnRevEqTab.Background = new SolidColorBrush(isRev ? Color.FromArgb(255, 56, 62, 74) : Color.FromArgb(255, 30, 34, 42));

		if (_processor != null)
		{
			if (_preEqPowerBtn != null) _preEqPowerBtn.IsChecked = _processor.PreEqEnabled;
			if (_revEqPowerBtn != null) _revEqPowerBtn.IsChecked = _processor.ReverbEqEnabled;

			bool assistOn = isRev ? _processor.UnmaskEnabled : _processor.AutoCutEnabled;
			if (_eqAssistText != null) _eqAssistText.Text = isRev ? "Unmask" : "Auto Cut";
			if (_eqAssistBtn != null)
			{
				_eqAssistBtn.IsChecked = assistOn;
				_eqAssistBtn.Background = new SolidColorBrush(assistOn ? Color.FromArgb(255, 48, 86, 128) : Color.FromArgb(255, 36, 40, 48));
			}
			if (_eqAmountHost != null) _eqAmountHost.Visibility = assistOn ? Visibility.Visible : Visibility.Collapsed;
			if (_eqAmountSlider != null) _eqAmountSlider.Value = isRev ? _processor.UnmaskAmountPct : _processor.AutoCutAmountPct;

			var freqs = isRev ? _processor.ReverbEqFreqs : _processor.PreEqFreqs;
			var gains = isRev ? _processor.ReverbEqGainsDb : _processor.PreEqGainsDb;
			var qs = isRev ? _processor.ReverbEqQs : _processor.PreEqQs;
			var shapes = isRev ? _processor.ReverbEqShapes : _processor.PreEqShapes;

			double f = freqs[_selectedEqBand];
			if (_eqFreqReadout != null) _eqFreqReadout.Text = f >= 1000 ? $"{f / 1000.0:0.00} kHz" : $"{f:0} Hz";
			if (_eqGainReadout != null) _eqGainReadout.Text = $"{gains[_selectedEqBand]:0.0} dB";
			if (_eqQReadout != null) _eqQReadout.Text = $"{qs[_selectedEqBand]:0.0}";

			var activeShape = shapes[_selectedEqBand];
			void StyleShape(Button b, NeoverbEqShape s, bool visible)
			{
				b.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
				bool sel = activeShape == s;
				b.Background = new SolidColorBrush(sel ? Color.FromArgb(255, 76, 84, 102) : Color.FromArgb(255, 38, 42, 50));
				b.Foreground = new SolidColorBrush(sel ? Colors.White : TextSecondary);
			}
			StyleShape(_shapeLowShelfBtn, NeoverbEqShape.LowShelf, _selectedEqBand == 0);
			StyleShape(_shapeHighPassBtn, NeoverbEqShape.HighPass, _selectedEqBand == 0);
			StyleShape(_shapeBellBtn, NeoverbEqShape.Bell, _selectedEqBand == 1);
			StyleShape(_shapeHighShelfBtn, NeoverbEqShape.HighShelf, _selectedEqBand == 2);
			StyleShape(_shapeLowPassBtn, NeoverbEqShape.LowPass, _selectedEqBand == 2);
		}
	}

	private static string FormatHzCompact(double hz) => hz >= 1000.0 ? $"{hz / 1000.0:0.00}k" : $"{hz:0}";
}
