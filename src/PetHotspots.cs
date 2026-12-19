using System;
using System.Windows;

namespace MilkFrog
{
	public static class PetHotspots
	{
		private static readonly double[][] Mouths = new double[7][]
		{
			new double[4] { 159.0, 94.0, 19.0, 12.0 },
			new double[4] { 201.0, 157.0, 34.0, 15.0 },
			new double[4] { 272.0, 159.0, 29.0, 15.0 },
			new double[4] { 142.0, 168.0, 35.0, 37.0 },
			new double[4] { 200.0, 137.0, 37.0, 14.0 },
			new double[4] { 234.0, 107.0, 25.0, 13.0 },
			new double[4] { 200.0, 149.0, 36.0, 12.0 }
		};

		private static readonly double[][] Bodies = new double[7][]
		{
			new double[4] { 195.0, 229.0, 81.0, 108.0 },
			new double[4] { 204.0, 250.0, 98.0, 88.0 },
			new double[4] { 227.0, 263.0, 100.0, 80.0 },
			new double[4] { 230.0, 260.0, 116.0, 70.0 },
			new double[4] { 201.0, 254.0, 131.0, 106.0 },
			new double[4] { 241.0, 246.0, 74.0, 105.0 },
			new double[4] { 200.0, 245.0, 77.0, 90.0 }
		};

		private static readonly double[][] Feet = new double[7][]
		{
			new double[4] { 200.0, 353.0, 84.0, 32.0 },
			new double[4] { 204.0, 355.0, 89.0, 25.0 },
			new double[4] { 235.0, 360.0, 76.0, 22.0 },
			new double[4] { 209.0, 347.0, 140.0, 32.0 },
			new double[4] { 200.0, 364.0, 106.0, 18.0 },
			new double[4] { 212.0, 359.0, 76.0, 27.0 },
			new double[4] { 200.0, 338.0, 65.0, 25.0 }
		};

		private static readonly double[][] Heads = new double[7][]
		{
			new double[4] { 188.0, 80.0, 48.0, 45.0 },
			new double[4] { 202.0, 126.0, 62.0, 56.0 },
			new double[4] { 270.0, 115.0, 55.0, 62.0 },
			new double[4] { 143.0, 137.0, 69.0, 85.0 },
			new double[4] { 200.0, 107.0, 93.0, 64.0 },
			new double[4] { 223.0, 89.0, 43.0, 44.0 },
			new double[4] { 200.0, 103.0, 73.0, 65.0 }
		};

		private static bool Contains(Point p, double[] e)
		{
			return Math.Pow((p.X - e[0]) / e[2], 2.0) + Math.Pow((p.Y - e[1]) / e[3], 2.0) <= 1.0;
		}

		public static Point Mouth(int id)
		{
			return new Point(Mouths[id][0], Mouths[id][1]);
		}

		public static PetZone Resolve(int id, Point p, bool opaque)
		{
			if (!opaque)
			{
				return PetZone.None;
			}
			if (Contains(p, Mouths[id]))
			{
				return PetZone.Mouth;
			}
			if (Contains(p, Bodies[id]))
			{
				return PetZone.Body;
			}
			if (Contains(p, Feet[id]))
			{
				return PetZone.Feet;
			}
			if (Contains(p, Heads[id]))
			{
				return PetZone.Head;
			}
			return PetZone.Body;
		}

		public static Point Inverse(PetForm form, FormMotion pose, Point target)
		{
			for (int i = 0; i < 32; i++)
			{
				for (int j = 0; j < 32; j++)
				{
					Point a = new Point((double)j * 400.0 / 32.0, (double)i * 400.0 / 32.0);
					Point point = new Point((double)(j + 1) * 400.0 / 32.0, a.Y);
					Point c = new Point(a.X, (double)(i + 1) * 400.0 / 32.0);
					Point b = new Point(point.X, c.Y);
					Point result;
					if (Triangle(target, form, pose, a, point, c, out result) || Triangle(target, form, pose, point, b, c, out result))
					{
						return result;
					}
				}
			}
			return new Point(-1.0, -1.0);
		}

		private static bool Triangle(Point p, PetForm form, FormMotion pose, Point a, Point b, Point c, out Point result)
		{
			Point point = SpriteMesh.Map(form, a.X, a.Y, pose);
			Point point2 = SpriteMesh.Map(form, b.X, b.Y, pose);
			Point point3 = SpriteMesh.Map(form, c.X, c.Y, pose);
			double num = (point2.Y - point3.Y) * (point.X - point3.X) + (point3.X - point2.X) * (point.Y - point3.Y);
			result = default(Point);
			if (Math.Abs(num) < 1E-05)
			{
				return false;
			}
			double num2 = ((point2.Y - point3.Y) * (p.X - point3.X) + (point3.X - point2.X) * (p.Y - point3.Y)) / num;
			double num3 = ((point3.Y - point.Y) * (p.X - point3.X) + (point.X - point3.X) * (p.Y - point3.Y)) / num;
			double num4 = 1.0 - num2 - num3;
			if (num2 < 0.0 || num3 < 0.0 || num4 < 0.0)
			{
				return false;
			}
			result = new Point(a.X * num2 + b.X * num3 + c.X * num4, a.Y * num2 + b.Y * num3 + c.Y * num4);
			return true;
		}
	}
}
