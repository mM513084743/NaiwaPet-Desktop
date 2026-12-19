using System;

namespace MilkFrog
{
	public sealed class FormMotion
	{
		public double StretchX = 1.0;

		public double StretchY = 1.0;

		public double Angle;

		public double Lift;

		public double Hop;

		public double Peck;

		public double Sniff;

		public double Wing;

		public double Tail;

		public double Step;

		public double Strength;

		public double BellyWave;

		public double LaughWave;

		public bool Rice;

		public static double Limit(double x)
		{
			return Math.Max(0.0, Math.Min(1.0, x));
		}

		public static double Smooth(double x)
		{
			x = Limit(x);
			return x * x * (3.0 - 2.0 * x);
		}

		private static double Pulse(double t, double start, double length)
		{
			double num = (t - start) / length;
			if (!(num > 0.0) || !(num < 1.0))
			{
				return 0.0;
			}
			return Math.Pow(Math.Sin(Math.PI * num), 2.0);
		}

		public static FormMotion At(int id, double time, double gait, double walking, bool paused, double laughAge, double pokeAge)
		{
			FormMotion formMotion = new FormMotion();
			if (paused)
			{
				return formMotion;
			}
			formMotion.Step = gait;
			formMotion.Strength = walking;
			double num = 1.0 - walking;
			switch (id)
			{
			case 1:
			{
				double t2 = time % 4.6;
				formMotion.Hop = num * (Pulse(t2, 0.55, 0.68) + 0.72 * Pulse(t2, 1.37, 0.6)) + walking * Math.Pow(Math.Sin(gait), 2.0);
				formMotion.Lift = -24.0 * formMotion.Hop;
				double num2 = num * (Pulse(t2, 0.36, 0.24) + Pulse(t2, 1.16, 0.24) + Pulse(t2, 1.91, 0.25));
				formMotion.StretchX = 1.0 + 0.045 * num2 - 0.025 * formMotion.Hop;
				formMotion.StretchY = 1.0 - 0.065 * num2 + 0.025 * formMotion.Hop;
				formMotion.Angle = 1.3 * Math.Sin(time * 2.1);
				formMotion.Tail = Math.Sin(time * 3.0) * 0.7;
				break;
			}
			case 2:
			{
				double t = time % 7.6;
				formMotion.Peck = num * Math.Max(Pulse(t, 1.1, 1.18), Math.Max(Pulse(t, 2.65, 1.08), Pulse(t, 4.05, 0.95)));
				formMotion.Rice = walking < 0.12;
				formMotion.StretchY = 1.0 - 0.09 * formMotion.Peck;
				formMotion.StretchX = 1.0 + 0.025 * formMotion.Peck;
				formMotion.Angle = 5.0 * formMotion.Peck;
				formMotion.Lift = -2.0 * Math.Abs(Math.Sin(gait)) * walking;
				break;
			}
			case 3:
				formMotion.Sniff = num * (0.4 + 0.6 * Pulse(time % 6.8, 0.7, 4.9));
				formMotion.Angle = -2.0 * formMotion.Sniff;
				formMotion.Tail = Math.Sin(time * 5.1);
				formMotion.Lift = -2.0 * Math.Abs(Math.Sin(gait * 2.0)) * walking;
				break;
			case 4:
				formMotion.Angle = Math.Sin(time * 1.65) * 3.0 * num + Math.Sin(gait) * 8.0 * walking;
				formMotion.StretchX = 1.0 + 0.007 * Math.Sin(time * 2.0);
				formMotion.StretchY = 1.0 - 0.007 * Math.Sin(time * 2.0);
				formMotion.Lift = -3.0 * Math.Abs(Math.Sin(gait)) * walking;
				break;
			case 5:
				formMotion.Wing = 0.5 + 0.5 * Math.Sin(time * 5.4);
				formMotion.Lift = -10.0 - 5.0 * Math.Sin(time * 2.7) - 4.0 * walking;
				formMotion.Angle = 1.6 * Math.Sin(time * 1.5);
				break;
			case 6:
				formMotion.Hop = Math.Sin(time * 2.0) * num;
				formMotion.Angle = Math.Sin(time * 1.8) * 1.8 * num + Math.Sin(gait) * 2.0 * walking;
				formMotion.StretchX = 1.0 + 0.009 * Math.Sin(time * 2.2);
				formMotion.StretchY = 1.0 - 0.009 * Math.Sin(time * 2.2);
				formMotion.Lift = -3.0 * Math.Abs(Math.Sin(gait)) * walking;
				break;
			}
			if (laughAge >= 0.0)
			{
				formMotion.Rice = false;
				formMotion.Peck = (formMotion.Sniff = 0.0);
				formMotion.LaughWave = Math.Sin(laughAge * 22.0) * (0.6 + 0.4 * Math.Sin(laughAge * 3.0) * Math.Sin(laughAge * 3.0));
				formMotion.StretchX *= 1.0 + 0.026 * formMotion.LaughWave;
				formMotion.StretchY *= 1.0 - 0.035 * formMotion.LaughWave;
				formMotion.Angle += 2.8 * formMotion.LaughWave;
				formMotion.Lift -= Math.Abs(formMotion.LaughWave) * 3.0;
			}
			if (pokeAge >= 0.0)
			{
				formMotion.Rice = false;
				formMotion.Peck = (formMotion.Sniff = 0.0);
				formMotion.BellyWave = -0.38 * Math.Cos(pokeAge * 15.0) * Math.Exp((0.0 - pokeAge) * 1.8);
			}
			return formMotion;
		}
	}
}
