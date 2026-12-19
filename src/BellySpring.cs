using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MilkFrog
{
	public sealed class BellySpring
	{
		private readonly int width;

		private readonly int height;

		private readonly int stride;

		private readonly byte[] source;

		private readonly byte[] output;

		private readonly WriteableBitmap image;

		private readonly double[] weights;

		private readonly double[] dxs;

		private readonly double[] dys;

		public BellySpring(BitmapSource idle)
		{
			FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap(idle, PixelFormats.Pbgra32, null, 0.0);
			width = formatConvertedBitmap.PixelWidth;
			height = formatConvertedBitmap.PixelHeight;
			stride = width * 4;
			source = new byte[stride * height];
			output = new byte[source.Length];
			formatConvertedBitmap.CopyPixels(source, stride, 0);
			image = new WriteableBitmap(width, height, 96.0, 96.0, PixelFormats.Pbgra32, null);
			weights = new double[width * height];
			dxs = new double[weights.Length];
			dys = new double[weights.Length];
			for (int i = 0; i < height; i++)
			{
				for (int j = 0; j < width; j++)
				{
					int num = i * width + j;
					double num2 = (double)j - (double)width * 0.48;
					double num3 = (double)i - (double)height * 0.54;
					dxs[num] = num2;
					dys[num] = num3;
					double num4 = num2 * num2 / ((double)(width * width) * 0.24 * 0.24) + num3 * num3 / ((double)(height * height) * 0.26 * 0.26);
					weights[num] = ((num4 < 1.0) ? Math.Pow(1.0 - num4, 2.0) : 0.0);
				}
			}
		}

		public BitmapSource At(double seconds)
		{
			double num = -0.58 * Math.Cos(seconds * 15.0) * Math.Exp((0.0 - seconds) * 1.8);
			Buffer.BlockCopy(source, 0, output, 0, source.Length);
			for (int i = 0; i < height; i++)
			{
				for (int j = 0; j < width; j++)
				{
					int num2 = i * width + j;
					if (weights[num2] == 0.0)
					{
						continue;
					}
					double num3 = num * weights[num2];
					double num4 = (double)j - dxs[num2] * num3;
					double num5 = (double)i + dys[num2] * num3 * 0.65;
					int num6 = (int)Math.Floor(num4);
					int num7 = (int)Math.Floor(num5);
					if (num6 >= 0 && num6 < width - 1 && num7 >= 0 && num7 < height - 1)
					{
						double num8 = num4 - (double)num6;
						double num9 = num5 - (double)num7;
						int num10 = num7 * stride + num6 * 4;
						int num11 = num2 * 4;
						for (int k = 0; k < 4; k++)
						{
							output[num11 + k] = (byte)((double)(int)source[num10 + k] * (1.0 - num8) * (1.0 - num9) + (double)(int)source[num10 + 4 + k] * num8 * (1.0 - num9) + (double)(int)source[num10 + stride + k] * (1.0 - num8) * num9 + (double)(int)source[num10 + stride + 4 + k] * num8 * num9);
						}
					}
				}
			}
			image.WritePixels(new Int32Rect(0, 0, width, height), output, stride, 0);
			return image;
		}

		public static bool Hit(double x, double y)
		{
			double num = (x - 0.47) / 0.2;
			double num2 = (y - 0.54) / 0.19;
			return num * num + num2 * num2 <= 1.0;
		}
	}
}
