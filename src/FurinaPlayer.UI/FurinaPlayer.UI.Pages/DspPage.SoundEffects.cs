using System;
using System.Collections.Generic;
using System.Linq;
using FurinaPlayer.Audio.Dsp;
using FurinaPlayer.Core.Services;
using FurinaPlayer.UI.Controls;
using FurinaPlayer.UI.Helpers;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace FurinaPlayer.UI.Pages;

public sealed partial class DspPage
{
	private Border? _soundEffectsWorkbench;
	private string _sfxSelectedCategory = "全部";
	private string _sfxActivePresetId = "off";
	private double _sfxIntensity = 1.0;
	private TextBlock? _sfxTitleTb;
	private TextBlock? _sfxSubtitleTb;
	private Border? _sfxEngineBadgeBorder;
	private TextBlock? _sfxEngineBadgeTb;
	private Border? _sfxActiveBadgeBorder;
	private TextBlock? _sfxActiveBadgeTb;
	private Border? _sfxBarBorder;
	private TextBlock? _sfxIntensityLabelTb;
	private TextBlock? _sfxIntensityValTb;
	private Button? _sfxBypassBtn;
	private Grid? _sfxCardsGrid;
	private readonly Dictionary<string, Button> _sfxCategoryButtons = new();

	public FrameworkElement CreateSoundEffectsWorkbench()
	{
		var settingsSvc = ViewModel?.SettingsService ?? new SettingsService();
		var settings = settingsSvc.Load();
		var engine = ViewModel?.AudioEngine ?? ViewModel?.Engine;

		_sfxActivePresetId = engine?.DspChain?.SoundEffects?.PresetId
			?? (string.IsNullOrWhiteSpace(settings.FurinaSoundEffectPreset) ? "off" : settings.FurinaSoundEffectPreset);
		_sfxIntensity = engine?.DspChain?.SoundEffects?.Intensity ?? Math.Clamp(settings.FurinaSoundEffectIntensity, 0.0, 1.5);

		var rootBorder = new Border
		{
			Background = new SolidColorBrush(Colors.Transparent),
			CornerRadius = new CornerRadius(0)
		};

		var sv = new ScrollViewer
		{
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
			HorizontalScrollMode = ScrollMode.Disabled,
			HorizontalContentAlignment = HorizontalAlignment.Stretch
		};

		var mainStack = new StackPanel
		{
			Spacing = 16,
			Padding = new Thickness(28, 20, 28, 28),
			HorizontalAlignment = HorizontalAlignment.Stretch
		};

		// 1. Header
		var headerGrid = new Grid();
		headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

		var titleStack = new StackPanel { Spacing = 4 };
		var titleRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
		_sfxTitleTb = new TextBlock
		{
			Text = Loc.T("音效"),
			FontSize = 24,
			FontWeight = FontWeights.Bold,
			VerticalAlignment = VerticalAlignment.Center
		};
		titleRow.Children.Add(_sfxTitleTb);
		_sfxEngineBadgeTb = new TextBlock
		{
			Text = Loc.T("FurinaPlayer 32 项实时音效引擎"),
			FontSize = 11,
			FontWeight = FontWeights.SemiBold
		};
		_sfxEngineBadgeBorder = new Border
		{
			CornerRadius = new CornerRadius(6),
			Padding = new Thickness(8, 3, 8, 3),
			VerticalAlignment = VerticalAlignment.Center,
			Child = _sfxEngineBadgeTb
		};
		titleRow.Children.Add(_sfxEngineBadgeBorder);
		titleStack.Children.Add(titleRow);
		_sfxSubtitleTb = new TextBlock
		{
			Text = Loc.T("完整兼容适配 22 项经典音效与 10 项 Audition 工作室级扩展音效，支持全局实时强度调节。"),
			FontSize = 13,
			TextWrapping = TextWrapping.Wrap
		};
		titleStack.Children.Add(_sfxSubtitleTb);
		Grid.SetColumn(titleStack, 0);
		headerGrid.Children.Add(titleStack);

		var activeInfo = FurinaSoundEffectsProcessor.Catalog.FirstOrDefault(p => p.Id == _sfxActivePresetId)
			?? FurinaSoundEffectsProcessor.Catalog[0];
		_sfxActiveBadgeTb = new TextBlock
		{
			Text = $"{Loc.T("当前")}: {activeInfo.Name}",
			FontSize = 12,
			FontWeight = FontWeights.SemiBold
		};
		_sfxActiveBadgeBorder = new Border
		{
			BorderThickness = new Thickness(1),
			CornerRadius = new CornerRadius(8),
			Padding = new Thickness(12, 6, 12, 6),
			VerticalAlignment = VerticalAlignment.Center,
			Child = _sfxActiveBadgeTb
		};
		Grid.SetColumn(_sfxActiveBadgeBorder, 1);
		headerGrid.Children.Add(_sfxActiveBadgeBorder);
		mainStack.Children.Add(headerGrid);

		// 2. Controls Bar (Category Filter + Intensity Slider + Reset)
		_sfxBarBorder = new Border
		{
			BorderThickness = new Thickness(1),
			CornerRadius = new CornerRadius(12),
			Padding = new Thickness(16, 12, 16, 12)
		};

		var barGrid = new Grid { ColumnSpacing = 16 };
		barGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		barGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

		var catPanel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, VerticalAlignment = VerticalAlignment.Center };
		_sfxCategoryButtons.Clear();
		foreach (var cat in new[] { "全部", "人声与空间", "复古与模拟", "调制与创意", "母带与动态" })
		{
			var btn = new Button
			{
				Content = Loc.T(cat),
				CornerRadius = new CornerRadius(8),
				Padding = new Thickness(12, 6, 12, 6),
				BorderThickness = new Thickness(1),
				FontSize = 12,
				FontWeight = FontWeights.SemiBold
			};
			string capturedCat = cat;
			btn.Click += (_, _) =>
			{
				_sfxSelectedCategory = capturedCat;
				UpdateSfxCategoryButtons();
				RebuildSfxCards();
			};
			_sfxCategoryButtons[cat] = btn;
			catPanel.Children.Add(btn);
		}
		Grid.SetColumn(catPanel, 0);
		barGrid.Children.Add(catPanel);

