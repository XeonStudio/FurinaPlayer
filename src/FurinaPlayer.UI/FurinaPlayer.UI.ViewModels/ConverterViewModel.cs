using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using FurinaPlayer.Audio.Services;
using FurinaPlayer.Core.Services;

namespace FurinaPlayer.UI.ViewModels;

public sealed class BatchObservableCollection<T> : ObservableCollection<T>
{
	private bool _suppressNotification;

	protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
		if (!_suppressNotification)
			base.OnCollectionChanged(e);
	}

	public void AddRange(IEnumerable<T> items)
	{
		if (items == null) return;
		var list = items as IReadOnlyList<T> ?? items.ToList();
		if (list.Count == 0) return;

		_suppressNotification = true;
		try
		{
			foreach (var item in list)
			{
				Add(item);
			}
		}
		finally
		{
			_suppressNotification = false;
		}
		OnPropertyChanged(new PropertyChangedEventArgs("Count"));
		OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
		OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
	}
}

public enum ConverterItemState
{
	Pending,
	Running,
	Succeeded,
	Failed,
	Cancelled
}

public sealed class ConverterTaskItem : ObservableObject
{
	public required string InputPath { get; init; }
	public string FileName => Path.GetFileName(InputPath);
	public string SourceExt => Path.GetExtension(InputPath).TrimStart('.').ToUpperInvariant();
	public string FileSizeText { get; init; } = string.Empty;

	private ConverterItemState _state = ConverterItemState.Pending;
	public ConverterItemState State
	{
		get => _state;
		set => SetProperty(ref _state, value);
	}

	private int _progress;
	public int Progress
	{
		get => _progress;
		set => SetProperty(ref _progress, value);
	}

	private string _statusText = Loc.T("等待转换");
	public string StatusText
	{
		get => _statusText;
		set => SetProperty(ref _statusText, value);
	}

	private string? _outputPath;
	public string? OutputPath
	{
		get => _outputPath;
		set => SetProperty(ref _outputPath, value);
	}

	private string _targetContainer = string.Empty;
	public string TargetContainer
	{
		get => _targetContainer;
		set => SetProperty(ref _targetContainer, value);
	}

	private string _resolvedTitle = string.Empty;
	public string ResolvedTitle
	{
		get => _resolvedTitle;
		set => SetProperty(ref _resolvedTitle, value);
	}

	private string _resolvedArtist = string.Empty;
	public string ResolvedArtist
	{
		get => _resolvedArtist;
		set => SetProperty(ref _resolvedArtist, value);
	}

	private bool _hasMetadata;
	public bool HasMetadata
	{
		get => _hasMetadata;
		set => SetProperty(ref _hasMetadata, value);
	}

	private bool _metadataCompleted;
	public bool MetadataCompleted
	{
		get => _metadataCompleted;
		set => SetProperty(ref _metadataCompleted, value);
	}

	private bool _hasLyrics;
	public bool HasLyrics
	{
		get => _hasLyrics;
		set => SetProperty(ref _hasLyrics, value);
	}

	private bool _lyricsCompleted;
	public bool LyricsCompleted
	{
		get => _lyricsCompleted;
		set => SetProperty(ref _lyricsCompleted, value);
	}

	private bool _hasCover;
	public bool HasCover
	{
		get => _hasCover;
		set => SetProperty(ref _hasCover, value);
	}

	private bool _coverCompleted;
	public bool CoverCompleted
	{
		get => _coverCompleted;
		set => SetProperty(ref _coverCompleted, value);
	}

	public event Action<ConverterTaskItem>? RowVisualChanged;

	public void NotifyRowVisualChanged() => RowVisualChanged?.Invoke(this);

	public void SetRunning(int progress, string status)
	{
		_state = ConverterItemState.Running;
		_progress = progress;
		_statusText = status;
		RowVisualChanged?.Invoke(this);
	}

	public void UpdateProgress(int progress, string status)
	{
		if (_progress == progress && string.Equals(_statusText, status, StringComparison.Ordinal))
			return;
		_progress = progress;
		_statusText = status;
		RowVisualChanged?.Invoke(this);
	}

