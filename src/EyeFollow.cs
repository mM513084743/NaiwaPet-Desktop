using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MilkFrog
{
	public sealed class EyeFollow
	{
		private readonly EyeRegion[] eyes;

		private readonly byte[] input = new byte[640000];

		private readonly byte[] output = new byte[640000];

		private readonly WriteableBitmap image = new WriteableBitmap(400, 400, 96.0, 96.0, PixelFormats.Pbgra32, null);

		public Vector Direction { get; private set; }

		public EyeFollow(EyeRegion[] eyes)
		{
			this.eyes = eyes;
		}

		public void Reset()
		{
			Direction = default(Vector);
		}

		public void Update(Point cursor, double dt)
		{
			if (eyes.Length == 0)
			{
				Reset();
				return;
			}
			double num = 0.0;
			double num2 = 0.0;
			EyeRegion[] array = eyes;
			foreach (EyeRegion eyeRegion in array)
			{
				num += eyeRegion.X;
				num2 += eyeRegion.Y;
			}
			num /= (double)eyes.Length;
			num2 /= (double)eyes.Length;
			Vector vector = new Vector((cursor.X - num) / 100.0, (cursor.Y - num2) / 100.0);
			if (vector.Length > 1.0)
			{
				vector.Normalize();
			}
			double num3 = 1.0 - Math.Exp((0.0 - Math.Max(0.0, Math.Min(0.1, dt))) * 12.0);
			Direction += (vector - Direction) * num3;
		}

		public BitmapSource Apply(BitmapSource source)
		{
			if (eyes.Length == 0)
			{
				return source;
			}
			if (source.Format != PixelFormats.Pbgra32)
			{
				source = new FormatConvertedBitmap(source, PixelFormats.Pbgra32, null, 0.0);
			}
			source.CopyPixels(input, 1600, 0);
			Buffer.BlockCopy(input, 0, output, 0, input.Length);
			EyeRegion[] array = eyes;
			foreach (EyeRegion eyeRegion in array)
			{
				for (int j = Math.Max(0, (int)(eyeRegion.Y - eyeRegion.Ry)); (double)j < Math.Min(400.0, eyeRegion.Y + eyeRegion.Ry + 1.0); j++)
				{
					for (int k = Math.Max(0, (int)(eyeRegion.X - eyeRegion.Rx)); (double)k < Math.Min(400.0, eyeRegion.X + eyeRegion.Rx + 1.0); k++)
					{
						double num = ((double)k - eyeRegion.X) / eyeRegion.Rx;
						double num2 = ((double)j - eyeRegion.Y) / eyeRegion.Ry;
						double num3 = Math.Sqrt(num * num + num2 * num2);
						if (!(num3 >= 1.0))
						{
							double num4 = FormMotion.Smooth((1.0 - num3) / 0.38);
							SpriteMesh.Sample(input, output, (j * 400 + k) * 4, (double)k - Direction.X * eyeRegion.Rx * 0.23 * num4, (double)j - Direction.Y * eyeRegion.Ry * 0.23 * num4);
						}
					}
				}
			}
			image.WritePixels(new Int32Rect(0, 0, 400, 400), output, 1600, 0);
			return image;
		}
	}
}
