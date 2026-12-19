using System;
using System.Windows;

namespace MilkFrog
{
	public sealed class CompanionActor
	{
		public readonly int Form;

		public readonly StrollController Walk;

		private Point destination;

		public Point Position { get; private set; }

		public Point SplitOrigin { get; private set; }

		public double SplitAge { get; private set; }

		public double PhaseOffset { get; private set; }

		public bool IsNew { get; private set; }

		public bool Splitting
		{
			get
			{
				return SplitAge < 1.0;
			}
		}

		public CompanionActor(int form, Point position, Random random)
		{
			Form = form;
			Position = position;
			Walk = new StrollController(new Random(random.Next()));
			PhaseOffset = random.NextDouble() * 10.0;
			SplitAge = 1.0;
		}

		public void Separate(Point target, bool isNew)
		{
			SplitOrigin = Position;
			destination = target;
			SplitAge = 0.0;
			IsNew = isNew;
			Walk.Interrupt(0.5);
			Walk.Face((target.X >= Position.X) ? 1 : (-1));
		}

		public void Update(double dt, Rect bounds, double size)
		{
			if (Splitting)
			{
				SplitAge = Math.Min(1.0, SplitAge + Math.Min(0.1, Math.Max(0.0, dt)) / 1.05);
				double splitAge = SplitAge;
				double num = splitAge * splitAge * splitAge * (splitAge * (splitAge * 6.0 - 15.0) + 10.0);
				Position = new Point(SplitOrigin.X + (destination.X - SplitOrigin.X) * num, SplitOrigin.Y + (destination.Y - SplitOrigin.Y) * num - 8.0 * Math.Sin(Math.PI * splitAge));
				Position = CompanionFlock.Clamp(Position, bounds, size);
			}
			else
			{
				Position = Walk.Update(dt, Position, bounds, size, false);
			}
		}
	}
}
