using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FurinaPlayer.Audio.Services;
using FurinaPlayer.Core.Services;
using FurinaPlayer.UI.Controls;
using FurinaPlayer.UI.ViewModels;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.UI;
using WinRT.Interop;

namespace FurinaPlayer.UI.Pages;

/// <summary>
/// 音频格式转换页面：支持 .ncm / .mgg / .kgm / .kwm 解密转码为 MP3/FLAC，
/// 自动检查并补齐音乐元数据、内嵌歌词与专辑封面，支持自定义保存路径与文件夹导出。
/// </summary>
public sealed partial class ConverterPage : Page
{
	public ConverterViewModel ViewModel { get; set; }

	private readonly Grid _rootGrid;
	private readonly Border _headerCard;
	private readonly Border _settingsCard;
	private readonly Border _progressCard;
	private readonly Border _listCard;
	private readonly ListView _queueListView;
	private readonly Border _emptyStatePanel;
	private readonly ProgressBar _overallProgressBar;
	private readonly TextBlock _overallStatusTb;
	private readonly TextBlock _overallPctTb;
	private readonly ComboBox _formatCombo;
	private readonly TextBox _outputDirBox;
	private readonly CheckBox _autoEnrichCheck;
	private readonly Button _startBtn;
	private readonly Button _stopBtn;
	private readonly Button _clearBtn;
	private readonly Button _openOutDirBtn;

	private static DataTemplate? _taskRowTemplate;
	private static Style? _taskItemContainerStyle;

	private static readonly SolidColorBrush s_rowBgDark = new(Color.FromArgb(40, 255, 255, 255));
	private static readonly SolidColorBrush s_rowBgLight = new(Color.FromArgb(105, 255, 255, 255));
	private static readonly SolidColorBrush s_rowBorderDark = new(Color.FromArgb(35, 255, 255, 255));
	private static readonly SolidColorBrush s_rowBorderLight = new(Color.FromArgb(40, 15, 23, 42));
	private static readonly SolidColorBrush s_whiteBrush = new(Colors.White);
	private static readonly SolidColorBrush s_darkTextBrush = new(Color.FromArgb(255, 15, 23, 42));
	private static readonly SolidColorBrush s_statusOkBrush = new(Color.FromArgb(255, 16, 185, 129));
	private static readonly SolidColorBrush s_statusErrBrush = new(Color.FromArgb(255, 239, 68, 68));
	private static readonly SolidColorBrush s_statusRunBrush = new(Color.FromArgb(255, 14, 165, 233));
	private static readonly SolidColorBrush s_accentNcm = new(Color.FromArgb(255, 225, 29, 72));
	private static readonly SolidColorBrush s_accentQmc = new(Color.FromArgb(255, 16, 185, 129));
	private static readonly SolidColorBrush s_accentKgm = new(Color.FromArgb(255, 37, 99, 235));
	private static readonly SolidColorBrush s_accentKwm = new(Color.FromArgb(255, 245, 158, 11));
	private static readonly SolidColorBrush s_accentDefault = new(Color.FromArgb(255, 99, 102, 241));
	private static readonly SolidColorBrush s_chipOkBg = new(Color.FromArgb(30, 16, 185, 129));
	private static readonly SolidColorBrush s_chipOkBorder = new(Color.FromArgb(90, 16, 185, 129));
	private static readonly SolidColorBrush s_chipWarnBg = new(Color.FromArgb(30, 245, 158, 11));
	private static readonly SolidColorBrush s_chipWarnBorder = new(Color.FromArgb(90, 245, 158, 11));

	private sealed class RowBindingHolder
	{
		public ConverterTaskItem? CurrentItem;
		public Action<ConverterTaskItem>? Handler;
		public Border ExtBadge = null!;
		public TextBlock ExtTb = null!;
		public TextBlock NameTb = null!;
		public TextBlock SizeTb = null!;
		public TextBlock TargetTb = null!;
		public TextBlock StatusTb = null!;
		public StackPanel ChipsPanel = null!;
		public Border[] Chips = null!;
		public TextBlock[] ChipTbs = null!;
		public ProgressBar ItemProgress = null!;
		public Button OpenBtn = null!;
		public Button RemoveBtn = null!;
	}

	private bool IsDark => ActualTheme == ElementTheme.Dark;

	public ConverterPage() : this(new ConverterViewModel()) { }

