using System.Windows.Media.Imaging;

namespace MilkFrog
{
	public sealed class FormAnimator
	{
		public readonly PetForm Definition;

		public readonly BitmapSource Idle;

		public readonly EyeFollow Eyes;

		private readonly SpriteMesh mesh;

		public FormAnimator(PetForm definition, BitmapSource original)
		{
			Definition = definition;
			Idle = ((definition.Id == 0) ? original : definition.Load());
			Eyes = new EyeFollow(definition.Eyes);
			mesh = new SpriteMesh(definition);
		}

		public BitmapSource Frame(FormMotion motion)
		{
			return mesh.Render(Eyes.Apply(Idle), motion);
		}

	}
}
