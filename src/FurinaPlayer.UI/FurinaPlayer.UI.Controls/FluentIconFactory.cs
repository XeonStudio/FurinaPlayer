using System;
using System.Collections.Generic;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.UI;
using FurinaPlayer.Core.Services;

namespace FurinaPlayer.UI.Controls;

public enum FluentIconKind
{
    AppLogo,
    Home,
    NowPlaying,
    AudioEditor,
    DspEffects,
    Settings,
    Play,
    Pause,
    Previous,
    Next,
    Stop,
    ModeSequential,
    ModeLoopOne,
    ModeLoopAll,
    ModeShuffle,
    Volume,
    RecentList,
    Eq,
    FolderScan,
    FileAdd,
    AlbumGrid,
    Search,
    ClearFilter,
    Delete,
    LyricsImport,
    MusicHero,
    ModeAudition,
    ModePowerPoint,
    ModeClassic,
    Rack,
    Spatial,
    Dynamics,
    HiRes,
    VstPlugin,
    FreeCanvas,
    RefreshReset,
    Save,
    Wallpaper,
    Font,
    DeviceAudio,
    DiagnosticLog,
    WindowMin,
    WindowMax,
    WindowRestore,
    WindowClose,
    ChevronUp,
    ChevronDown,
    EditResize,
    FormatConverter
}

