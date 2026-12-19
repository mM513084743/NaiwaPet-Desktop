using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;

namespace MilkFrog
{
    internal sealed class StickerWindow : Window
    {
        readonly PetWindow pet;
        readonly StickerPlayer player;
        readonly TextBlock count = Theme.Text("",12,Theme.Green);
        readonly TextBlock status = Theme.Text("",12,Theme.Muted);
        readonly CheckBox enabled = new CheckBox();
        readonly DispatcherTimer timer = new DispatcherTimer { Interval=TimeSpan.FromSeconds(2) };

        public StickerWindow(PetWindow owner, StickerPlayer library)
        {
            pet=owner;
            player=library;
            Owner=pet;
            Title="待机表情包";
            Background=Theme.Cream;
            Width=374;
            ResizeMode=ResizeMode.NoResize;
            SizeToContent=SizeToContent.Height;
            WindowStartupLocation=WindowStartupLocation.CenterScreen;
            ShowInTaskbar=false;
            FontFamily=new FontFamily("Microsoft YaHei UI");
            Content=BuildPanel();
            AllowDrop=true;
            DragOver+=delegate(object sender, DragEventArgs e) {
                e.Effects=e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
                e.Handled=true;
            };
            Drop+=delegate(object sender, DragEventArgs e) {
                var paths=e.Data.GetData(DataFormats.FileDrop) as string[];
                if (paths!=null) Import(paths);
            };
            timer.Tick+=delegate { Refresh(); };
            Loaded+=delegate { timer.Start(); };
            Closed+=delegate { timer.Stop(); pet.Save(); };
            Refresh();
        }

        Border BuildPanel()
        {
            var panel=new StackPanel();
            var header=new DockPanel { Margin=new Thickness(14,0,14,0) };
            DockPanel.SetDock(count,Dock.Right);
            header.Children.Add(count);
            var title=Theme.Text("待机表情包",17);
            title.FontWeight=FontWeights.Bold;
            header.Children.Add(title);
            panel.Children.Add(new Border { Height=50, CornerRadius=new CornerRadius(14), Background=Theme.Gold, Child=header });

            var drop=new StackPanel();
            var prompt=Theme.Text("把图片拖到这里",15,Theme.Green);
            prompt.HorizontalAlignment=HorizontalAlignment.Center;
            prompt.FontWeight=FontWeights.SemiBold;
            drop.Children.Add(prompt);
            var types=Theme.Text("GIF  ·  PNG  ·  JPG  ·  BMP",12,Theme.Muted);
            types.HorizontalAlignment=HorizontalAlignment.Center;
            types.Margin=new Thickness(0,5,0,14);
            drop.Children.Add(types);
            var buttons=new System.Windows.Controls.Primitives.UniformGrid { Columns=2 };
            var add=Theme.Button("添加图片",Pick,true);
            var folder=Theme.Button("打开文件夹",OpenFolder);
            foreach (var button in new[] {add,folder})
            {
                button.Margin=new Thickness(4,0,4,0);
                button.Height=35;
                button.FontSize=13;
                buttons.Children.Add(button);
            }
            drop.Children.Add(buttons);
            panel.Children.Add(new Border { Child=drop, BorderBrush=Theme.Edge, BorderThickness=new Thickness(1),
                CornerRadius=new CornerRadius(14), Background=Brushes.White, Margin=new Thickness(0,10,0,12), Padding=new Thickness(10,16,10,14) });

            enabled.Template=Theme.Face("Switch");
            enabled.Content=Theme.Text("待机时在奶蛙上方显示",13);
            enabled.VerticalContentAlignment=VerticalAlignment.Center;
            enabled.IsChecked=pet.Settings.PlayStickers;
            enabled.Margin=new Thickness(8,0,8,14);
            enabled.Click+=delegate {
                pet.SetStickerVisibility(enabled.IsChecked==true);
            };
            panel.Children.Add(enabled);
            var settings=pet.Settings;
            AddSlider(panel,"表情包大小",60,400,5,settings.StickerSize," px",n=>settings.StickerSize=n);
            AddSlider(panel,"头顶间距",0,220,1,settings.StickerGap," px",n=>settings.StickerGap=n);
            AddSlider(panel,"透明度",0,95,1,settings.StickerTransparency,"%",n=>settings.StickerTransparency=n);
            AddSlider(panel,"图片切换间隔",1,60,1,settings.StickerSeconds," 秒",n=>settings.StickerSeconds=n);
            status.Margin=new Thickness(8,0,8,5);
            status.TextWrapping=TextWrapping.Wrap;
            status.Text="GIF 按原速播放，关闭显示不会删除图片。";
            panel.Children.Add(status);
            return new Border { Padding=new Thickness(12), Background=Theme.Cream, Child=panel };
        }

        static void AddSlider(StackPanel panel,string name,int min,int max,int step,int initial,string unit,Action<int> apply)
        {
            var row=new DockPanel { Margin=new Thickness(8,0,8,0) };
            var value=Theme.Text(initial+unit,15,Theme.Green);
            value.FontWeight=FontWeights.SemiBold;
            DockPanel.SetDock(value,Dock.Right);
            row.Children.Add(value);
            row.Children.Add(Theme.Text(name,13));
            panel.Children.Add(row);
            var slider=new Slider { Minimum=min, Maximum=max, TickFrequency=step, SmallChange=step,
                IsSnapToTickEnabled=true, IsMoveToPointEnabled=true, Value=initial,
                Margin=new Thickness(7,1,7,4), Template=Theme.Face("Level") };
            System.Windows.Automation.AutomationProperties.SetName(slider,name);
            slider.ValueChanged+=delegate {
                int n=(int)Math.Round(slider.Value);
                apply(n);
                value.Text=n+unit;
            };
            panel.Children.Add(slider);
        }

        internal void SyncSwitch(bool visible) { enabled.IsChecked=visible; }

        void Refresh()
        {
            player.Refresh();
            count.Text=player.Count+" 张"+(player.Skipped>0 ? " · 跳过 "+player.Skipped+" 张" : "");
        }

        void OpenFolder()
        {
            try
            {
                Directory.CreateDirectory(player.Folder);
                Process.Start(new ProcessStartInfo("explorer.exe","\""+player.Folder+"\"") { UseShellExecute=false });
            }
            catch (Exception e) { status.Text="打开失败，"+e.Message; }
        }

        void Pick()
        {
            var dialog=new OpenFileDialog { Multiselect=true, Title="选择表情包",
                Filter="表情包|"+string.Join(";",StickerPlayer.Extensions.Select(ext=>"*"+ext)) };
            if (dialog.ShowDialog(this)==true) Import(dialog.FileNames);
        }

        internal void Import(string[] paths)
        {
            int added=0;
            try
            {
                Directory.CreateDirectory(player.Folder);
                foreach (string path in paths)
                {
                    if (!StickerPlayer.Supports(path) || !File.Exists(path)) continue;
                    var target=Path.Combine(player.Folder,Path.GetFileName(path));
                    if (File.Exists(target)) continue;
                    File.Copy(path,target,false);
                    added++;
                }
                status.Text="已添加 "+added+" 张"+(paths.Length>added ? "，同名或不支持的文件已跳过。" : "，原文件保留在原处。");
            }
            catch (Exception e) { status.Text="导入失败，"+e.Message; }
            Refresh();
        }
    }
}
