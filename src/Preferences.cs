using System;

namespace MilkFrog
{
	public sealed class Preferences
	{
		public double X { get; set; }

		public double Y { get; set; }

		public double Size { get; set; }

		public bool HasPosition { get; set; }

		public bool Topmost { get; set; }

		public bool Paused { get; set; }

		public bool Physics { get; set; }
		public bool Locked { get; set; }
		public bool Wander { get; set; }

		public bool Muted { get; set; }

		public int Form { get; set; }

		public bool PlayStickers { get; set; }

		public int StickerSize { get; set; }
		public int StickerGap { get; set; }
		public int StickerTransparency { get; set; }

		public int StickerSeconds { get; set; }

		public double Volume { get; set; }

		public Preferences()
		{
			Physics = true;
			PlayStickers = true;
			StickerSeconds = 5;
			StickerSize = 155;
			StickerGap = 2;
			Size = 250.0;
			Topmost = true;
			Volume = 0.7;
		}

		public void Validate()
		{
			StickerSize = Math.Max(60, Math.Min(400, StickerSize));
			StickerGap = Math.Max(0, Math.Min(220, StickerGap));
			StickerTransparency = Math.Max(0, Math.Min(95, StickerTransparency));
			StickerSeconds = Math.Max(1, Math.Min(60, StickerSeconds));
			if (Form < 0 || Form > 6)
			{
				Form = 0;
			}
			if (double.IsNaN(Volume) || double.IsInfinity(Volume))
			{
				Volume = 0.7;
			}
			Volume = Math.Max(0.0, Math.Min(1.0, Volume));
			if (double.IsNaN(Size) || double.IsInfinity(Size))
			{
				Size = 250.0;
			}
			Size = Math.Max(160.0, Math.Min(380.0, Size));
			if (double.IsNaN(X) || double.IsInfinity(X) || double.IsNaN(Y) || double.IsInfinity(Y))
			{
				HasPosition = false;
			}
		}
	}
}