/// <summary>
/// Microsoft Fluent UI Colorful Multi-Layer Vector Icon Factory.
/// Renders layered geometric gradient tiles & depth plates matching the Fluent Design colorful iconography.
/// </summary>
public static class FluentIconFactory
{
    public static LinearGradientBrush Grad(byte r1, byte g1, byte b1, byte r2, byte g2, byte b2, double angle = 45)
    {
        var brush = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0),
            EndPoint = angle == 90 ? new Point(0, 1) : (angle == 0 ? new Point(1, 0) : new Point(1, 1))
        };
        brush.GradientStops.Add(new GradientStop { Color = Color.FromArgb(255, r1, g1, b1), Offset = 0.0 });
        brush.GradientStops.Add(new GradientStop { Color = Color.FromArgb(255, r2, g2, b2), Offset = 1.0 });
        return brush;
    }

    public static SolidColorBrush Solid(byte r, byte g, byte b, byte a = 255)
        => new SolidColorBrush(Color.FromArgb(a, r, g, b));

    public static FrameworkElement Create(FluentIconKind kind, double size = 20)
    {
        double s = Math.Max(14, size);
        var root = new Grid
        {
            Width = s,
            Height = s,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };

        switch (kind)
        {
            case FluentIconKind.AppLogo:
                BuildAppLogo(root, s);
                break;
            case FluentIconKind.Home:
                BuildHome(root, s);
                break;
            case FluentIconKind.NowPlaying:
                BuildNowPlaying(root, s);
                break;
            case FluentIconKind.AudioEditor:
                BuildAudioEditor(root, s);
                break;
            case FluentIconKind.DspEffects:
                BuildDspEffects(root, s);
                break;
            case FluentIconKind.Settings:
                BuildSettings(root, s);
                break;
            case FluentIconKind.Play:
                BuildPlay(root, s);
                break;
            case FluentIconKind.Pause:
                BuildPause(root, s);
                break;
            case FluentIconKind.Previous:
                BuildSkip(root, s, isNext: false);
                break;
            case FluentIconKind.Next:
                BuildSkip(root, s, isNext: true);
                break;
            case FluentIconKind.Stop:
                BuildStop(root, s);
                break;
            case FluentIconKind.ModeSequential:
                BuildPlayMode(root, s, "SEQ", Grad(14, 165, 233, 37, 99, 235), Grad(56, 189, 248, 59, 130, 246));
                break;
            case FluentIconKind.ModeLoopOne:
                BuildPlayMode(root, s, "1", Grad(16, 185, 129, 5, 150, 105), Grad(52, 211, 153, 16, 185, 129));
                break;
            case FluentIconKind.ModeLoopAll:
                BuildPlayMode(root, s, "ALL", Grad(99, 102, 241, 67, 56, 202), Grad(129, 140, 248, 99, 102, 241));
                break;
            case FluentIconKind.ModeShuffle:
                BuildPlayMode(root, s, "SHF", Grad(245, 158, 11, 217, 119, 6), Grad(251, 191, 36, 245, 158, 11));
                break;
            case FluentIconKind.Volume:
                BuildVolume(root, s);
                break;
            case FluentIconKind.RecentList:
                BuildRecentList(root, s);
                break;
            case FluentIconKind.Eq:
                BuildEq(root, s);
                break;
            case FluentIconKind.FolderScan:
                BuildFolderScan(root, s);
                break;
            case FluentIconKind.FileAdd:
                BuildFileAdd(root, s);
                break;
            case FluentIconKind.AlbumGrid:
                BuildAlbumGrid(root, s);
                break;
            case FluentIconKind.Search:
                BuildSearch(root, s);
                break;
            case FluentIconKind.ClearFilter:
                BuildClearFilter(root, s);
                break;
            case FluentIconKind.Delete:
                BuildDelete(root, s);
                break;
            case FluentIconKind.LyricsImport:
                BuildLyricsImport(root, s);
                break;
            case FluentIconKind.MusicHero:
                BuildMusicHero(root, s);
                break;
            case FluentIconKind.ModeAudition:
                BuildModeBadge(root, s, "Au", Grad(6, 78, 59, 15, 118, 110), Grad(16, 185, 129, 20, 184, 166));
                break;
            case FluentIconKind.ModePowerPoint:
                BuildModeBadge(root, s, "P", Grad(154, 52, 18, 185, 28, 28), Grad(249, 115, 22, 220, 38, 38));
                break;
            case FluentIconKind.ModeClassic:
                BuildModeBadge(root, s, "♪", Grad(30, 58, 138, 67, 56, 202), Grad(56, 189, 248, 99, 102, 241));
                break;
            case FluentIconKind.Rack:
                BuildRack(root, s);
                break;
            case FluentIconKind.Spatial:
                BuildSpatial(root, s);
                break;
            case FluentIconKind.Dynamics:
                BuildDynamics(root, s);
                break;
            case FluentIconKind.HiRes:
                BuildHiRes(root, s);
                break;
            case FluentIconKind.VstPlugin:
                BuildVstPlugin(root, s);
                break;
            case FluentIconKind.FreeCanvas:
                BuildFreeCanvas(root, s);
                break;
            case FluentIconKind.RefreshReset:
                BuildRefreshReset(root, s);
                break;
            case FluentIconKind.FormatConverter:
                BuildFormatConverter(root, s);
                break;
            case FluentIconKind.Save:
                BuildSave(root, s);
                break;
            case FluentIconKind.Wallpaper:
                BuildWallpaper(root, s);
                break;
            case FluentIconKind.Font:
                BuildFont(root, s);
                break;
            case FluentIconKind.DeviceAudio:
                BuildDeviceAudio(root, s);
                break;
            case FluentIconKind.DiagnosticLog:
                BuildDiagnosticLog(root, s);
                break;
            case FluentIconKind.WindowMin:
                BuildWindowMin(root, s);
                break;
            case FluentIconKind.WindowMax:
                BuildWindowMax(root, s);
                break;
            case FluentIconKind.WindowRestore:
                BuildWindowRestore(root, s);
                break;
            case FluentIconKind.WindowClose:
                BuildWindowClose(root, s);
                break;
            case FluentIconKind.ChevronUp:
                BuildChevron(root, s, up: true);
                break;
            case FluentIconKind.ChevronDown:
                BuildChevron(root, s, up: false);
                break;
            case FluentIconKind.EditResize:
                BuildEditResize(root, s);
                break;
        }

        return root;
    }

    private static void BuildAppLogo(Grid root, double s)
    {
        string logoPath = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "AppLogo.png");
        if (System.IO.File.Exists(logoPath))
        {
            var img = new Image
            {
                Width = s,
                Height = s,
                Stretch = Stretch.Uniform,
                Source = new BitmapImage
                {
                    DecodePixelType = DecodePixelType.Logical,
                    DecodePixelWidth = Math.Max(32, (int)Math.Ceiling(s * 2)),
                    UriSource = new Uri(logoPath)
                }
            };
            root.Children.Add(img);
            return;
        }

        root.Children.Add(new Border
        {
            Width = s * 0.78,
            Height = s * 0.78,
            CornerRadius = new CornerRadius(s * 0.22),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom,
            Background = Grad(124, 58, 237, 67, 56, 202)
        });
        root.Children.Add(new Border
        {
            Width = s * 0.82,
            Height = s * 0.82,
            CornerRadius = new CornerRadius(s * 0.24),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Background = Grad(56, 189, 248, 37, 99, 235),
            BorderBrush = Solid(255, 255, 255, 90),
            BorderThickness = new Thickness(1)
        });
        var tri = new Polygon
        {
            Fill = Solid(255, 255, 255),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, s * 0.06, s * 0.06),
            Points = new PointCollection
            {
                new Point(s * 0.28, s * 0.22),
                new Point(s * 0.28, s * 0.58),
                new Point(s * 0.58, s * 0.40)
            }
        };
        root.Children.Add(tri);
    }

    private static void BuildHome(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.76,
            Height = s * 0.62,
            CornerRadius = new CornerRadius(s * 0.16),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Bottom,
            Background = Grad(37, 99, 235, 29, 78, 216)
        });
        var roof = new Polygon
        {
            Fill = Grad(103, 232, 249, 14, 165, 233),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Top,
            Points = new PointCollection
            {
                new Point(s * 0.50, s * 0.08),
                new Point(s * 0.94, s * 0.48),
                new Point(s * 0.06, s * 0.48)
            }
        };
        root.Children.Add(roof);
        root.Children.Add(new Border
        {
            Width = s * 0.26,
            Height = s * 0.34,
            CornerRadius = new CornerRadius(s * 0.08, s * 0.08, s * 0.04, s * 0.04),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, 0, s * 0.04),
            Background = Grad(224, 242, 254, 125, 211, 252)
        });
    }

    private static void BuildNowPlaying(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.84,
            Height = s * 0.72,
            CornerRadius = new CornerRadius(s * 0.16),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom,
            Background = Grad(139, 92, 246, 79, 70, 229)
        });
        var mainPlate = new Border
        {
            Width = s * 0.86,
            Height = s * 0.76,
            CornerRadius = new CornerRadius(s * 0.18),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Background = Grad(56, 189, 248, 2, 132, 199)
        };
        root.Children.Add(mainPlate);
        root.Children.Add(new Border
        {
            Width = s * 0.86,
            Height = s * 0.22,
            CornerRadius = new CornerRadius(s * 0.18, s * 0.18, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Background = Grad(125, 211, 252, 56, 189, 248)
        });
        root.Children.Add(new Polygon
        {
            Fill = Solid(255, 255, 255),
            Points = new PointCollection
            {
                new Point(s * 0.33, s * 0.34),
                new Point(s * 0.33, s * 0.64),
                new Point(s * 0.60, s * 0.49)
            }
        });
    }

    private static void BuildAudioEditor(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.88,
            Height = s * 0.82,
            CornerRadius = new CornerRadius(s * 0.20),
            Background = Grad(13, 148, 136, 15, 118, 110)
        });
        root.Children.Add(new Border
        {
            Width = s * 0.82,
            Height = s * 0.76,
            CornerRadius = new CornerRadius(s * 0.18),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Background = Grad(45, 212, 191, 16, 185, 129)
        });
        var bars = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = s * 0.07,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        double[] heights = { 0.26, 0.48, 0.34, 0.54, 0.30 };
        foreach (var h in heights)
        {
            bars.Children.Add(new Border
            {
                Width = Math.Max(2, s * 0.085),
                Height = s * h,
                CornerRadius = new CornerRadius(s * 0.04),
                VerticalAlignment = VerticalAlignment.Center,
                Background = Solid(255, 255, 255)
            });
        }
        root.Children.Add(bars);
    }

    private static void BuildDspEffects(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.80,
            Height = s * 0.80,
            CornerRadius = new CornerRadius(s * 0.20),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom,
            Background = Grad(192, 38, 211, 126, 34, 206)
        });
        root.Children.Add(new Border
        {
            Width = s * 0.80,
            Height = s * 0.80,
            CornerRadius = new CornerRadius(s * 0.20),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Background = Grad(168, 85, 247, 99, 102, 241)
        });
        var canvas = new Canvas { Width = s * 0.80, Height = s * 0.80, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
        double[] xs = { 0.22, 0.40, 0.58 };
        double[] ys = { 0.46, 0.24, 0.50 };
        for (int i = 0; i < 3; i++)
        {
            var line = new Border
            {
                Width = Math.Max(1.8, s * 0.06),
                Height = s * 0.50,
                CornerRadius = new CornerRadius(2),
                Background = Solid(255, 255, 255, 190)
            };
            Canvas.SetLeft(line, s * xs[i] - s * 0.03);
            Canvas.SetTop(line, s * 0.15);
            canvas.Children.Add(line);

            var knob = new Ellipse
            {
                Width = s * 0.18,
                Height = s * 0.18,
                Fill = i == 1 ? Grad(253, 224, 71, 245, 158, 11) : Grad(103, 232, 249, 56, 189, 248)
            };
            Canvas.SetLeft(knob, s * xs[i] - s * 0.09);
            Canvas.SetTop(knob, s * ys[i]);
            canvas.Children.Add(knob);
        }
        root.Children.Add(canvas);
    }

    private static void BuildSettings(Grid root, double s)
    {
        var outer = new Grid { Width = s * 0.90, Height = s * 0.90 };
        int[] angles = { 0, 45, 90, 135 };
        foreach (var ang in angles)
        {
            outer.Children.Add(new Border
            {
                Width = s * 0.30,
                Height = s * 0.90,
                CornerRadius = new CornerRadius(s * 0.08),
                Background = Grad(148, 163, 184, 71, 85, 105),
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = new RotateTransform { Angle = ang }
            });
        }
        outer.Children.Add(new Ellipse
        {
            Width = s * 0.72,
            Height = s * 0.72,
            Fill = Grad(203, 213, 225, 100, 116, 139)
        });
        outer.Children.Add(new Ellipse
        {
            Width = s * 0.38,
            Height = s * 0.38,
            Fill = Grad(56, 189, 248, 37, 99, 235)
        });
        root.Children.Add(outer);
    }

    private static void BuildPlay(Grid root, double s)
    {
        root.Children.Add(new Ellipse
        {
            Width = s * 0.94,
            Height = s * 0.94,
            Fill = Grad(56, 189, 248, 37, 99, 235)
        });
        root.Children.Add(new Ellipse
        {
            Width = s * 0.78,
            Height = s * 0.78,
            Fill = Grad(14, 165, 233, 29, 78, 216)
        });
        root.Children.Add(new Polygon
        {
            Fill = Solid(255, 255, 255),
            Points = new PointCollection
            {
                new Point(s * 0.38, s * 0.28),
                new Point(s * 0.38, s * 0.72),
                new Point(s * 0.72, s * 0.50)
            }
        });
    }

    private static void BuildPause(Grid root, double s)
    {
        root.Children.Add(new Ellipse
        {
            Width = s * 0.94,
            Height = s * 0.94,
            Fill = Grad(56, 189, 248, 37, 99, 235)
        });
        root.Children.Add(new Ellipse
        {
            Width = s * 0.78,
            Height = s * 0.78,
            Fill = Grad(14, 165, 233, 29, 78, 216)
        });
        var sp = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = s * 0.12,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        sp.Children.Add(new Border
        {
            Width = s * 0.14,
            Height = s * 0.42,
            CornerRadius = new CornerRadius(s * 0.05),
            Background = Solid(255, 255, 255)
        });
        sp.Children.Add(new Border
        {
            Width = s * 0.14,
            Height = s * 0.42,
            CornerRadius = new CornerRadius(s * 0.05),
            Background = Solid(255, 255, 255)
        });
        root.Children.Add(sp);
    }

    private static void BuildSkip(Grid root, double s, bool isNext)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.88,
            Height = s * 0.88,
            CornerRadius = new CornerRadius(s * 0.24),
            Background = Grad(56, 189, 248, 59, 130, 246)
        });
        var bar = new Border
        {
            Width = s * 0.11,
            Height = s * 0.44,
            CornerRadius = new CornerRadius(s * 0.04),
            Background = Grad(186, 230, 253, 255, 255, 255),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = isNext ? new Thickness(s * 0.28, 0, 0, 0) : new Thickness(0, 0, s * 0.28, 0)
        };
        var tri = new Polygon
        {
            Fill = Solid(255, 255, 255),
            Points = isNext
                ? new PointCollection
                {
                    new Point(s * 0.28, s * 0.28),
                    new Point(s * 0.28, s * 0.72),
                    new Point(s * 0.60, s * 0.50)
                }
                : new PointCollection
                {
                    new Point(s * 0.72, s * 0.28),
                    new Point(s * 0.72, s * 0.72),
                    new Point(s * 0.40, s * 0.50)
                }
        };
        root.Children.Add(tri);
        root.Children.Add(bar);
    }

    private static void BuildStop(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.86,
            Height = s * 0.86,
            CornerRadius = new CornerRadius(s * 0.24),
            Background = Grad(251, 113, 133, 225, 29, 72)
        });
        root.Children.Add(new Border
        {
            Width = s * 0.38,
            Height = s * 0.38,
            CornerRadius = new CornerRadius(s * 0.08),
            Background = Solid(255, 255, 255)
        });
    }

    private static void BuildPlayMode(Grid root, double s, string badge, Brush backBrush, Brush frontBrush)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.82,
            Height = s * 0.76,
            CornerRadius = new CornerRadius(s * 0.20),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom,
            Background = backBrush
        });
        var front = new Border
        {
            Width = s * 0.84,
            Height = s * 0.78,
            CornerRadius = new CornerRadius(s * 0.22),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Background = frontBrush
        };
        front.Child = new TextBlock
        {
            Text = badge,
            FontSize = badge.Length > 1 ? s * 0.30 : s * 0.42,
            FontWeight = FontWeights.ExtraBold,
            Foreground = Solid(255, 255, 255),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        root.Children.Add(front);
    }

    private static void BuildVolume(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.88,
            Height = s * 0.88,
            CornerRadius = new CornerRadius(s * 0.24),
            Background = Grad(56, 189, 248, 37, 99, 235)
        });
        root.Children.Add(new Polygon
        {
            Fill = Solid(255, 255, 255),
            Points = new PointCollection
            {
                new Point(s * 0.22, s * 0.40),
                new Point(s * 0.36, s * 0.40),
                new Point(s * 0.54, s * 0.24),
                new Point(s * 0.54, s * 0.76),
                new Point(s * 0.36, s * 0.60),
                new Point(s * 0.22, s * 0.60)
            }
        });
        root.Children.Add(new Border
        {
            Width = s * 0.10,
            Height = s * 0.34,
            CornerRadius = new CornerRadius(s * 0.05),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, s * 0.22, 0),
            Background = Grad(165, 243, 252, 255, 255, 255)
        });
    }

    private static void BuildRecentList(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.80,
            Height = s * 0.80,
            CornerRadius = new CornerRadius(s * 0.20),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom,
            Background = Grad(99, 102, 241, 67, 56, 202)
        });
        root.Children.Add(new Ellipse
        {
            Width = s * 0.82,
            Height = s * 0.82,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Fill = Grad(56, 189, 248, 14, 165, 233)
        });
        root.Children.Add(new Border
        {
            Width = s * 0.09,
            Height = s * 0.26,
            CornerRadius = new CornerRadius(2),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(s * 0.37, s * 0.20, 0, 0),
            Background = Solid(255, 255, 255)
        });
        root.Children.Add(new Border
        {
            Width = s * 0.24,
            Height = s * 0.09,
            CornerRadius = new CornerRadius(2),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(s * 0.37, s * 0.39, 0, 0),
            Background = Solid(255, 255, 255)
        });
    }

    private static void BuildEq(Grid root, double s)
    {
        BuildDspEffects(root, s);
    }

    private static void BuildFolderScan(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.50,
            Height = s * 0.36,
            CornerRadius = new CornerRadius(s * 0.10, s * 0.10, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(s * 0.06, s * 0.10, 0, 0),
            Background = Grad(217, 119, 6, 180, 83, 9)
        });
        root.Children.Add(new Border
        {
            Width = s * 0.74,
            Height = s * 0.50,
            CornerRadius = new CornerRadius(s * 0.08),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, s * 0.18, 0, 0),
            Background = Grad(224, 242, 254, 186, 230, 253)
        });
        root.Children.Add(new Border
        {
            Width = s * 0.88,
            Height = s * 0.58,
            CornerRadius = new CornerRadius(s * 0.14),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(s * 0.04, 0, 0, s * 0.08),
            Background = Grad(253, 224, 71, 245, 158, 11)
        });
        root.Children.Add(new Ellipse
        {
            Width = s * 0.42,
            Height = s * 0.42,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom,
            Fill = Grad(56, 189, 248, 37, 99, 235)
        });
    }

    private static void BuildFileAdd(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.68,
            Height = s * 0.84,
            CornerRadius = new CornerRadius(s * 0.14),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(s * 0.08, s * 0.06, 0, 0),
            Background = Grad(96, 165, 250, 37, 99, 235)
        });
        root.Children.Add(new Border
        {
            Width = s * 0.24,
            Height = s * 0.24,
            CornerRadius = new CornerRadius(0, s * 0.14, 0, s * 0.08),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(s * 0.52, s * 0.06, 0, 0),
            Background = Grad(186, 230, 253, 125, 211, 252)
        });
        var badge = new Grid
        {
            Width = s * 0.48,
            Height = s * 0.48,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom
        };
        badge.Children.Add(new Ellipse { Fill = Grad(52, 211, 153, 5, 150, 105) });
        badge.Children.Add(new Border
        {
            Width = s * 0.24,
            Height = s * 0.07,
            CornerRadius = new CornerRadius(2),
            Background = Solid(255, 255, 255)
        });
        badge.Children.Add(new Border
        {
            Width = s * 0.07,
            Height = s * 0.24,
            CornerRadius = new CornerRadius(2),
            Background = Solid(255, 255, 255)
        });
        root.Children.Add(badge);
    }

    private static void BuildAlbumGrid(Grid root, double s)
    {
        double cell = s * 0.39;
        var c1 = new Border { Width = cell, Height = cell, CornerRadius = new CornerRadius(s * 0.10), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(s * 0.06), Background = Grad(56, 189, 248, 14, 165, 233) };
        var c2 = new Border { Width = cell, Height = cell, CornerRadius = new CornerRadius(s * 0.10), HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(s * 0.06), Background = Grad(168, 85, 247, 126, 34, 206) };
        var c3 = new Border { Width = cell, Height = cell, CornerRadius = new CornerRadius(s * 0.10), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(s * 0.06), Background = Grad(52, 211, 153, 16, 185, 129) };
        var c4 = new Border { Width = cell, Height = cell, CornerRadius = new CornerRadius(s * 0.10), HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(s * 0.06), Background = Grad(251, 191, 36, 245, 158, 11) };
        root.Children.Add(c1);
        root.Children.Add(c2);
        root.Children.Add(c3);
        root.Children.Add(c4);
    }

    private static void BuildSearch(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.36,
            Height = s * 0.14,
            CornerRadius = new CornerRadius(s * 0.07),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, s * 0.08, s * 0.12),
            Background = Grad(99, 102, 241, 67, 56, 202),
            RenderTransformOrigin = new Point(0.5, 0.5),
            RenderTransform = new RotateTransform { Angle = 45 }
        });
        root.Children.Add(new Ellipse
        {
            Width = s * 0.68,
            Height = s * 0.68,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(s * 0.06),
            Fill = Grad(56, 189, 248, 37, 99, 235)
        });
        root.Children.Add(new Ellipse
        {
            Width = s * 0.38,
            Height = s * 0.38,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(s * 0.21),
            Fill = Grad(224, 242, 254, 186, 230, 253)
        });
    }

    private static void BuildClearFilter(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.86,
            Height = s * 0.86,
            CornerRadius = new CornerRadius(s * 0.24),
            Background = Grad(251, 146, 60, 234, 88, 12)
        });
        root.Children.Add(new Border
        {
            Width = s * 0.48,
            Height = s * 0.10,
            CornerRadius = new CornerRadius(2),
            Background = Solid(255, 255, 255),
            RenderTransformOrigin = new Point(0.5, 0.5),
            RenderTransform = new RotateTransform { Angle = 45 }
        });
        root.Children.Add(new Border
        {
            Width = s * 0.48,
            Height = s * 0.10,
            CornerRadius = new CornerRadius(2),
            Background = Solid(255, 255, 255),
            RenderTransformOrigin = new Point(0.5, 0.5),
            RenderTransform = new RotateTransform { Angle = -45 }
        });
    }

    private static void BuildDelete(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.72,
            Height = s * 0.14,
            CornerRadius = new CornerRadius(s * 0.06),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, s * 0.10, 0, 0),
            Background = Grad(253, 164, 175, 244, 63, 94)
        });
        root.Children.Add(new Border
        {
            Width = s * 0.62,
            Height = s * 0.66,
            CornerRadius = new CornerRadius(s * 0.08, s * 0.08, s * 0.16, s * 0.16),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, 0, s * 0.06),
            Background = Grad(244, 63, 94, 190, 18, 60)
        });
    }

    private static void BuildLyricsImport(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.78,
            Height = s * 0.66,
            CornerRadius = new CornerRadius(s * 0.20),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom,
            Background = Grad(99, 102, 241, 67, 56, 202)
        });
        var bubble = new Border
        {
            Width = s * 0.80,
            Height = s * 0.68,
            CornerRadius = new CornerRadius(s * 0.22),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Background = Grad(56, 189, 248, 14, 165, 233)
        };
        var lines = new StackPanel
        {
            Spacing = s * 0.08,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        lines.Children.Add(new Border { Width = s * 0.44, Height = s * 0.08, CornerRadius = new CornerRadius(2), Background = Solid(255, 255, 255) });
        lines.Children.Add(new Border { Width = s * 0.30, Height = s * 0.08, CornerRadius = new CornerRadius(2), HorizontalAlignment = HorizontalAlignment.Left, Background = Solid(255, 255, 255, 210) });
        bubble.Child = lines;
        root.Children.Add(bubble);
    }

    private static void BuildMusicHero(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.82,
            Height = s * 0.82,
            CornerRadius = new CornerRadius(s * 0.24),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom,
            Background = Grad(168, 85, 247, 109, 40, 217)
        });
        root.Children.Add(new Ellipse
        {
            Width = s * 0.88,
            Height = s * 0.88,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Fill = Grad(56, 189, 248, 37, 99, 235)
        });
        root.Children.Add(new Ellipse
        {
            Width = s * 0.56,
            Height = s * 0.56,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(s * 0.16),
            Fill = Grad(30, 41, 59, 15, 23, 42)
        });
        root.Children.Add(new Ellipse
        {
            Width = s * 0.24,
            Height = s * 0.24,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(s * 0.32),
            Fill = Grad(253, 224, 71, 245, 158, 11)
        });
    }

    private static void BuildModeBadge(Grid root, double s, string text, Brush back, Brush front)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.78,
            Height = s * 0.86,
            CornerRadius = new CornerRadius(s * 0.18),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            Background = back
        });
        var badge = new Border
        {
            Width = s * 0.64,
            Height = s * 0.64,
            CornerRadius = new CornerRadius(s * 0.16),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
            Background = front,
            BorderBrush = Solid(255, 255, 255, 90),
            BorderThickness = new Thickness(1)
        };
        badge.Child = new TextBlock
        {
            Text = text,
            FontSize = s * 0.38,
            FontWeight = FontWeights.ExtraBold,
            Foreground = Solid(255, 255, 255),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        root.Children.Add(badge);
    }

    private static void BuildRack(Grid root, double s)
    {
        var sp = new StackPanel
        {
            Spacing = s * 0.06,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        sp.Children.Add(new Border { Width = s * 0.86, Height = s * 0.22, CornerRadius = new CornerRadius(s * 0.07), Background = Grad(253, 224, 71, 245, 158, 11) });
        sp.Children.Add(new Border { Width = s * 0.86, Height = s * 0.22, CornerRadius = new CornerRadius(s * 0.07), Background = Grad(251, 146, 60, 234, 88, 12) });
        sp.Children.Add(new Border { Width = s * 0.86, Height = s * 0.22, CornerRadius = new CornerRadius(s * 0.07), Background = Grad(168, 85, 247, 126, 34, 206) });
        root.Children.Add(sp);
    }

    private static void BuildSpatial(Grid root, double s)
    {
        root.Children.Add(new Ellipse
        {
            Width = s * 0.92,
            Height = s * 0.92,
            Fill = Grad(37, 99, 235, 30, 58, 138)
        });
        root.Children.Add(new Ellipse
        {
            Width = s * 0.64,
            Height = s * 0.64,
            Fill = Grad(14, 165, 233, 2, 132, 199)
        });
        root.Children.Add(new Ellipse
        {
            Width = s * 0.34,
            Height = s * 0.34,
            Fill = Grad(103, 232, 249, 45, 212, 191)
        });
    }

    private static void BuildDynamics(Grid root, double s)
    {
        root.Children.Add(new Ellipse
        {
            Width = s * 0.90,
            Height = s * 0.90,
            Fill = Grad(249, 115, 22, 220, 38, 38)
        });
        root.Children.Add(new Polygon
        {
            Fill = Grad(254, 240, 138, 255, 255, 255),
            Points = new PointCollection
            {
                new Point(s * 0.56, s * 0.16),
                new Point(s * 0.28, s * 0.54),
                new Point(s * 0.48, s * 0.54),
                new Point(s * 0.42, s * 0.84),
                new Point(s * 0.72, s * 0.44),
                new Point(s * 0.52, s * 0.44)
            }
        });
    }

    private static void BuildHiRes(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.72,
            Height = s * 0.72,
            CornerRadius = new CornerRadius(s * 0.16),
            Background = Grad(253, 224, 71, 217, 119, 6),
            RenderTransformOrigin = new Point(0.5, 0.5),
            RenderTransform = new RotateTransform { Angle = 45 }
        });
        var inner = new Border
        {
            Width = s * 0.56,
            Height = s * 0.40,
            CornerRadius = new CornerRadius(s * 0.10),
            Background = Grad(16, 185, 129, 5, 150, 105)
        };
        inner.Child = new TextBlock
        {
            Text = "HD",
            FontSize = s * 0.26,
            FontWeight = FontWeights.ExtraBold,
            Foreground = Solid(255, 255, 255),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        root.Children.Add(inner);
    }

    private static void BuildVstPlugin(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.74,
            Height = s * 0.74,
            CornerRadius = new CornerRadius(s * 0.18),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Bottom,
            Background = Grad(139, 92, 246, 109, 40, 217)
        });
        root.Children.Add(new Border
        {
            Width = s * 0.52,
            Height = s * 0.52,
            CornerRadius = new CornerRadius(s * 0.14),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Top,
            Background = Grad(56, 189, 248, 14, 165, 233)
        });
    }

    private static void BuildFreeCanvas(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.88,
            Height = s * 0.76,
            CornerRadius = new CornerRadius(s * 0.18),
            Background = Grad(56, 189, 248, 37, 99, 235)
        });
        root.Children.Add(new Border
        {
            Width = s * 0.46,
            Height = s * 0.14,
            CornerRadius = new CornerRadius(s * 0.06),
            Background = Grad(253, 224, 71, 245, 158, 11),
            RenderTransformOrigin = new Point(0.5, 0.5),
            RenderTransform = new RotateTransform { Angle = -30 }
        });
    }

    private static void BuildRefreshReset(Grid root, double s)
    {
        root.Children.Add(new Ellipse
        {
            Width = s * 0.86,
            Height = s * 0.86,
            Fill = Grad(56, 189, 248, 37, 99, 235)
        });
        root.Children.Add(new Ellipse
        {
            Width = s * 0.46,
            Height = s * 0.46,
            Fill = Grad(224, 242, 254, 186, 230, 253)
        });
        root.Children.Add(new Polygon
        {
            Fill = Solid(255, 255, 255),
            Points = new PointCollection
            {
                new Point(s * 0.52, s * 0.08),
                new Point(s * 0.80, s * 0.24),
                new Point(s * 0.52, s * 0.38)
            }
        });
    }

    private static void BuildSave(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.86,
            Height = s * 0.86,
            CornerRadius = new CornerRadius(s * 0.24),
            Background = Grad(52, 211, 153, 5, 150, 105)
        });
        root.Children.Add(new Polygon
        {
            Fill = Solid(255, 255, 255),
            Points = new PointCollection
            {
                new Point(s * 0.24, s * 0.52),
                new Point(s * 0.42, s * 0.70),
                new Point(s * 0.78, s * 0.32),
                new Point(s * 0.68, s * 0.24),
                new Point(s * 0.42, s * 0.52),
                new Point(s * 0.32, s * 0.42)
            }
        });
    }

    private static void BuildWallpaper(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.88,
            Height = s * 0.82,
            CornerRadius = new CornerRadius(s * 0.18),
            Background = Grad(56, 189, 248, 37, 99, 235)
        });
        root.Children.Add(new Ellipse
        {
            Width = s * 0.22,
            Height = s * 0.22,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, s * 0.18, s * 0.20, 0),
            Fill = Grad(254, 240, 138, 250, 204, 21)
        });
        root.Children.Add(new Polygon
        {
            Fill = Grad(167, 139, 250, 109, 40, 217),
            Points = new PointCollection
            {
                new Point(s * 0.10, s * 0.86),
                new Point(s * 0.44, s * 0.42),
                new Point(s * 0.88, s * 0.86)
            }
        });
    }

    private static void BuildFont(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.82,
            Height = s * 0.82,
            CornerRadius = new CornerRadius(s * 0.20),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom,
            Background = Grad(168, 85, 247, 109, 40, 217)
        });
        var plate = new Border
        {
            Width = s * 0.82,
            Height = s * 0.82,
            CornerRadius = new CornerRadius(s * 0.20),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Background = Grad(56, 189, 248, 37, 99, 235)
        };
        plate.Child = new TextBlock
        {
            Text = "Aa",
            FontSize = s * 0.40,
            FontWeight = FontWeights.ExtraBold,
            Foreground = Solid(255, 255, 255),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        root.Children.Add(plate);
    }

    private static void BuildDeviceAudio(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.78,
            Height = s * 0.88,
            CornerRadius = new CornerRadius(s * 0.20),
            Background = Grad(71, 85, 105, 30, 41, 59)
        });
        root.Children.Add(new Ellipse
        {
            Width = s * 0.24,
            Height = s * 0.24,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, s * 0.14, 0, 0),
            Fill = Grad(103, 232, 249, 14, 165, 233)
        });
        root.Children.Add(new Ellipse
        {
            Width = s * 0.42,
            Height = s * 0.42,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, 0, s * 0.12),
            Fill = Grad(56, 189, 248, 37, 99, 235)
        });
    }

    private static void BuildDiagnosticLog(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.88,
            Height = s * 0.78,
            CornerRadius = new CornerRadius(s * 0.18),
            Background = Grad(51, 65, 85, 15, 23, 42)
        });
        root.Children.Add(new Border
        {
            Width = s * 0.88,
            Height = s * 0.22,
            CornerRadius = new CornerRadius(s * 0.18, s * 0.18, 0, 0),
            VerticalAlignment = VerticalAlignment.Top,
            Background = Grad(100, 116, 139, 71, 85, 105)
        });
        root.Children.Add(new Border
        {
            Width = s * 0.44,
            Height = s * 0.24,
            CornerRadius = new CornerRadius(s * 0.08),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, s * 0.06, s * 0.06),
            Background = Grad(52, 211, 153, 16, 185, 129)
        });
    }

    private static void BuildWindowMin(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.72,
            Height = s * 0.18,
            CornerRadius = new CornerRadius(s * 0.09),
            Background = Grad(56, 189, 248, 37, 99, 235)
        });
    }

    private static void BuildWindowMax(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.72,
            Height = s * 0.72,
            CornerRadius = new CornerRadius(s * 0.18),
            BorderBrush = Grad(56, 189, 248, 37, 99, 235),
            BorderThickness = new Thickness(2.2),
            Background = Grad(224, 242, 254, 186, 230, 253)
        });
    }

    private static void BuildWindowRestore(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.58,
            Height = s * 0.58,
            CornerRadius = new CornerRadius(s * 0.14),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, s * 0.10, s * 0.10, 0),
            Background = Grad(99, 102, 241, 67, 56, 202)
        });
        root.Children.Add(new Border
        {
            Width = s * 0.58,
            Height = s * 0.58,
            CornerRadius = new CornerRadius(s * 0.14),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(s * 0.10, 0, 0, s * 0.10),
            Background = Grad(56, 189, 248, 14, 165, 233)
        });
    }

    private static void BuildWindowClose(Grid root, double s)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.76,
            Height = s * 0.76,
            CornerRadius = new CornerRadius(s * 0.22),
            Background = Grad(251, 113, 133, 225, 29, 72)
        });
        root.Children.Add(new Border
        {
            Width = s * 0.42,
            Height = s * 0.10,
            CornerRadius = new CornerRadius(2),
            Background = Solid(255, 255, 255),
            RenderTransformOrigin = new Point(0.5, 0.5),
            RenderTransform = new RotateTransform { Angle = 45 }
        });
        root.Children.Add(new Border
        {
            Width = s * 0.42,
            Height = s * 0.10,
            CornerRadius = new CornerRadius(2),
            Background = Solid(255, 255, 255),
            RenderTransformOrigin = new Point(0.5, 0.5),
            RenderTransform = new RotateTransform { Angle = -45 }
        });
    }

    private static void BuildChevron(Grid root, double s, bool up)
    {
        root.Children.Add(new Border
        {
            Width = s * 0.84,
            Height = s * 0.84,
            CornerRadius = new CornerRadius(s * 0.22),
            Background = Grad(56, 189, 248, 59, 130, 246)
        });
        root.Children.Add(new Polygon
        {
            Fill = Solid(255, 255, 255),
            Points = up
                ? new PointCollection
                {
                    new Point(s * 0.50, s * 0.30),
                    new Point(s * 0.72, s * 0.62),
                    new Point(s * 0.28, s * 0.62)
                }
                : new PointCollection
                {
                    new Point(s * 0.28, s * 0.38),
                    new Point(s * 0.72, s * 0.38),
                    new Point(s * 0.50, s * 0.70)
                }
        });
    }

    private static void BuildEditResize(Grid root, double s)
    {
        // Fluent Blue-Cyan Pen/Sliders tile (Row 5 Col 13 of reference image)
        root.Children.Add(new Border
        {
            Width = s * 0.84,
            Height = s * 0.84,
            CornerRadius = new CornerRadius(s * 0.22),
            Background = Grad(56, 189, 248, 37, 99, 235)
        });
        root.Children.Add(new Border
        {
            Width = s * 0.52,
            Height = s * 0.16,
            CornerRadius = new CornerRadius(s * 0.06),
            Background = Grad(253, 224, 71, 245, 158, 11),
            RenderTransformOrigin = new Point(0.5, 0.5),
            RenderTransform = new RotateTransform { Angle = -45 }
        });
    }

    /// <summary>
    /// Replaces a ButtonBase's content with a colorful monoline outline icon (and optional label).
    /// </summary>
    public static void SetButtonFluentIcon(ButtonBase? btn, FluentIconKind kind, string? label = null, double iconSize = 18)
    {
        if (btn == null) return;
        var icon = CreateOutlineForKind(kind, iconSize);
        if (string.IsNullOrWhiteSpace(label))
        {
            btn.Content = icon;
        }
        else
        {
            var sp = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 6,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            sp.Children.Add(icon);
            sp.Children.Add(new TextBlock
            {
                Text = label,
                FontSize = iconSize <= 16 ? 11 : 12,
                VerticalAlignment = VerticalAlignment.Center,
                FontWeight = FontWeights.Medium
            });
            btn.Content = sp;
            btn.FontSize = iconSize <= 16 ? 11 : 12;
        }
    }

    public static FluentIconKind ResolvePlayModeKind(string? modeText)
    {
        if (string.IsNullOrWhiteSpace(modeText)) return FluentIconKind.ModeSequential;
        if (modeText.Contains("单曲")) return FluentIconKind.ModeLoopOne;
        if (modeText.Contains("列表") || modeText.Contains("全部")) return FluentIconKind.ModeLoopAll;
        if (modeText.Contains("随机")) return FluentIconKind.ModeShuffle;
        return FluentIconKind.ModeSequential;
    }

    /// <summary>
    /// Recursively upgrades buttons and standalone FontIcons in a visual tree (loaded from XAML/XBF)
    /// to colorful Fluent UI icons. Does NOT touch WebView2 internals (Audition DAW & PowerPoint Theme).
    /// </summary>
    public static void UpgradeButtonsInVisualTree(DependencyObject? root)
    {
        if (root == null) return;
        int count = VisualTreeHelper.GetChildrenCount(root);
        for (int i = 0; i < count; i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is WebView2) continue;

            if (child is ButtonBase btn && child is not HyperlinkButton)
            {
                TryUpgradeButton(btn);
            }
            else if (child is Panel panel)
            {
                TryUpgradeStandalonePanelIcons(panel);
                UpgradeButtonsInVisualTree(child);
            }
            else
            {
                UpgradeButtonsInVisualTree(child);
            }
        }
    }

    private static void TryUpgradeStandalonePanelIcons(Panel panel)
    {
        for (int i = 0; i < panel.Children.Count; i++)
        {
            if (panel.Children[i] is FontIcon fi && fi.Tag as string != "__fluent_upgraded")
            {
                FluentIconKind? kind = MapGlyphToFluentKind(fi.Glyph);
                if (kind.HasValue)
                {
                    double size = fi.FontSize > 0 ? Math.Max(18, fi.FontSize + 4) : 18;
                    var replacement = CreateOutlineForKind(kind.Value, size);
                    replacement.Margin = fi.Margin;
                    replacement.HorizontalAlignment = fi.HorizontalAlignment;
                    replacement.VerticalAlignment = fi.VerticalAlignment;
                    if (panel is Grid)
                    {
                        Grid.SetRow(replacement, Grid.GetRow(fi));
                        Grid.SetColumn(replacement, Grid.GetColumn(fi));
                        Grid.SetRowSpan(replacement, Grid.GetRowSpan(fi));
                        Grid.SetColumnSpan(replacement, Grid.GetColumnSpan(fi));
                    }
                    panel.Children[i] = replacement;
                }
            }
        }
    }

    private static void TryUpgradeButton(ButtonBase btn)
    {
        if (btn.Tag is string tagStr && tagStr == "__fluent_upgraded") return;
        // Never touch navigation buttons or complex composite layout buttons
        if (btn.Tag is string customTag && !string.IsNullOrEmpty(customTag) && customTag != "__fluent_upgraded") return;
        if (btn.Content is Grid or Canvas) return;
        if (btn.Content is StackPanel spCheck && spCheck.Children.Count > 2) return;

        string? text = ExtractButtonText(btn.Content);
        string? glyph = ExtractFontIconGlyph(btn.Content);
        string? tooltip = ToolTipService.GetToolTip(btn) as string;

        if (tooltip != null && (tooltip.Contains("播放模式") || tooltip.Contains("循环模式")))
        {
            string modeLabel = string.IsNullOrWhiteSpace(text) ? "顺序播放" : text;
            SetButtonFluentIcon(btn, ResolvePlayModeKind(modeLabel), Loc.T(modeLabel), 18);
            return;
        }

        FluentIconKind? matchedKind = MapButtonToFluentKind(btn.Name, text, glyph, tooltip);
        string? outlineOverrideKey = MapButtonToOutlineOverrideKey(text, glyph, tooltip);
        if (matchedKind.HasValue || outlineOverrideKey != null)
        {
            bool isBigTransport = string.IsNullOrWhiteSpace(text) && (btn.Width >= 48 || btn.Height >= 48 || (tooltip == "播放" || tooltip == "暂停") && btn.Parent is StackPanel sp && sp.Spacing >= 10);
            double size = isBigTransport
                ? (btn.Width > 0 && btn.Width < 48 ? Math.Min(38, btn.Width - 6) : 42)
                : (string.IsNullOrWhiteSpace(text) ? (btn.Width >= 38 ? Math.Min(36, btn.Width - 6) : (btn.Width > 0 ? Math.Min(20, btn.Width - 10) : 20)) : 18);
            if (isBigTransport)
            {
                btn.Padding = new Thickness(0);
                btn.Background = new SolidColorBrush(Colors.Transparent);
                btn.BorderThickness = new Thickness(0);
            }
            else if (btn.Width >= 38)
            {
                btn.Padding = new Thickness(0);
            }
            if (outlineOverrideKey != null)
            {
                SetButtonOutlineIcon(btn, outlineOverrideKey, text, size);
            }
            else
            {
                SetButtonFluentIcon(btn, matchedKind!.Value, text, size);
            }
            if (btn.Tag == null)
            {
                btn.Tag = "__fluent_upgraded";
            }
        }
    }

    private static string? ExtractButtonText(object? content)
    {
        if (content is string s) return s;
        if (content is TextBlock tb) return tb.Text;
        if (content is Panel panel)
        {
            foreach (var child in panel.Children)
            {
                if (child is TextBlock ctb && !string.IsNullOrWhiteSpace(ctb.Text))
                    return ctb.Text;
            }
        }
        return null;
    }

    private static string? ExtractFontIconGlyph(object? content)
    {
        if (content is FontIcon fi) return fi.Glyph;
        if (content is Panel panel)
        {
            foreach (var child in panel.Children)
            {
                if (child is FontIcon cfi) return cfi.Glyph;
            }
        }
        return null;
    }

    private static FluentIconKind? MapGlyphToFluentKind(string? glyph)
    {
        if (string.IsNullOrEmpty(glyph)) return null;
        return glyph switch
        {
            "\uE768" => FluentIconKind.Play,
            "\uE769" => FluentIconKind.Pause,
            "\uE892" => FluentIconKind.Previous,
            "\uE893" => FluentIconKind.Next,
            "\uE71A" => FluentIconKind.Stop,
            "\uE767" => FluentIconKind.Volume,
            "\uE823" or "\uE8FD" => FluentIconKind.RecentList,
            "\uE995" or "\uE9E9" => FluentIconKind.Eq,
            "\uE950" or "\uE74C" => FluentIconKind.Spatial,
            "\uE9D9" or "\uE994" or "\uE895" => FluentIconKind.Dynamics,
            "\uE774" or "\uE8B8" => FluentIconKind.HiRes,
            "\uE71D" => FluentIconKind.VstPlugin,
            "\uE8B7" or "\uE8DA" => FluentIconKind.FolderScan,
            "\uE8E5" or "\uE710" => FluentIconKind.FileAdd,
            "\uE809" or "\uF0E2" => FluentIconKind.AlbumGrid,
            "\uE721" or "\uE91B" => FluentIconKind.Search,
            "\uE711" => FluentIconKind.ClearFilter,
            "\uE74D" => FluentIconKind.Delete,
            "\uE72C" or "\uE7A7" or "\uE7A6" => FluentIconKind.RefreshReset,
            "\uE74E" => FluentIconKind.Save,
            "\uE70F" => FluentIconKind.EditResize,
            "\uE70E" => FluentIconKind.ChevronUp,
            "\uE70D" => FluentIconKind.ChevronDown,
            "\uE8D6" => FluentIconKind.AppLogo,
            "\uE80F" => FluentIconKind.Home,
            "\uE713" => FluentIconKind.Settings,
            "\uE921" => FluentIconKind.WindowMin,
            "\uE922" => FluentIconKind.WindowMax,
            "\uE923" => FluentIconKind.WindowRestore,
            "\uE8BB" => FluentIconKind.WindowClose,
            _ => null
        };
    }

    private static FluentIconKind? MapButtonToFluentKind(string? name, string? text, string? glyph, string? tooltip)
    {
        if (!string.IsNullOrEmpty(name))
        {
            switch (name)
            {
                case "MinButton": return FluentIconKind.WindowMin;
                case "MaxButton": return FluentIconKind.WindowMax;
                case "CloseButton": return FluentIconKind.WindowClose;
                case "RecentButton": return FluentIconKind.RecentList;
                case "PreviewPlayButton": return FluentIconKind.Play;
                case "LyricFontButton": return FluentIconKind.Font;
            }
        }

        var byGlyph = MapGlyphToFluentKind(glyph);
        if (byGlyph.HasValue) return byGlyph.Value;

        string combined = $"{text} {tooltip}".Trim();
        if (!string.IsNullOrWhiteSpace(combined))
        {
            if (combined.Contains("上一曲")) return FluentIconKind.Previous;
            if (combined.Contains("下一曲")) return FluentIconKind.Next;
            if (combined.Contains("暂停")) return FluentIconKind.Pause;
            if (combined.Contains("停止")) return FluentIconKind.Stop;
            if (combined.Contains("最近播放")) return FluentIconKind.RecentList;
            if (combined.Contains("调整面板大小")) return FluentIconKind.EditResize;
            if (combined.Contains("扫描") || combined.Contains("添加文件夹") || combined.Contains("添加音乐文件夹") || combined.Contains("添加目录") || combined.Contains("浏览")) return FluentIconKind.FolderScan;
            if (combined.Contains("添加文件") || combined.Contains("打开") || combined.Contains("选择文件") || combined.Contains("载入") || combined.Contains("导入音频")) return FluentIconKind.FileAdd;
            if (combined.Contains("专辑") || combined.Contains("网格") || combined.Contains("列表视图")) return FluentIconKind.AlbumGrid;
            if (combined.Contains("清除") || combined.Contains("清空")) return FluentIconKind.ClearFilter;
            if (combined.Contains("移除") || combined.Contains("卸载") || combined.Contains("删除") || combined.Contains("剪辑")) return FluentIconKind.Delete;
            if (combined.Contains("歌词")) return FluentIconKind.LyricsImport;
            if (combined.Contains("重置") || combined.Contains("刷新") || combined.Contains("恢复") || combined.Contains("撤销") || combined.Contains("重做")) return FluentIconKind.RefreshReset;
            if (combined.Contains("保存") || combined.Contains("导出") || combined.Contains("标准化")) return FluentIconKind.Save;
            if (combined.Contains("图片") || combined.Contains("壁纸") || combined.Contains("背景") || combined.Contains("封面")) return FluentIconKind.Wallpaper;
            if (combined.Contains("字体")) return FluentIconKind.Font;
            if (combined.Contains("设备") || combined.Contains("声卡")) return FluentIconKind.DeviceAudio;
            if (combined.Contains("日志") || combined.Contains("崩溃")) return FluentIconKind.DiagnosticLog;
            if (combined.Contains("插件") || combined.Contains("VST") || combined.Contains("界面")) return FluentIconKind.VstPlugin;
            if (combined.Contains("预设") || combined.Contains("AutoEq") || combined.Contains("EQ") || combined.Contains("DSP") || combined.Contains("淡入")) return FluentIconKind.Eq;
            if (combined.Contains("播放") || combined.Contains("预览")) return FluentIconKind.Play;
        }

        return null;
    }

    private static void BuildFormatConverter(Grid root, double s)
    {
        var plate = new Border
        {
            Width = s,
            Height = s,
            CornerRadius = new CornerRadius(s * 0.28),
            Background = Grad(14, 165, 233, 99, 102, 241),
            BorderBrush = Solid(255, 255, 255, 65),
            BorderThickness = new Thickness(1)
        };
        root.Children.Add(plate);

        var icon = new FontIcon
        {
            Glyph = "\uE8AB",
            FontSize = Math.Max(10, s * 0.54),
            Foreground = Solid(255, 255, 255),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        root.Children.Add(icon);
    }

    /// <summary>
    /// Creates a crisp colored monoline vector outline icon matching the minimalist sidebar style.
    /// </summary>
    public static FrameworkElement CreateOutlineNavIcon(string key, double size = 20)
    {
        double s = Math.Max(14, size);
        var canvas = new Canvas
        {
            Width = 24,
            Height = 24
        };

        void AddPath(string data, Brush stroke, double thickness = 2.0, Brush? fill = null)
        {
            var geom = (Geometry)Microsoft.UI.Xaml.Markup.XamlBindingHelper.ConvertValue(typeof(Geometry), data);
            var path = new Microsoft.UI.Xaml.Shapes.Path
            {
                Data = geom,
                Stroke = stroke,
                StrokeThickness = thickness,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                StrokeLineJoin = PenLineJoin.Round,
                Fill = fill ?? new SolidColorBrush(Colors.Transparent)
            };
            canvas.Children.Add(path);
        }

        void AddCircle(double cx, double cy, double r, Brush stroke, double thickness = 2.0, Brush? fill = null)
        {
            var el = new Ellipse
            {
                Width = r * 2,
                Height = r * 2,
                Stroke = stroke,
                StrokeThickness = thickness,
                Fill = fill ?? new SolidColorBrush(Colors.Transparent)
            };
            Canvas.SetLeft(el, cx - r);
            Canvas.SetTop(el, cy - r);
            canvas.Children.Add(el);
        }

        void AddRect(double x, double y, double w, double h, double rx, Brush stroke, double thickness = 2.0)
        {
            var rect = new Rectangle
            {
                Width = w,
                Height = h,
                RadiusX = rx,
                RadiusY = rx,
                Stroke = stroke,
                StrokeThickness = thickness,
                Fill = new SolidColorBrush(Colors.Transparent)
            };
            Canvas.SetLeft(rect, x);
            Canvas.SetTop(rect, y);
            canvas.Children.Add(rect);
        }

        void AddLine(double x1, double y1, double x2, double y2, Brush stroke, double thickness = 2.0)
        {
            canvas.Children.Add(new Line
            {
                X1 = x1,
                Y1 = y1,
                X2 = x2,
                Y2 = y2,
                Stroke = stroke,
                StrokeThickness = thickness,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            });
        }

        switch (key)
        {
            case "home":
            {
                var c = Solid(56, 189, 248); // Sky blue
                AddPath("M3,10.5 L12,3 L21,10.5 V19.5 A1.5,1.5 0 0 1 19.5,21 H14.8 V15.2 A1,1 0 0 0 13.8,14.2 H10.2 A1,1 0 0 0 9.2,15.2 V21 H4.5 A1.5,1.5 0 0 1 3,19.5 Z", c, 2.0);
                break;
            }
            case "albums":
            {
                var c = Solid(129, 140, 248); // Indigo
                AddRect(3.2, 3.2, 17.6, 17.6, 4.2, c, 2.0);
                AddCircle(12, 12, 5.0, c, 2.0);
                AddCircle(12, 12, 1.35, c, 0, fill: c);
                break;
            }
            case "songs":
            {
                var c = Solid(56, 189, 248); // Cyan-blue
                AddPath("M9,18 V6.5 L19,4.5 V16", c, 2.0);
                AddCircle(6.5, 18, 2.6, c, 2.0);
                AddCircle(16.5, 16, 2.6, c, 2.0);
                break;
            }
            case "favorites":
            {
                var c = Solid(248, 113, 113); // Coral red
                AddPath("M12,20.2 C12,20.2 3.5,14.8 3.5,8.9 C3.5,5.9 5.8,3.8 8.5,3.8 C10.2,3.8 11.4,4.7 12,5.8 C12.6,4.7 13.8,3.8 15.5,3.8 C18.2,3.8 20.5,5.9 20.5,8.9 C20.5,14.8 12,20.2 12,20.2 Z", c, 2.0);
                break;
            }
            case "streaming":
            {
                var c = Solid(192, 132, 252); // Violet
                AddCircle(12, 12, 8.6, c, 1.9);
                AddPath("M3.6,12 H20.4", c, 1.8);
                AddPath("M12,3.4 C9.2,6.4 7.8,9.1 7.8,12 C7.8,14.9 9.2,17.6 12,20.6 C14.8,17.6 16.2,14.9 16.2,12 C16.2,9.1 14.8,6.4 12,3.4 Z", c, 1.8);
                break;
            }
            case "playing":
            {
                var c = Solid(96, 165, 250); // Azure blue
                AddPath("M7.5,4.8 L19.2,12 L7.5,19.2 Z", c, 2.0);
                break;
            }
            case "editor":
            {
                var c = Solid(52, 211, 153); // Emerald
                AddLine(3.5, 8.2, 12.2, 8.2, c, 2.0);
                AddLine(17.2, 8.2, 20.5, 8.2, c, 2.0);
                AddCircle(14.7, 8.2, 2.5, c, 2.0);
                AddLine(3.5, 15.8, 6.8, 15.8, c, 2.0);
                AddLine(11.8, 15.8, 20.5, 15.8, c, 2.0);
                AddCircle(9.3, 15.8, 2.5, c, 2.0);
                break;
            }
            case "dsp":
            {
                var c = Solid(251, 191, 36); // Amber
                AddPath("M14.7,6.3 A4.8,4.8 0 0 0 8.5,12.5 L4.1,16.9 A2.1,2.1 0 0 0 7.1,19.9 L11.5,15.5 A4.8,4.8 0 0 0 17.7,9.3 L14.9,12.1 L11.9,9.1 Z", c, 1.9);
                break;
            }
            case "converter":
            {
                var c = Solid(45, 212, 191); // Teal
                // Wrench (left)
                AddPath("M8.2,3.6 C6.5,3.6 5.1,4.8 5.1,6.4 C5.1,7.5 5.6,8.4 6.4,8.9 V18.6 A1.8,1.8 0 0 0 10.0,18.6 V8.9 C10.8,8.4 11.3,7.5 11.3,6.4 C11.3,4.8 9.9,3.6 8.2,3.6 Z", c, 1.85);
                AddLine(8.2, 3.6, 8.2, 6.5, c, 1.85);
                // Screwdriver (right)
                AddLine(16.6, 3.6, 16.6, 12.2, c, 1.9);
                AddLine(15.0, 3.6, 18.2, 3.6, c, 1.9);
                AddRect(14.5, 12.2, 4.2, 8.2, 1.8, c, 1.85);
                break;
            }
            case "settings":
            case "system":
            {
                var c = Solid(147, 197, 253); // Soft blue
                AddCircle(12, 12, 3.2, c, 1.95);
                AddPath("M19.4,13.5 C19.5,13 19.6,12.5 19.6,12 C19.6,11.5 19.5,11 19.4,10.5 L21.4,9 L19.4,5.6 L17,6.5 C16.3,5.9 15.5,5.5 14.6,5.2 L14.2,2.7 H9.8 L9.4,5.2 C8.5,5.5 7.7,5.9 7,6.5 L4.6,5.6 L2.6,9 L4.6,10.5 C4.5,11 4.4,11.5 4.4,12 C4.4,12.5 4.5,13 4.6,13.5 L2.6,15 L4.6,18.4 L7,17.5 C7.7,18.1 8.5,18.5 9.4,18.8 L9.8,21.3 H14.2 L14.6,18.8 C15.5,18.5 16.3,18.1 17,17.5 L19.4,18.4 L21.4,15 Z", c, 1.85);
                break;
            }
            case "audio":
            {
                var c = Solid(56, 189, 248); // Sky blue
                AddPath("M4,9.5 H7.8 L12.5,5.5 V18.5 L7.8,14.5 H4 Z", c, 1.95);
                AddPath("M15.8,9.2 A4.2,4.2 0 0 1 15.8,14.8", c, 1.95);
                AddPath("M18.4,6.6 A7.8,7.8 0 0 1 18.4,17.4", c, 1.95);
                break;
            }
            case "repair":
            {
                var c = Solid(52, 211, 153); // Emerald
                AddPath("M12,3.2 L19.2,6.2 V11.5 C19.2,16.1 16.1,19.4 12,21 C7.9,19.4 4.8,16.1 4.8,11.5 V6.2 Z", c, 1.95);
                AddPath("M8.8,12.2 L11.1,14.5 L15.5,9.7", c, 2.0);
                break;
            }
            case "appearance":
            {
                var c = Solid(192, 132, 252); // Violet
                AddPath("M12,3.5 C7.3,3.5 3.5,7.3 3.5,12 C3.5,16.7 7.3,20.5 12,20.5 C13.5,20.5 14.5,19.6 14.5,18.4 C14.5,17.8 14.2,17.3 13.9,16.9 C13.5,16.5 13.3,16 13.3,15.5 C13.3,14.4 14.2,13.6 15.3,13.6 H17.1 C19.2,13.6 20.5,12.3 20.5,10.2 C20.5,6.4 16.7,3.5 12,3.5 Z", c, 1.9);
                AddCircle(8.0, 11.2, 1.1, c, 0, fill: c);
                AddCircle(10.6, 7.6, 1.1, c, 0, fill: c);
                AddCircle(15.0, 7.8, 1.1, c, 0, fill: c);
                break;
            }
            case "pet":
            {
                var c = Solid(244, 114, 182); // Rose pink
                AddPath("M4.8,11.8 L6.2,4.6 L10,8 H14 L17.8,4.6 L19.2,11.8 C19.2,16.8 16,20.2 12,20.2 C8,20.2 4.8,16.8 4.8,11.8 Z", c, 1.9);
                AddCircle(9.4, 12.6, 1.0, c, 0, fill: c);
                AddCircle(14.6, 12.6, 1.0, c, 0, fill: c);
                AddPath("M10.2,15.8 Q12,17.3 13.8,15.8", c, 1.8);
                break;
            }
            case "library":
            {
                var c = Solid(251, 191, 36); // Amber gold
                AddPath("M3.5,7.2 A2,2 0 0 1 5.5,5.2 H9.5 L11.5,7.5 H18.5 A2,2 0 0 1 20.5,9.5 V17.2 A2,2 0 0 1 18.5,19.2 H5.5 A2,2 0 0 1 3.5,17.2 Z", c, 1.95);
                break;
            }
            case "backup":
            {
                var c = Solid(56, 189, 248); // Cyan
                AddPath("M20,12 A8,8 0 1 1 17.6,6.3", c, 1.95);
                AddPath("M20.2,4.2 V8.6 H15.8", c, 1.95);
                break;
            }
            case "lyrics":
            {
                var c = Solid(56, 189, 248); // Sky blue
                AddLine(4.5, 7, 19.5, 7, c, 1.9);
                AddLine(4.5, 12, 16.5, 12, c, 1.9);
                AddLine(4.5, 17, 13.5, 17, c, 1.9);
                break;
            }
            case "about":
            default:
            {
                var c = Solid(129, 140, 248); // Indigo
                AddCircle(12, 12, 8.6, c, 1.95);
                AddLine(12, 11.2, 12, 16.4, c, 2.0);
                AddCircle(12, 7.8, 1.15, c, 0, fill: c);
                break;
            }
            case "artists":
            {
                var c = Solid(167, 139, 250); // Lavender violet
                AddCircle(12, 8.0, 3.6, c, 1.95);
                AddPath("M4.8,19.8 C4.8,15.8 8.0,13.2 12,13.2 C16.0,13.2 19.2,15.8 19.2,19.8", c, 1.95);
                break;
            }
            case "shuffle":
            {
                var c = Solid(251, 191, 36); // Amber
                AddPath("M3.5,7 H7.2 L16.2,17 H20.5", c, 1.9);
                AddPath("M3.5,17 H7.2 L10.2,13.6", c, 1.9);
                AddPath("M13.8,10.4 L16.2,7 H20.5", c, 1.9);
                AddPath("M18,4.6 L20.6,7 L18,9.4", c, 1.9);
                AddPath("M18,14.6 L20.6,17 L18,19.4", c, 1.9);
                break;
            }
            case "file_add":
            {
                var c = Solid(56, 189, 248); // Sky blue
                AddPath("M6,3.5 H14 L18.5,8 V19 A1.5,1.5 0 0 1 17,20.5 H6 A1.5,1.5 0 0 1 4.5,19 V5 A1.5,1.5 0 0 1 6,3.5 Z", c, 1.9);
                AddPath("M14,3.5 V8 H18.5", c, 1.8);
                AddLine(11.5, 11.2, 11.5, 16.4, c, 1.9);
                AddLine(8.9, 13.8, 14.1, 13.8, c, 1.9);
                break;
            }
            case "undo":
            {
                var c = Solid(56, 189, 248); // Sky blue
                AddPath("M7.5,8.5 L3.8,12.2 L7.5,15.9", c, 1.95);
                AddPath("M4.2,12.2 H14.5 A5.2,5.2 0 0 1 19.7,17.4", c, 1.95);
                break;
            }
            case "redo":
            {
                var c = Solid(56, 189, 248); // Sky blue
                AddPath("M16.5,8.5 L20.2,12.2 L16.5,15.9", c, 1.95);
                AddPath("M19.8,12.2 H9.5 A5.2,5.2 0 0 0 4.3,17.4", c, 1.95);
                break;
            }
            case "cut":
            {
                var c = Solid(248, 113, 113); // Coral red
                AddCircle(6.5, 7.2, 2.5, c, 1.85);
                AddCircle(6.5, 16.8, 2.5, c, 1.85);
                AddLine(8.5, 8.7, 19.5, 16.5, c, 1.9);
                AddLine(8.5, 15.3, 19.5, 7.5, c, 1.9);
                break;
            }
            case "delete":
            {
                var c = Solid(248, 113, 113); // Coral red
                AddLine(4.5, 6.8, 19.5, 6.8, c, 1.9);
                AddPath("M9,6.8 V4.6 A1,1 0 0 1 10,3.6 H14 A1,1 0 0 1 15,4.6 V6.8", c, 1.85);
                AddPath("M6.5,6.8 L7.5,19.2 A1.5,1.5 0 0 0 9,20.5 H15 A1.5,1.5 0 0 0 16.5,19.2 L17.5,6.8", c, 1.9);
                AddLine(10.2, 10.5, 10.2, 16.8, c, 1.75);
                AddLine(13.8, 10.5, 13.8, 16.8, c, 1.75);
                break;
            }
            case "fade":
            {
                var c = Solid(192, 132, 252); // Violet
                AddPath("M3.5,17.5 C7.5,17.5 9.5,6.5 12,6.5 C14.5,6.5 16.5,17.5 20.5,17.5", c, 1.95);
                AddLine(3.5, 19.5, 20.5, 19.5, c, 1.6);
                break;
            }
            case "normalize":
            {
                var c = Solid(52, 211, 153); // Emerald
                AddLine(4.5, 6.5, 19.5, 6.5, c, 1.8);
                AddLine(7.0, 18.0, 7.0, 11.2, c, 2.0);
                AddLine(12.0, 18.0, 12.0, 8.8, c, 2.0);
                AddLine(17.0, 18.0, 17.0, 10.6, c, 2.0);
                break;
            }
            case "export":
            {
                var c = Solid(52, 211, 153); // Emerald
                AddLine(12, 4.2, 12, 15.0, c, 1.95);
                AddPath("M8.2,11.2 L12,15.2 L15.8,11.2", c, 1.95);
                AddPath("M4.8,16.5 V19 A1.5,1.5 0 0 0 6.3,20.5 H17.7 A1.5,1.5 0 0 0 19.2,19 V16.5", c, 1.95);
                break;
            }
            case "stop":
            {
                var c = Solid(248, 113, 113); // Coral red
                AddRect(6.2, 6.2, 11.6, 11.6, 2.6, c, 2.0);
                break;
            }
            case "pause":
            {
                var c = Solid(96, 165, 250); // Azure blue
                AddRect(6.8, 5.2, 3.6, 13.6, 1.2, c, 1.95);
                AddRect(13.6, 5.2, 3.6, 13.6, 1.2, c, 1.95);
                break;
            }
            case "previous":
            {
                var c = Solid(96, 165, 250); // Azure blue
                AddLine(6.2, 5.5, 6.2, 18.5, c, 2.0);
                AddPath("M18.2,5.6 L8.8,12 L18.2,18.4 Z", c, 1.95);
                break;
            }
            case "next":
            {
                var c = Solid(96, 165, 250); // Azure blue
                AddLine(17.8, 5.5, 17.8, 18.5, c, 2.0);
                AddPath("M5.8,5.6 L15.2,12 L5.8,18.4 Z", c, 1.95);
                break;
            }
        }

        return new Viewbox
        {
            Width = s,
            Height = s,
            Stretch = Stretch.Uniform,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Child = canvas
        };
    }

    public static FrameworkElement CreateOutlineForKind(FluentIconKind kind, double size = 18)
    {
        return kind switch
        {
            FluentIconKind.Home => CreateOutlineNavIcon("home", size),
            FluentIconKind.AlbumGrid => CreateOutlineNavIcon("albums", size),
            FluentIconKind.RecentList => CreateOutlineNavIcon("songs", size),
            FluentIconKind.MusicHero => CreateOutlineNavIcon("favorites", size),
            FluentIconKind.NowPlaying or FluentIconKind.Play => CreateOutlineNavIcon("playing", size),
            FluentIconKind.Pause => CreateOutlineNavIcon("pause", size),
            FluentIconKind.Stop => CreateOutlineNavIcon("stop", size),
            FluentIconKind.Previous => CreateOutlineNavIcon("previous", size),
            FluentIconKind.Next => CreateOutlineNavIcon("next", size),
            FluentIconKind.ModeShuffle => CreateOutlineNavIcon("shuffle", size),
            FluentIconKind.AudioEditor or FluentIconKind.Eq => CreateOutlineNavIcon("editor", size),
            FluentIconKind.DspEffects or FluentIconKind.Rack => CreateOutlineNavIcon("dsp", size),
            FluentIconKind.FormatConverter => CreateOutlineNavIcon("converter", size),
            FluentIconKind.Settings => CreateOutlineNavIcon("settings", size),
            FluentIconKind.Volume or FluentIconKind.DeviceAudio => CreateOutlineNavIcon("audio", size),
            FluentIconKind.FolderScan => CreateOutlineNavIcon("library", size),
            FluentIconKind.FileAdd => CreateOutlineNavIcon("file_add", size),
            FluentIconKind.Delete => CreateOutlineNavIcon("delete", size),
            FluentIconKind.RefreshReset => CreateOutlineNavIcon("backup", size),
            FluentIconKind.Save => CreateOutlineNavIcon("export", size),
            FluentIconKind.LyricsImport => CreateOutlineNavIcon("lyrics", size),
            FluentIconKind.DiagnosticLog => CreateOutlineNavIcon("repair", size),
            FluentIconKind.Wallpaper or FluentIconKind.ModeClassic => CreateOutlineNavIcon("appearance", size),
            FluentIconKind.Spatial or FluentIconKind.Dynamics => CreateOutlineNavIcon("fade", size),
            FluentIconKind.VstPlugin => CreateOutlineNavIcon("dsp", size),
            _ => Create(kind, size)
        };
    }

    public static void SetButtonOutlineIcon(ButtonBase? btn, string outlineKey, string? label = null, double iconSize = 18)
    {
        if (btn == null) return;
        var icon = CreateOutlineNavIcon(outlineKey, iconSize);
        if (string.IsNullOrWhiteSpace(label))
        {
            btn.Content = icon;
        }
        else
        {
            var sp = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 6,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            sp.Children.Add(icon);
            sp.Children.Add(new TextBlock
            {
                Text = label,
                FontSize = iconSize <= 16 ? 11 : 12,
                VerticalAlignment = VerticalAlignment.Center,
                FontWeight = FontWeights.Medium
            });
            btn.Content = sp;
            btn.FontSize = iconSize <= 16 ? 11 : 12;
        }
    }

    private static string? MapButtonToOutlineOverrideKey(string? text, string? glyph, string? tooltip)
    {
        if (glyph == "\uE7A7") return "undo";
        if (glyph == "\uE7A6") return "redo";
        string combined = $"{text} {tooltip}".Trim();
        if (string.IsNullOrWhiteSpace(combined)) return null;
        if (combined.Contains("撤销") || combined.Contains("Undo", StringComparison.OrdinalIgnoreCase)) return "undo";
        if (combined.Contains("重做") || combined.Contains("Redo", StringComparison.OrdinalIgnoreCase)) return "redo";
        if (combined.Contains("剪辑") || combined.Contains("Trim", StringComparison.OrdinalIgnoreCase) || combined.Contains("Cut", StringComparison.OrdinalIgnoreCase)) return "cut";
        if (combined.Contains("删除") || combined.Contains("Delete", StringComparison.OrdinalIgnoreCase)) return "delete";
        if (combined.Contains("淡入淡出") || combined.Contains("Fade", StringComparison.OrdinalIgnoreCase)) return "fade";
        if (combined.Contains("标准化") || combined.Contains("Normalize", StringComparison.OrdinalIgnoreCase)) return "normalize";
        if (combined.Contains("导出") || combined.Contains("Export", StringComparison.OrdinalIgnoreCase)) return "export";
        if (combined.Contains("应用 DSP") || combined.Contains("Apply DSP", StringComparison.OrdinalIgnoreCase)) return "dsp";
        if (combined.Contains("载入当前") || combined.Contains("Load Current", StringComparison.OrdinalIgnoreCase)) return "playing";
        return null;
    }
}
