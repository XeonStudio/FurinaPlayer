using System;
using FurinaPlayer.Audio.Dsp;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using SkiaSharp;
using SkiaSharp.Views.Windows;
using Windows.Foundation;
using Windows.UI;

namespace FurinaPlayer.UI.Controls;

public sealed partial class NeoverbWorkbenchControl
{
	private KnobHandle CreateArcKnob(
		string label,
		double min,
		double max,
		double defaultVal,
		Color accent,
		Func<double> getter,
		Action<double> setter,
		Func<double, string> formatter,
		double step = 0.0,
		double diameter = 48.0)
	{
		var canvas = new SKXamlCanvas { Width = diameter, Height = diameter };
		var labelTb = new TextBlock
		{
			Text = label,
			FontSize = 10.5,
			Foreground = new SolidColorBrush(TextSecondary),
			HorizontalAlignment = HorizontalAlignment.Center
		};

		var container = new Grid { HorizontalAlignment = HorizontalAlignment.Center };
		container.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		container.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		Grid.SetRow(canvas, 0);
		Grid.SetRow(labelTb, 1);
		container.Children.Add(canvas);
		container.Children.Add(labelTb);

		bool dragging = false;
		double dragStartY = 0;
		double dragStartVal = defaultVal;

		canvas.PaintSurface += (_, e) =>
		{
			var c = e.Surface.Canvas;
			int w = e.Info.Width;
			int h = e.Info.Height;
			c.Clear(SKColors.Transparent);
			if (w <= 8 || h <= 8) return;

			double val = Math.Clamp(getter(), min, max);
			float norm = (float)((val - min) / Math.Max(1e-9, max - min));
			float cx = w * 0.5f;
			float cy = h * 0.5f;
			float r = Math.Min(w, h) * 0.5f - 4.5f;
			var rect = new SKRect(cx - r, cy - r, cx + r, cy + r);

			// Inner dark disc
			using var fillPaint = new SKPaint { IsAntialias = true, Color = new SKColor(18, 20, 25, 255) };
			c.DrawCircle(cx, cy, r - 2.5f, fillPaint);

			// Track arc (135 deg -> +270 deg sweep)
			using var trackPaint = new SKPaint
			{
				IsAntialias = true,
				Style = SKPaintStyle.Stroke,
				StrokeWidth = 3.2f,
				StrokeCap = SKStrokeCap.Round,
				Color = new SKColor(66, 72, 86, 220)
			};
			c.DrawArc(rect, 135f, 270f, false, trackPaint);

			// Active colored arc
			if (norm > 0.002f)
			{
				using var arcPaint = new SKPaint
				{
					IsAntialias = true,
					Style = SKPaintStyle.Stroke,
					StrokeWidth = 3.4f,
					StrokeCap = SKStrokeCap.Round,
					Color = new SKColor(accent.R, accent.G, accent.B, 255)
				};
				c.DrawArc(rect, 135f, 270f * norm, false, arcPaint);
			}

			// Center value text
			string txt = formatter(val);
			using var textPaint = new SKPaint
			{
				IsAntialias = true,
				Color = new SKColor(238, 242, 250, 255),
				TextSize = Math.Max(10f, r * 0.52f),
				TextAlign = SKTextAlign.Center,
				Typeface = SKTypeface.FromFamilyName("Segoe UI", SKFontStyle.Bold)
			};
			var fm = textPaint.FontMetrics;
			float textY = cy - (fm.Ascent + fm.Descent) * 0.5f;
			c.DrawText(txt, cx, textY, textPaint);
		};

		canvas.PointerPressed += (_, e) =>
		{
			dragging = true;
			dragStartY = e.GetCurrentPoint(canvas).Position.Y;
			dragStartVal = Math.Clamp(getter(), min, max);
			canvas.CapturePointer(e.Pointer);
			e.Handled = true;
		};
		canvas.PointerMoved += (_, e) =>
		{
			if (!dragging) return;
			double dy = dragStartY - e.GetCurrentPoint(canvas).Position.Y;
			double span = max - min;
			double next = Math.Clamp(dragStartVal + (dy / 130.0) * span, min, max);
			if (step > 0.0) next = Math.Round(next / step) * step;
			setter(Math.Clamp(next, min, max));
			canvas.Invalidate();
			e.Handled = true;
		};
		canvas.PointerReleased += (_, e) =>
		{
			dragging = false;
			try { canvas.ReleasePointerCapture(e.Pointer); } catch { }
		};
		canvas.PointerWheelChanged += (_, e) =>
		{
			double delta = e.GetCurrentPoint(canvas).Properties.MouseWheelDelta / 120.0;
			double inc = step > 0 ? step : (max - min) * 0.025;
			double next = Math.Clamp(getter() + delta * inc, min, max);
			setter(next);
			canvas.Invalidate();
			e.Handled = true;
		};
		canvas.DoubleTapped += (_, _) =>
		{
			setter(defaultVal);
			canvas.Invalidate();
		};

		var handle = new KnobHandle
		{
			Container = container,
			Canvas = canvas,
			Refresh = () => canvas.Invalidate()
		};
		_syncActions.Add(handle.Refresh);
		return handle;
	}