	public ConverterPage(ConverterViewModel vm)
	{
		ViewModel = vm;
		DataContext = vm;
		NavigationCacheMode = Microsoft.UI.Xaml.Navigation.NavigationCacheMode.Required;

		_rootGrid = new Grid
		{
			Padding = new Thickness(28, 22, 28, 24),
			RowSpacing = 16,
			AllowDrop = true
		};
		_rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Header
		_rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Settings
		_rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Overall Progress
		_rootGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Queue List

		_rootGrid.DragOver += OnPageDragOver;
		_rootGrid.Drop += OnPageDrop;

		// 1. Header Card
		_headerCard = CreateCardBorder(new Thickness(20, 16, 20, 16));
		var headerGrid = new Grid { ColumnSpacing = 16 };
		headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

		var iconContainer = new Border
		{
			Width = 48,
			Height = 48,
			CornerRadius = new CornerRadius(12),
			VerticalAlignment = VerticalAlignment.Center
		};
		iconContainer.Child = FluentIconFactory.Create(FluentIconKind.FormatConverter, 32);
		Grid.SetColumn(iconContainer, 0);
		headerGrid.Children.Add(iconContainer);

		var titleStack = new StackPanel { Spacing = 4, VerticalAlignment = VerticalAlignment.Center };
		titleStack.Children.Add(new TextBlock
		{
			Text = Loc.T("音频格式转换与标签补全"),
			FontSize = 20,
			FontWeight = FontWeights.SemiBold
		});
		titleStack.Children.Add(new TextBlock
		{
			Text = Loc.T("支持网易云 (.ncm)、QQ 音乐 (.mgg / .mflac)、酷狗 (.kgm / .vpr)、酷我 (.kwm) 解密转换为通用 MP3 / FLAC，并自动检查补齐元数据、内嵌歌词与专辑封面。"),
			FontSize = 12,
			Opacity = 0.72,
			TextWrapping = TextWrapping.Wrap
		});
		Grid.SetColumn(titleStack, 1);
		headerGrid.Children.Add(titleStack);

		var actionButtons = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 10,
			VerticalAlignment = VerticalAlignment.Center
		};
		var addFilesBtn = new Button { Content = CreateIconLabel(FluentIconKind.FileAdd, Loc.T("添加文件")), CornerRadius = new CornerRadius(8), Padding = new Thickness(12, 8, 12, 8) };
		addFilesBtn.Click += async (_, _) => await PickFilesAsync();

		var addFolderBtn = new Button { Content = CreateIconLabel(FluentIconKind.FolderScan, Loc.T("添加文件夹")), CornerRadius = new CornerRadius(8), Padding = new Thickness(12, 8, 12, 8) };
		addFolderBtn.Click += async (_, _) => await PickInputFolderAsync();

		_startBtn = new Button
		{
			Content = CreateIconLabel(FluentIconKind.Play, Loc.T("开始转换")),
			CornerRadius = new CornerRadius(8),
			Padding = new Thickness(14, 8, 14, 8),
			Background = new SolidColorBrush(Color.FromArgb(255, 14, 165, 233)),
			Foreground = new SolidColorBrush(Colors.White)
		};
		_startBtn.Click += async (_, _) => await StartConversionAsync();

		_stopBtn = new Button
		{
			Content = CreateIconLabel(FluentIconKind.Stop, Loc.T("停止转换")),
			CornerRadius = new CornerRadius(8),
			Padding = new Thickness(12, 8, 12, 8),
			Visibility = Visibility.Collapsed
		};
		_stopBtn.Click += (_, _) => ViewModel.CancelConversion();

		_clearBtn = new Button
		{
			Content = CreateIconLabel(FluentIconKind.ClearFilter, Loc.T("清空列表")),
			CornerRadius = new CornerRadius(8),
			Padding = new Thickness(12, 8, 12, 8)
		};
		_clearBtn.Click += (_, _) => ViewModel.ClearList();

		actionButtons.Children.Add(addFilesBtn);
		actionButtons.Children.Add(addFolderBtn);
		actionButtons.Children.Add(_startBtn);
		actionButtons.Children.Add(_stopBtn);
		actionButtons.Children.Add(_clearBtn);
		Grid.SetColumn(actionButtons, 2);
		headerGrid.Children.Add(actionButtons);

		_headerCard.Child = headerGrid;
		Grid.SetRow(_headerCard, 0);
		_rootGrid.Children.Add(_headerCard);

