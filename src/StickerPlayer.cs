using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace MilkFrog
{
    // Decode off the UI thread. Frozen frames can be presented directly by WPF.
    internal sealed class StickerClip
    {
        readonly List<BitmapSource> frames = new List<BitmapSource>();
        readonly List<long> ends = new List<long>();
        public readonly string Key;

        StickerClip(string key) { Key = key; }

        public BitmapSource At(double seconds)
        {
            if (frames.Count == 1) return frames[0];
            long time = (long)(seconds * 1000) % ends[ends.Count - 1];
            int index = ends.BinarySearch(time);
            return frames[index < 0 ? ~index : index + 1];
        }

        // GDI+ exposes just the first frame of GIFs with no loop extension.
        // Supply that extension in memory after the optional global color table.
        static Stream Open(string path)
        {
            using (var file = new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite | FileShare.Delete))
            {
                if (file.Length > 32L*1024*1024) throw new InvalidDataException("Image too large");
                var data = new byte[(int)file.Length];
                for (int offset=0; offset<data.Length;)
                {
                    int n = file.Read(data,offset,data.Length-offset);
                    if (n==0) throw new EndOfStreamException();
                    offset+=n;
                }
                if (data.Length<14 || data[0]!='G' || data[1]!='I' || data[2]!='F')
                    return new MemoryStream(data,false);
                int pos=13+((data[10]&128)!=0 ? 6 << (data[10]&7) : 0);
                if (pos>=data.Length) throw new InvalidDataException("Truncated GIF");
                int prefix=Math.Min(4096,data.Length-pos);
                string extensions=System.Text.Encoding.ASCII.GetString(data,pos,prefix);
                if (extensions.Contains("NETSCAPE2.0") || extensions.Contains("ANIMEXTS1.0"))
                    return new MemoryStream(data,false);
                byte[] loop={33,255,11,78,69,84,83,67,65,80,69,50,46,48,3,1,0,0,0};
                var buffer=new MemoryStream(data.Length+loop.Length);
                buffer.Write(data,0,pos);
                buffer.Write(loop,0,loop.Length);
                buffer.Write(data,pos,data.Length-pos);
                buffer.Position=0;
                return buffer;
            }
        }

        public static StickerClip Load(string path, string key)
        {
            try
            {
                using (var file = Open(path))
                using (var image = Image.FromStream(file, false, false))
                {
                    if ((long)image.Width * image.Height > 24000000) return null;
                    int count = image.RawFormat.Guid == ImageFormat.Gif.Guid
                        ? image.GetFrameCount(FrameDimension.Time) : 1;
                    if (count < 1 || count > 1500) return null;
                    byte[] delays = count > 1 && image.PropertyIdList.Contains(0x5100)
                        ? image.GetPropertyItem(0x5100).Value : new byte[0];
                    // Keep the decoded pixel buffer under 32 MiB per clip.
                    double factor = Math.Min(1.0, Math.Min(600.0 / Math.Max(image.Width, image.Height),
                        Math.Sqrt(8388608.0 / count / image.Width / image.Height)));
                    int w = Math.Max(1, (int)(image.Width * factor));
                    int h = Math.Max(1, (int)(image.Height * factor));
                    var clip = new StickerClip(key);
                    long end = 0;
                    using (var canvas = new Bitmap(w,h,PixelFormat.Format32bppPArgb))
                    {
                        var bounds = new Rectangle(0,0,w,h);
                        for (int i=0; i<count; i++)
                        {
                            if (count > 1) image.SelectActiveFrame(FrameDimension.Time,i);
                            using (var g = Graphics.FromImage(canvas))
                            {
                                g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
                                g.DrawImage(image,bounds,0,0,image.Width,image.Height,GraphicsUnit.Pixel);
                            }
                            var data = canvas.LockBits(bounds,ImageLockMode.ReadOnly,canvas.PixelFormat);
                            try
                            {
                                var frame = BitmapSource.Create(w,h,96,96,System.Windows.Media.PixelFormats.Pbgra32,
                                    null,data.Scan0,data.Stride*h,data.Stride);
                                frame.Freeze();
                                clip.frames.Add(frame);
                            }
                            finally { canvas.UnlockBits(data); }
                            long delay = delays.Length >= (i+1)*4 ? BitConverter.ToUInt32(delays,i*4)*10L : 100;
                            end += delay < 20 ? 100 : delay;
                            clip.ends.Add(end);
                        }
                    }
                    return clip;
                }
            }
            catch (Exception) { return null; } // Unreadable, incomplete or malformed image.
        }
    }

    internal sealed class StickerPlayer
    {
        class Entry
        {
            public string Path;
            public string Key;
        }

        public static readonly string[] Extensions = { ".gif", ".png", ".jpg", ".jpeg", ".bmp" };
        public readonly string Folder;
        readonly HashSet<string> skipped = new HashSet<string>();
        List<Entry> files = new List<Entry>();
        Task<StickerClip> pending;
        string loading;
        StickerClip current, next;
        double age, scanAt;
        public int Count { get { return files.Count; } }
        public int Skipped { get { return skipped.Count; } }

        public StickerPlayer(string folder) { Folder = folder; }
        public static bool Supports(string path)
        {
            return Extensions.Contains(Path.GetExtension(path),StringComparer.OrdinalIgnoreCase);
        }

        public void Refresh()
        {
            var entries = new List<Entry>();
            try
            {
                if (Directory.Exists(Folder))
                    foreach (var f in new DirectoryInfo(Folder).EnumerateFiles().Where(f => Supports(f.Name))
                        .OrderBy(f => f.Name,StringComparer.OrdinalIgnoreCase))
                    {
                        entries.Add(new Entry { Path=f.FullName, Key=f.Name+"|"+f.Length+"|"+f.LastWriteTimeUtc.Ticks });
                    }
            }
            catch (IOException) { return; }
            catch (UnauthorizedAccessException) { return; }
            files = entries;
            skipped.IntersectWith(files.Select(f => f.Key));
            if (current != null && !files.Any(f => f.Key == current.Key)) current = null;
            if (next != null && !files.Any(f => f.Key == next.Key)) next = null;
        }

        public void Clear()
        {
            current = next = null;
            pending = null;
            scanAt = age = 0;
        }

        // Use actual idle time only, so a walk or an interaction doesn't skip pictures.
        public BitmapSource Tick(double now,double dt,int interval)
        {
            if (now >= scanAt) { Refresh(); scanAt=now+1.5; }
            if (pending != null && pending.IsCompleted)
            {
                if (files.Any(f => f.Key == loading))
                {
                    next = pending.Result;
                    if (next == null) skipped.Add(loading);
                }
                pending = null;
            }
            age += Math.Max(0,dt);
            if (next != null && (current == null || age >= interval))
            {
                current = next;
                next = null;
                age = 0;
            }
            if (pending == null && next == null && files.Count > skipped.Count + (current == null ? 0 : 1))
            {
                int index = current == null ? -1 : files.FindIndex(f => f.Key == current.Key);
                for (int offset=1;offset<=files.Count;offset++)
                {
                    var file = files[(index+offset)%files.Count];
                    if (skipped.Contains(file.Key) || (current != null && current.Key == file.Key)) continue;
                    loading = file.Key;
                    pending = Task.Run(() => StickerClip.Load(file.Path,file.Key));
                    break;
                }
            }
            return current == null ? null : current.At(age);
        }
    }
}
