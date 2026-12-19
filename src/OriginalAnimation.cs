using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Windows.Media.Imaging;

namespace MilkFrog
{
    public sealed class OriginalAnimation : IDisposable
    {
        private readonly ZipArchive archive;
        private readonly Dictionary<int, BitmapSource> cache = new Dictionary<int, BitmapSource>();
        private readonly Queue<int> recent = new Queue<int>();
        public readonly BitmapSource Idle;
        public readonly int Count;
        public const int Fps = 30;
        public double Duration { get { return (double)Count / Fps; } }

        public OriginalAnimation()
        {
            var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("MilkFrog.Laugh");
            archive = new ZipArchive(stream, ZipArchiveMode.Read);
            Count = archive.Entries.Count - 1;
            Idle = Read("idle.png");
        }

        private BitmapSource Read(string name)
        {
            using (Stream stream = archive.GetEntry(name).Open())
            using (var buffer = new MemoryStream())
            {
                stream.CopyTo(buffer);
                buffer.Position = 0;
                var image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.StreamSource = buffer;
                image.EndInit();
                image.Freeze();
                return image;
            }
        }

        public BitmapSource Frame(double seconds)
        {
            int index = Math.Min(Count - 1, Math.Max(0, (int)(seconds * Fps)));
            BitmapSource image;
            if (cache.TryGetValue(index, out image)) return image;
            image = Read(index.ToString("D4") + ".png");
            cache[index] = image;
            recent.Enqueue(index);
            if (recent.Count > 18) cache.Remove(recent.Dequeue());
            return image;
        }

        public void Dispose() { archive.Dispose(); }
    }
}
