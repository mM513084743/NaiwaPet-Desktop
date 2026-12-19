using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MilkFrog
{
	public sealed class SpriteMesh
	{
		private const int N = 32;

		private const int Side = 33;

		private readonly PetForm form;

		private readonly byte[] input = new byte[640000];

		private readonly byte[] output = new byte[640000];

		private readonly Point[] vertices = new Point[1089];

		private readonly WriteableBitmap image = new WriteableBitmap(400, 400, 96.0, 96.0, PixelFormats.Pbgra32, null);

		public SpriteMesh(PetForm form)
		{
			this.form = form;
		}

		public static Point Map(PetForm form, double x, double y, FormMotion m)
		{
			double num = x / 400.0;
			double num2 = y / 400.0;
			double num3 = 0.0;
			double num4 = 0.0;
			if (form.Id == 1)
			{
				double num5 = FormMotion.Smooth((0.37 - num2) / 0.16);
				num3 += (double)((!(num < 0.5)) ? 1 : (-1)) * num5 * 2.5 * m.Hop;
				num4 += num5 * 2.0 * m.Hop;
				double num6 = FormMotion.Smooth((num - 0.68) / 0.13) * FormMotion.Smooth((num2 - 0.66) / 0.1);
				num4 += num6 * m.Tail * 6.0;
			}
			if (form.Id == 2)
			{
				double num7 = FormMotion.Smooth((0.64 - num2) / 0.3) * FormMotion.Smooth((num - 0.39) / 0.15);
				double num8 = 1.35 * m.Peck * num7;
				double num9 = Math.Cos(num8);
				double num10 = Math.Sin(num8);
				double num11 = x - 238.0;
				double num12 = y - 236.0;
				num3 += num9 * num11 - num10 * num12 - num11 - 50.0 * m.Peck * num7;
				num4 += num10 * num11 + num9 * num12 - num12 + 104.0 * m.Peck * num7;
			}
			if (form.Id == 3)
			{
				double num13 = FormMotion.Smooth((0.67 - num2) / 0.27) * (1.0 - FormMotion.Smooth((num - 0.5) / 0.19));
				double num14 = -0.35 * m.Sniff * num13;
				double num15 = Math.Cos(num14);
				double num16 = Math.Sin(num14);
				double num17 = x - 181.0;
				double num18 = y - 227.0;
				num3 += num15 * num17 - num16 * num18 - num17;
				num4 += num16 * num17 + num15 * num18 - num18 + 12.0 * m.Sniff * num13;
				num3 += num13 * m.Sniff * 2.0 * Math.Sin(m.Tail * 2.0);
				double num19 = FormMotion.Smooth((num - 0.75) / 0.1) * FormMotion.Smooth((0.57 - num2) / 0.15);
				num3 += num19 * 8.0 * m.Tail;
			}
			if (form.Id == 5)
			{
				double num20 = FormMotion.Smooth((0.45 - num) / 0.14) * FormMotion.Smooth((0.66 - num2) / 0.14) * FormMotion.Smooth((num2 - 0.13) / 0.1);
				num3 += (176.0 - x) * 0.32 * m.Wing * num20;
				num4 += (x - 176.0) * 0.23 * m.Wing * num20;
				double num21 = FormMotion.Smooth((num - 0.64) / 0.07) * (1.0 - FormMotion.Smooth((num - 0.77) / 0.04)) * FormMotion.Smooth((0.4 - num2) / 0.1);
				num3 += (262.0 - x) * 0.22 * m.Wing * num21;
				num4 -= (x - 262.0) * 0.32 * m.Wing * num21;
			}
			if (form.Id == 6)
			{
				double num22 = FormMotion.Smooth((Math.Abs(num - 0.5) - 0.2) / 0.06) * FormMotion.Smooth((num2 - 0.4) / 0.08) * (1.0 - FormMotion.Smooth((num2 - 0.7) / 0.08));
				num4 += 2.0 * m.Hop * num22;
			}
			if (m.Strength > 0.0 && (form.Id == 2 || form.Id == 3 || form.Id == 6))
			{
				double num23 = FormMotion.Smooth((num2 - ((form.Id == 3) ? 0.65 : ((form.Id == 6) ? 0.74 : 0.79))) / 0.15);
				double num24 = ((form.Id == 3) ? Math.Cos((num - 0.25) * Math.PI * 5.0) : Math.Tanh((num - ((form.Id == 6) ? 0.5 : 0.59)) * 16.0));
				num3 += Math.Sin(m.Step) * num24 * 7.0 * m.Strength * num23;
				num4 -= Math.Max(0.0, Math.Cos(m.Step) * num24) * 7.0 * m.Strength * num23;
			}
			if (m.BellyWave != 0.0 || m.LaughWave != 0.0)
			{
				double num25 = num - form.Belly.X;
				double num26 = num2 - form.Belly.Y;
				double num27 = num25 * num25 / 0.0576 + num26 * num26 / 0.0625;
				double num28 = ((num27 < 1.0) ? ((1.0 - num27) * (1.0 - num27)) : 0.0);
				num3 += num25 * 400.0 * num28 * m.BellyWave;
				num4 -= num26 * 400.0 * num28 * m.BellyWave * 0.65;
				num3 += num28 * m.LaughWave * 3.0;
			}
			return new Point(x + num3, y + num4);
		}

		public static Point GazeCursor(PetForm form, FormMotion motion, Point cursor)
		{
			if (form.Eyes.Length == 0)
			{
				return cursor;
			}
			double num = 0.0;
			double num2 = 0.0;
			EyeRegion[] eyes = form.Eyes;
			foreach (EyeRegion eyeRegion in eyes)
			{
				num += eyeRegion.X;
				num2 += eyeRegion.Y;
			}
			num /= (double)form.Eyes.Length;
			num2 /= (double)form.Eyes.Length;
			Point point = Map(form, num, num2, motion);
			Point point2 = Map(form, num + 1.0, num2, motion);
			Point point3 = Map(form, num, num2 + 1.0, motion);
			double num3 = point2.X - point.X;
			double num4 = point3.X - point.X;
			double num5 = point2.Y - point.Y;
			double num6 = point3.Y - point.Y;
			double num7 = num3 * num6 - num4 * num5;
			if (Math.Abs(num7) < 0.05)
			{
				return new Point(num, num2);
			}
			double num8 = cursor.X - point.X;
			double num9 = cursor.Y - point.Y;
			return new Point(num + (num6 * num8 - num4 * num9) / num7, num2 + ((0.0 - num5) * num8 + num3 * num9) / num7);
		}

		public BitmapSource Render(BitmapSource source, FormMotion motion)
		{
			source.CopyPixels(input, 1600, 0);
			Array.Clear(output, 0, output.Length);
			for (int i = 0; i <= 32; i++)
			{
				for (int j = 0; j <= 32; j++)
				{
					vertices[i * 33 + j] = Map(form, (double)j * 399.0 / 32.0, (double)i * 399.0 / 32.0, motion);
				}
			}
			for (int num = 31; num >= 0; num--)
			{
				for (int k = 0; k < 32; k++)
				{
					int num2 = num * 33 + k;
					int num3 = num2 + 1;
					int num4 = num2 + 33;
					int bi = num4 + 1;
					Triangle(num2, num3, num4);
					Triangle(num3, bi, num4);
				}
			}
			if (motion.Rice)
			{
				for (int l = 0; l < 6; l++)
				{
					int num5 = 291 + l * 9;
					int num6 = 365 + l % 3 * 3;
					for (int m = num6 - 1; m <= num6 + 1; m++)
					{
						for (int n = num5 - 2; n <= num5 + 2; n++)
						{
							if (!((double)((n - num5) * (n - num5)) / 6.25 + (double)((m - num6) * (m - num6)) / 1.5 > 1.0))
							{
								int num7 = (m * 400 + n) * 4;
								output[num7] = 178;
								output[num7 + 1] = 230;
								output[num7 + 2] = 247;
								output[num7 + 3] = byte.MaxValue;
							}
						}
					}
				}
			}
			image.WritePixels(new Int32Rect(0, 0, 400, 400), output, 1600, 0);
			return image;
		}

		private void Triangle(int ai, int bi, int ci)
		{
			Point point = vertices[ai];
			Point point2 = vertices[bi];
			Point point3 = vertices[ci];
			double num = (point2.Y - point3.Y) * (point.X - point3.X) + (point3.X - point2.X) * (point.Y - point3.Y);
			if (Math.Abs(num) < 1E-05)
			{
				return;
			}
			double num2 = (double)(ai % 33) * 399.0 / 32.0;
			double num3 = (double)(ai / 33) * 399.0 / 32.0;
			double num4 = (double)(bi % 33) * 399.0 / 32.0;
			double num5 = (double)(bi / 33) * 399.0 / 32.0;
			double num6 = (double)(ci % 33) * 399.0 / 32.0;
			double num7 = (double)(ci / 33) * 399.0 / 32.0;
			int num8 = Math.Max(0, (int)Math.Floor(Math.Min(point.X, Math.Min(point2.X, point3.X))));
			int num9 = Math.Min(399, (int)Math.Ceiling(Math.Max(point.X, Math.Max(point2.X, point3.X))));
			int num10 = Math.Max(0, (int)Math.Floor(Math.Min(point.Y, Math.Min(point2.Y, point3.Y))));
			int num11 = Math.Min(399, (int)Math.Ceiling(Math.Max(point.Y, Math.Max(point2.Y, point3.Y))));
			double num12 = (point2.Y - point3.Y) / num;
			double num13 = (point3.X - point2.X) / num;
			double num14 = (point3.Y - point.Y) / num;
			double num15 = (point.X - point3.X) / num;
			for (int i = num10; i <= num11; i++)
			{
				double num16 = num12 * ((double)num8 - point3.X) + num13 * ((double)i - point3.Y);
				double num17 = num14 * ((double)num8 - point3.X) + num15 * ((double)i - point3.Y);
				int num18 = num8;
				while (num18 <= num9)
				{
					double num19 = 1.0 - num16 - num17;
					if (!(num16 < -1E-05) && !(num17 < -1E-05) && !(num19 < -1E-05))
					{
						double num20 = num16 * num2 + num17 * num4 + num19 * num6;
						double num21 = num16 * num3 + num17 * num5 + num19 * num7;
						int num22 = Math.Max(0, Math.Min(399, (int)num20));
						int num23 = Math.Max(0, Math.Min(399, (int)num21));
						if (input[(num23 * 400 + num22) * 4 + 3] != 0)
						{
							int num24 = (i * 400 + num18) * 4;
							byte b = output[num24];
							byte b2 = output[num24 + 1];
							byte b3 = output[num24 + 2];
							byte b4 = output[num24 + 3];
							Sample(input, output, num24, num20, num21);
							if (output[num24 + 3] < byte.MaxValue && b4 > 0)
							{
								double num25 = 1.0 - (double)(int)output[num24 + 3] / 255.0;
								output[num24] = (byte)Math.Min(255.0, (double)(int)output[num24] + (double)(int)b * num25);
								output[num24 + 1] = (byte)Math.Min(255.0, (double)(int)output[num24 + 1] + (double)(int)b2 * num25);
								output[num24 + 2] = (byte)Math.Min(255.0, (double)(int)output[num24 + 2] + (double)(int)b3 * num25);
								output[num24 + 3] = (byte)Math.Min(255.0, (double)(int)output[num24 + 3] + (double)(int)b4 * num25);
							}
						}
					}
					num18++;
					num16 += num12;
					num17 += num14;
				}
			}
		}

		public static void Sample(byte[] source, byte[] destination, int q, double x, double y)
		{
			x = Math.Max(0.0, Math.Min(398.999, x));
			y = Math.Max(0.0, Math.Min(398.999, y));
			int num = (int)x;
			int num2 = (int)y;
			int num3 = (num2 * 400 + num) * 4;
			double num4 = x - (double)num;
			double num5 = y - (double)num2;
			double num6 = (1.0 - num4) * (1.0 - num5);
			double num7 = num4 * (1.0 - num5);
			double num8 = (1.0 - num4) * num5;
			double num9 = num4 * num5;
			for (int i = 0; i < 4; i++)
			{
				destination[q + i] = (byte)((double)(int)source[num3 + i] * num6 + (double)(int)source[num3 + 4 + i] * num7 + (double)(int)source[num3 + 1600 + i] * num8 + (double)(int)source[num3 + 1604 + i] * num9);
			}
		}
	}
}
