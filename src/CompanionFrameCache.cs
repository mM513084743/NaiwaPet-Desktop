using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MilkFrog
{
	internal sealed class CompanionFrameCache
	{
		private readonly Dictionary<int, BitmapSource> frames = new Dictionary<int, BitmapSource>();

		private readonly Dictionary<int, FormAnimator> animators = new Dictionary<int, FormAnimator>();

		private readonly PetWindow pet;

		private WalkingPose frogWalk;

		public CompanionFrameCache(PetWindow pet)
		{
			this.pet = pet;
		}

		public BitmapSource Get(int id, double time, double gait, bool walking)
		{
			double num = (walking ? (gait / (Math.PI * 2.0)) : (time / 3.0));
			int num2 = (int)((num - Math.Floor(num)) * 16.0);
			int key = id * 32 + (walking ? 16 : 0) + num2;
			BitmapSource value;
			if (frames.TryGetValue(key, out value))
			{
				return value;
			}
			FormAnimator value2;
			if (!animators.TryGetValue(id, out value2))
			{
				value2 = new FormAnimator(PetForm.Get(id), pet.GetForm(0).Idle);
				animators[id] = value2;
			}
			double num3 = (double)num2 * Math.PI * 2.0 / 16.0;
			if (id == 0)
			{
				if (frogWalk == null)
				{
					frogWalk = new WalkingPose(value2.Idle);
				}
				value = (walking ? frogWalk.At(num3, 1.0) : value2.Idle);
			}
			else
			{
				value = value2.Frame(FormMotion.At(id, (double)num2 * 3.0 / 16.0, num3, walking ? 1 : 0, false, -1.0, -1.0));
			}
			DrawingVisual drawingVisual = new DrawingVisual();
			using (DrawingContext drawingContext = drawingVisual.RenderOpen())
			{
				drawingContext.DrawImage(value, new Rect(0.0, 0.0, 224.0, 224.0));
			}
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(224, 224, 96.0, 96.0, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(drawingVisual);
			renderTargetBitmap.Freeze();
			frames[key] = renderTargetBitmap;
			return renderTargetBitmap;
		}
	}
}
