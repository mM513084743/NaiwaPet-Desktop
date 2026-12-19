using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using MilkFrog;

// Runs against the same embedded resources as the portable build. No audio or user settings.
internal static class Check
{
    static void Require(bool ok, string message)
    {
        if (!ok) throw new InvalidDataException(message);
    }

    static void CheckImage(BitmapSource frame)
    {
        Require(frame.PixelWidth == 400 && frame.PixelHeight == 400, "Expected a 400x400 sprite");
    }

    static void Preview(FrameworkElement view, string name)
    {
        view.Measure(new Size(700,900));
        var size = view.DesiredSize;
        view.Arrange(new Rect(size));
        view.UpdateLayout();
        var bmp = new RenderTargetBitmap((int)Math.Ceiling(size.Width),(int)Math.Ceiling(size.Height),96,96,System.Windows.Media.PixelFormats.Pbgra32);
        bmp.Render(view);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bmp));
        using (var output = File.Create(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,name+".png")))
            encoder.Save(output);
    }

    static void CheckOutline(StickerOverlay layer, BitmapSource frame, string name)
    {
        layer.Display(frame, 180);
        layer.UpdateLayout();
        var root=(Grid)layer.Content;
        var border=(Border)root.Children[0];
        var picture=(Image)border.Child;
        Require(picture.Source==frame && picture.Stretch==System.Windows.Media.Stretch.Uniform,"Original frame");
        Require(border.CornerRadius.TopLeft>0 && ((System.Windows.Media.SolidColorBrush)border.BorderBrush).Color.A<255,"Rounded translucent stroke");
        double ratio=(double)frame.PixelWidth/frame.PixelHeight;
        Console.WriteLine("{0}: {1}x{2}, picture {3}x{4}",name,layer.Width,layer.Height,picture.ActualWidth,picture.ActualHeight);
        Require(Math.Abs(picture.ActualWidth/picture.ActualHeight-ratio)<.001,"Unchanged image ratio");
        Require(Math.Abs(layer.Width-12-picture.ActualWidth)<1.5 && Math.Abs(layer.Height-12-picture.ActualHeight)<1.5,"Outline follows image");
        Require(Math.Abs(layer.Left+layer.Width/2-layer.Owner.Left-layer.Owner.Width/2)<1,"Centered");
        var bmp=new RenderTargetBitmap((int)Math.Ceiling(layer.Width),(int)Math.Ceiling(layer.Height),96,96,System.Windows.Media.PixelFormats.Pbgra32);
        bmp.Render(root);
        var encoder=new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bmp));
        using(var output=File.Create(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,name+".png")))
            encoder.Save(output);
    }

    static void CheckStickers(PetWindow pet)
    {
        var folder = Path.Combine(Storage.DirectoryPath,"check-"+Guid.NewGuid().ToString("N"));
        var player = new StickerPlayer(folder);
        var window = new StickerWindow(pet,player);
        var panel = (Border)window.Content;
        panel.Width=356;
        Preview(panel,"stickers");
        var sliders = ((StackPanel)panel.Child).Children.OfType<Slider>().ToArray();
        sliders[0].Value=120;
        sliders[1].Value=36;
        sliders[2].Value=40;
        Require(pet.Settings.StickerSize==120 && pet.Settings.StickerGap==36 && pet.Settings.StickerTransparency==40,"Overlay sliders");
        var slider = sliders[3];
        slider.Value=12;
        Require(pet.Settings.StickerSeconds==12,"Sticker interval");
        slider.Value=5;
        Require(player.Tick(0,0,5)==null,"Empty folder");
        var png=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"picker.png");
        var gif=Environment.GetEnvironmentVariable("PET_TEST_GIF");
        if(string.IsNullOrEmpty(gif))
        {
            gif=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"sample.gif");
            var encoder=new GifBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(pet.GetForm(0).Idle));
            encoder.Frames.Add(BitmapFrame.Create(pet.GetForm(1).Idle));
            using(var stream=File.Create(gif))encoder.Save(stream);
        }
        var clip=StickerClip.Load(gif,"sample");
        Require(clip!=null && Enumerable.Range(1,15).Any(i=>clip.At(0)!=clip.At(i*.05)),"Animated GIF frames");
        window.Import(new[]{png,png,gif});
        Require(player.Count==2,"Duplicate import");
        string broken=Path.Combine(folder,"000.png");
        File.WriteAllText(broken,"not an image");
        player.Refresh();
        BitmapSource first=null;
        for(int i=0;i<500;i++)
        {
            first=player.Tick(.1,0,5);
            if(first!=null && player.Skipped==1)break;
            System.Threading.Thread.Sleep(5);
        }
        Require(first!=null && player.Skipped==1,"Skip broken file");
        Require(player.Tick(4,4,5).PixelWidth==first.PixelWidth,"Wait for interval");
        BitmapSource second=player.Tick(5,1,5);
        for(int i=0;i<500 && second.PixelWidth==first.PixelWidth;i++)
        {
            System.Threading.Thread.Sleep(5);
            second=player.Tick(5,0,5);
        }
        Require(second.PixelWidth!=first.PixelWidth,"Rotate images");
        File.Delete(Path.Combine(folder,Path.GetFileName(gif)));
        File.Delete(Path.Combine(folder,Path.GetFileName(png)));
        File.Delete(broken);
        Require(player.Tick(7,2,5)==null,"Deleted pictures");
        Directory.Delete(folder);
        window.Close();
        // Exercise the real animation tick, including the handoff back to the pet.
        var flags=System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        var tick=typeof(PetWindow).GetMethod("Animate",flags);
        var image=(Image)typeof(PetWindow).GetField("sprite",flags).GetValue(pet);
        string library=Path.Combine(Storage.DirectoryPath,"表情包");
        Directory.CreateDirectory(library);
        string temp=Path.Combine(library,Guid.NewGuid().ToString("N")+".png");
        File.Copy(png,temp);
        try
        {
            pet.Settings.Paused=false;
            pet.Settings.Wander=false;
            pet.Top=pet.WorkArea().Top+180;
            pet.SetStickerVisibility(true);
            Func<StickerOverlay> overlay=()=>pet.OwnedWindows.OfType<StickerOverlay>().FirstOrDefault();
            for (int n=0;n<300 && overlay()==null;n++)
            {
                tick.Invoke(pet,null);
                System.Threading.Thread.Sleep(10);
            }
            Require(((BitmapSource)image.Source).PixelWidth==400, "Pet still displayed");
            var layer=overlay();
            Require(layer!=null && layer.IsVisible && !layer.IsHitTestVisible && layer.Top+layer.Height<pet.Top,"Sticker above pet");
            Require(Math.Abs(layer.Opacity-.6)<.001 && Math.Abs(pet.Top-layer.Top-layer.Height-36)<1.5,"Opacity and gap");
            double ownerWidth=pet.Width;
            double oldWidth=layer.Width;
            pet.Settings.StickerSize=95;
            tick.Invoke(pet,null);
            Require(layer.Width<oldWidth && pet.Width==ownerWidth,"Independent sticker size");
            pet.Save();
            var saved=Storage.Read<Preferences>("settings.json");
            Require(saved.StickerSize==95 && saved.StickerGap==36 && saved.StickerTransparency==40,"Saved sticker controls");
            pet.Settings.StickerSize=155;
            pet.Settings.StickerGap=2;
            pet.Settings.StickerTransparency=0;
            CheckOutline(layer,StickerClip.Load(png,"still").At(0),"outline-still");
            CheckOutline(layer,clip.At(0),"outline-gif");
            var container=layer.Content;
            var bounds=new Rect(layer.Left,layer.Top,layer.Width,layer.Height);
            CheckOutline(layer,clip.At(.15),"outline-next");
            Require(layer.Content==container && bounds==new Rect(layer.Left,layer.Top,layer.Width,layer.Height),"Stable frame bounds");
            layer.Display(clip.At(0),48);
            Require(layer.Top>=pet.Top-48 && layer.Top+layer.Height<pet.Top,"Near-edge bounds");
            pet.Top=pet.WorkArea().Top+12;
            tick.Invoke(pet,null);
            Require(!layer.IsVisible,"Hide near top edge");
            pet.Top=pet.WorkArea().Top+180;
            tick.Invoke(pet,null);
            Require(layer.IsVisible,"Return to idle");
            var toggle=pet.ContextMenu.Items.OfType<MenuItem>().Single(m=>m.Header.ToString()=="显示头顶表情包");
            toggle.IsChecked=false;
            toggle.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            Require(!layer.IsVisible && !Storage.Read<Preferences>("settings.json").PlayStickers,"Disable and persist");
            pet.SetStickerVisibility(true);
            pet.Laugh();
            tick.Invoke(pet,null);
            Require(((BitmapSource)image.Source).PixelWidth==400,"Interaction overrides sticker");
        }
        finally { File.Delete(temp); }
        Console.WriteLine("Sticker checks passed");
    }

    static void Run()
    {
        using (var animation = new OriginalAnimation())
        using (var sounds = new NativeAudio())
        {
            CheckImage(animation.Idle);
            for (int i = 0; i < animation.Count; i++)
                CheckImage(animation.Frame((i + .5) / OriginalAnimation.Fps));
            CheckImage(new BellySpring(animation.Idle).At(.16));
            CheckImage(new WalkingPose(animation.Idle).At(1, 1));
            Require(sounds.Summon != null && sounds.Laugh.Duration > 0, "Missing sounds");
            Console.WriteLine("{0} frames, {1:F2}s, {2} sounds", animation.Count,
                animation.Duration, sounds.Common.Count + sounds.Chicken.Count + sounds.Mouse.Count + 1);
            foreach (var form in PetForm.All)
            {
                var actor = new FormAnimator(form, animation.Idle);
                CheckImage(actor.Idle);
                if (form.Id != 0) CheckImage(actor.Frame(FormMotion.At(form.Id, 1, 1, 0, false, .5, -1)));
                Require(PetHotspots.Resolve(form.Id, PetHotspots.Mouth(form.Id), true) == PetZone.Mouth, "Mouth zone");
                Require(sounds.ChooseClick(form.Id) != null, "No click sound");
            }
            Require(PetHotspots.Resolve(0, new Point(195,229), true) == PetZone.Body, "Belly");
            Require(PetHotspots.Resolve(0, new Point(200,353), true) == PetZone.Feet, "Feet");
            Require(PetHotspots.Resolve(0, new Point(188,65), true) == PetZone.Head, "Head");
            Require(PetHotspots.Resolve(0, new Point(195,229), false) == PetZone.None, "Alpha");
        }
        var flock = new CompanionFlock(new Rect(0,0,1600,900), 200, new Random(1));
        flock.Summon(0, new Point(500,500));
        Require(flock.TotalCount == 7, "Summon");
        flock.Summon(0, new Point(500,500));
        Require(flock.TotalCount == 14, "Double");
        flock.Update(.033);
        Storage.DirectoryPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "test-state");
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        var pet = new PetWindow { Opacity = 0, ShowActivated = false };
        pet.Settings.Muted = true;
        try
        {
            pet.Show();
            pet.UpdateLayout();
            foreach (var form in PetForm.All)
            {
                pet.SetForm(form.Id);
                Require(pet.CurrentForm.Definition.Id == form.Id, "Switch");
            }
            pet.SetForm(0);
            Preview(pet.Switcher.Picker(),"picker");
            CheckStickers(pet);
            var level = Theme.LevelPanel(pet);
            level.Width=300;
            Preview(level,"volume");
            var slider = ((StackPanel)level.Child).Children.OfType<Slider>().Single();
            slider.Value = 28;
            Require(Math.Abs(pet.Settings.Volume - .28) < .001, "Volume");
            slider.Value = 70;
            pet.ContextMenu.Tag = pet.CurrentForm.Idle;
            Preview(pet.ContextMenu,"menu");
            foreach (var row in pet.ContextMenu.Items.OfType<MenuItem>()) {
                Require(row.Template != null && row.Icon != null, "Menu row");
                if (row.HasItems) {
                    Require(row.Template.FindName("PART_Popup",row) != null, "Submenu popup");
                    foreach (MenuItem entry in row.Items) Require(entry.Template != null, "Submenu template");
                }
            }
            var mute = pet.ContextMenu.Items.OfType<MenuItem>().Single(m => m.Header.ToString() == "静音");
            mute.IsChecked = false;
            mute.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            Require(!pet.Settings.Muted,"Switch off");
            mute.IsChecked = true;
            mute.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            Require(pet.Settings.Muted,"Switch on");
            pet.PokeBelly();
            pet.Laugh();
            pet.WalkTo(new Point(360,380));
            var labels = pet.ContextMenu.Items.OfType<MenuItem>().Select(m => m.Header.ToString());
            Console.WriteLine(string.Join(" | ", labels));
            Require(labels.Contains("捧腹大笑") && labels.Contains("戳戳肚子"), "Interaction menu");
            Require(labels.Contains("物理效果") && labels.Contains("锁定位置"), "Motion menu");
            var motion = new PetPhysics();
            var start = new Point(-150, 20);
            motion.Grab(start,0);
            motion.Track(new Point(-145,20),.05);
            Require(!motion.Release(start,.06),"Gentle drag");
            motion.Grab(start,0);
            for (int i=1; i<=20; ++i) motion.Track(new Point(-150,20-15*i),i*.05);
            Require(!motion.Release(new Point(-150,-280),1.01),"Slow upward drag stays put");
            motion.Grab(start,0);
            motion.Track(new Point(-40,20),.05);
            Require(!motion.Release(start,.15),"Pause before release cancels throw");
            motion.Grab(start,0);
            motion.Track(new Point(-125,20),.007);
            Require(!motion.Release(start,.01),"Brief jitter is not a throw");
            motion.Grab(start,0);
            motion.Track(new Point(-40,20),.05);
            Require(motion.Release(start,.06),"Throw");
            var bounds = new Rect(-400,0,400,500);
            bool wall=false, floor=false;
            Point end=start;
            for (int i=0; i<180 && motion.Active; ++i) {
                end=motion.Advance(.033,bounds);
                Require(bounds.Contains(end),"Bounds");
                wall |= motion.Squash<0;
                floor |= motion.Squash>0;
            }
            Require(wall && floor && !motion.Active && end.Y==500, "Bounce and rest");
            var locked=pet.ContextMenu.Items.OfType<MenuItem>().Single(m=>m.Header.ToString()=="锁定位置");
            locked.IsChecked=true;
            locked.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            pet.WalkTo(new Point(0,0));
            Require(pet.Settings.Locked && Storage.Read<Preferences>("settings.json").Locked,"Lock saved");
            locked.IsChecked=false;
            locked.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            Require(!pet.AllowDrop, "File drop should be disabled");
        }
        finally { pet.Close(); app.Shutdown(); }
        Require(Storage.Read<Preferences>("settings.json").Muted, "Settings");
        Console.WriteLine("MilkFrog checks passed");
    }

    [STAThread]
    public static int Main()
    {
        try { Run(); return 0; }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