		// 2. Settings Card (Target Format + Output Directory + Auto-Enrich)
		_settingsCard = CreateCardBorder(new Thickness(20, 14, 20, 14));
		var settingsGrid = new Grid { RowSpacing = 12, ColumnSpacing = 16 };
		settingsGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		settingsGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		settingsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		settingsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		settingsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

		var fmtLabel = new TextBlock { Text = Loc.T("目标格式"), VerticalAlignment = VerticalAlignment.Center, FontWeight = FontWeights.Medium };
		Grid.SetRow(fmtLabel, 0);
		Grid.SetColumn(fmtLabel, 0);
		settingsGrid.Children.Add(fmtLabel);

		var fmtRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 18, VerticalAlignment = VerticalAlignment.Center };
		_formatCombo = new ComboBox { Width = 220, CornerRadius = new CornerRadius(8) };
		_formatCombo.Items.Add(Loc.T("自动匹配 (.mp3 / .flac)"));
		_formatCombo.Items.Add(Loc.T("MP3 (320 kbps)"));
		_formatCombo.Items.Add(Loc.T("FLAC (无损)"));
		_formatCombo.SelectedIndex = (int)ViewModel.TargetFormat;
		_formatCombo.SelectionChanged += (_, _) =>
		{
			if (_formatCombo.SelectedIndex >= 0)
				ViewModel.TargetFormat = (ConvertTargetFormat)_formatCombo.SelectedIndex;
		};
		fmtRow.Children.Add(_formatCombo);

		_autoEnrichCheck = new CheckBox
		{
			Content = Loc.T("自动检查并补齐音乐元数据、内嵌歌词与专辑封面"),
			IsChecked = ViewModel.AutoEnrichMetadata,
			VerticalAlignment = VerticalAlignment.Center
		};
		_autoEnrichCheck.Checked += (_, _) => ViewModel.AutoEnrichMetadata = true;
		_autoEnrichCheck.Unchecked += (_, _) => ViewModel.AutoEnrichMetadata = false;
		fmtRow.Children.Add(_autoEnrichCheck);

		Grid.SetRow(fmtRow, 0);
		Grid.SetColumn(fmtRow, 1);
		Grid.SetColumnSpan(fmtRow, 2);
		settingsGrid.Children.Add(fmtRow);

		var pathLabel = new TextBlock { Text = Loc.T("保存路径"), VerticalAlignment = VerticalAlignment.Center, FontWeight = FontWeights.Medium };
		Grid.SetRow(pathLabel, 1);
		Grid.SetColumn(pathLabel, 0);
		settingsGrid.Children.Add(pathLabel);

		_outputDirBox = new TextBox
		{
			PlaceholderText = Loc.T("与源文件同目录（可在右侧自定义路径）"),
			Text = ViewModel.OutputDirectory,
			CornerRadius = new CornerRadius(8),
			VerticalAlignment = VerticalAlignment.Center
		};
		_outputDirBox.TextChanged += (_, _) => ViewModel.OutputDirectory = _outputDirBox.Text?.Trim() ?? string.Empty;
		Grid.SetRow(_outputDirBox, 1);
		Grid.SetColumn(_outputDirBox, 1);
		settingsGrid.Children.Add(_outputDirBox);

		var pathBtns = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
		var browseOutBtn = new Button { Content = Loc.T("浏览文件夹..."), CornerRadius = new CornerRadius(8), Padding = new Thickness(12, 6, 12, 6) };
		browseOutBtn.Click += async (_, _) => await PickOutputFolderAsync();
		_openOutDirBtn = new Button { Content = Loc.T("打开输出目录"), CornerRadius = new CornerRadius(8), Padding = new Thickness(12, 6, 12, 6) };
		_openOutDirBtn.Click += (_, _) => OpenOutputDirectory();
		pathBtns.Children.Add(browseOutBtn);
		pathBtns.Children.Add(_openOutDirBtn);
		Grid.SetRow(pathBtns, 1);
		Grid.SetColumn(pathBtns, 2);
		settingsGrid.Children.Add(pathBtns);

		_settingsCard.Child = settingsGrid;
		Grid.SetRow(_settingsCard, 1);
		_rootGrid.Children.Add(_settingsCard);

		// 3. Overall Progress Card
		_progressCard = CreateCardBorder(new Thickness(20, 12, 20, 12));
		_progressCard.Visibility = Visibility.Collapsed;
		var progGrid = new Grid { RowSpacing = 6, ColumnSpacing = 12 };
		progGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		progGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		progGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		progGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
		progGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

		var progTitle = new TextBlock { Text = Loc.T("总进度"), FontWeight = FontWeights.SemiBold, FontSize = 13 };
		Grid.SetRow(progTitle, 0);
		Grid.SetColumn(progTitle, 0);
		progGrid.Children.Add(progTitle);

		_overallStatusTb = new TextBlock { FontSize = 13, Opacity = 0.8 };
		Grid.SetRow(_overallStatusTb, 0);
		Grid.SetColumn(_overallStatusTb, 1);
		progGrid.Children.Add(_overallStatusTb);

		_overallPctTb = new TextBlock { FontSize = 13, FontWeight = FontWeights.SemiBold };
		Grid.SetRow(_overallPctTb, 0);
		Grid.SetColumn(_overallPctTb, 2);
		progGrid.Children.Add(_overallPctTb);

		_overallProgressBar = new ProgressBar { Minimum = 0, Maximum = 100, Value = 0, Height = 6, CornerRadius = new CornerRadius(3) };
		Grid.SetRow(_overallProgressBar, 1);
		Grid.SetColumnSpan(_overallProgressBar, 3);
		progGrid.Children.Add(_overallProgressBar);

		_progressCard.Child = progGrid;
		Grid.SetRow(_progressCard, 2);
		_rootGrid.Children.Add(_progressCard);

		// 4. Task Queue List Card
		_listCard = CreateCardBorder(new Thickness(14));
		var listGrid = new Grid();

		_emptyStatePanel = new Border
		{
			Padding = new Thickness(24),
			CornerRadius = new CornerRadius(12),
			BorderThickness = new Thickness(1.5),
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		var emptyStack = new StackPanel { Spacing = 12, HorizontalAlignment = HorizontalAlignment.Center };
		emptyStack.Children.Add(FluentIconFactory.Create(FluentIconKind.FormatConverter, 48));
		emptyStack.Children.Add(new TextBlock
		{
			Text = Loc.T("拖放 .ncm / .mgg / .kgm / .kwm 文件或文件夹到此处，或点击上方按钮添加"),
			FontSize = 14,
			Opacity = 0.78,
			TextAlignment = TextAlignment.Center,
			TextWrapping = TextWrapping.Wrap,
			MaxWidth = 460
		});
		_emptyStatePanel.Child = emptyStack;
		listGrid.Children.Add(_emptyStatePanel);

		_queueListView = new ListView
		{
			SelectionMode = ListViewSelectionMode.None,
			IsItemClickEnabled = false,
			ItemTemplate = GetTaskRowTemplate(),
			ItemContainerStyle = GetTaskItemContainerStyle(),
			ItemsSource = ViewModel.Items,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			VerticalAlignment = VerticalAlignment.Stretch
		};
		_queueListView.ContainerContentChanging += OnQueueContainerContentChanging;
		listGrid.Children.Add(_queueListView);

		_listCard.Child = listGrid;
		Grid.SetRow(_listCard, 3);
		_rootGrid.Children.Add(_listCard);

		Content = BuildToolboxShell(_rootGrid);

		ViewModel.Items.CollectionChanged += OnItemsCollectionChanged;
		ViewModel.PropertyChanged += OnViewModelPropertyChanged;
		ActualThemeChanged += (_, _) => ApplyThemeBrushes();
		Loaded += (_, _) =>
		{
			ApplyThemeBrushes();
			SyncQueueSummaryState();
		};
	}

	private static DataTemplate GetTaskRowTemplate()
	{
		return _taskRowTemplate ??= (DataTemplate)XamlReader.Load(
			"""
			<DataTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation">
				<Border CornerRadius="10" Padding="14,12,14,12" BorderThickness="1" HorizontalAlignment="Stretch">
					<Grid ColumnSpacing="14" RowSpacing="6" HorizontalAlignment="Stretch">
						<Grid.ColumnDefinitions>
							<ColumnDefinition Width="Auto"/>
							<ColumnDefinition Width="*"/>
							<ColumnDefinition Width="Auto"/>
						</Grid.ColumnDefinitions>
						<Grid.RowDefinitions>
							<RowDefinition Height="Auto"/>
							<RowDefinition Height="Auto"/>
						</Grid.RowDefinitions>
						<Border Grid.RowSpan="2" Grid.Column="0" CornerRadius="6" Padding="8,4,8,4" VerticalAlignment="Center">
							<TextBlock FontSize="11" FontWeight="Bold" Foreground="White"/>
						</Border>
						<StackPanel Grid.Row="0" Grid.Column="1" Spacing="3">
							<StackPanel Orientation="Horizontal" Spacing="8">
								<TextBlock FontSize="14" FontWeight="SemiBold" TextTrimming="CharacterEllipsis"/>
								<TextBlock FontSize="12" Opacity="0.65" VerticalAlignment="Center"/>
								<TextBlock FontSize="11" FontWeight="SemiBold" Foreground="#0EA5E9" VerticalAlignment="Center"/>
							</StackPanel>
							<StackPanel Orientation="Horizontal" Spacing="8">
								<TextBlock FontSize="12" Opacity="0.8" TextTrimming="CharacterEllipsis"/>
								<StackPanel Orientation="Horizontal" Spacing="6" Visibility="Collapsed">
									<Border CornerRadius="5" Padding="6,2,6,2" BorderThickness="1"><TextBlock FontSize="11" FontWeight="Medium"/></Border>
									<Border CornerRadius="5" Padding="6,2,6,2" BorderThickness="1"><TextBlock FontSize="11" FontWeight="Medium"/></Border>
									<Border CornerRadius="5" Padding="6,2,6,2" BorderThickness="1"><TextBlock FontSize="11" FontWeight="Medium"/></Border>
								</StackPanel>
							</StackPanel>
						</StackPanel>
						<ProgressBar Grid.Row="1" Grid.Column="1" Minimum="0" Maximum="100" Height="4" CornerRadius="2"/>
						<StackPanel Grid.RowSpan="2" Grid.Column="2" Orientation="Horizontal" Spacing="6" VerticalAlignment="Center">
							<Button FontSize="12" Padding="10,5,10,5" CornerRadius="6" Visibility="Collapsed"/>
							<Button FontSize="12" Padding="10,5,10,5" CornerRadius="6"/>
						</StackPanel>
					</Grid>
				</Border>
			</DataTemplate>
			""");
	}

	private static Style GetTaskItemContainerStyle()
	{
		return _taskItemContainerStyle ??= (Style)XamlReader.Load(
			"""
			<Style xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" TargetType="ListViewItem">
				<Setter Property="HorizontalContentAlignment" Value="Stretch"/>
				<Setter Property="Padding" Value="0"/>
				<Setter Property="Margin" Value="0,0,0,8"/>
				<Setter Property="MinHeight" Value="0"/>
				<Setter Property="Background" Value="Transparent"/>
			</Style>
			""");
	}

	private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		DispatcherQueue?.TryEnqueue(() =>
		{
			if (e.PropertyName == nameof(ConverterViewModel.IsConverting) || e.PropertyName == nameof(ConverterViewModel.IsImporting))
			{
				bool busy = ViewModel.IsConverting || ViewModel.IsImporting;
				_startBtn.Visibility = ViewModel.IsConverting ? Visibility.Collapsed : Visibility.Visible;
				_startBtn.IsEnabled = !ViewModel.IsImporting;
				_stopBtn.Visibility = ViewModel.IsConverting ? Visibility.Visible : Visibility.Collapsed;
				_clearBtn.IsEnabled = !busy;
				_formatCombo.IsEnabled = !busy;
				if (ViewModel.IsImporting)
				{
					_progressCard.Visibility = Visibility.Visible;
					_overallStatusTb.Text = Loc.T("正在后台扫描并导入文件，请稍候...");
				}
				else
				{
					SyncQueueSummaryState();
				}
			}
			else if (e.PropertyName is nameof(ConverterViewModel.OverallProgress) or nameof(ConverterViewModel.OverallStatusText) or nameof(ConverterViewModel.TotalCount))
			{
				SyncQueueSummaryState();
			}
		});
	}

	private void OnItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
		DispatcherQueue?.TryEnqueue(SyncQueueSummaryState);
	}

	private void SyncQueueSummaryState()
	{
		bool hasItems = ViewModel.Items.Count > 0;
		_emptyStatePanel.Visibility = hasItems ? Visibility.Collapsed : Visibility.Visible;
		_queueListView.Visibility = hasItems ? Visibility.Visible : Visibility.Collapsed;
		_progressCard.Visibility = (hasItems || ViewModel.IsImporting) ? Visibility.Visible : Visibility.Collapsed;
		_overallProgressBar.Value = ViewModel.OverallProgress;
		if (!ViewModel.IsImporting)
		{
			_overallStatusTb.Text = ViewModel.OverallStatusText;
		}
		_overallPctTb.Text = $"{ViewModel.OverallProgress:0}%";
	}

	private void OnQueueContainerContentChanging(ListViewBase sender, ContainerContentChangingEventArgs args)
	{
		if (args.ItemContainer?.ContentTemplateRoot is not Border rowBorder || rowBorder.Child is not Grid grid)
			return;

		if (rowBorder.Tag is not RowBindingHolder holder)
		{
			var extBadge = (Border)grid.Children[0];
			var infoStack = (StackPanel)grid.Children[1];
			var titleRow = (StackPanel)infoStack.Children[0];
			var statusRow = (StackPanel)infoStack.Children[1];
			var chipsPanel = (StackPanel)statusRow.Children[1];
			var chip0 = (Border)chipsPanel.Children[0];
			var chip1 = (Border)chipsPanel.Children[1];
			var chip2 = (Border)chipsPanel.Children[2];
			var itemProgress = (ProgressBar)grid.Children[2];
			var actPanel = (StackPanel)grid.Children[3];
			var openBtn = (Button)actPanel.Children[0];
			var removeBtn = (Button)actPanel.Children[1];

			openBtn.Content = Loc.T("打开所在位置");
			removeBtn.Content = Loc.T("移除");

			holder = new RowBindingHolder
			{
				ExtBadge = extBadge,
				ExtTb = (TextBlock)extBadge.Child,
				NameTb = (TextBlock)titleRow.Children[0],
				SizeTb = (TextBlock)titleRow.Children[1],
				TargetTb = (TextBlock)titleRow.Children[2],
				StatusTb = (TextBlock)statusRow.Children[0],
				ChipsPanel = chipsPanel,
				Chips = new[] { chip0, chip1, chip2 },
				ChipTbs = new[] { (TextBlock)chip0.Child, (TextBlock)chip1.Child, (TextBlock)chip2.Child },
				ItemProgress = itemProgress,
				OpenBtn = openBtn,
				RemoveBtn = removeBtn
			};

			holder.Handler = changedItem =>
			{
				DispatcherQueue?.TryEnqueue(() =>
				{
					if (ReferenceEquals(holder.CurrentItem, changedItem))
					{
						SyncRowVisuals(holder, rowBorder, changedItem);
					}
				});
			};

			openBtn.Click += (_, _) =>
			{
				var cur = holder.CurrentItem;
				if (cur != null && !string.IsNullOrEmpty(cur.OutputPath) && File.Exists(cur.OutputPath))
				{
					Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{cur.OutputPath}\"") { UseShellExecute = true });
				}
			};
			removeBtn.Click += (_, _) =>
			{
				var cur = holder.CurrentItem;
				if (cur != null) ViewModel.RemoveItem(cur);
			};

			rowBorder.Tag = holder;
		}

		if (args.InRecycleQueue)
		{
			if (holder.CurrentItem != null && holder.Handler != null)
			{
				holder.CurrentItem.RowVisualChanged -= holder.Handler;
				holder.CurrentItem = null;
			}
			args.Handled = true;
			return;
		}

		if (args.Item is not ConverterTaskItem item)
			return;

		if (args.Phase == 0)
		{
			if (!ReferenceEquals(holder.CurrentItem, item))
			{
				if (holder.CurrentItem != null && holder.Handler != null)
				{
					holder.CurrentItem.RowVisualChanged -= holder.Handler;
				}
				holder.CurrentItem = item;
				if (holder.Handler != null)
				{
					item.RowVisualChanged += holder.Handler;
				}
			}
			SyncRowVisuals(holder, rowBorder, item);
			args.Handled = true;
		}
	}

	private void SyncRowVisuals(RowBindingHolder h, Border rowBorder, ConverterTaskItem item)
	{
		bool dark = IsDark;
		rowBorder.Background = dark ? s_rowBgDark : s_rowBgLight;
		rowBorder.BorderBrush = dark ? s_rowBorderDark : s_rowBorderLight;

		h.ExtBadge.Background = GetFormatAccentBrush(item.SourceExt);
		h.ExtTb.Text = item.SourceExt;
		h.NameTb.Text = item.FileName;
		h.SizeTb.Text = item.FileSizeText;
		h.TargetTb.Text = string.IsNullOrEmpty(item.TargetContainer) ? string.Empty : $"→ {item.TargetContainer}";
		h.ItemProgress.Value = item.Progress;
		h.StatusTb.Text = item.StatusText;
		h.StatusTb.Foreground = item.State switch
		{
			ConverterItemState.Succeeded => s_statusOkBrush,
			ConverterItemState.Failed => s_statusErrBrush,
			ConverterItemState.Running => s_statusRunBrush,
			_ => dark ? s_whiteBrush : s_darkTextBrush
		};
		h.OpenBtn.Visibility = !string.IsNullOrEmpty(item.OutputPath) ? Visibility.Visible : Visibility.Collapsed;

		if (item.State == ConverterItemState.Succeeded)
		{
			h.ChipsPanel.Visibility = Visibility.Visible;
			ApplyChipVisual(h.Chips[0], h.ChipTbs[0],
				item.MetadataCompleted ? Loc.T("元数据(已补齐)") : (item.HasMetadata ? Loc.T("元数据 ✓") : Loc.T("元数据缺失")),
				item.HasMetadata);
			ApplyChipVisual(h.Chips[1], h.ChipTbs[1],
				item.LyricsCompleted ? Loc.T("歌词(已补齐)") : (item.HasLyrics ? Loc.T("内嵌歌词 ✓") : Loc.T("无内嵌歌词")),
				item.HasLyrics);
			ApplyChipVisual(h.Chips[2], h.ChipTbs[2],
				item.CoverCompleted ? Loc.T("封面(已补齐)") : (item.HasCover ? Loc.T("封面 ✓") : Loc.T("无封面")),
				item.HasCover);
		}
		else
		{
			h.ChipsPanel.Visibility = Visibility.Collapsed;
		}
	}

	private static void ApplyChipVisual(Border border, TextBlock tb, string text, bool ok)
	{
		border.Background = ok ? s_chipOkBg : s_chipWarnBg;
		border.BorderBrush = ok ? s_chipOkBorder : s_chipWarnBorder;
		tb.Foreground = ok ? s_statusOkBrush : s_accentKwm;
		tb.Text = text;
	}

	private static SolidColorBrush GetFormatAccentBrush(string ext) => ext.ToUpperInvariant() switch
	{
		"NCM" => s_accentNcm,
		"MGG" or "MGG0" or "MGG1" or "MFLAC" or "QMCFLAC" => s_accentQmc,
		"KGM" or "KGMA" or "VPR" => s_accentKgm,
		"KWM" => s_accentKwm,
		_ => s_accentDefault
	};

	private static StackPanel CreateIconLabel(FluentIconKind kind, string label)
	{
		var sp = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
		sp.Children.Add(FluentIconFactory.Create(kind, 16));
		sp.Children.Add(new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center });
		return sp;
	}

	private Border CreateCardBorder(Thickness padding) => new()
	{
		CornerRadius = new CornerRadius(14),
		Padding = padding,
		BorderThickness = new Thickness(1)
	};

	public void ApplyThemeBrushes()
	{
		bool dark = LiquidGlassEngine.IsElementDarkTheme(this);
		var bg = new SolidColorBrush(dark ? Color.FromArgb(38, 255, 255, 255) : Color.FromArgb(165, 255, 255, 255));
		var border = new SolidColorBrush(dark ? Color.FromArgb(42, 255, 255, 255) : Color.FromArgb(42, 15, 23, 42));

		foreach (var card in new[] { _headerCard, _settingsCard, _progressCard, _listCard })
		{
			card.Background = bg;
			card.BorderBrush = border;
			LiquidGlassEngine.AttachInteractiveLiquidGlass(card, LiquidGlassVariant.Regular, dark);
		}
		_emptyStatePanel.BorderBrush = new SolidColorBrush(dark ? Color.FromArgb(55, 255, 255, 255) : Color.FromArgb(55, 15, 23, 42));
		foreach (var item in ViewModel.Items)
		{
			item.NotifyRowVisualChanged();
		}
		UpdateToolboxNavStyles();
	}

	private async Task PickFilesAsync()
	{
		try
		{
			var picker = new FileOpenPicker
			{
				SuggestedStartLocation = PickerLocationId.MusicLibrary
			};
			foreach (var ext in new[] { ".ncm", ".mgg", ".mgg0", ".mgg1", ".mflac", ".mflac0", ".qmcflac", ".qmc0", ".qmc3", ".kgm", ".kgma", ".vpr", ".kwm" })
			{
				picker.FileTypeFilter.Add(ext);
			}
			nint hwnd = WindowNative.GetWindowHandle(WindowManager.CurrentWindow);
			InitializeWithWindow.Initialize(picker, hwnd);
			var files = await picker.PickMultipleFilesAsync();
			if (files is { Count: > 0 })
			{
				await ViewModel.AddFilesAsync(files.Select(f => f.Path));
			}
		}
		catch { }
	}

	private async Task PickInputFolderAsync()
	{
		string? selectedFolder = null;
		try
		{
			var picker = new FolderPicker
			{
				SuggestedStartLocation = PickerLocationId.MusicLibrary,
				FileTypeFilter = { "*" }
			};
			nint hwnd = WindowNative.GetWindowHandle(WindowManager.CurrentWindow);
			InitializeWithWindow.Initialize(picker, hwnd);
			var folder = await picker.PickSingleFolderAsync();
			selectedFolder = folder?.Path;
		}
		catch
		{
			selectedFolder = await PromptFolderPathFallbackAsync();
		}

		if (!string.IsNullOrWhiteSpace(selectedFolder))
		{
			await ViewModel.AddFolderAsync(selectedFolder);
		}
	}

	private async Task<string?> PromptFolderPathFallbackAsync()
	{
		try
		{
			if (XamlRoot == null) return null;
			var pathBox = new TextBox
			{
				PlaceholderText = @"D:\Music\Downloads",
				MinWidth = 420
			};
			var dlg = new ContentDialog
			{
				Title = Loc.T("输入待转换文件夹路径"),
				Content = pathBox,
				PrimaryButtonText = Loc.T("导入文件夹"),
				CloseButtonText = Loc.T("取消"),
				DefaultButton = ContentDialogButton.Primary,
				XamlRoot = XamlRoot
			};
			var result = await dlg.ShowAsync();
			if (result == ContentDialogResult.Primary)
			{
				string path = pathBox.Text?.Trim() ?? string.Empty;
				return Directory.Exists(path) ? path : null;
			}
		}
		catch { }
		return null;
	}

	private async Task PickOutputFolderAsync()
	{
		try
		{
			var picker = new FolderPicker
			{
				SuggestedStartLocation = PickerLocationId.MusicLibrary,
				FileTypeFilter = { "*" }
			};
			nint hwnd = WindowNative.GetWindowHandle(WindowManager.CurrentWindow);
			InitializeWithWindow.Initialize(picker, hwnd);
			var folder = await picker.PickSingleFolderAsync();
			if (folder != null)
			{
				_outputDirBox.Text = folder.Path;
				ViewModel.OutputDirectory = folder.Path;
			}
		}
		catch { }
	}

	private void OpenOutputDirectory()
	{
		string dir = ViewModel.OutputDirectory;
		if (string.IsNullOrWhiteSpace(dir))
		{
			var firstWithOut = ViewModel.Items.FirstOrDefault(i => !string.IsNullOrEmpty(i.OutputPath));
			if (firstWithOut != null) dir = Path.GetDirectoryName(firstWithOut.OutputPath) ?? string.Empty;
			else if (ViewModel.Items.Count > 0) dir = Path.GetDirectoryName(ViewModel.Items[0].InputPath) ?? string.Empty;
		}
		if (!string.IsNullOrWhiteSpace(dir) && Directory.Exists(dir))
		{
			Process.Start(new ProcessStartInfo("explorer.exe", $"\"{dir}\"") { UseShellExecute = true });
		}
	}

	private async Task StartConversionAsync()
	{
		await ViewModel.StartConversionAsync(action =>
		{
			if (DispatcherQueue != null)
				DispatcherQueue.TryEnqueue(() => action());
			else
				action();
		});
	}

	private void OnPageDragOver(object sender, DragEventArgs e)
	{
		if (e.DataView.Contains(StandardDataFormats.StorageItems))
		{
			e.AcceptedOperation = DataPackageOperation.Copy;
		}
	}

	private async void OnPageDrop(object sender, DragEventArgs e)
	{
		if (!e.DataView.Contains(StandardDataFormats.StorageItems)) return;
		var items = await e.DataView.GetStorageItemsAsync();
		var files = new List<string>();
		var folders = new List<string>();
		foreach (var it in items)
		{
			if (it is StorageFile sf) files.Add(sf.Path);
			else if (it is StorageFolder sd) folders.Add(sd.Path);
		}
		if (files.Count > 0) await ViewModel.AddFilesAsync(files);
		foreach (var dir in folders) await ViewModel.AddFolderAsync(dir);
	}
}
