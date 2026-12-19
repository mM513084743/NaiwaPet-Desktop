using System;
using System.Collections.Generic;
using System.Windows;

namespace MilkFrog
{
	public sealed class CompanionFlock
	{
		private readonly List<CompanionActor> actors = new List<CompanionActor>();

		private readonly Random random;

		public IList<CompanionActor> Actors
		{
			get
			{
				return actors.AsReadOnly();
			}
		}

		public int TotalCount
		{
			get
			{
				return actors.Count + 1;
			}
		}

		public Rect Bounds { get; private set; }

		public double Size { get; private set; }

		public CompanionFlock(Rect bounds, double size, Random random)
		{
			Bounds = bounds;
			Size = size;
			this.random = random;
		}

		public static Point Clamp(Point p, Rect bounds, double size)
		{
			return new Point(Math.Max(bounds.Left, Math.Min(bounds.Right - size, p.X)), Math.Max(bounds.Top, Math.Min(bounds.Bottom - size, p.Y)));
		}

		private Point Nearby(Point p, double angle, double distance)
		{
			return Clamp(new Point(p.X + Math.Cos(angle) * distance, p.Y + Math.Sin(angle) * distance * 0.6), Bounds, Size);
		}

		public void Summon(int mainForm, Point origin)
		{
			origin = Clamp(origin, Bounds, Size);
			if (actors.Count == 0)
			{
				for (int i = 0; i < PetForm.All.Length; i++)
				{
					if (i != mainForm)
					{
						CompanionActor companionActor = new CompanionActor(i, origin, random);
						double angle = ((double)i + 0.35) * Math.PI * 2.0 / (double)PetForm.All.Length;
						Point point = Nearby(origin, angle, Size * (1.05 + random.NextDouble() * 0.5));
						if ((point - origin).Length < Size * 0.45)
						{
							point = Clamp(new Point(Bounds.Left + random.NextDouble() * Math.Max(0.0, Bounds.Width - Size), Bounds.Top + random.NextDouble() * Math.Max(0.0, Bounds.Height - Size)), Bounds, Size);
						}
						companionActor.Separate(point, true);
						actors.Add(companionActor);
					}
				}
				return;
			}
			int count = actors.Count;
			int num = checked((count + 1) * 2 - 1);
			List<CompanionActor> list = new List<CompanionActor>(count + 1);
			for (int j = 0; j < count; j++)
			{
				list.Add(new CompanionActor(actors[j].Form, actors[j].Position, random));
			}
			list.Add(new CompanionActor(mainForm, origin, random));
			if (actors.Capacity < num)
			{
				actors.Capacity = num;
			}
			for (int k = 0; k < count; k++)
			{
				CompanionActor companionActor2 = actors[k];
				double num2 = random.NextDouble() * Math.PI * 2.0;
				Point target = Nearby(companionActor2.Position, num2, Size * 0.42);
				Point target2 = Nearby(companionActor2.Position, num2 + Math.PI, Size * 0.42);
				companionActor2.Separate(target, false);
				list[k].Separate(target2, true);
			}
			list[count].Separate(Nearby(origin, random.NextDouble() * Math.PI * 2.0, Size * 0.82), true);
			actors.AddRange(list);
		}

		public void Update(double dt)
		{
			foreach (CompanionActor actor in actors)
			{
				actor.Update(dt, Bounds, Size);
			}
		}

		public void Resize(Rect bounds, double size)
		{
			Bounds = bounds;
			Size = size;
			foreach (CompanionActor actor in actors)
			{
				actor.Separate(Clamp(actor.Position, bounds, size), false);
			}
		}
	}
}
