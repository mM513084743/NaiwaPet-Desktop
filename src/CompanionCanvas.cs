using System;
using System.Windows;
using System.Windows.Media;

namespace MilkFrog
{
	internal sealed class CompanionCanvas : FrameworkElement
	{
		private readonly CompanionFlock flock;

		private readonly CompanionFrameCache cache;

		public double Time;

		private static readonly Brush glow = new SolidColorBrush(Color.FromArgb(120, 227, 206, 136));

		private static readonly Pen ring = new Pen(new SolidColorBrush(Color.FromArgb(150, 175, 193, 142)), 1.7);

		public CompanionCanvas(CompanionFlock flock, CompanionFrameCache cache)
		{
			this.flock = flock;
			this.cache = cache;
			base.IsHitTestVisible = false;
			RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.HighQuality);
		}

		protected override void OnRender(DrawingContext dc)
		{
			double size = flock.Size;
			foreach (CompanionActor actor in flock.Actors)
			{
				bool flag = actor.Walk.Strength > 0.15;
				double time = Time + actor.PhaseOffset;
				double gait = actor.Walk.Gait;
				FormMotion formMotion = FormMotion.At(actor.Form, time, gait, flag ? 1 : 0, false, -1.0, -1.0);
				double splitAge = actor.SplitAge;
				double num = (actor.Splitting ? Math.Sin(splitAge * Math.PI) : 0.0);
				double num2 = actor.Position.X - flock.Bounds.Left;
				double num3 = actor.Position.Y - flock.Bounds.Top;
				if (actor.Splitting && actor.IsNew)
				{
					dc.PushOpacity((1.0 - splitAge) * 0.7);
					dc.DrawEllipse(null, ring, new Point(num2 + size * 0.5, num3 + size * 0.62), size * (0.12 + 0.28 * splitAge), size * (0.1 + 0.19 * splitAge));
					for (int i = 0; i < 5; i++)
					{
						double num4 = (double)i * Math.PI * 2.0 / 5.0 + splitAge * 0.7;
						dc.DrawEllipse(glow, null, new Point(num2 + size * 0.5 + Math.Cos(num4) * size * (0.15 + 0.35 * splitAge), num3 + size * 0.55 + Math.Sin(num4) * size * (0.13 + 0.3 * splitAge)), 2.4 * (1.0 - splitAge) + 0.5, 2.4 * (1.0 - splitAge) + 0.5);
					}
					dc.Pop();
				}
				dc.PushOpacity((actor.Splitting && actor.IsNew) ? Math.Min(1.0, 0.18 + splitAge * 2.5) : 1.0);
				dc.PushTransform(new TranslateTransform(num2 + 12.0, num3 + 12.0 + formMotion.Lift * (size - 24.0) / 400.0));
				double num5 = size - 24.0;
				double centerX = num5 * 0.5;
				double centerY = num5 * 0.94;
				double num6 = ((actor.Walk.Facing == PetForm.Get(actor.Form).NativeFacing) ? 1 : (-1));
				dc.PushTransform(new ScaleTransform(num6 * actor.Walk.TurnWidth * formMotion.StretchX * (1.0 + 0.09 * num), formMotion.StretchY * (1.0 - 0.075 * num), centerX, centerY));
				dc.PushTransform(new RotateTransform(formMotion.Angle + Math.Sin(gait) * actor.Walk.Strength, centerX, centerY));
				dc.DrawImage(cache.Get(actor.Form, time, gait, flag), new Rect(0.0, 0.0, num5, num5));
				dc.Pop();
				dc.Pop();
				dc.Pop();
				dc.Pop();
			}
		}
	}
}
