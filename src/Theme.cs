using System;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using Forms = System.Windows.Forms;
using Color = System.Drawing.Color;

namespace MilkFrog
{
    public static class Theme
    {
        private static readonly ResourceDictionary Resources = Load();

        private static ResourceDictionary Load()
        {
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Theme.xaml"))
                return (ResourceDictionary)XamlReader.Load(stream);
        }

        public static readonly Brush Ink = (Brush)Resources["Ink"];
        public static readonly Brush Green = (Brush)Resources["Green"];
        public static readonly Brush Muted = (Brush)Resources["Muted"];
        public static readonly Brush Cream = (Brush)Resources["Cream"];
        public static readonly Brush Gold = (Brush)Resources["Gold"];
        public static readonly Brush Edge = (Brush)Resources["Edge"];
        public static ControlTemplate Face(string name) { return (ControlTemplate)Resources[name]; }

        public static TextBlock Text(string text, double size, Brush color = null)
        {
            return new TextBlock {
                Text = text, FontSize = size, Foreground = color ?? Ink,
                FontFamily = new FontFamily("Microsoft YaHei UI"),
                VerticalAlignment = VerticalAlignment.Center
            };
        }

        public static Button Button(string text, Action action, bool primary = false)
        {
            var button = new Button {
                Content = text, Template = Face("ButtonFace"), Background = primary ? Gold : Cream,
                BorderBrush = Edge, BorderThickness = new Thickness(1), Foreground = Ink,
                FontFamily = new FontFamily("Microsoft YaHei UI"), Cursor = Cursors.Hand
            };
            button.Click += delegate { action(); };
            return button;
        }

        public static void StyleMenu(ContextMenu menu, PetWindow pet)
        {
            menu.Template = Face("MenuFace");
            menu.Foreground = Ink;
            menu.MaxHeight = SystemParameters.WorkArea.Height - 12;
            menu.Opened += delegate {
                menu.Tag = pet.CurrentForm.Idle;
                menu.MaxHeight = pet.WorkArea().Height - 12;
            };
            var glyphs = "\uE899\uE815\uE71A\uE91B\uE7B3\uE8AB\uE716\uE72B\uE767\uE74F\uE718\uE769\uE945\uE72E\uE805\uE740\uE921\uE711";
            int i=0;
            foreach (var element in menu.Items)
            {
                var row = element as MenuItem;
                if (row == null) { ((Separator)element).Template = Face("Divider"); continue; }
                row.Template = Face("MenuRow");
                if (i >= glyphs.Length) continue;
                var icon = Text(glyphs[i++].ToString(), 15, Green);
                icon.FontFamily = new FontFamily("Segoe MDL2 Assets");
                row.Icon = icon;
                foreach (MenuItem child in row.Items) child.Template = Face("MenuRow");
            }
        }

        public static Border LevelPanel(PetWindow pet)
        {
            var panel = new StackPanel();
            var header = new DockPanel { Margin = new Thickness(16,0,16,0) };
            var label = Text("", 17, Green);
            label.FontWeight = FontWeights.Bold;
            label.Margin = new Thickness(16,0,0,0);
            DockPanel.SetDock(label,Dock.Right);
            header.Children.Add(label);
            var title = Text("奶蛙音量",16);
            title.FontWeight = FontWeights.SemiBold;
            header.Children.Add(title);
            panel.Children.Add(new Border { Background = Gold, CornerRadius = new CornerRadius(12), Height=48, Child=header });
            var slider = new Slider {
                Maximum=100, Value=pet.Settings.Volume*100, IsMoveToPointEnabled=true,
                Margin=new Thickness(14,10,14,4), Template=Face("Level")
            };
            label.Text = Math.Round(slider.Value) + "%";
            slider.ValueChanged += delegate {
                label.Text = Math.Round(slider.Value) + "%";
                pet.Settings.Volume = slider.Value / 100;
            };
            panel.Children.Add(slider);
            var hint = Text("下次播放声音时生效",12,Muted);
            hint.Margin = new Thickness(16,0,0,8);
            panel.Children.Add(hint);
            return new Border { MinWidth=272, Padding=new Thickness(10), Background=Cream, Child=panel };
        }

        public sealed class TrayColors : Forms.ProfessionalColorTable
        {
            private static Color Paper = Color.FromArgb(255,249,228);
            private static Color Yellow = Color.FromArgb(255,220,78);
            public override Color ToolStripDropDownBackground { get { return Paper; } }
            public override Color MenuItemSelected { get { return Yellow; } }
            public override Color MenuItemBorder { get { return Yellow; } }
            public override Color MenuBorder { get { return Color.Goldenrod; } }
            public override Color ImageMarginGradientBegin { get { return Yellow; } }
            public override Color ImageMarginGradientMiddle { get { return Yellow; } }
            public override Color ImageMarginGradientEnd { get { return Yellow; } }
            public override Color CheckBackground { get { return Color.LightGreen; } }
        }
    }
}
