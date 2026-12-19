using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MilkFrog
{
	public sealed class WalkingPose
	{
		private readonly int width;

		private readonly int height;

		private readonly int stride;

		private readonly byte[] pixels;

		private readonly byte[] output;

		private readonly double[] legWeight;

		private readonly double[] leftWeight;

		private readonly WriteableBitmap image;

		private readonly BitmapSource idle;

		private double lastPhase = double.NaN;

		private double lastStrength;

		public WalkingPose(BitmapSource source)
		{
			idle = source;
			FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap(source, PixelFormats.Pbgra32, null, 0.0);
			width = source.PixelWidth;
			height = source.PixelHeight;
			stride = width * 4;
			pixels = new byte[stride * height];
			output = new byte[pixels.Length];
			formatConvertedBitmap.CopyPixels(pixels, stride, 0);
			image = new WriteableBitmap(width, height, 96.0, 96.0, PixelFormats.Pbgra32, null);
			legWeight = new double[width * height];
			leftWeight = new double[legWeight.Length];
			for (int i = 0; i < height; i++)
			{
				for (int j = 0; j < width; j++)
				{
					int num = i * width + j;
					double num2 = Limit(((double)i / (double)height - 0.64) / 0.24);
					legWeight[num] = num2 * num2 * (3.0 - 2.0 * num2);
					double num3 = (double)width * (0.473 + Math.Max(0.0, (double)i / (double)height - 0.67) * 0.12);
					double num4 = Limit(((double)j - num3) / ((double)width * 0.17) + 0.5);
					leftWeight[num] = 1.0 - num4 * num4 * (3.0 - 2.0 * num4);
				}
			}
		}

		private static double Limit(double x)
		{
			return Math.Max(0.0, Math.Min(1.0, x));
		}

		private static void Foot(double phase, out double x, out double lift)
		{
			double num = phase / (Math.PI * 2.0);
			num -= Math.Floor(num);
			if (num < 0.6)
			{
				x = -15.0 + 50.0 * num;
				lift = 0.0;
				return;
			}
			double num2 = (num - 0.6) / 0.4;
			double num3 = num2 * num2 * (3.0 - 2.0 * num2);
			x = 15.0 - 30.0 * num3;
			lift = 13.0 * Math.Sin(Math.PI * num2);
		}

		public BitmapSource At(double phase, double strength)
		{
			strength = Limit(strength);
			if (strength < 0.005)
			{
				lastPhase = double.NaN;
				return idle;
			}
			if (phase == lastPhase && strength == lastStrength)
			{
				return image;
			}
			lastPhase = phase;
			lastStrength = strength;
			double x;
			double lift;
			Foot(phase, out x, out lift);
			double x2;
			double lift2;
			Foot(phase + Math.PI, out x2, out lift2);
			double num = (double)width / 400.0;
			x *= num * strength;
			x2 *= num * strength;
			lift *= (double)height / 400.0 * strength;
			lift2 *= (double)height / 400.0 * strength;
			Buffer.BlockCopy(pixels, 0, output, 0, pixels.Length);
			for (int i = (int)((double)height * 0.64); i < height; i++)
			{
				for (int j = 0; j < width; j++)
				{
					int num2 = i * width + j;
					double num3 = legWeight[num2];
					double num4 = leftWeight[num2];
					double num5 = (double)j - num3 * (x * num4 + x2 * (1.0 - num4));
					double num6 = (double)i + num3 * (lift * num4 + lift2 * (1.0 - num4));
					int num7 = (int)Math.Floor(num5);
					int num8 = (int)Math.Floor(num6);
					int num9 = num2 * 4;
					if (num7 < 0 || num7 >= width - 1 || num8 < 0 || num8 >= height - 1)
					{
						output[num9] = (output[num9 + 1] = (output[num9 + 2] = (output[num9 + 3] = 0)));
						continue;
					}
					double num10 = num5 - (double)num7;
					double num11 = num6 - (double)num8;
					int num12 = num8 * stride + num7 * 4;
					for (int k = 0; k < 4; k++)
					{
						output[num9 + k] = (byte)((double)(int)pixels[num12 + k] * (1.0 - num10) * (1.0 - num11) + (double)(int)pixels[num12 + 4 + k] * num10 * (1.0 - num11) + (double)(int)pixels[num12 + stride + k] * (1.0 - num10) * num11 + (double)(int)pixels[num12 + stride + 4 + k] * num10 * num11);
					}
				}
			}
			image.WritePixels(new Int32Rect(0, 0, width, height), output, stride, 0);
			return image;
		}
	}
}
