using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MilkFrog
{
    internal sealed class StickerOverlay : Window
    {
        // Outside the image: 3.5 DIP clearance, 1.5 DIP stroke, 1 DIP for edge rounding.
        const double Inset = 6;
        Rect requestedBounds = Rect.Empty;
        readonly Border outline = new Border {
            BorderBrush = new SolidColorBrush(Color.FromArgb(172, 219, 184, 72)),
            BorderThickness = new Thickness(1.5),
            Padding = new Thickness(3.5),
            Margin = new Thickness(1),
            CornerRadius = new CornerRadius(10)
        };
        readonly Image picture = new Image { Stretch = Stretch.Uniform, VerticalAlignment = VerticalAlignment.Bottom };
        [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr hwnd,int index);
        [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr hwnd,int index,int value);

        internal StickerOverlay(PetWindow pet)
        {
            Owner = pet;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            ResizeMode = ResizeMode.NoResize;
            Background = Brushes.Transparent;
            ShowInTaskbar = ShowActivated = Focusable = IsHitTestVisible = false;
            outline.Child = picture;
            Content = new Grid { Children = { outline } };
            RenderOptions.SetBitmapScalingMode(picture,BitmapScalingMode.HighQuality);
            SourceInitialized += delegate {
                var h = new WindowInteropHelper(this).Handle;
                // Transparent to pointer input, non-activating tool window.
                SetWindowLong(h,-20,GetWindowLong(h,-20) | 0x20 | 0x80 | 0x08000000);
            };
        }

        internal void Display(BitmapSource frame,double space)
        {
            var settings = ((PetWindow)Owner).Settings;
            // Shrink to fit the work area without changing the saved size or aspect ratio.
            var area = ((PetWindow)Owner).WorkArea();
            double gap = Math.Min(settings.StickerGap, Math.Max(0,space-46));
            double scale = Math.Min(settings.StickerSize / (double)Math.Max(frame.PixelWidth,frame.PixelHeight),
                                    (space-gap-2*Inset) / frame.PixelHeight);
            scale = Math.Min(scale,(area.Width-2*Inset)/frame.PixelWidth);
            double width = frame.PixelWidth * scale + 2 * Inset;
            double height = frame.PixelHeight * scale + 2 * Inset;
            double left = Math.Max(area.Left,Math.Min(area.Right-width,Owner.Left + (Owner.Width-width)/2));
            double top = Owner.Top - height - gap;
            double opacity = 1 - settings.StickerTransparency / 100.0;
            if (Opacity != opacity) Opacity = opacity;
            // Windows rounds native window coordinates to pixels. Compare requested
            // bounds rather than repeatedly correcting the rounded values on every GIF frame.
            var bounds = new Rect(left, top, width, height);
            if (bounds != requestedBounds)
            {
                Width = width;
                Height = height;
                Left = left;
                Top = top;
                requestedBounds = bounds;
            }
            if (Topmost != Owner.Topmost) Topmost = Owner.Topmost;
            if (picture.Source != frame) picture.Source = frame;
            if (!IsVisible) Show();
        }

        internal void Dismiss()
        {
            if (IsVisible) Hide();
            picture.Source = null;
        }
    }
}
