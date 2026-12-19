using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MilkFrog
{
	public sealed class PetForm
	{
		public readonly int Id;

		public readonly int NativeFacing;

		public readonly string Key;

		public readonly string Name;

		public readonly string Description;

		public readonly EyeRegion[] Eyes;

		public readonly Point Belly;

		public static readonly PetForm[] All = new PetForm[7]
		{
			new PetForm(0, "frog", "奶蛙", "原来的圆肚肚奶蛙", -1, new Point(0.48, 0.54), new EyeRegion(182.0, 72.0, 9.0, 8.0), new EyeRegion(159.0, 73.0, 2.2, 5.0)),
			new PetForm(1, "mouse", "奶鼠", "蹦蹦跳跳 · 耳朵轻颤", 1, new Point(0.51, 0.59), E(0.416, 0.287, 0.036, 0.037), E(0.595, 0.287, 0.036, 0.037)),
			new PetForm(2, "chicken", "奶鸡", "低头啄米 · 咯咯哒", 1, new Point(0.57, 0.65), E(0.623, 0.236, 0.04, 0.037), E(0.772, 0.237, 0.019, 0.035)),
			new PetForm(3, "dog", "奶狗", "原图笑脸 · 尾巴轻摇", -1, new Point(0.57, 0.61)),
			new PetForm(4, "egg", "奶蛋", "圆滚滚 · 轻轻左右摇", 1, new Point(0.5, 0.59), E(0.382, 0.241, 0.046, 0.049), E(0.625, 0.241, 0.047, 0.049)),
			new PetForm(5, "angel", "天使奶蛙", "白羽扇动 · 轻盈漂浮", 1, new Point(0.64, 0.59), E(0.539, 0.188, 0.03, 0.031), E(0.634, 0.154, 0.022, 0.014)),
			new PetForm(6, "baby", "小奶蛙", "圆圆小肚子 · 轻轻摇摆", 1, new Point(0.49, 0.61), E(0.36, 0.258, 0.031, 0.042), E(0.615, 0.258, 0.031, 0.042))
		};

		public PetForm(int id, string key, string name, string description, int facing, Point belly, params EyeRegion[] eyes)
		{
			Id = id;
			Key = key;
			Name = name;
			Description = description;
			NativeFacing = facing;
			Belly = belly;
			Eyes = eyes;
		}

		private static EyeRegion E(double x, double y, double rx, double ry)
		{
			return new EyeRegion(24.0 + 352.0 * x, 24.0 + 352.0 * y, 352.0 * rx, 352.0 * ry);
		}

		public static PetForm Get(int id)
		{
			return All[(id >= 0 && id < All.Length) ? id : 0];
		}

		public BitmapSource Load()
		{
			return LoadSprite(Key);
		}

		public static BitmapSource LoadSprite(string key)
		{
			using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("MilkFrog.Forms." + key))
			{
				if (stream == null)
				{
					throw new InvalidDataException("Missing form: " + key);
				}
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.StreamSource = stream;
				bitmapImage.EndInit();
				bitmapImage.Freeze();
				DrawingVisual drawingVisual = new DrawingVisual();
				RenderOptions.SetBitmapScalingMode(drawingVisual, BitmapScalingMode.HighQuality);
				double num = 352.0 / (double)Math.Max(bitmapImage.PixelWidth, bitmapImage.PixelHeight);
				double num2 = (double)bitmapImage.PixelWidth * num;
				double num3 = (double)bitmapImage.PixelHeight * num;
				using (DrawingContext drawingContext = drawingVisual.RenderOpen())
				{
					drawingContext.DrawImage(bitmapImage, new Rect((400.0 - num2) / 2.0, 376.0 - num3, num2, num3));
				}
				RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(400, 400, 96.0, 96.0, PixelFormats.Pbgra32);
				renderTargetBitmap.Render(drawingVisual);
				renderTargetBitmap.Freeze();
				return renderTargetBitmap;
			}
		}

		public bool BellyHit(double x, double y)
		{
			double num = (x - Belly.X) / 0.19;
			double num2 = (y - Belly.Y) / 0.17;
			return num * num + num2 * num2 <= 1.0;
		}
	}
}
