using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace MilkFrog
{
	public sealed class CompanionWindow : Window
	{
		private readonly CompanionCanvas canvas;

		private readonly DispatcherTimer timer = new DispatcherTimer(DispatcherPriority.Background);

		private readonly Stopwatch clock = Stopwatch.StartNew();

		private double last;

		public readonly CompanionFlock Flock;

		public CompanionWindow(PetWindow pet, Rect area)
		{
			base.Owner = pet;
			base.Title = "奶氏伙伴 · 桌面散步";
			base.WindowStyle = WindowStyle.None;
			base.ResizeMode = ResizeMode.NoResize;
			base.AllowsTransparency = true;
			base.Background = Brushes.Transparent;
			base.ShowInTaskbar = false;
			base.ShowActivated = false;
			base.Focusable = false;
			base.IsHitTestVisible = false;
			base.Topmost = pet.Topmost;
			base.Left = area.Left;
			base.Top = area.Top;
			base.Width = area.Width;
			base.Height = area.Height;
			Flock = new CompanionFlock(area, pet.Width, new Random());
			canvas = new CompanionCanvas(Flock, new CompanionFrameCache(pet));
			base.Content = canvas;
			EventHandler value = delegate
			{
				IntPtr handle = new WindowInteropHelper(this).Handle;
				SetWindowLong(handle, -20, GetWindowLong(handle, -20) | 0x20 | 0x80 | 0x8000000);
				HwndSource.FromHwnd(handle).AddHook(HitThrough);
			};
			base.SourceInitialized += value;
			timer.Interval = TimeSpan.FromMilliseconds(40.0);
			timer.Tick += delegate
			{
				double totalSeconds = clock.Elapsed.TotalSeconds;
				double dt = totalSeconds - last;
				last = totalSeconds;
				Flock.Update(dt);
				canvas.Time = totalSeconds;
				canvas.InvalidateVisual();
			};
			base.IsVisibleChanged += delegate
			{
				last = clock.Elapsed.TotalSeconds;
				if (base.IsVisible)
				{
					timer.Start();
				}
				else
				{
					timer.Stop();
				}
			};
			base.Closed += delegate
			{
				timer.Stop();
			};
		}

		public void RefreshArea(Rect area, double size)
		{
			base.Left = area.Left;
			base.Top = area.Top;
			base.Width = area.Width;
			base.Height = area.Height;
			Flock.Resize(area, size);
		}

		private static IntPtr HitThrough(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
		{
			switch (msg)
			{
			case 132:
				handled = true;
				return new IntPtr(-1);
			case 33:
				handled = true;
				return new IntPtr(3);
			default:
				return IntPtr.Zero;
			}
		}

		[DllImport("user32.dll")]
		private static extern int GetWindowLong(IntPtr hWnd, int index);

		[DllImport("user32.dll")]
		private static extern int SetWindowLong(IntPtr hWnd, int index, int value);
	}
}