	private ToneBoxHandle CreateToneCurveBox(
		string label,
		Color accent,
		double min,
		double max,
		double defaultVal,
		bool withSubSlider,
		Func<double> getter,
		Action<double> setter,
		Func<double, string> formatter,
		bool isLowpass)
	{
		var stack = new StackPanel { Spacing = 4, VerticalAlignment = VerticalAlignment.Center };
		var canvas = new SKXamlCanvas { Height = 36, MinWidth = 76 };
		var box = new Border
		{
			Background = new SolidColorBrush(Color.FromArgb(255, 16, 18, 22)),
			BorderBrush = new SolidColorBrush(Color.FromArgb(255, 58, 64, 78)),
			BorderThickness = new Thickness(1),
			CornerRadius = new CornerRadius(3),
			Child = canvas
		};
		stack.Children.Add(box);

		Slider? subSlider = null;
		if (withSubSlider)
		{
			subSlider = new Slider
			{
				Minimum = min,
				Maximum = max,
				Value = defaultVal,
				Height = 20,
				Margin = new Thickness(0, -6, 0, -6),
				Foreground = new SolidColorBrush(accent)
			};
			subSlider.ValueChanged += (_, e) =>
			{
				if (_suppressEvents) return;
				setter(e.NewValue);
				canvas.Invalidate();
			};
			stack.Children.Add(subSlider);
		}

		stack.Children.Add(new TextBlock
		{
			Text = label,
			FontSize = 10.5,
			Foreground = new SolidColorBrush(TextSecondary),
			HorizontalAlignment = HorizontalAlignment.Center
		});

		bool dragging = false;
		double dragStartX = 0;
		double dragStartVal = defaultVal;

		double ToNorm(double v)
		{
			if (isLowpass)
			{
				double lMin = Math.Log10(Math.Max(1.0, min));
				double lMax = Math.Log10(Math.Max(1.0, max));
				return Math.Clamp((Math.Log10(Math.Clamp(v, min, max)) - lMin) / Math.Max(1e-6, lMax - lMin), 0.0, 1.0);
			}
			return Math.Clamp((v - min) / Math.Max(1e-6, max - min), 0.0, 1.0);
		}

		double FromNorm(double n)
		{
			double clamped = Math.Clamp(n, 0.0, 1.0);
			if (isLowpass)
			{
				double lMin = Math.Log10(Math.Max(1.0, min));
				double lMax = Math.Log10(Math.Max(1.0, max));
				return Math.Pow(10.0, lMin + clamped * (lMax - lMin));
			}
			return min + clamped * (max - min);
		}

		canvas.PaintSurface += (_, e) =>
		{
			var c = e.Surface.Canvas;
			float w = e.Info.Width;
			float h = e.Info.Height;
			c.Clear(SKColors.Transparent);
			if (w <= 8 || h <= 6) return;

			double val = getter();
			float n = (float)ToNorm(val);

			using var path = new SKPath();
			if (isLowpass)
			{
				float cutX = Math.Clamp(n * (w - 8f) + 4f, 6f, w - 4f);
				path.MoveTo(0f, h);
				path.LineTo(0f, 6f);
				path.LineTo(Math.Max(0f, cutX - 16f), 6f);
				path.QuadTo(cutX, 6f, cutX + 10f, h);
				path.Close();
			}
			else
			{
				// Crossover tilt curve: left bass ratio vs right high ratio
				float leftY = Math.Clamp(h * (0.78f - n * 0.56f), 5f, h - 4f);
				float rightY = Math.Clamp(h * (0.22f + n * 0.56f), 5f, h - 4f);
				path.MoveTo(0f, h);
				path.LineTo(0f, leftY);
				path.CubicTo(w * 0.45f, leftY, w * 0.55f, rightY, w, rightY);
				path.LineTo(w, h);
				path.Close();
			}

			using var fill = new SKPaint { IsAntialias = true, Color = new SKColor(accent.R, accent.G, accent.B, 72) };
			c.DrawPath(path, fill);
			using var stroke = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 1.6f, Color = new SKColor(accent.R, accent.G, accent.B, 235) };
			c.DrawPath(path, stroke);

			using var txtPaint = new SKPaint
			{
				IsAntialias = true,
				Color = new SKColor(238, 242, 250, 255),
				TextSize = 11.5f,
				TextAlign = SKTextAlign.Center,
				Typeface = SKTypeface.FromFamilyName("Segoe UI", SKFontStyle.Bold)
			};
			var fm = txtPaint.FontMetrics;
			c.DrawText(formatter(val), w * 0.5f, h * 0.5f - (fm.Ascent + fm.Descent) * 0.5f, txtPaint);
		};

