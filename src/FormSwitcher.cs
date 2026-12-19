using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace MilkFrog
{
	public sealed class FormSwitcher : Border
	{
		private readonly PetWindow pet;

		private readonly Popup popup;

		private readonly Button toggle;

		public bool IsOpen
		{
			get
			{
				return popup.IsOpen;
			}
		}

		public double RestOpacity
		{
			get
			{
				return 0.65;
			}
		}

		public FormSwitcher(PetWindow pet)
		{
			this.pet = pet;
			base.Width = 104.0;
			base.Height = 35.0;
			base.HorizontalAlignment = HorizontalAlignment.Center;
			base.VerticalAlignment = VerticalAlignment.Top;
			base.Background = Brushes.Transparent;
			toggle = Theme.Button("", Open, true);
			toggle.Width = 30.0;
			toggle.Height = 30.0;
			toggle.Padding = new Thickness(5.0);
			toggle.HorizontalAlignment = HorizontalAlignment.Center;
			toggle.VerticalAlignment = VerticalAlignment.Top;
			toggle.ToolTip = "切换形态";
			toggle.Opacity = RestOpacity;
			AutomationProperties.SetName(toggle, "切换形态");
			Grid grid = new Grid
			{
				Width = 20.0,
				Height = 20.0
			};
			Path element = new Path
			{
				Data = Geometry.Parse("M 4,5 A 7,7 0 0 1 16,7 M 16,15 A 7,7 0 0 1 4,13"),
				Stroke = Theme.Green,
				StrokeThickness = 2.7,
				StrokeStartLineCap = PenLineCap.Round,
				StrokeEndLineCap = PenLineCap.Round
			};
			grid.Children.Add(element);
			grid.Children.Add(new Path
			{
				Data = Geometry.Parse("M 12,7 L 19,5 L 17,12 Z M 8,13 L 1,15 L 3,8 Z"),
				Fill = Theme.Green
			});
			toggle.Content = grid;
			Child = toggle;
			popup = new Popup
			{
				PlacementTarget = toggle,
				Placement = PlacementMode.Top,
				AllowsTransparency = true,
				StaysOpen = false,
				VerticalOffset = -4.0
			};
			Popup obj = popup;
			EventHandler value = delegate
			{
				Fade(base.IsMouseOver);
			};
			obj.Closed += value;
			base.MouseEnter += delegate
			{
				Fade(true);
			};
			base.MouseLeave += delegate
			{
				Fade(popup.IsOpen);
			};
			base.Unloaded += delegate
			{
				Close();
			};
		}

		public void Fade(bool highlighted)
		{
			toggle.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(highlighted ? 1.0 : RestOpacity, TimeSpan.FromMilliseconds(150.0)));
		}

		public void Open()
		{
			if (popup.IsOpen)
			{
				Close();
				return;
			}
			pet.PrepareFormSwitch();
			popup.Child = Picker();
			popup.IsOpen = true;
			Fade(true);
		}

		internal Border Picker()
		{
			var panel = new StackPanel();
			var active = pet.CurrentForm.Definition;
			var header = new DockPanel { Margin = new Thickness(10,0,14,0) };
			header.Children.Add(new Image { Source = pet.CurrentForm.Idle, Width=66, Height=68 });
			var info = new StackPanel { VerticalAlignment=VerticalAlignment.Center, Margin=new Thickness(6,0,0,0) };
			var name = Theme.Text(active.Name,17);
			name.FontWeight = FontWeights.Bold;
			info.Children.Add(name);
			info.Children.Add(Theme.Text(active.Description,12));
			var badge = new Border {
				Background=Theme.Green, CornerRadius=new CornerRadius(10), VerticalAlignment=VerticalAlignment.Center,
				Padding=new Thickness(9,3,9,3), Child=Theme.Text("使用中",11,Brushes.White)
			};
			DockPanel.SetDock(badge,Dock.Right);
			header.Children.Add(badge);
			header.Children.Add(info);
			panel.Children.Add(new Border { Background=Theme.Gold, Child=header, CornerRadius=new CornerRadius(14) });
			var grid = new UniformGrid { Columns=3, Rows=2, Margin=new Thickness(-3,6,-3,-3) };
			foreach (var form in PetForm.All)
			{
				if (form.Id == active.Id) continue;
				var content = new StackPanel();
				content.Children.Add(new Image { Source=pet.GetForm(form.Id).Idle, Width=74, Height=66 });
				var label = Theme.Text(form.Name,12);
				label.TextAlignment = TextAlignment.Center;
				content.Children.Add(label);
				var option = Theme.Button("", delegate { pet.SetForm(form.Id); Close(); });
				option.Content = content;
				option.Margin = new Thickness(3);
				option.Padding = new Thickness(4,2,4,7);
				option.Background = Brushes.White;
				option.ToolTip = form.Description;
				AutomationProperties.SetName(option, form.Name);
				grid.Children.Add(option);
			}
			panel.Children.Add(grid);
			return new Border { Width=322, Child=panel, BorderBrush=Theme.Edge, Background=Theme.Cream,
				BorderThickness=new Thickness(1), CornerRadius=new CornerRadius(18), Padding=new Thickness(10) };
		}

		public void Close()
		{
			popup.IsOpen = false;
		}
	}
}