		var intensityPanel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, VerticalAlignment = VerticalAlignment.Center };
		_sfxIntensityLabelTb = new TextBlock
		{
			Text = Loc.T("效果强度"),
			FontSize = 12,
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center
		};
		intensityPanel.Children.Add(_sfxIntensityLabelTb);

		var intensitySlider = new Slider
		{
			Minimum = 0,
			Maximum = 150,
			Value = Math.Round(_sfxIntensity * 100.0),
			Width = 150,
			VerticalAlignment = VerticalAlignment.Center
		};
		_sfxIntensityValTb = new TextBlock
		{
			Text = $"{Math.Round(_sfxIntensity * 100.0):0}%",
			FontSize = 12,
			FontWeight = FontWeights.SemiBold,
			Width = 42,
			VerticalAlignment = VerticalAlignment.Center
		};
		intensitySlider.ValueChanged += (_, e) =>
		{
			_sfxIntensity = Math.Clamp(e.NewValue / 100.0, 0.0, 1.5);
			if (_sfxIntensityValTb != null)
			{
				_sfxIntensityValTb.Text = $"{Math.Round(e.NewValue):0}%";
			}
			ApplyAndSaveSoundEffect(_sfxActivePresetId, _sfxIntensity);
		};

		_sfxBypassBtn = new Button
		{
			Content = Loc.T("一键直通"),
			CornerRadius = new CornerRadius(8),
			Padding = new Thickness(12, 6, 12, 6),
			BorderThickness = new Thickness(1),
			FontSize = 12
		};
		_sfxBypassBtn.Click += (_, _) =>
		{
			_sfxActivePresetId = "off";
			ApplyAndSaveSoundEffect("off", _sfxIntensity);
			if (_sfxActiveBadgeTb != null)
			{
				_sfxActiveBadgeTb.Text = $"{Loc.T("当前")}: {Loc.T(FurinaSoundEffectsProcessor.Catalog[0].Name)}";
			}
			RebuildSfxCards();
		};

		intensityPanel.Children.Add(intensitySlider);
		intensityPanel.Children.Add(_sfxIntensityValTb);
		intensityPanel.Children.Add(_sfxBypassBtn);
		Grid.SetColumn(intensityPanel, 1);
		barGrid.Children.Add(intensityPanel);

		_sfxBarBorder.Child = barGrid;
		mainStack.Children.Add(_sfxBarBorder);

		// 3. Cards Grid
		_sfxCardsGrid = new Grid
		{
			ColumnSpacing = 12,
			RowSpacing = 12,
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		_sfxCardsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		_sfxCardsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		_sfxCardsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		mainStack.Children.Add(_sfxCardsGrid);

		sv.Content = mainStack;
		rootBorder.Child = sv;
		_soundEffectsWorkbench = rootBorder;
		RefreshSoundEffectsTheme(IsDspDark);
		return _soundEffectsWorkbench;
	}

	private void RefreshSoundEffectsTheme(bool isDark)
	{
		if (_soundEffectsWorkbench != null)
		{
			_soundEffectsWorkbench.RequestedTheme = isDark ? ElementTheme.Dark : ElementTheme.Light;
		}
		if (_sfxTitleTb != null)
		{
			_sfxTitleTb.Foreground = new SolidColorBrush(isDark ? Color.FromArgb(255, 241, 245, 249) : Color.FromArgb(255, 22, 26, 36));
		}
		if (_sfxSubtitleTb != null)
		{
			_sfxSubtitleTb.Foreground = new SolidColorBrush(isDark ? Color.FromArgb(255, 148, 163, 184) : Color.FromArgb(255, 92, 98, 114));
		}

		Color accentColor = isDark ? Color.FromArgb(255, 96, 165, 250) : Color.FromArgb(255, 37, 99, 235);
		if (_sfxEngineBadgeBorder != null)
		{
			_sfxEngineBadgeBorder.Background = new SolidColorBrush(Color.FromArgb((byte)(isDark ? 32 : 24), 37, 99, 235));
		}
		if (_sfxEngineBadgeTb != null)
		{
			_sfxEngineBadgeTb.Foreground = new SolidColorBrush(accentColor);
		}
		if (_sfxActiveBadgeBorder != null)
		{
			_sfxActiveBadgeBorder.Background = new SolidColorBrush(Color.FromArgb((byte)(isDark ? 32 : 20), 37, 99, 235));
			_sfxActiveBadgeBorder.BorderBrush = new SolidColorBrush(Color.FromArgb((byte)(isDark ? 90 : 60), 37, 99, 235));
		}
		if (_sfxActiveBadgeTb != null)
		{
			_sfxActiveBadgeTb.Foreground = new SolidColorBrush(accentColor);
		}
		if (_sfxIntensityLabelTb != null)
		{
			_sfxIntensityLabelTb.Foreground = new SolidColorBrush(isDark ? Color.FromArgb(255, 226, 232, 240) : Color.FromArgb(255, 55, 65, 81));
		}
		if (_sfxIntensityValTb != null)
		{
			_sfxIntensityValTb.Foreground = new SolidColorBrush(accentColor);
		}
		if (_sfxBypassBtn != null)
		{
			_sfxBypassBtn.RequestedTheme = isDark ? ElementTheme.Dark : ElementTheme.Light;
			_sfxBypassBtn.Background = new SolidColorBrush(isDark ? Color.FromArgb(28, 255, 255, 255) : Color.FromArgb(140, 255, 255, 255));
			_sfxBypassBtn.BorderBrush = new SolidColorBrush(isDark ? Color.FromArgb(55, 255, 255, 255) : Color.FromArgb(30, 0, 0, 0));
			_sfxBypassBtn.Foreground = new SolidColorBrush(isDark ? Color.FromArgb(255, 226, 232, 240) : Color.FromArgb(255, 45, 52, 64));
		}
		if (_sfxBarBorder != null)
		{
			_sfxBarBorder.Background = new SolidColorBrush(isDark ? Color.FromArgb(46, 30, 41, 59) : Color.FromArgb(140, 255, 255, 255));
			_sfxBarBorder.BorderBrush = new SolidColorBrush(isDark ? Color.FromArgb(64, 255, 255, 255) : Color.FromArgb(30, 0, 0, 0));
			LiquidGlassEngine.AttachInteractiveLiquidGlass(_sfxBarBorder, LiquidGlassVariant.Regular, isDark: isDark, enablePointerTracking: false);
		}

		UpdateSfxCategoryButtons(isDark);
		RebuildSfxCards(isDark);
	}

	private void UpdateSfxCategoryButtons(bool? isDarkOverride = null)
	{
		bool isDark = isDarkOverride ?? IsDspDark;
		foreach (var kv in _sfxCategoryButtons)
		{
			bool selected = kv.Key == _sfxSelectedCategory;
			kv.Value.RequestedTheme = isDark ? ElementTheme.Dark : ElementTheme.Light;
			kv.Value.Background = new SolidColorBrush(selected
				? Color.FromArgb(255, 37, 99, 235)
				: (isDark ? Color.FromArgb(28, 255, 255, 255) : Color.FromArgb(20, 0, 0, 0)));
			kv.Value.BorderBrush = new SolidColorBrush(selected
				? Color.FromArgb(255, 37, 99, 235)
				: (isDark ? Color.FromArgb(55, 255, 255, 255) : Color.FromArgb(30, 0, 0, 0)));
			kv.Value.Foreground = new SolidColorBrush(selected
				? Colors.White
				: (isDark ? Color.FromArgb(255, 226, 232, 240) : Color.FromArgb(255, 45, 52, 64)));
		}
	}

	private void RebuildSfxCards(bool? isDarkOverride = null)
	{
		if (_sfxCardsGrid == null) return;
		bool isDark = isDarkOverride ?? IsDspDark;
		_sfxCardsGrid.Children.Clear();
		_sfxCardsGrid.RowDefinitions.Clear();

		var items = FurinaSoundEffectsProcessor.Catalog
			.Where(p => _sfxSelectedCategory == "全部" || p.Id == "off" || p.Category == _sfxSelectedCategory)
			.ToList();

		int cols = 3;
		int rows = (items.Count + cols - 1) / cols;
		for (int r = 0; r < rows; r++)
		{
			_sfxCardsGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		}

		for (int i = 0; i < items.Count; i++)
		{
			var preset = items[i];
			bool isSelected = string.Equals(preset.Id, _sfxActivePresetId, StringComparison.OrdinalIgnoreCase);

			var cardBtn = new Button
			{
				HorizontalAlignment = HorizontalAlignment.Stretch,
				VerticalAlignment = VerticalAlignment.Stretch,
				HorizontalContentAlignment = HorizontalAlignment.Stretch,
				VerticalContentAlignment = VerticalAlignment.Top,
				Padding = new Thickness(14, 12, 14, 12),
				CornerRadius = new CornerRadius(12),
				RequestedTheme = isDark ? ElementTheme.Dark : ElementTheme.Light,
				Background = new SolidColorBrush(isSelected
					? Color.FromArgb((byte)(isDark ? 56 : 28), 37, 99, 235)
					: (isDark ? Color.FromArgb(46, 30, 41, 59) : Color.FromArgb(140, 255, 255, 255))),
				BorderBrush = new SolidColorBrush(isSelected
					? Color.FromArgb((byte)(isDark ? 230 : 220), isDark ? (byte)59 : (byte)37, isDark ? (byte)130 : (byte)99, isDark ? (byte)246 : (byte)235)
					: (isDark ? Color.FromArgb(64, 255, 255, 255) : Color.FromArgb(35, 0, 0, 0))),
				BorderThickness = new Thickness(isSelected ? 1.8 : 1.0)
			};
			if (!isSelected)
			{
				LiquidGlassEngine.AttachInteractiveLiquidGlass(cardBtn, LiquidGlassVariant.Clear, isDark: isDark, enablePointerTracking: false);
			}

			var content = new StackPanel { Spacing = 6 };
			var topRow = new Grid();
			topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
			topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

			var nameTb = new TextBlock
			{
				Text = Loc.T(preset.Name),
				FontSize = 14,
				FontWeight = FontWeights.SemiBold,
				Foreground = new SolidColorBrush(isSelected
					? (isDark ? Color.FromArgb(255, 147, 197, 253) : Color.FromArgb(255, 29, 78, 216))
					: (isDark ? Color.FromArgb(255, 241, 245, 249) : Color.FromArgb(255, 22, 26, 36))),
				TextTrimming = TextTrimming.CharacterEllipsis
			};
			Grid.SetColumn(nameTb, 0);
			topRow.Children.Add(nameTb);

			string tagText = preset.OriginTag == "ECHO" ? "Furina · Classic" : Loc.T(preset.OriginTag);
			Color tagColor = isDark
				? (preset.OriginTag == "Audition"
					? Color.FromArgb(255, 192, 132, 252)
					: (preset.OriginTag == "系统" ? Color.FromArgb(255, 148, 163, 184) : Color.FromArgb(255, 96, 165, 250)))
				: (preset.OriginTag == "Audition"
					? Color.FromArgb(255, 124, 58, 237)
					: (preset.OriginTag == "系统" ? Color.FromArgb(255, 100, 116, 139) : Color.FromArgb(255, 37, 99, 235)));
			var tagBorder = new Border
			{
				Background = new SolidColorBrush(Color.FromArgb((byte)(isDark ? 32 : 22), tagColor.R, tagColor.G, tagColor.B)),
				CornerRadius = new CornerRadius(5),
				Padding = new Thickness(6, 2, 6, 2),
				Child = new TextBlock
				{
					Text = tagText,
					FontSize = 10,
					FontWeight = FontWeights.SemiBold,
					Foreground = new SolidColorBrush(tagColor)
				}
			};
			Grid.SetColumn(tagBorder, 1);
			topRow.Children.Add(tagBorder);

			content.Children.Add(topRow);
			content.Children.Add(new TextBlock
			{
				Text = Loc.T(preset.Description),
				FontSize = 12,
				Foreground = new SolidColorBrush(isSelected
					? (isDark ? Color.FromArgb(255, 203, 213, 225) : Color.FromArgb(255, 71, 85, 105))
					: (isDark ? Color.FromArgb(255, 148, 163, 184) : Color.FromArgb(255, 92, 98, 114))),
				TextWrapping = TextWrapping.Wrap,
				MaxLines = 2
			});

			cardBtn.Content = content;
			string capturedId = preset.Id;
			string capturedName = preset.Name;
			cardBtn.Click += (_, _) =>
			{
				_sfxActivePresetId = capturedId;
				ApplyAndSaveSoundEffect(capturedId, _sfxIntensity);
				if (_sfxActiveBadgeTb != null)
				{
					_sfxActiveBadgeTb.Text = $"{Loc.T("当前")}: {capturedName}";
				}
				RebuildSfxCards();
			};

			Grid.SetRow(cardBtn, i / cols);
			Grid.SetColumn(cardBtn, i % cols);
			_sfxCardsGrid.Children.Add(cardBtn);
		}
	}

	private void ApplyAndSaveSoundEffect(string presetId, double intensity)
	{
		var engine = ViewModel?.AudioEngine ?? ViewModel?.Engine;
		engine?.SetSoundEffect(presetId, intensity);

		var settingsSvc = ViewModel?.SettingsService ?? new SettingsService();
		var settings = settingsSvc.Load();
		settings.FurinaSoundEffectPreset = presetId;
		settings.FurinaSoundEffectIntensity = intensity;
		settingsSvc.Save(settings);
	}
}