		canvas.PointerPressed += (_, e) =>
		{
			dragging = true;
			dragStartX = e.GetCurrentPoint(canvas).Position.X;
			dragStartVal = getter();
			canvas.CapturePointer(e.Pointer);
			e.Handled = true;
		};
		canvas.PointerMoved += (_, e) =>
		{
			if (!dragging) return;
			double dx = e.GetCurrentPoint(canvas).Position.X - dragStartX;
			double next = FromNorm(ToNorm(dragStartVal) + dx / 110.0);
			setter(next);
			if (subSlider != null)
			{
				bool prev = _suppressEvents;
				_suppressEvents = true;
				subSlider.Value = next;
				_suppressEvents = prev;
			}
			canvas.Invalidate();
			e.Handled = true;
		};
		canvas.PointerReleased += (_, e) =>
		{
			dragging = false;
			try { canvas.ReleasePointerCapture(e.Pointer); } catch { }
		};
		canvas.DoubleTapped += (_, _) =>
		{
			setter(defaultVal);
			if (subSlider != null)
			{
				bool prev = _suppressEvents;
				_suppressEvents = true;
				subSlider.Value = defaultVal;
				_suppressEvents = prev;
			}
			canvas.Invalidate();
		};

		var handle = new ToneBoxHandle
		{
			Container = stack,
			Canvas = canvas,
			SubSlider = subSlider,
			Refresh = () =>
			{
				if (subSlider != null) subSlider.Value = getter();
				canvas.Invalidate();
			}
		};
		_syncActions.Add(handle.Refresh);
		return handle;
	}

	private FaderHandle CreateVerticalFader(
		string label,
		double min,
		double max,
		double defaultVal,
		bool isLevelMeter,
		Func<double> getter,
		Action<double> setter,
		Func<double, string> formatter)
	{
		var stack = new StackPanel { Spacing = 4, HorizontalAlignment = HorizontalAlignment.Center };
		var canvas = new SKXamlCanvas { Width = 54, Height = 126 };
		var valTb = new TextBlock
		{
			Text = formatter(defaultVal),
			FontSize = 10.5,
			Foreground = new SolidColorBrush(TextPrimary),
			HorizontalAlignment = HorizontalAlignment.Center
		};
		var lblTb = new TextBlock
		{
			Text = label,
			FontSize = 10.5,
			Foreground = new SolidColorBrush(TextSecondary),
			HorizontalAlignment = HorizontalAlignment.Center
		};
		stack.Children.Add(canvas);
		stack.Children.Add(lblTb);
		stack.Children.Add(valTb);

		bool dragging = false;

		canvas.PaintSurface += (_, e) =>
		{
			var c = e.Surface.Canvas;
			float w = e.Info.Width;
			float h = e.Info.Height;
			c.Clear(SKColors.Transparent);
			if (w <= 8 || h <= 20) return;

			double val = Math.Clamp(getter(), min, max);
			float norm = (float)((val - min) / Math.Max(1e-9, max - min));
			float cx = w * 0.5f;
			float top = 10f;
			float bot = h - 10f;
			float trackH = bot - top;
			float thumbY = bot - norm * trackH;

			// Base slot
			using var slotPaint = new SKPaint { IsAntialias = true, Color = new SKColor(58, 64, 76, 220), StrokeWidth = 4.5f, StrokeCap = SKStrokeCap.Round };
			c.DrawLine(cx, top, cx, bot, slotPaint);

			if (isLevelMeter)
			{
				// Live stereo output peak bar behind Level fader
				float peak = Math.Max(_processor?.LastOutPeakL ?? 0f, _processor?.LastOutPeakR ?? 0f);
				float db = peak <= 1e-4f ? -24f : (float)Math.Clamp(20.0 * Math.Log10(peak), -24.0, 6.0);
				float meterNorm = (db + 24f) / 30f;
				float mTop = bot - meterNorm * trackH;
				using var meterPaint = new SKPaint { IsAntialias = true, Color = new SKColor(56, 189, 248, 175), StrokeWidth = 4.5f, StrokeCap = SKStrokeCap.Round };
				c.DrawLine(cx - 8f, bot, cx - 8f, mTop, meterPaint);

				// 0 dB unity notch
				float zeroNorm = (float)((0.0 - min) / (max - min));
				float zeroY = bot - zeroNorm * trackH;
				using var tickPaint = new SKPaint { Color = new SKColor(156, 165, 181, 180), StrokeWidth = 1.2f };
				c.DrawLine(cx - 10f, zeroY, cx + 10f, zeroY, tickPaint);
			}
			else
			{
				// Glowing white active fill for Dry/Wet
				using var activePaint = new SKPaint { IsAntialias = true, Color = new SKColor(238, 242, 248, 255), StrokeWidth = 4.5f, StrokeCap = SKStrokeCap.Round };
				c.DrawLine(cx, bot, cx, thumbY, activePaint);
			}

			// Circular studio thumb
			using var thumbFill = new SKPaint { IsAntialias = true, Color = new SKColor(236, 240, 248, 255) };
			c.DrawCircle(cx, thumbY, 6.2f, thumbFill);
			using var thumbDot = new SKPaint { IsAntialias = true, Color = new SKColor(24, 28, 34, 255) };
			c.DrawCircle(cx, thumbY, 1.8f, thumbDot);
		};

		void UpdateFromY(double y)
		{
			double h = Math.Max(30.0, canvas.ActualHeight);
			double norm = Math.Clamp(1.0 - (y - 10.0) / Math.Max(10.0, h - 20.0), 0.0, 1.0);
			double next = min + norm * (max - min);
			setter(next);
			valTb.Text = formatter(next);
			canvas.Invalidate();
		}

		canvas.PointerPressed += (_, e) =>
		{
			dragging = true;
			canvas.CapturePointer(e.Pointer);
			UpdateFromY(e.GetCurrentPoint(canvas).Position.Y);
			e.Handled = true;
		};
		canvas.PointerMoved += (_, e) =>
		{
			if (!dragging) return;
			UpdateFromY(e.GetCurrentPoint(canvas).Position.Y);
			e.Handled = true;
		};
		canvas.PointerReleased += (_, e) =>
		{
			dragging = false;
			try { canvas.ReleasePointerCapture(e.Pointer); } catch { }
		};
		canvas.DoubleTapped += (_, _) =>
		{
			setter(defaultVal);
			valTb.Text = formatter(defaultVal);
			canvas.Invalidate();
		};

		var handle = new FaderHandle
		{
			Container = stack,
			Canvas = canvas,
			Refresh = () =>
			{
				valTb.Text = formatter(Math.Clamp(getter(), min, max));
				canvas.Invalidate();
			}
		};
		_syncActions.Add(handle.Refresh);
		return handle;
	}

	private static void PaintOrbitalBadge(object? sender, SKPaintSurfaceEventArgs e)
	{
		var c = e.Surface.Canvas;
		float w = e.Info.Width;
		float h = e.Info.Height;
		c.Clear(SKColors.Transparent);
		if (w <= 4 || h <= 4) return;

		using var bgGrad = SKShader.CreateLinearGradient(
			new SKPoint(0, 0), new SKPoint(w, h),
			new[] { new SKColor(236, 72, 153, 255), new SKColor(99, 102, 241, 255), new SKColor(56, 189, 248, 255) },
			new[] { 0f, 0.55f, 1f }, SKShaderTileMode.Clamp);
		using var bgPaint = new SKPaint { IsAntialias = true, Shader = bgGrad };
		c.DrawRoundRect(new SKRoundRect(new SKRect(0, 0, w, h), 5f, 5f), bgPaint);

		using var ringPaint = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, Color = new SKColor(255, 255, 255, 210) };
		float cx = w * 0.5f;
		float cy = h * 0.52f;
		for (int i = 0; i < 4; i++)
		{
			c.DrawCircle(cx, cy - i * 1.2f, 5f + i * 2.5f, ringPaint);
		}
	}

	private void OnBlendPadPaint(object? sender, SKPaintSurfaceEventArgs e)
	{
		var canvas = e.Surface.Canvas;
		float w = e.Info.Width;
		float h = e.Info.Height;
		canvas.Clear(SKColors.Transparent);
		if (w <= 10 || h <= 10) return;

		SKPoint top = new(w * 0.5f, 16f);
		SKPoint bl = new(w * 0.14f, h - 18f);
		SKPoint br = new(w * 0.86f, h - 18f);

		using var triPath = new SKPath();
		triPath.MoveTo(top);
		triPath.QuadTo(w * 0.18f, h * 0.44f, bl.X, bl.Y);
		triPath.QuadTo(w * 0.5f, h - 4f, br.X, br.Y);
		triPath.QuadTo(w * 0.82f, h * 0.44f, top.X, top.Y);
		triPath.Close();

		using (var p = new SKPaint { IsAntialias = true })
		{
			p.Shader = SKShader.CreateRadialGradient(top, h * 0.85f, new[] { new SKColor(14, 165, 233, 185), new SKColor(14, 165, 233, 8) }, null, SKShaderTileMode.Clamp);
			canvas.DrawPath(triPath, p);
			p.Shader = SKShader.CreateRadialGradient(bl, w * 0.65f, new[] { new SKColor(217, 70, 239, 175), new SKColor(217, 70, 239, 8) }, null, SKShaderTileMode.Clamp);
			canvas.DrawPath(triPath, p);
			p.Shader = SKShader.CreateRadialGradient(br, w * 0.65f, new[] { new SKColor(244, 63, 94, 175), new SKColor(244, 63, 94, 8) }, null, SKShaderTileMode.Clamp);
			canvas.DrawPath(triPath, p);
		}

		// Concentric guide curves matching Neoverb's Blend Pad
		using var ringPaint = new SKPaint { Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f, IsAntialias = true, Color = new SKColor(255, 255, 255, 42) };
		canvas.DrawPath(triPath, ringPaint);

		double bx = _processor?.BlendX ?? 0.5;
		double by = _processor?.BlendY ?? 0.45;
		float px = (float)(bl.X + (br.X - bl.X) * bx);
		px = (float)(top.X * (1.0 - by) + px * by);
		float py = (float)(top.Y * (1.0 - by) + bl.Y * by);

		using var glowPaint = new SKPaint { IsAntialias = true, Color = new SKColor(255, 255, 255, 58) };
		canvas.DrawCircle(px, py, 18f, glowPaint);
		using var puckPaint = new SKPaint { IsAntialias = true, Color = new SKColor(225, 110, 140, 235) };
		canvas.DrawCircle(px, py, 10f, puckPaint);
		using var puckRing = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, Color = SKColors.White };
		canvas.DrawCircle(px, py, 10f, puckRing);
	}

	private void OnBlendPadPointerPressed(object sender, PointerRoutedEventArgs e)
	{
		_draggingPad = true;
		_blendPadCanvas.CapturePointer(e.Pointer);
		UpdatePadFromPointer(e.GetCurrentPoint(_blendPadCanvas).Position);
		e.Handled = true;
	}

	private void OnBlendPadPointerMoved(object sender, PointerRoutedEventArgs e)
	{
		if (!_draggingPad) return;
		UpdatePadFromPointer(e.GetCurrentPoint(_blendPadCanvas).Position);
		e.Handled = true;
	}

	private void OnBlendPadPointerReleased(object sender, PointerRoutedEventArgs e)
	{
		_draggingPad = false;
		try { _blendPadCanvas.ReleasePointerCapture(e.Pointer); } catch { }
	}

	private void UpdatePadFromPointer(Point pt)
	{
		if (_processor == null || _blendPadCanvas.ActualWidth <= 10 || _blendPadCanvas.ActualHeight <= 10) return;
		double w = _blendPadCanvas.ActualWidth;
		double h = _blendPadCanvas.ActualHeight;
		double by = Math.Clamp((pt.Y - 16.0) / Math.Max(20.0, h - 34.0), 0.0, 1.0);
		double spanHalf = Math.Max(0.06, by * 0.36);
		double normX = Math.Clamp(pt.X / w, 0.5 - spanHalf, 0.5 + spanHalf);
		double bx = by < 0.02 ? 0.5 : Math.Clamp((normX - (0.5 - spanHalf)) / (2.0 * spanHalf), 0.0, 1.0);

		_processor.BlendX = bx;
		_processor.BlendY = by;
		UpdateWeightReadouts();
		_blendPadCanvas.Invalidate();
		NotifyChanged("Blend Pad");
	}

	private void OnModPadPaint(object? sender, SKPaintSurfaceEventArgs e)
	{
		var c = e.Surface.Canvas;
		float w = e.Info.Width;
		float h = e.Info.Height;
		c.Clear(SKColors.Transparent);
		if (w <= 12 || h <= 12) return;

		// Dotted grid matching Neoverb Mod XY Pad
		using var dotPaint = new SKPaint { IsAntialias = true, Color = new SKColor(96, 104, 120, 140) };
		for (int gx = 1; gx <= 9; gx++)
		{
			for (int gy = 1; gy <= 8; gy++)
			{
				c.DrawCircle(w * gx / 10f, h * gy / 9f, 1.1f, dotPaint);
			}
		}

		using var axisPaint = new SKPaint { IsAntialias = true, Color = new SKColor(148, 163, 184, 190), TextSize = 9.5f, TextAlign = SKTextAlign.Center };
		c.DrawText("R", w * 0.5f, h - 4f, axisPaint);
		c.DrawText("D", w - 7f, h * 0.52f, axisPaint);

		double rateNorm = Math.Clamp(((_processor?.ModRateHz ?? 0.48) - 0.05) / 4.95, 0.0, 1.0);
		double depthNorm = Math.Clamp((_processor?.ModDepthPct ?? 25.0) / 100.0, 0.0, 1.0);
		float px = (float)(12.0 + rateNorm * (w - 24.0));
		float py = (float)((h - 12.0) - depthNorm * (h - 24.0));

		using var puckRing = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, Color = SKColors.White };
		c.DrawCircle(px, py, 7.5f, puckRing);
	}

	private void OnModPadPointerPressed(object sender, PointerRoutedEventArgs e)
	{
		_draggingMod = true;
		_modPadCanvas.CapturePointer(e.Pointer);
		UpdateModFromPointer(e.GetCurrentPoint(_modPadCanvas).Position);
		e.Handled = true;
	}

	private void OnModPadPointerMoved(object sender, PointerRoutedEventArgs e)
	{
		if (!_draggingMod) return;
		UpdateModFromPointer(e.GetCurrentPoint(_modPadCanvas).Position);
		e.Handled = true;
	}

	private void OnModPadPointerReleased(object sender, PointerRoutedEventArgs e)
	{
		_draggingMod = false;
		try { _modPadCanvas.ReleasePointerCapture(e.Pointer); } catch { }
	}

	private void UpdateModFromPointer(Point pt)
	{
		if (_processor == null || _modPadCanvas.ActualWidth <= 10 || _modPadCanvas.ActualHeight <= 10) return;
		double w = _modPadCanvas.ActualWidth;
		double h = _modPadCanvas.ActualHeight;
		double nx = Math.Clamp((pt.X - 10.0) / Math.Max(10.0, w - 20.0), 0.0, 1.0);
		double ny = Math.Clamp(1.0 - (pt.Y - 10.0) / Math.Max(10.0, h - 20.0), 0.0, 1.0);

		_processor.ModRateHz = Math.Round((0.05 + nx * 4.95) * 100.0) / 100.0;
		_processor.ModDepthPct = Math.Round(ny * 100.0);
		UpdateModModeButtons();
		_modPadCanvas.Invalidate();
		NotifyChanged("Mod XY Pad");
	}

	private static float FreqToX(double hz, float width)
	{
		double logMin = Math.Log10(20.0);
		double logMax = Math.Log10(20000.0);
		double n = Math.Clamp((Math.Log10(Math.Clamp(hz, 20.0, 20000.0)) - logMin) / (logMax - logMin), 0.0, 1.0);
		return (float)(n * width);
	}

	private static double XToFreq(double x, double width)
	{
		double logMin = Math.Log10(20.0);
		double logMax = Math.Log10(20000.0);
		double n = Math.Clamp(x / Math.Max(1.0, width), 0.0, 1.0);
		return Math.Pow(10.0, logMin + n * (logMax - logMin));
	}

	private static float DbToY(double db, float height)
	{
		// +12 top -> -24 bottom
		double n = Math.Clamp((12.0 - db) / 36.0, 0.0, 1.0);
		return (float)(6.0 + n * (height - 20.0));
	}

	private static double YToDb(double y, double height)
	{
		double n = Math.Clamp((y - 6.0) / Math.Max(10.0, height - 20.0), 0.0, 1.0);
		return 12.0 - n * 36.0;
	}

	private void OnEqCanvasPaint(object? sender, SKPaintSurfaceEventArgs e)
	{
		var c = e.Surface.Canvas;
		float w = e.Info.Width;
		float h = e.Info.Height;
		c.Clear(new SKColor(18, 20, 25, 255));
		if (w <= 20 || h <= 20) return;

		// Vertical frequency grid lines (100, 300, 1k, 3k, 10k)
		using var gridPaint = new SKPaint { Color = new SKColor(52, 58, 70, 150), StrokeWidth = 1f };
		using var lblPaint = new SKPaint { IsAntialias = true, Color = new SKColor(126, 134, 150, 210), TextSize = 10f };
		foreach (var (hz, lbl) in new[] { (20.0, "Hz"), (100.0, "100"), (300.0, "300"), (1000.0, "1k"), (3000.0, "3k"), (10000.0, "10k") })
		{
			float gx = FreqToX(hz, w);
			if (hz > 25) c.DrawLine(gx, 0, gx, h, gridPaint);
			c.DrawText(lbl, Math.Min(gx + 3f, w - 26f), h - 4f, lblPaint);
		}

		// Horizontal dB lines (+12, 0, -6, -24)
		foreach (var (db, lbl) in new[] { (12.0, "12"), (0.0, "0"), (-6.0, "-6"), (-24.0, "-24") })
		{
			float gy = DbToY(db, h);
			c.DrawLine(0, gy, w, gy, gridPaint);
			c.DrawText(lbl, w - 22f, Math.Max(11f, gy + 3f), lblPaint);
		}

		// Live spectrum & masking flash overlay
		if (_processor != null && _showSpectrum && _processor.Enabled)
		{
			var spec = _activeEqTab == 1 ? _processor.WetSpectrumDb : _processor.DrySpectrumDb;
			using var specPath = new SKPath();
			specPath.MoveTo(0, h);
			for (int k = 0; k < 32; k++)
			{
				float sx = k / 31f * w;
				float norm = Math.Clamp((spec[k] + 72f) / 72f, 0f, 1f);
				float sy = h - norm * (h * 0.72f);
				specPath.LineTo(sx, sy);
			}
			specPath.LineTo(w, h);
			specPath.Close();
			using var specPaint = new SKPaint { IsAntialias = true, Color = new SKColor(148, 163, 184, 34) };
			c.DrawPath(specPath, specPaint);

			if (_activeEqTab == 1 && _processor.MaskingMeterEnabled)
			{
				for (int k = 0; k < 31; k++)
				{
					float m = _processor.MaskingEnergy[k];
					if (m > 0.14f)
					{
						float x0 = k / 31f * w;
						float x1 = (k + 1) / 31f * w;
						byte a = (byte)Math.Clamp((int)(m * 75f), 0, 80);
						using var flash = new SKPaint { Color = new SKColor(255, 255, 255, a) };
						c.DrawRect(x0, 0, x1 - x0, h, flash);
					}
				}
			}
		}

		// Combined frequency response curve
		bool isRev = _activeEqTab == 1;
		using var curvePath = new SKPath();
		const int steps = 110;
		for (int i = 0; i <= steps; i++)
		{
			float x = (float)i / steps * w;
			double hz = XToFreq(x, w);
			double mag = _processor?.EvaluateEqMagnitudeDb(isRev, hz) ?? 0.0;
			float y = DbToY(mag, h);
			if (i == 0) curvePath.MoveTo(x, y);
			else curvePath.LineTo(x, y);
		}
		bool eqOn = _processor == null || (isRev ? _processor.ReverbEqEnabled : _processor.PreEqEnabled);
		using var curvePaint = new SKPaint
		{
			IsAntialias = true,
			Style = SKPaintStyle.Stroke,
			StrokeWidth = 2.0f,
			Color = eqOn ? new SKColor(226, 232, 240, 235) : new SKColor(100, 110, 128, 140)
		};
		c.DrawPath(curvePath, curvePaint);

		// 3 draggable EQ band nodes
		if (_processor != null)
		{
			var freqs = isRev ? _processor.ReverbEqFreqs : _processor.PreEqFreqs;
			var gains = isRev ? _processor.ReverbEqGainsDb : _processor.PreEqGainsDb;
			var shapes = isRev ? _processor.ReverbEqShapes : _processor.PreEqShapes;

			for (int b = 0; b < 3; b++)
			{
				float nx = FreqToX(freqs[b], w);
				double dispDb = (shapes[b] == NeoverbEqShape.HighPass || shapes[b] == NeoverbEqShape.LowPass) ? 0.0 : gains[b];
				float ny = DbToY(dispDb, h);
				bool sel = b == _selectedEqBand;

				using var fill = new SKPaint { IsAntialias = true, Color = sel ? new SKColor(56, 189, 248, 95) : new SKColor(25, 28, 34, 210) };
				c.DrawCircle(nx, ny, sel ? 8.5f : 7f, fill);
				using var ring = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = sel ? 2.2f : 1.6f, Color = SKColors.White };
				c.DrawCircle(nx, ny, sel ? 8.5f : 7f, ring);
			}
		}
	}

	private void OnEqPointerPressed(object sender, PointerRoutedEventArgs e)
	{
		if (_processor == null || _eqCanvas.ActualWidth <= 10 || _eqCanvas.ActualHeight <= 10) return;
		var pt = e.GetCurrentPoint(_eqCanvas).Position;
		double w = _eqCanvas.ActualWidth;
		double h = _eqCanvas.ActualHeight;
		bool isRev = _activeEqTab == 1;
		var freqs = isRev ? _processor.ReverbEqFreqs : _processor.PreEqFreqs;
		var gains = isRev ? _processor.ReverbEqGainsDb : _processor.PreEqGainsDb;
		var shapes = isRev ? _processor.ReverbEqShapes : _processor.PreEqShapes;

		int best = 0;
		double bestDist = double.MaxValue;
		for (int b = 0; b < 3; b++)
		{
			double nx = FreqToX(freqs[b], (float)w);
			double dispDb = (shapes[b] == NeoverbEqShape.HighPass || shapes[b] == NeoverbEqShape.LowPass) ? 0.0 : gains[b];
			double ny = DbToY(dispDb, (float)h);
			double dx = pt.X - nx;
			double dy = pt.Y - ny;
			double d = Math.Sqrt(dx * dx + dy * dy);
			if (d < bestDist) { bestDist = d; best = b; }
		}

		_selectedEqBand = best;
		_draggingEqBand = best;
		_eqCanvas.CapturePointer(e.Pointer);
		UpdateEqNodeFromPointer(pt);
		e.Handled = true;
	}

	private void OnEqPointerMoved(object sender, PointerRoutedEventArgs e)
	{
		if (_draggingEqBand < 0) return;
		UpdateEqNodeFromPointer(e.GetCurrentPoint(_eqCanvas).Position);
		e.Handled = true;
	}

	private void OnEqPointerReleased(object sender, PointerRoutedEventArgs e)
	{
		_draggingEqBand = -1;
		try { _eqCanvas.ReleasePointerCapture(e.Pointer); } catch { }
	}

	private void OnEqPointerWheelChanged(object sender, PointerRoutedEventArgs e)
	{
		if (_processor == null) return;
		double delta = e.GetCurrentPoint(_eqCanvas).Properties.MouseWheelDelta / 120.0;
		var qs = _activeEqTab == 1 ? _processor.ReverbEqQs : _processor.PreEqQs;
		qs[_selectedEqBand] = Math.Clamp(qs[_selectedEqBand] + delta * 0.15, 0.25, 8.0);
		UpdateEqTabAndShapeVisuals();
		_eqCanvas.Invalidate();
		NotifyChanged("EQ Band Q");
		e.Handled = true;
	}

	private void OnEqDoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
	{
		if (_processor == null) return;
		bool isRev = _activeEqTab == 1;
		var freqs = isRev ? _processor.ReverbEqFreqs : _processor.PreEqFreqs;
		var gains = isRev ? _processor.ReverbEqGainsDb : _processor.PreEqGainsDb;
		var qs = isRev ? _processor.ReverbEqQs : _processor.PreEqQs;
		double[] defFreq = isRev ? new[] { 140.0, 1800.0, 8200.0 } : new[] { 100.0, 1500.0, 9500.0 };
		freqs[_selectedEqBand] = defFreq[_selectedEqBand];
		gains[_selectedEqBand] = 0.0;
		qs[_selectedEqBand] = 0.7;
		UpdateEqTabAndShapeVisuals();
		_eqCanvas.Invalidate();
		NotifyChanged("Reset EQ Band");
	}

	private void UpdateEqNodeFromPointer(Point pt)
	{
		if (_processor == null || _draggingEqBand < 0 || _eqCanvas.ActualWidth <= 10 || _eqCanvas.ActualHeight <= 10) return;
		bool isRev = _activeEqTab == 1;
		var freqs = isRev ? _processor.ReverbEqFreqs : _processor.PreEqFreqs;
		var gains = isRev ? _processor.ReverbEqGainsDb : _processor.PreEqGainsDb;
		var shapes = isRev ? _processor.ReverbEqShapes : _processor.PreEqShapes;

		freqs[_draggingEqBand] = Math.Clamp(XToFreq(pt.X, _eqCanvas.ActualWidth), 20.0, 20000.0);
		if (shapes[_draggingEqBand] != NeoverbEqShape.HighPass && shapes[_draggingEqBand] != NeoverbEqShape.LowPass)
		{
			gains[_draggingEqBand] = Math.Clamp(Math.Round(YToDb(pt.Y, _eqCanvas.ActualHeight) * 2.0) / 2.0, -24.0, 12.0);
		}
		UpdateEqTabAndShapeVisuals();
		_eqCanvas.Invalidate();
		NotifyChanged("EQ Band Drag");
	}
}
