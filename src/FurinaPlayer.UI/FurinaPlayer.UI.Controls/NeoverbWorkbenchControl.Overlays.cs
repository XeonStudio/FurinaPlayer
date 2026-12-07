using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using FurinaPlayer.Audio.Dsp;
using FurinaPlayer.Core.Services;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace FurinaPlayer.UI.Controls;

public sealed partial class NeoverbWorkbenchControl
{
	private static string UserPresetsFilePath => Path.Combine(
		Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
		"FurinaPlayer",
		"neoverb_user_presets.json");

	private void LoadPresetCatalog()
	{
		_allPresets.Clear();
		_allPresets.AddRange(FurinaNeoverbProcessor.Presets);

		// Optionally load factory presets from iZotope Neoverb Pro installation (read-only, fault-tolerant)
		try
		{
			const string factoryRoot = @"C:\Program Files\iZotope\Neoverb Pro\Presets";
			if (Directory.Exists(factoryRoot))
			{
				foreach (string file in Directory.EnumerateFiles(factoryRoot, "*.preset", SearchOption.AllDirectories))
				{
					string name = Path.GetFileNameWithoutExtension(file);
					if (_allPresets.Any(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase))) continue;
					string cat = new DirectoryInfo(Path.GetDirectoryName(file) ?? factoryRoot).Name;
					string json = File.ReadAllText(file);
					var parsed = FurinaNeoverbProcessor.TryParseIzotopePresetJson(json, name, cat);
					if (parsed != null)
					{
						_allPresets.Add(parsed);
					}
				}
			}
		}
		catch
		{
		}