	public void ResetPending(string status)
	{
		_state = ConverterItemState.Pending;
		_progress = 0;
		_statusText = status;
		_outputPath = null;
		_targetContainer = string.Empty;
		RowVisualChanged?.Invoke(this);
	}

	public void ApplyResult(ConvertResult result, bool cancelled)
	{
		if (result.Success)
		{
			_state = ConverterItemState.Succeeded;
			_progress = 100;
			_statusText = Loc.T("转换完成");
			_outputPath = result.OutputPath;
			_targetContainer = result.TargetContainer.ToUpperInvariant();
			_resolvedTitle = result.Title;
			_resolvedArtist = result.Artist;
			_hasMetadata = result.HasMetadata;
			_metadataCompleted = result.MetadataCompleted;
			_hasLyrics = result.HasLyrics;
			_lyricsCompleted = result.LyricsCompleted;
			_hasCover = result.HasCover;
			_coverCompleted = result.CoverCompleted;
		}
		else if (cancelled)
		{
			_state = ConverterItemState.Cancelled;
			_statusText = Loc.T("任务已取消");
		}
		else
		{
			_state = ConverterItemState.Failed;
			_progress = 0;
			_statusText = result.ErrorMessage ?? "Error";
		}
		RowVisualChanged?.Invoke(this);
	}
}

public sealed class ConverterViewModel : ObservableObject
{
	private readonly FormatConverterService _converter;
	private CancellationTokenSource? _cts;

	public BatchObservableCollection<ConverterTaskItem> Items { get; } = new();

	private ConvertTargetFormat _targetFormat = ConvertTargetFormat.AutoMp3OrFlac;
	public ConvertTargetFormat TargetFormat
	{
		get => _targetFormat;
		set => SetProperty(ref _targetFormat, value);
	}

	private string _outputDirectory = string.Empty;
	public string OutputDirectory
	{
		get => _outputDirectory;
		set => SetProperty(ref _outputDirectory, value);
	}

	private bool _autoEnrichMetadata = true;
	public bool AutoEnrichMetadata
	{
		get => _autoEnrichMetadata;
		set => SetProperty(ref _autoEnrichMetadata, value);
	}

	private bool _isConverting;
	public bool IsConverting
	{
		get => _isConverting;
		set => SetProperty(ref _isConverting, value);
	}

	private bool _isImporting;
	public bool IsImporting
	{
		get => _isImporting;
		set => SetProperty(ref _isImporting, value);
	}

	private int _completedCount;
	public int CompletedCount
	{
		get => _completedCount;
		set => SetProperty(ref _completedCount, value);
	}

	private int _totalCount;
	public int TotalCount
	{
		get => _totalCount;
		set => SetProperty(ref _totalCount, value);
	}

	private double _overallProgress;
	public double OverallProgress
	{
		get => _overallProgress;
		set => SetProperty(ref _overallProgress, value);
	}

	private string _overallStatusText = string.Empty;
	public string OverallStatusText
	{
		get => _overallStatusText;
		set => SetProperty(ref _overallStatusText, value);
	}

	public ConverterViewModel(FormatConverterService? converter = null)
	{
		_converter = converter ?? new FormatConverterService();
	}

	public int AddFiles(IEnumerable<string> filePaths)
	{
		var existing = new HashSet<string>(Items.Select(i => i.InputPath), StringComparer.OrdinalIgnoreCase);
		var batch = BuildTaskItems(filePaths, existing, CancellationToken.None);
		if (batch.Count > 0)
		{
			Items.AddRange(batch);
			UpdateCounters();
		}
		return batch.Count;
	}

