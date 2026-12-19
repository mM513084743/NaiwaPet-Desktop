using System;
using System.Windows;

namespace MilkFrog
{
	public sealed class StrollController
	{
		private readonly Random random;

		private Point start;

		private Point target;

		private double age;

		private double duration;

		private double rest = 1.2;

		private double arc;

		private int nextFacing = -1;

		public int Facing { get; private set; }

		public WalkPhase Phase { get; private set; }

		public double Gait { get; private set; }

		public double Strength { get; private set; }

		public double TurnWidth { get; private set; }

		public StrollController()
			: this(new Random())
		{
		}

		public StrollController(Random random)
		{
			this.random = random;
			Facing = -1;
			TurnWidth = 1.0;
		}

		public void Face(int direction)
		{
			Facing = ((direction >= 0) ? 1 : (-1));
			TurnWidth = 1.0;
		}

		private static double Clamp(double value, double min, double max)
		{
			return Math.Max(min, Math.Min(max, value));
		}

		private static double Smooth(double value)
		{
			return value * value * value * (value * (value * 6.0 - 15.0) + 10.0);
		}

		public void Interrupt(double dt)
		{
			Phase = WalkPhase.Resting;
			age = 0.0;
			rest = Math.Max(rest, 1.2);
			TurnWidth = 1.0;
			Strength = Math.Max(0.0, Strength - Math.Max(0.0, dt) * 5.0);
		}

		public Point Update(double dt, Point position, Rect area, double size, bool blocked)
		{
			if (dt <= 0.0)
			{
				return position;
			}
			if (dt > 0.5)
			{
				Interrupt(0.5);
				return position;
			}
			dt = Math.Min(dt, 0.1);
			if (blocked)
			{
				Interrupt(dt);
				return position;
			}
			double num = Math.Max(area.Left, area.Right - size);
			double num2 = Math.Max(area.Top, area.Bottom - size);
			Point point = new Point(Clamp(position.X, area.Left, num), Clamp(position.Y, area.Top, num2));
			if ((point - position).Length > 0.01)
			{
				Interrupt(dt);
				return point;
			}
			age += dt;
			if (Phase == WalkPhase.Resting)
			{
				Strength = Math.Max(0.0, Strength - dt * 4.0);
				TurnWidth = 1.0;
				if (age < rest)
				{
					return position;
				}
				double num3 = position.X - area.Left;
				double num4 = num - position.X;
				int num5 = ((random.NextDouble() < 0.74) ? Facing : (-Facing));
				double num6 = Math.Min(65.0, size * 0.3);
				if (num5 < 0 && num3 < num6)
				{
					num5 = 1;
				}
				if (num5 > 0 && num4 < num6)
				{
					num5 = -1;
				}
				double num7 = ((num5 < 0) ? num3 : num4);
				if (num7 < 8.0)
				{
					age = 0.0;
					rest = 2.0;
					return position;
				}
				double num8 = Math.Min(num7, size * (0.42 + random.NextDouble() * 0.85));
				start = position;
				target = new Point(position.X + (double)num5 * num8, Clamp(position.Y + (random.NextDouble() - 0.5) * size * 0.15, area.Top, num2));
				arc = (random.NextDouble() - 0.5) * Math.Min(16.0, size * 0.065);
				arc = Clamp(arc, area.Top - Math.Min(start.Y, target.Y), num2 - Math.Max(start.Y, target.Y));
				duration = Math.Max(2.8, 1.875 * (target - start).Length / (size * (0.11 + random.NextDouble() * 0.045)));
				nextFacing = num5;
				age = 0.0;
				Phase = ((num5 != Facing) ? WalkPhase.Turning : WalkPhase.Walking);
				return position;
			}
			if (Phase == WalkPhase.Turning)
			{
				double num9 = Math.Min(1.0, age / 0.58);
				TurnWidth = 0.28 + 0.72 * Math.Abs(Math.Cos(Math.PI * Smooth(num9)));
				if (num9 >= 0.5)
				{
					Facing = nextFacing;
				}
				if (num9 >= 1.0)
				{
					Phase = WalkPhase.Walking;
					age = 0.0;
					TurnWidth = 1.0;
				}
				return position;
			}
			double num10 = Math.Min(1.0, age / duration);
			double num11 = Smooth(num10);
			Point point2 = new Point(start.X + (target.X - start.X) * num11, start.Y + (target.Y - start.Y) * num11 + arc * Math.Sin(Math.PI * num11));
			point2.X = Clamp(point2.X, area.Left, num);
			point2.Y = Clamp(point2.Y, area.Top, num2);
			double length = (point2 - position).Length;
			double num12 = Math.Max(0.1, (size - 24.0) / 400.0);
			Gait += length / (50.0 * num12) * Math.PI * 2.0;
			double num13 = length / dt;
			double num14 = Clamp(num13 / (size * 0.07), 0.0, 1.0);
			Strength += Clamp(num14 - Strength, (0.0 - dt) * 4.0, dt * 3.0);
			if (num10 >= 1.0)
			{
				Phase = WalkPhase.Resting;
				age = 0.0;
				rest = 2.4 + random.NextDouble() * 4.8;
			}
			return point2;
		}
	}
}