		LoadUserPresetsFromDisk();
	}

	private void LoadUserPresetsFromDisk()
	{
		_userPresets.Clear();
		try
		{
			if (!File.Exists(UserPresetsFilePath)) return;
			string json = File.ReadAllText(UserPresetsFilePath);
			var list = JsonSerializer.Deserialize<List<NeoverbPreset>>(json);
			if (list != null)
			{
				_userPresets.AddRange(list);
			}
		}
		catch
		{
		}
	}

	private void SaveUserPresetsToDisk()
	{
		try
		{
			string? dir = Path.GetDirectoryName(UserPresetsFilePath);
			if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
			string json = JsonSerializer.Serialize(_userPresets, new JsonSerializerOptions { WriteIndented = true });
			File.WriteAllText(UserPresetsFilePath, json);
		}
		catch
		{
		}
	}

	private NeoverbPreset CaptureCurrentAsPreset(string name)
	{
		var p = _processor ?? new FurinaNeoverbProcessor();
		return new NeoverbPreset
		{
			Name = name,
			Category = "User Presets",
			BlendX = p.BlendX,
			BlendY = p.BlendY,
			ReflectionsSpace = p.ReflectionsSpace,
			PlateSpace = p.PlateSpace,
			HallSpace = p.HallSpace,
			HallFlavor = p.HallFlavor,
			TailOneType = p.TailOneType,
			TailTwoType = p.TailTwoType,
			ModMode = p.ModMode,
			ModRateHz = p.ModRateHz,
			ModDepthPct = p.ModDepthPct,
			PreDelayMs = p.PreDelayMs,
			SmoothPct = p.SmoothPct,
			DryWetPct = p.DryWetPct,
			LevelDb = p.LevelDb,
			AutoCutEnabled = p.AutoCutEnabled,
			UnmaskEnabled = p.UnmaskEnabled,
			ReflectionsTimeMs = p.ReflectionsTimeMs,
			ReflectionsSize = p.ReflectionsSize,
			ReflectionsDiffusion = p.ReflectionsDiffusion,
			ReflectionsAngle = p.ReflectionsAngle,
			ReflectionsLowpassHz = p.ReflectionsLowpassHz,
			TailOneSize = p.TailOneSize,
			TailOneDiffusion = p.TailOneDiffusion,
			TailOneAttackPct = p.TailOneAttackPct,
			TailOneCrossoverHz = p.TailOneCrossoverHz,
			TailOneHiLoBalance = p.TailOneHiLoBalance,
			TailOneDampingHz = p.TailOneDampingHz,
			TailTwoSize = p.TailTwoSize,
			TailTwoDiffusion = p.TailTwoDiffusion,
			TailTwoAttackPct = p.TailTwoAttackPct,
			TailTwoCrossoverHz = p.TailTwoCrossoverHz,
			TailTwoHiLoBalance = p.TailTwoHiLoBalance,
			TailTwoDampingHz = p.TailTwoDampingHz,
			PreEqFreqs = (double[])p.PreEqFreqs.Clone(),
			PreEqGainsDb = (double[])p.PreEqGainsDb.Clone(),
			PreEqQs = (double[])p.PreEqQs.Clone(),
			PreEqShapes = (NeoverbEqShape[])p.PreEqShapes.Clone(),
			ReverbEqFreqs = (double[])p.ReverbEqFreqs.Clone(),
			ReverbEqGainsDb = (double[])p.ReverbEqGainsDb.Clone(),
			ReverbEqQs = (double[])p.ReverbEqQs.Clone(),
			ReverbEqShapes = (NeoverbEqShape[])p.ReverbEqShapes.Clone()
		};
	}

	private void OpenOverlay(FrameworkElement dialogCard)
	{
		_overlayLayer.Children.Clear();
		_overlayLayer.Children.Add(dialogCard);
		_overlayLayer.Visibility = Visibility.Visible;
	}

	private void CloseOverlay()
	{
		_overlayLayer.Visibility = Visibility.Collapsed;
		_overlayLayer.Children.Clear();
	}

	private Border MakeOverlayFrame(string title, double maxWidth, FrameworkElement body)
	{
		var closeBtn = new Button
		{
			Content = "✕",
			Width = 28,
			Height = 28,
			Padding = new Thickness(0),
			CornerRadius = new CornerRadius(14),
			Background = new SolidColorBrush(Color.FromArgb(255, 48, 53, 64)),
			Foreground = new SolidColorBrush(TextPrimary)
		};
		closeBtn.Click += (_, _) => CloseOverlay();

		var header = new Grid { Margin = new Thickness(0, 0, 0, 12) };
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		var titleTb = new TextBlock { Text = title, FontSize = 17, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush(TextPrimary), VerticalAlignment = VerticalAlignment.Center };
		Grid.SetColumn(titleTb, 0);
		Grid.SetColumn(closeBtn, 1);
		header.Children.Add(titleTb);
		header.Children.Add(closeBtn);

		var root = new StackPanel { Spacing = 8 };
		root.Children.Add(header);
		root.Children.Add(body);

		return new Border
		{
			Background = new SolidColorBrush(Color.FromArgb(255, 24, 27, 34)),
			BorderBrush = new SolidColorBrush(Color.FromArgb(255, 74, 82, 98)),
			BorderThickness = new Thickness(1),
			CornerRadius = new CornerRadius(12),
			Padding = new Thickness(22, 18, 22, 18),
			MaxWidth = maxWidth,
			MinWidth = Math.Min(420, maxWidth),
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			Child = root
		};
	}

	// =========================================================================
	// 1. Reverb Assistant Wizard Overlay
	// =========================================================================
	private void ShowReverbAssistantOverlay()
	{
		double styleVal = 0.45;
		int sizeStep = 2; // M
		double dryWetVal = _processor?.DryWetPct ?? 32.0;
		string toneKey = "clean";

		var wizardHost = new Grid();

		// Step 1: Configuration
		var step1 = new StackPanel { Spacing = 16, HorizontalAlignment = HorizontalAlignment.Stretch };
		step1.Children.Add(new TextBlock { Text = "Style", FontSize = 13, Foreground = new SolidColorBrush(TextSecondary), HorizontalAlignment = HorizontalAlignment.Center });

		var styleSlider = new Slider
		{
			Minimum = 0,
			Maximum = 100,
			Value = 45,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			Foreground = new LinearGradientBrush
			{
				StartPoint = new Windows.Foundation.Point(0, 0.5),
				EndPoint = new Windows.Foundation.Point(1, 0.5),
				GradientStops =
				{
					new GradientStop { Color = CyanAccent, Offset = 0 },
					new GradientStop { Color = MagentaAccent, Offset = 0.5 },
					new GradientStop { Color = CoralAccent, Offset = 1 }
				}
			}
		};
		styleSlider.ValueChanged += (_, e) => styleVal = e.NewValue / 100.0;
		step1.Children.Add(styleSlider);

		var styleLabels = new Grid();
		styleLabels.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		styleLabels.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		var lblReal = new TextBlock { Text = "Realistic", FontSize = 11.5, Foreground = new SolidColorBrush(TextSecondary), HorizontalAlignment = HorizontalAlignment.Left };
		var lblDram = new TextBlock { Text = "Dramatic", FontSize = 11.5, Foreground = new SolidColorBrush(TextSecondary), HorizontalAlignment = HorizontalAlignment.Right };
		Grid.SetColumn(lblReal, 0);
		Grid.SetColumn(lblDram, 1);
		styleLabels.Children.Add(lblReal);
		styleLabels.Children.Add(lblDram);
		step1.Children.Add(styleLabels);

		// Size (XS / S / M / L / XL) + Dry/Wet
		var midRow = new Grid { ColumnSpacing = 18 };
		midRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		midRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

		var sizePanel = new StackPanel { Spacing = 6 };
		sizePanel.Children.Add(new TextBlock { Text = "Size", FontSize = 13, Foreground = new SolidColorBrush(TextSecondary), HorizontalAlignment = HorizontalAlignment.Center });
		var sizeBtnRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, HorizontalAlignment = HorizontalAlignment.Center };
		var sizeNames = new[] { "XS", "S", "M", "L", "XL" };
		var sizeBtns = new Button[5];
		void RefreshSizeBtns()
		{
			for (int i = 0; i < 5; i++)
			{
				bool sel = i == sizeStep;
				sizeBtns[i].Background = new SolidColorBrush(sel ? Color.FromArgb(255, 78, 86, 102) : BgCell);
				sizeBtns[i].Foreground = new SolidColorBrush(sel ? Colors.White : TextSecondary);
			}
		}
		for (int i = 0; i < 5; i++)
		{
			int idx = i;
			var sb = new Button { Content = sizeNames[i], Padding = new Thickness(12, 5, 12, 5), CornerRadius = new CornerRadius(6) };
			sb.Click += (_, _) => { sizeStep = idx; RefreshSizeBtns(); };
			sizeBtns[i] = sb;
			sizeBtnRow.Children.Add(sb);
		}
		RefreshSizeBtns();
		sizePanel.Children.Add(sizeBtnRow);
		Grid.SetColumn(sizePanel, 0);
		midRow.Children.Add(sizePanel);

		var dwStack = new StackPanel { Spacing = 4, Width = 110 };
		var dwValTb = new TextBlock { Text = $"Dry/Wet {dryWetVal:0}%", FontSize = 11.5, Foreground = new SolidColorBrush(TextPrimary), HorizontalAlignment = HorizontalAlignment.Center };
		var dwSlider = new Slider { Minimum = 0, Maximum = 100, Value = dryWetVal };
		dwSlider.ValueChanged += (_, e) => { dryWetVal = e.NewValue; dwValTb.Text = $"Dry/Wet {dryWetVal:0}%"; };
		dwStack.Children.Add(dwValTb);
		dwStack.Children.Add(dwSlider);
		Grid.SetColumn(dwStack, 1);
		midRow.Children.Add(dwStack);
		step1.Children.Add(midRow);

		// Tone 4-tile selector
		step1.Children.Add(new TextBlock { Text = "Tone", FontSize = 13, Foreground = new SolidColorBrush(TextSecondary), HorizontalAlignment = HorizontalAlignment.Center });
		var toneGrid = new Grid { ColumnSpacing = 4, HorizontalAlignment = HorizontalAlignment.Center };
		var toneDefs = new[] { ("clean", "Clean", "\uE734"), ("dark", "Dark", "\uE753"), ("bright", "Bright", "\uE706"), ("airy", "Airy", "\uE9CA") };
		var toneBtns = new Button[4];
		void RefreshToneBtns()
		{
			for (int i = 0; i < 4; i++)
			{
				bool sel = toneDefs[i].Item1 == toneKey;
				toneBtns[i].Background = new SolidColorBrush(sel ? Color.FromArgb(255, 76, 84, 100) : BgCardDeep);
				toneBtns[i].BorderBrush = new SolidColorBrush(sel ? Color.FromArgb(255, 148, 163, 184) : BorderSubtle);
			}
		}
		for (int i = 0; i < 4; i++)
		{
			toneGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(88) });
			var (k, lbl, glyph) = toneDefs[i];
			var tb = new Button
			{
				HorizontalAlignment = HorizontalAlignment.Stretch,
				Padding = new Thickness(8, 12, 8, 12),
				BorderThickness = new Thickness(1),
				CornerRadius = new CornerRadius(4),
				Content = new StackPanel
				{
					Spacing = 5,
					Children =
					{
						new FontIcon { Glyph = glyph, FontSize = 16, Foreground = new SolidColorBrush(TextPrimary), HorizontalAlignment = HorizontalAlignment.Center },
						new TextBlock { Text = lbl, FontSize = 12, Foreground = new SolidColorBrush(TextPrimary), HorizontalAlignment = HorizontalAlignment.Center }
					}
				}
			};
			tb.Click += (_, _) => { toneKey = k; RefreshToneBtns(); };
			toneBtns[i] = tb;
			Grid.SetColumn(tb, i);
			toneGrid.Children.Add(tb);
		}
		RefreshToneBtns();
		step1.Children.Add(toneGrid);

		var nextBtn = new Button
		{
			Content = Loc.T("Next →"),
			HorizontalAlignment = HorizontalAlignment.Right,
			Padding = new Thickness(18, 7, 18, 7),
			CornerRadius = new CornerRadius(14),
			Background = new SolidColorBrush(Color.FromArgb(255, 78, 86, 100)),
			Foreground = new SolidColorBrush(Colors.White)
		};
		step1.Children.Add(nextBtn);

		// Step 2: Analyzing + Step 3: Finished Summary
		var step2 = new StackPanel { Spacing = 14, Visibility = Visibility.Collapsed, HorizontalAlignment = HorizontalAlignment.Center, Padding = new Thickness(20, 30, 20, 30) };
		step2.Children.Add(new ProgressRing { IsActive = true, Width = 36, Height = 36 });
		step2.Children.Add(new TextBlock { Text = Loc.T("正在分析频谱与混响共振..."), FontSize = 14, Foreground = new SolidColorBrush(TextPrimary) });

		var step3 = new StackPanel { Spacing = 14, Visibility = Visibility.Collapsed, HorizontalAlignment = HorizontalAlignment.Center, Padding = new Thickness(12, 10, 12, 6) };
		step3.Children.Add(new TextBlock { Text = Loc.T("已生成智能混响方案"), FontSize = 16, FontWeight = FontWeights.SemiBold, Foreground = new SolidColorBrush(TextPrimary), HorizontalAlignment = HorizontalAlignment.Center });
		step3.Children.Add(new TextBlock { Text = Loc.T("✂ Auto Cut — 已自动创建 Pre EQ 共振削减曲线"), FontSize = 13, Foreground = new SolidColorBrush(TextSecondary), HorizontalAlignment = HorizontalAlignment.Center });
		step3.Children.Add(new TextBlock { Text = Loc.T("▣ Unmask — 已自动创建干湿声掩蔽避让曲线"), FontSize = 13, Foreground = new SolidColorBrush(TextSecondary), HorizontalAlignment = HorizontalAlignment.Center });
		var acceptBtn = new Button
		{
			Content = Loc.T("Accept 应用"),
			HorizontalAlignment = HorizontalAlignment.Center,
			Padding = new Thickness(24, 8, 24, 8),
			CornerRadius = new CornerRadius(16),
			Background = new SolidColorBrush(Color.FromArgb(255, 37, 99, 235)),
			Foreground = new SolidColorBrush(Colors.White)
		};
		acceptBtn.Click += (_, _) =>
		{
			_processor?.ApplyReverbAssistantWizard(styleVal, sizeStep, dryWetVal, toneKey, runAutoCut: true, runUnmask: true);
			SyncFromProcessor();
			NotifyChanged("Reverb Assistant", markDirty: true);
			CloseOverlay();
		};
		step3.Children.Add(acceptBtn);

		nextBtn.Click += async (_, _) =>
		{
			step1.Visibility = Visibility.Collapsed;
			step2.Visibility = Visibility.Visible;
			await Task.Delay(350);
			step2.Visibility = Visibility.Collapsed;
			step3.Visibility = Visibility.Visible;
		};

		wizardHost.Children.Add(step1);
		wizardHost.Children.Add(step2);
		wizardHost.Children.Add(step3);

		OpenOverlay(MakeOverlayFrame("Reverb Assistant", 520, wizardHost));
	}

	// =========================================================================
	// 2. Presets Browser & User Presets CRUD Overlay
	// =========================================================================
	private void ShowPresetsOverlay()
	{
		string selectedCat = "All";
		string search = string.Empty;
		NeoverbPreset? selectedUserPreset = null;

		var body = new StackPanel { Spacing = 10 };
		var searchBox = new TextBox { PlaceholderText = Loc.T("搜索预设名称..."), HorizontalAlignment = HorizontalAlignment.Stretch };
		body.Children.Add(searchBox);

		var split = new Grid { ColumnSpacing = 12, Height = 290 };
		split.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(160) });
		split.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

		var catList = new ListView { SelectionMode = ListViewSelectionMode.Single };
		catList.Items.Add("All");
		catList.Items.Add("User Presets");
		foreach (var c in FurinaNeoverbProcessor.PresetCategories) catList.Items.Add(c);
		catList.SelectedIndex = 0;

		var presetList = new ListView { SelectionMode = ListViewSelectionMode.Single };
		var userActionsBar = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 4, 0, 0) };
		var newNameBox = new TextBox { PlaceholderText = Loc.T("新用户预设名称..."), Width = 170 };
		var btnNew = new Button { Content = "+ New", Padding = new Thickness(10, 4, 10, 4) };
		var btnUpdate = new Button { Content = "Update", Padding = new Thickness(10, 4, 10, 4), IsEnabled = false };
		var btnRename = new Button { Content = "Rename", Padding = new Thickness(10, 4, 10, 4), IsEnabled = false };
		var btnDelete = new Button { Content = "Delete", Padding = new Thickness(10, 4, 10, 4), IsEnabled = false };

		void RefreshList()
		{
			presetList.Items.Clear();
			IEnumerable<NeoverbPreset> src = selectedCat == "User Presets"
				? _userPresets
				: _allPresets.Concat(_userPresets).Where(p => selectedCat == "All" || string.Equals(p.Category, selectedCat, StringComparison.OrdinalIgnoreCase));

			if (!string.IsNullOrWhiteSpace(search))
			{
				src = src.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
			}
			foreach (var p in src)
			{
				presetList.Items.Add(new ListViewItem
				{
					Content = $"{Loc.T(p.Name)}  [{Loc.T(p.Category)}]",
					Tag = p
				});
			}
		}

		catList.SelectionChanged += (_, _) =>
		{
			if (catList.SelectedItem is string s) selectedCat = s;
			selectedUserPreset = null;
			btnUpdate.IsEnabled = btnRename.IsEnabled = btnDelete.IsEnabled = false;
			RefreshList();
		};
		searchBox.TextChanged += (_, _) => { search = searchBox.Text.Trim(); RefreshList(); };

		presetList.SelectionChanged += (_, _) =>
		{
			if (presetList.SelectedItem is ListViewItem { Tag: NeoverbPreset p })
			{
				bool isUser = _userPresets.Contains(p);
				selectedUserPreset = isUser ? p : null;
				btnUpdate.IsEnabled = btnRename.IsEnabled = btnDelete.IsEnabled = isUser;
				ApplyCatalogPreset(p);
			}
		};

		btnNew.Click += (_, _) =>
		{
			string nm = string.IsNullOrWhiteSpace(newNameBox.Text) ? $"User Preset {_userPresets.Count + 1}" : newNameBox.Text.Trim();
			var created = CaptureCurrentAsPreset(nm);
			_userPresets.Add(created);
			SaveUserPresetsToDisk();
			_currentPresetName = nm;
			_isDirtyPreset = false;
			UpdatePresetHeaderLabel();
			newNameBox.Text = string.Empty;
			RefreshList();
		};
		btnUpdate.Click += (_, _) =>
		{
			if (selectedUserPreset == null) return;
			int idx = _userPresets.IndexOf(selectedUserPreset);
			if (idx >= 0)
			{
				_userPresets[idx] = CaptureCurrentAsPreset(selectedUserPreset.Name);
				SaveUserPresetsToDisk();
				_isDirtyPreset = false;
				UpdatePresetHeaderLabel();
				RefreshList();
			}
		};
		btnRename.Click += (_, _) =>
		{
			if (selectedUserPreset == null || string.IsNullOrWhiteSpace(newNameBox.Text)) return;
			int idx = _userPresets.IndexOf(selectedUserPreset);
			if (idx >= 0)
			{
				_userPresets[idx] = CaptureCurrentAsPreset(newNameBox.Text.Trim());
				SaveUserPresetsToDisk();
				_currentPresetName = newNameBox.Text.Trim();
				UpdatePresetHeaderLabel();
				newNameBox.Text = string.Empty;
				RefreshList();
			}
		};
		btnDelete.Click += (_, _) =>
		{
			if (selectedUserPreset == null) return;
			_userPresets.Remove(selectedUserPreset);
			SaveUserPresetsToDisk();
			selectedUserPreset = null;
			btnUpdate.IsEnabled = btnRename.IsEnabled = btnDelete.IsEnabled = false;
			RefreshList();
		};

		RefreshList();
		Grid.SetColumn(catList, 0);
		Grid.SetColumn(presetList, 1);
		split.Children.Add(catList);
		split.Children.Add(presetList);
		body.Children.Add(split);

		userActionsBar.Children.Add(newNameBox);
		userActionsBar.Children.Add(btnNew);
		userActionsBar.Children.Add(btnUpdate);
		userActionsBar.Children.Add(btnRename);
		userActionsBar.Children.Add(btnDelete);
		body.Children.Add(userActionsBar);

		OpenOverlay(MakeOverlayFrame($"Presets ({_allPresets.Count + _userPresets.Count})", 660, body));
	}

	// =========================================================================
	// 3. Undo History Overlay
	// =========================================================================
	private void ShowHistoryOverlay()
	{
		var lv = new ListView { Height = 260, SelectionMode = ListViewSelectionMode.Single };
		for (int i = _undoHistory.Count - 1; i >= 0; i--)
		{
			var snap = _undoHistory[i];
			lv.Items.Add(new ListViewItem
			{
				Content = $"{snap.Timestamp:HH:mm:ss}  —  {snap.Label}",
				Tag = snap
			});
		}
		lv.SelectionChanged += (_, _) =>
		{
			if (lv.SelectedItem is ListViewItem { Tag: NeoverbStateSnapshot snap } && _processor != null)
			{
				_processor.RestoreSnapshot(snap);
				SyncFromProcessor();
				ParametersChanged?.Invoke();
				CloseOverlay();
			}
		};
		OpenOverlay(MakeOverlayFrame(Loc.T("操作历史 (Undo History)"), 440, lv));
	}

	// =========================================================================
	// 4. Options Overlay
	// =========================================================================
	private void ShowOptionsOverlay()
	{
		var stack = new StackPanel { Spacing = 12 };
		var chkTips = new CheckBox { Content = Loc.T("显示参数提示 (Show Tooltips)"), IsChecked = _showTooltips };
		chkTips.Checked += (_, _) => _showTooltips = true;
		chkTips.Unchecked += (_, _) => _showTooltips = false;

		var chkSpec = new CheckBox { Content = Loc.T("EQ 背景实时频谱显示"), IsChecked = _showSpectrum };
		chkSpec.Checked += (_, _) => { _showSpectrum = true; _eqCanvas?.Invalidate(); };
		chkSpec.Unchecked += (_, _) => { _showSpectrum = false; _eqCanvas?.Invalidate(); };

		var chkMask = new CheckBox { Content = Loc.T("启用 Reverb EQ 掩蔽闪光指示 (Masking Meter)"), IsChecked = _processor?.MaskingMeterEnabled ?? true };
		chkMask.Checked += (_, _) => { if (_processor != null) _processor.MaskingMeterEnabled = true; _eqCanvas?.Invalidate(); };
		chkMask.Unchecked += (_, _) => { if (_processor != null) _processor.MaskingMeterEnabled = false; _eqCanvas?.Invalidate(); };

		var bpmVal = new TextBlock { Text = $"{_processor?.HostBpm ?? 120:0} BPM", FontSize = 12, Foreground = new SolidColorBrush(TextPrimary) };
		var bpmSlider = new Slider { Minimum = 40, Maximum = 240, Value = _processor?.HostBpm ?? 120 };
		bpmSlider.ValueChanged += (_, e) =>
		{
			if (_processor != null) _processor.HostBpm = e.NewValue;
			bpmVal.Text = $"{e.NewValue:0} BPM";
		};
		var bpmRow = new StackPanel { Spacing = 4, Children = { new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { new TextBlock { Text = Loc.T("宿主要拍速度 (Host BPM)"), FontSize = 12, Foreground = new SolidColorBrush(TextSecondary) }, bpmVal } }, bpmSlider } };

		var footer = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 6, 0, 0) };
		var resetBtn = new Button { Content = Loc.T("恢复出厂设置 (Reset)") };
		resetBtn.Click += (_, _) =>
		{
			if (_allPresets.Count > 0) ApplyCatalogPreset(_allPresets[0]);
			CloseOverlay();
		};
		var closeBtn = new Button { Content = Loc.T("Close"), Background = new SolidColorBrush(Color.FromArgb(255, 76, 84, 100)), Foreground = new SolidColorBrush(Colors.White) };
		closeBtn.Click += (_, _) => CloseOverlay();
		footer.Children.Add(resetBtn);
		footer.Children.Add(closeBtn);

		stack.Children.Add(chkTips);
		stack.Children.Add(chkSpec);
		stack.Children.Add(chkMask);
		stack.Children.Add(bpmRow);
		stack.Children.Add(new TextBlock { Text = "FurinaPlayer Neoverb Pro Studio Engine · 3-Engine FDN + Dual 3-Band Biquad", FontSize = 11, Foreground = new SolidColorBrush(TextSecondary) });
		stack.Children.Add(footer);

		OpenOverlay(MakeOverlayFrame("Options", 460, stack));
	}

	// =========================================================================
	// 5. Help (?) Overlay
	// =========================================================================
	private void ShowHelpOverlay()
	{
		var stack = new StackPanel { Spacing = 8 };
		foreach (var line in new[]
		{
			Loc.T("• 三角混合面板 / 高级参数矩阵：点击中栏右侧 ▶ / ◀ 箭头条切换三角混合垫与 3 引擎完整参数矩阵。"),
			Loc.T("• 旋钮与推子交互：上下拖拽精细调节、滚轮微调、双击旋钮或推子立即恢复默认值。"),
			Loc.T("• 引擎切换与静音：点击引擎图标可独立静音/开启；点击 < / > 可切换 Plate/Room/M.Chamber 与 Hall/L.Chamber。"),
			Loc.T("• Pre EQ / Reverb EQ：拖拽节点调频与增益、滚轮调 Q 值、双击节点复位；支持 Auto Cut 与 Unmask 智能分析。")
		})
		{
			stack.Children.Add(new TextBlock { Text = line, FontSize = 12.5, Foreground = new SolidColorBrush(TextSecondary), TextWrapping = TextWrapping.Wrap });
		}
		OpenOverlay(MakeOverlayFrame(Loc.T("Neoverb Studio 使用说明"), 500, stack));
	}
}