	public int AddFolder(string folderPath)
	{
		if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath)) return 0;
		try
		{
			var files = Directory.EnumerateFiles(folderPath, "*.*", SearchOption.AllDirectories)
				.Where(AudioDecoders.IsSupportedExtension);
			return AddFiles(files);
		}
		catch
		{
			return 0;
		}
	}

	public async Task<int> AddFilesAsync(IEnumerable<string> filePaths, CancellationToken ct = default)
	{
		var pathSnapshot = filePaths as IReadOnlyList<string> ?? filePaths.ToList();
		if (pathSnapshot.Count == 0) return 0;

		var existing = new HashSet<string>(Items.Select(i => i.InputPath), StringComparer.OrdinalIgnoreCase);
		IsImporting = true;
		try
		{
			var batch = await Task.Run(() => BuildTaskItems(pathSnapshot, existing, ct), ct);
			if (batch.Count > 0)
			{
				Items.AddRange(batch);
				UpdateCounters();
			}
			return batch.Count;
		}
		finally
		{
			IsImporting = false;
		}
	}

	public async Task<int> AddFolderAsync(string folderPath, CancellationToken ct = default)
	{
		if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath)) return 0;

		var existing = new HashSet<string>(Items.Select(i => i.InputPath), StringComparer.OrdinalIgnoreCase);
		IsImporting = true;
		try
		{
			var batch = await Task.Run(() =>
			{
				try
				{
					var files = Directory.EnumerateFiles(folderPath, "*.*", SearchOption.AllDirectories)
						.Where(AudioDecoders.IsSupportedExtension);
					return BuildTaskItems(files, existing, ct);
				}
				catch
				{
					return new List<ConverterTaskItem>();
				}
			}, ct);

			if (batch.Count > 0)
			{
				Items.AddRange(batch);
				UpdateCounters();
			}
			return batch.Count;
		}
		finally
		{
			IsImporting = false;
		}
	}

	private static List<ConverterTaskItem> BuildTaskItems(IEnumerable<string> filePaths, HashSet<string> existing, CancellationToken ct)
	{
		var batch = new List<ConverterTaskItem>();
		string waitingText = Loc.T("等待转换");
		foreach (string path in filePaths)
		{
			if (ct.IsCancellationRequested) break;
			if (string.IsNullOrWhiteSpace(path)) continue;
			if (!AudioDecoders.IsSupportedExtension(path)) continue;
			if (!existing.Add(path)) continue;

			long bytes = 0;
			try
			{
				var fi = new FileInfo(path);
				if (!fi.Exists) continue;
				bytes = fi.Length;
			}
			catch
			{
				continue;
			}

			batch.Add(new ConverterTaskItem
			{
				InputPath = path,
				FileSizeText = FormatSize(bytes),
				StatusText = waitingText
			});
		}
		return batch;
	}

	public void RemoveItem(ConverterTaskItem item)
	{
		if (IsConverting && item.State == ConverterItemState.Running) return;
		Items.Remove(item);
		UpdateCounters();
	}

	public void ClearList()
	{
		if (IsConverting) return;
		Items.Clear();
		UpdateCounters();
	}

	public void CancelConversion()
	{
		_cts?.Cancel();
	}

	public async Task StartConversionAsync(Action<Action> dispatchToUi)
	{
		if (IsConverting || Items.Count == 0) return;

		_cts?.Dispose();
		_cts = new CancellationTokenSource();
		var ct = _cts.Token;

		IsConverting = true;
		var pending = Items.Where(i => i.State != ConverterItemState.Succeeded).ToList();
		if (pending.Count == 0)
		{
			string waitingText = Loc.T("等待转换");
			foreach (var item in Items)
			{
				item.ResetPending(waitingText);
			}
			pending = Items.ToList();
		}

		int totalPending = pending.Count;
		TotalCount = totalPending;
		CompletedCount = 0;
		OverallProgress = 0;
		OverallStatusText = Loc.F("已完成 {0} / {1} 首", 0, totalPending);

		string outDirSnapshot = string.IsNullOrWhiteSpace(OutputDirectory) ? string.Empty : OutputDirectory;
		ConvertTargetFormat targetFmt = TargetFormat;
		bool autoEnrich = AutoEnrichMetadata;
		int completed = 0;
		long lastOverallUiTick = 0;

		try
		{
			int maxWorkers = Math.Clamp(Environment.ProcessorCount / 2, 2, 4);
			using var sem = new SemaphoreSlim(maxWorkers, maxWorkers);
			var tasks = new List<Task>(totalPending);

			await Task.Run(async () =>
			{
				foreach (var item in pending)
				{
					if (ct.IsCancellationRequested) break;
					await sem.WaitAsync(ct).ConfigureAwait(false);
					tasks.Add(Task.Run(async () =>
					{
						try
						{
							if (ct.IsCancellationRequested) return;

							dispatchToUi(() => item.SetRunning(5, Loc.T("正在解密私有音频容器...")));

							int lastReportedPct = 5;
							string lastReportedStage = string.Empty;
							var progress = new SyncProgress<ConvertProgressInfo>(info =>
							{
								if (info.Percent == lastReportedPct && string.Equals(info.Stage, lastReportedStage, StringComparison.Ordinal))
									return;
								lastReportedPct = info.Percent;
								lastReportedStage = info.Stage;
								dispatchToUi(() => item.UpdateProgress(info.Percent, info.Stage));
							});

							var result = await _converter.ConvertFileAsync(new ConvertRequest
							{
								InputPath = item.InputPath,
								OutputDirectory = string.IsNullOrWhiteSpace(outDirSnapshot) ? null : outDirSnapshot,
								TargetFormat = targetFmt,
								AutoEnrichMetadata = autoEnrich,
								EnableOnlineEnrich = autoEnrich
							}, progress, ct).ConfigureAwait(false);

							int doneNow = Interlocked.Increment(ref completed);
							long nowTick = Environment.TickCount64;
							long prevTick = Volatile.Read(ref lastOverallUiTick);
							bool shouldUpdateOverall = doneNow >= totalPending || (nowTick - prevTick >= 60 && Interlocked.CompareExchange(ref lastOverallUiTick, nowTick, prevTick) == prevTick);

							dispatchToUi(() =>
							{
								item.ApplyResult(result, ct.IsCancellationRequested);
								if (shouldUpdateOverall)
								{
									CompletedCount = doneNow;
									OverallProgress = (double)doneNow / Math.Max(1, totalPending) * 100.0;
									OverallStatusText = Loc.F("已完成 {0} / {1} 首", doneNow, totalPending);
								}
							});
						}
						catch (OperationCanceledException)
						{
							dispatchToUi(() => item.ApplyResult(new ConvertResult { Success = false }, cancelled: true));
						}
						finally
						{
							sem.Release();
						}
					}, CancellationToken.None));
				}

				await Task.WhenAll(tasks).ConfigureAwait(false);
			}, CancellationToken.None).ConfigureAwait(false);
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			int finalCompleted = Volatile.Read(ref completed);
			dispatchToUi(() =>
			{
				CompletedCount = finalCompleted;
				OverallProgress = (double)finalCompleted / Math.Max(1, totalPending) * 100.0;
				OverallStatusText = Loc.F("已完成 {0} / {1} 首", finalCompleted, totalPending);
				IsConverting = false;
			});
		}
	}

	private sealed class SyncProgress<T>(Action<T> handler) : IProgress<T>
	{
		public void Report(T value) => handler(value);
	}

	private void UpdateCounters()
	{
		TotalCount = Items.Count;
		CompletedCount = Items.Count(i => i.State == ConverterItemState.Succeeded);
		OverallProgress = TotalCount > 0 ? (double)CompletedCount / TotalCount * 100.0 : 0;
		OverallStatusText = TotalCount > 0 ? Loc.F("已完成 {0} / {1} 首", CompletedCount, TotalCount) : string.Empty;
	}

	private static string FormatSize(long bytes)
	{
		if (bytes <= 0) return "0 KB";
		double mb = bytes / (1024.0 * 1024.0);
		return mb >= 1.0 ? $"{mb:0.00} MB" : $"{Math.Max(1, bytes / 1024)} KB";
	}
}
