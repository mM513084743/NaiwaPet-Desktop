namespace MilkFrog
{
	public sealed class EyeRegion
	{
		public readonly double X;

		public readonly double Y;

		public readonly double Rx;

		public readonly double Ry;

		public EyeRegion(double x, double y, double rx, double ry)
		{
			X = x;
			Y = y;
			Rx = rx;
			Ry = ry;
		}
	}
}
