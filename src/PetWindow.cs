using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;
using PetMenu = System.Windows.Controls.ContextMenu;
using PetItem = System.Windows.Controls.MenuItem;

namespace MilkFrog
{
	public sealed class PetWindow : Window
	{

		private readonly StickerPlayer stickers = new StickerPlayer(Path.Combine(Storage.DirectoryPath, "表情包"));
		private StickerWindow stickerWindow;
		private StickerOverlay stickerOverlay;
		private PetItem stickerToggle;

		internal void SetStickerVisibility(bool visible)
		{
			Settings.PlayStickers = visible;
			stickerToggle.IsChecked = visible;
			if (stickerWindow != null) stickerWindow.SyncSwitch(visible);
			if (!visible)
			{
				stickers.Clear();
				if (stickerOverlay != null) stickerOverlay.Dismiss();
			}
			Save();
		}

		private double stickerResumeAt;

		private CompanionWindow companions;


		public readonly NativeAudio Audio = new NativeAudio();

		private FormMotion lastPose;

		private double audioCooldown = -100.0;

		private bool bodySwitcherHovered;

		private PetZone pendingZone;

		private System.Windows.Point pendingTarget;

		private bool commandedWalk;

		private System.Windows.Point walkStart;

		private System.Windows.Point walkTarget;

		private double walkStartTime;

		private double walkDuration;

		private double walkGait;

		private int walkFacing = -1;

		public readonly Preferences Settings;

		private readonly System.Windows.Controls.Image sprite = new System.Windows.Controls.Image
		{
			Stretch = Stretch.Uniform
		};

		private readonly OriginalAnimation original = new OriginalAnimation();

		private readonly BellySpring belly;

		private readonly WalkingPose walkingPose;

		private readonly Dictionary<int, FormAnimator> forms = new Dictionary<int, FormAnimator>();

		public readonly FormSwitcher Switcher;

		private double actionDuration;

		private readonly StrollController stroll = new StrollController();

		private double lastAnimationTime;

		private readonly DispatcherTimer animation = new DispatcherTimer();

		private readonly DispatcherTimer clickDelay = new DispatcherTimer();

		private readonly Stopwatch elapsed = Stopwatch.StartNew();

		private readonly ScaleTransform scale = new ScaleTransform(1.0, 1.0);

		private readonly RotateTransform rotate = new RotateTransform();

		private readonly TranslateTransform translate = new TranslateTransform();

		private readonly NotifyIcon tray;

		private System.Windows.Point pressedPoint;

		private double pressedLeft;

		private double pressedTop;

		private bool pressed;

		private bool dragged;

		private bool doubleClick;
        private readonly PetPhysics physics = new PetPhysics();
        private int pokeCount;
        private double lastPoke, upsetUntil;
        private readonly TextBlock upset = new TextBlock {
            Text = " (｡•́︿•̀｡) ", FontSize = 19, Foreground = Theme.Green,
            Background = Theme.Cream, HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Top, Visibility = Visibility.Collapsed, IsHitTestVisible = false
        };

		private double actionStarted;

		private bool laughing;

		private bool wobbling;

		public int CompanionCount
		{
			get
			{
				if (companions != null)
				{
					return companions.Flock.TotalCount - 1;
				}
				return 0;
			}
		}

		public FormAnimator CurrentForm
		{
			get
			{
				return GetForm(Settings.Form);
			}
		}

		private void InitializeCompanions()
		{
			base.IsVisibleChanged += delegate
			{
				if (companions != null)
				{
					if (base.IsVisible)
					{
						companions.Show();
					}
					else
					{
						companions.Hide();
					}
				}
			};
			base.SizeChanged += delegate
			{
				if (companions != null)
				{
					companions.RefreshArea(WorkArea(), base.Width);
				}
			};
		}


		public void SummonCompanions()
		{
			clickDelay.Stop();
			Switcher.Close();
			if (companions == null)
			{
				companions = new CompanionWindow(this, WorkArea());
			}
			companions.Flock.Summon(Settings.Form, new System.Windows.Point(base.Left, base.Top));
			companions.Show();
			if (Audio.Summon != null)
			{
				StopInteraction();
				if (!Settings.Muted)
				{
					Audio.Play(Audio.Summon, Settings.Volume);
				}
			}
		}

		public void RecallCompanions()
		{
			clickDelay.Stop();
			if (companions != null)
			{
				CompanionWindow companionWindow = companions;
				companions = null;
				companionWindow.Close();
				if (Audio.Summon != null && Audio.LastId == Audio.Summon.Id) Audio.Stop();
			}
		}

		private void InitializePet()
		{
			base.Height = Settings.Size + 36.0;
			System.Windows.Controls.Image image = sprite;
			double width = (sprite.Height = Settings.Size - 24.0);
			image.Width = width;
			sprite.VerticalAlignment = VerticalAlignment.Top;
			InitializeCompanions();
			base.SizeChanged += delegate
			{
				System.Windows.Controls.Image image2 = sprite;
				double width2 = (sprite.Height = Math.Max(100.0, base.Width - 24.0));
				image2.Width = width2;
			};
			base.Closing += delegate
			{
				RecallCompanions();
			};
			base.Closed += delegate
			{
				Audio.Dispose();
			};
		}

		public PetZone HitZone(System.Windows.Point local)
		{
			if (sprite.ActualWidth <= 0.0)
			{
				return PetZone.None;
			}
			System.Windows.Point point = new System.Windows.Point(local.X / sprite.ActualWidth * 400.0, local.Y / sprite.ActualHeight * 400.0);
			if (Settings.Form != 0 && lastPose != null)
			{
				point = PetHotspots.Inverse(CurrentForm.Definition, lastPose, point);
			}
			int num = (int)point.X;
			int num2 = (int)point.Y;
			if (num < 0 || num >= 400 || num2 < 0 || num2 >= 400)
			{
				return PetZone.None;
			}
			byte[] array = new byte[4];
			BitmapSource bitmapSource = CurrentForm.Idle;
			bitmapSource.CopyPixels(new Int32Rect(num, num2, 1, 1), array, 4, 0);
			return PetHotspots.Resolve(Settings.Form, point, array[3] > 35);
		}

		private void UpdatePetControls()
		{
			if (!base.IsVisible || !base.IsLoaded)
			{
				return;
			}
			System.Drawing.Point position = System.Windows.Forms.Cursor.Position;
			System.Windows.Point local = sprite.PointFromScreen(new System.Windows.Point(position.X, position.Y));
			bool flag = local.X >= 0.0 && local.Y >= 0.0 && local.X < sprite.ActualWidth && local.Y < sprite.ActualHeight && HitZone(local) != PetZone.None;
			if (flag != bodySwitcherHovered)
			{
				bodySwitcherHovered = flag;
				Switcher.Fade(flag || Switcher.IsMouseOver || Switcher.IsOpen);
			}
		}

		public void RandomVoice()
		{
			double totalSeconds = elapsed.Elapsed.TotalSeconds;
			if (totalSeconds < audioCooldown)
			{
				return;
			}
			audioCooldown = totalSeconds + 1.0;
			AudioClip audioClip = Audio.ChooseClick(Settings.Form);
			if (audioClip == null)
			{
				return;
			}
			if (audioClip == Audio.Laugh)
			{
				Laugh();
				return;
			}
			if (!Settings.Muted)
			{
				Audio.Play(audioClip, Settings.Volume);
			}
		}

		private void ShowStickers()
		{
			if (stickerWindow == null)
			{
				stickerWindow = new StickerWindow(this, stickers);
				stickerWindow.Closed += delegate { stickerWindow = null; };
				stickerWindow.Show();
			}
			stickerWindow.Activate();
		}

		public void ShowVolume()
		{
			var window = new Window {
				Title="音量", Owner=this, Width=316, SizeToContent=SizeToContent.Height,
				ResizeMode=ResizeMode.NoResize, WindowStartupLocation=WindowStartupLocation.CenterOwner,
				Content=Theme.LevelPanel(this), Background=Theme.Cream, ShowInTaskbar=false
			};
			window.Closed += delegate { Save(); };
			window.Show();
		}

		public void WalkTo(System.Windows.Point target)
		{
			StopInteraction();
			if (Settings.Locked) return;
			Rect rect = WorkArea();
			walkStart = new System.Windows.Point(base.Left, base.Top);
			walkTarget = new System.Windows.Point(Math.Max(rect.Left, Math.Min(rect.Right - base.Width, target.X - base.Width / 2.0)), Math.Max(rect.Top, Math.Min(rect.Bottom - base.Height, target.Y - Settings.Size * 0.92)));
			walkDuration = Math.Max(0.7, (walkTarget - walkStart).Length / 70.0);
			walkStartTime = elapsed.Elapsed.TotalSeconds;
			walkFacing = ((walkTarget.X >= base.Left) ? 1 : (-1));
			commandedWalk = true;
		}

		private void UpdateCommandedWalk(double t)
		{
			double num = Math.Min(1.0, (t - walkStartTime) / walkDuration);
			double num2 = num * num * (3.0 - 2.0 * num);
			System.Windows.Point point = new System.Windows.Point(walkStart.X + (walkTarget.X - walkStart.X) * num2, walkStart.Y + (walkTarget.Y - walkStart.Y) * num2);
			walkGait += (point - new System.Windows.Point(base.Left, base.Top)).Length / Math.Max(0.1, (base.Width - 24.0) / 400.0) / 50.0 * Math.PI * 2.0;
			base.Left = point.X;
			base.Top = point.Y;
			if (num >= 1.0)
			{
				commandedWalk = false;
				stroll.Face(walkFacing);
				Save();
			}
		}

		public FormAnimator GetForm(int id)
		{
			FormAnimator value;
			if (!forms.TryGetValue(id, out value))
			{
				value = new FormAnimator(PetForm.Get(id), original.Idle);
				forms[id] = value;
			}
			return value;
		}

		public PetWindow()
		{
			base.Title = "奶蛙桌宠";
			Settings = Storage.Read<Preferences>("settings.json") ?? new Preferences();
			Settings.Validate();
			base.Width = (base.Height = Settings.Size);
			base.WindowStyle = WindowStyle.None;
			base.ResizeMode = ResizeMode.NoResize;
			base.AllowsTransparency = true;
			base.Background = System.Windows.Media.Brushes.Transparent;
			base.Topmost = Settings.Topmost;
			base.ShowInTaskbar = false;
			base.FontFamily = new System.Windows.Media.FontFamily("Microsoft YaHei UI");
			belly = new BellySpring(original.Idle);
			walkingPose = new WalkingPose(original.Idle);
			TransformGroup renderTransform = new TransformGroup
			{
				Children =
				{
					(Transform)scale,
					(Transform)rotate,
					(Transform)translate
				}
			};
			sprite.RenderTransform = renderTransform;
			sprite.RenderTransformOrigin = new System.Windows.Point(0.5, 0.94);
			sprite.Margin = new Thickness(12.0);
			RenderOptions.SetBitmapScalingMode(sprite, BitmapScalingMode.HighQuality);
			sprite.ToolTip = "头部、嘴巴：随机语音\n身体：戳肚子，双击大笑\n脚部：走过来 · 右键：更多";
			Grid grid = new Grid
			{
				Children = { (UIElement)sprite }
			};
			Switcher = new FormSwitcher(this);
			grid.Children.Add(upset);
			grid.Children.Add(Switcher);
			base.Content = grid;
			sprite.Source = CurrentForm.Idle;
			InitializePet();
			base.Left = (Settings.HasPosition ? Settings.X : (SystemParameters.WorkArea.Right - base.Width - 45.0));
			base.Top = (Settings.HasPosition ? Settings.Y : (SystemParameters.WorkArea.Bottom - base.Height - 20.0));
			base.MouseLeftButtonDown += OnDown;
			base.MouseMove += OnMove;
			base.MouseLeftButtonUp += OnUp;
			base.LostMouseCapture += delegate
			{
				pressed = false;
			};
			base.ContextMenu = CreateMenu();
            base.ContextMenu.Opened += delegate { physics.Stop(); };
            IsVisibleChanged += delegate { if (!IsVisible) physics.Stop(); };
			animation.Interval = TimeSpan.FromMilliseconds(33.0);
			animation.Tick += delegate
			{
				Animate();
				UpdatePetControls();
			};
			animation.Start();
			clickDelay.Interval = TimeSpan.FromMilliseconds(SystemInformation.DoubleClickTime + 35);
			clickDelay.Tick += delegate
			{
				clickDelay.Stop();
				if (pendingZone == PetZone.Feet)
				{
					WalkTo(pendingTarget);
					RandomVoice();
				}
				else if (pendingZone == PetZone.Body)
				{
					PokeBelly();
					RandomVoice();
				}
				else if (pendingZone != PetZone.None)
				{
					RandomVoice();
				}
			};
			tray = new NotifyIcon
			{
				Text = "奶蛙 · 双击召回，右键更多",
				Icon = SystemIcons.Application,
				Visible = true
			};
			try
			{
				TransformedBitmap source = new TransformedBitmap(original.Idle, new ScaleTransform(32.0 / (double)original.Idle.PixelWidth, 32.0 / (double)original.Idle.PixelHeight));
				PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder
				{
					Frames = { BitmapFrame.Create(source) }
				};
				using (MemoryStream memoryStream = new MemoryStream())
				{
					pngBitmapEncoder.Save(memoryStream);
					memoryStream.Position = 0L;
					using (Bitmap bitmap = new Bitmap(memoryStream))
					{
						IntPtr hicon = bitmap.GetHicon();
						tray.Icon = (Icon)System.Drawing.Icon.FromHandle(hicon).Clone();
						DestroyIcon(hicon);
					}
				}
			}
			catch
			{
			}
			ContextMenuStrip contextMenuStrip = new ContextMenuStrip
			{
				Items =
				{
					{
						"召回奶蛙",
						(System.Drawing.Image)null,
						(EventHandler)delegate
						{
							base.Dispatcher.Invoke(Recall);
						}
					},
					{
						"收回所有伙伴",
						(System.Drawing.Image)null,
						(EventHandler)delegate
						{
							base.Dispatcher.Invoke(RecallCompanions);
						}
					}
				}
			};
			ToolStripMenuItem trayForms = new ToolStripMenuItem("切换形态");
			contextMenuStrip.Items.Add(trayForms);
			PetForm[] all = PetForm.All;
			foreach (PetForm petForm in all)
			{
				int id = petForm.Id;
				ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem(petForm.Name);
				toolStripMenuItem.Click += delegate
				{
					base.Dispatcher.Invoke(delegate
					{
						SetForm(id);
					});
				};
				trayForms.DropDownItems.Add(toolStripMenuItem);
			}
			trayForms.DropDownOpening += delegate
			{
				for (int i = 0; i < trayForms.DropDownItems.Count; i++)
				{
					((ToolStripMenuItem)trayForms.DropDownItems[i]).Checked = i == Settings.Form;
				}
			};
			contextMenuStrip.Items.Add("待机表情包", null, delegate
			{
				base.Dispatcher.Invoke(delegate { if (!IsVisible) Recall(); ShowStickers(); });
			});
			contextMenuStrip.Items.Add("隐藏 / 显示", null, delegate
			{
				base.Dispatcher.Invoke(delegate
				{
					if (base.IsVisible)
					{
						Hide();
					}
					else
					{
						Recall();
					}
				});
			});
			contextMenuStrip.Items.Add("退出奶蛙", null, delegate
			{
				base.Dispatcher.Invoke(base.Close);
			});
			contextMenuStrip.Renderer = new ToolStripProfessionalRenderer(new Theme.TrayColors());
			tray.ContextMenuStrip = contextMenuStrip;
			tray.DoubleClick += delegate
			{
				base.Dispatcher.Invoke(Recall);
			};
			base.Loaded += delegate
			{
				ClampPosition();
			};
			base.IsVisibleChanged += delegate
			{
				if (!base.IsVisible)
				{
					if (stickerOverlay != null) stickerOverlay.Dismiss();
					Switcher.Close();
				}
			};
			base.Closing += delegate
			{
				Switcher.Close();
				Save();
			};
			base.Closed += delegate
			{
				animation.Stop();
				clickDelay.Stop();
				original.Dispose();
				tray.Visible = false;
				tray.Dispose();
				SystemEvents.DisplaySettingsChanged -= DisplayChanged;
			};
			SystemEvents.DisplaySettingsChanged += DisplayChanged;
		}

		[DllImport("user32.dll")]
		private static extern bool DestroyIcon(IntPtr hIcon);

		private void DisplayChanged(object sender, EventArgs args)
		{
			base.Dispatcher.BeginInvoke((Action)delegate
			{
				ClampPosition();
				if (companions != null)
				{
					companions.RefreshArea(WorkArea(), base.Width);
				}
			});
		}

		private void StopInteraction()
		{
			StopInteraction(true);
		}

		private void StopInteraction(bool stopAudio)
		{
			if (stickerOverlay != null) stickerOverlay.Dismiss();
			stickerResumeAt = elapsed.Elapsed.TotalSeconds + 1.5;
			physics.Stop();
            upsetUntil = 0;
            upset.Visibility = Visibility.Collapsed;
            laughing = (wobbling = false);
			commandedWalk = false;
			if (stopAudio)
			{
				Audio.Stop();
			}
			sprite.Source = CurrentForm.Idle;
			stroll.Interrupt(0.5);
		}

		public void PrepareFormSwitch()
		{
			clickDelay.Stop();
			pressed = false;
			ReleaseMouseCapture();
			StopInteraction();
		}

		public void SetForm(int id)
		{
			if (id >= 0 && id < PetForm.All.Length)
			{
				Switcher.Close();
				clickDelay.Stop();
				StopInteraction();
				Settings.Form = id;
				CurrentForm.Eyes.Reset();
				sprite.Source = CurrentForm.Idle;
				ScaleTransform scaleTransform = scale;
				double scaleX = (scale.ScaleY = 1.0);
				scaleTransform.ScaleX = scaleX;
				RotateTransform rotateTransform = rotate;
				double angle = (translate.Y = 0.0);
				rotateTransform.Angle = angle;
				lastPose = null;
				commandedWalk = false;
				Save();
			}
		}

		public void Laugh()
		{
			StopInteraction();
			laughing = true;
			actionStarted = elapsed.Elapsed.TotalSeconds;
			commandedWalk = false;
			actionDuration = Settings.Form == 0 ? original.Duration : Audio.Laugh.Duration;
			if (!Settings.Muted)
			{
				Audio.Play(Audio.Laugh, Settings.Volume);
			}
		}

		public void PokeBelly()
		{
			StopInteraction();
			wobbling = true;
			actionStarted = elapsed.Elapsed.TotalSeconds;
		}

		private void Animate()
		{
			double totalSeconds = elapsed.Elapsed.TotalSeconds;
			double dt = ((lastAnimationTime == 0.0) ? 0.0 : (totalSeconds - lastAnimationTime));
			lastAnimationTime = totalSeconds;
			if (!base.IsVisible)
			{
				stroll.Interrupt(dt);
				if (laughing)
				{
					StopInteraction();
				}
				return;
			}
			double num = totalSeconds - actionStarted;
			if ((laughing && num >= actionDuration) || (wobbling && num >= 3.0))
			{
				StopInteraction(false);
			}
			bool sad = totalSeconds < upsetUntil;
            upset.Visibility = sad ? Visibility.Visible : Visibility.Collapsed;
            if (physics.Active)
            {
                Rect screen = WorkArea();
                var pos = physics.Advance(dt, new Rect(screen.Left, screen.Top,
                    Math.Max(0, screen.Width - Width), Math.Max(0, screen.Height - Height)));
                Left = pos.X;
                Top = pos.Y;
                if (!physics.Active) Save();
            }
            bool flag = laughing || wobbling || sad || physics.Active;
			bool flag2 = Settings.Locked || Settings.Paused || flag || Switcher.IsOpen || !Settings.Wander || pressed || clickDelay.IsEnabled || PointerNearby() || base.ContextMenu.IsOpen;
			foreach (Window ownedWindow in base.OwnedWindows)
			{
				if (ownedWindow.IsVisible && !(ownedWindow is CompanionWindow) && ownedWindow != stickerOverlay)
				{
					flag2 = true;
					break;
				}
			}
			Rect area = StrollArea();
			System.Windows.Point point = stroll.Update(dt, new System.Windows.Point(base.Left, base.Top), area, base.Width, flag2 || commandedWalk);
			if (Math.Abs(point.X - base.Left) > 0.001)
			{
				base.Left = point.X;
			}
			if (Math.Abs(point.Y - base.Top) > 0.001)
			{
				base.Top = point.Y;
			}
			if (commandedWalk)
			{
				UpdateCommandedWalk(totalSeconds);
			}
			double space = Top - area.Top;
			bool canPlay = Settings.PlayStickers && space >= 48 && !Settings.Paused && !flag && !pressed &&
				!clickDelay.IsEnabled && !commandedWalk && !Switcher.IsOpen &&
				stroll.Phase == WalkPhase.Resting && stroll.Strength < .01 && totalSeconds >= stickerResumeAt;
			var sticker = canPlay ? stickers.Tick(totalSeconds, dt, Settings.StickerSeconds) : null;
			if (sticker != null)
			{
				if (stickerOverlay == null) stickerOverlay = new StickerOverlay(this);
				stickerOverlay.Display(sticker, space);
			}
			else if (stickerOverlay != null) stickerOverlay.Dismiss();

			FormAnimator currentForm = CurrentForm;
			double num2 = (((commandedWalk ? walkFacing : stroll.Facing) == currentForm.Definition.NativeFacing) ? 1 : (-1));
			double num3 = (commandedWalk ? walkGait : stroll.Gait);
			double num4 = (commandedWalk ? 1.0 : stroll.Strength);
			System.Windows.Point cursor = new System.Windows.Point(200.0, 120.0);
			if (base.IsLoaded && sprite.ActualWidth > 0.0 && Math.Abs(scale.ScaleX) > 0.01)
			{
				System.Drawing.Point position = System.Windows.Forms.Cursor.Position;
				System.Windows.Point point2 = sprite.PointFromScreen(new System.Windows.Point(position.X, position.Y));
				cursor = new System.Windows.Point(point2.X / sprite.ActualWidth * 400.0, point2.Y / sprite.ActualHeight * 400.0);
			}
			if (physics.Active || sad)
            {
                lastPose = null;
                sprite.Source = currentForm.Idle;
                double squash = sad ? .055 + .015 * Math.Sin(num * 15) : physics.Squash;
                scale.ScaleX = num2 * (1 + squash * .55);
                scale.ScaleY = 1 - squash;
                rotate.Angle = sad ? 2.5 * Math.Sin(num * 13) : 0;
                translate.Y = 0;
                return;
            }
            if (currentForm.Definition.Id == 0)
			{
				lastPose = null;
				currentForm.Eyes.Update(cursor, dt);
				if (laughing)
				{
					sprite.Source = original.Frame(num);
					scale.ScaleX = num2;
					scale.ScaleY = 1.0;
					RotateTransform rotateTransform = rotate;
					double angle = (translate.Y = 0.0);
					rotateTransform.Angle = angle;
				}
				else if (wobbling)
				{
					sprite.Source = currentForm.Eyes.Apply(belly.At(num));
					scale.ScaleX = num2;
					scale.ScaleY = 1.0;
					RotateTransform rotateTransform2 = rotate;
					double angle2 = (translate.Y = 0.0);
					rotateTransform2.Angle = angle2;
				}
				else if (Settings.Paused && !commandedWalk)
				{
					sprite.Source = currentForm.Eyes.Apply(original.Idle);
					scale.ScaleX = num2;
					scale.ScaleY = 1.0;
					RotateTransform rotateTransform3 = rotate;
					double angle3 = (translate.Y = 0.0);
					rotateTransform3.Angle = angle3;
				}
				else
				{
					sprite.Source = currentForm.Eyes.Apply(walkingPose.At(num3, num4));
					scale.ScaleX = num2 * stroll.TurnWidth * (1.0 + 0.006 * Math.Sin(totalSeconds * 2.2) * (1.0 - num4));
					scale.ScaleY = 1.0 + 0.009 * Math.Sin(totalSeconds * 2.2) * (1.0 - num4) + 0.006 * Math.Cos(num3 * 2.0) * num4;
					rotate.Angle = num2 * (Math.Sin(totalSeconds * 1.4) * 0.65 * (1.0 - num4) + Math.Sin(num3) * 1.1 * num4 - 0.6 * num4);
					translate.Y = (0.0 - Math.Abs(Math.Sin(num3))) * 1.8 * (base.Width / 250.0) * num4;
				}
				return;
			}
			bool flag3 = Settings.Paused && !commandedWalk;
			FormMotion formMotion = FormMotion.At(Settings.Form, totalSeconds, num3, (flag || flag3) ? 0.0 : num4, flag3 && !flag, laughing ? num : (-1.0), wobbling ? num : (-1.0));
			lastPose = formMotion;
			currentForm.Eyes.Update(SpriteMesh.GazeCursor(currentForm.Definition, formMotion, cursor), dt);
			sprite.Source = currentForm.Frame(formMotion);
			scale.ScaleX = num2 * stroll.TurnWidth * formMotion.StretchX;
			scale.ScaleY = formMotion.StretchY;
			rotate.Angle = num2 * formMotion.Angle;
			translate.Y = formMotion.Lift * (sprite.ActualHeight / 400.0);
		}

		private bool PointerNearby()
		{
			if (base.IsMouseOver)
			{
				return true;
			}
			if (!base.IsLoaded)
			{
				return false;
			}
			System.Drawing.Point position = System.Windows.Forms.Cursor.Position;
			System.Windows.Point point = PointFromScreen(new System.Windows.Point(position.X, position.Y));
			if (point.X > -18.0 && point.X < base.Width + 18.0 && point.Y > -18.0)
			{
				return point.Y < base.Height + 18.0;
			}
			return false;
		}

		private void OnDown(object sender, MouseButtonEventArgs e)
		{
			if (FromSwitcher(e.OriginalSource as DependencyObject) || e.ChangedButton != MouseButton.Left)
			{
				return;
			}
			pendingZone = HitZone(e.GetPosition(sprite));
			if (pendingZone != PetZone.None)
			{
				stickerResumeAt = elapsed.Elapsed.TotalSeconds + 1.5;
				System.Windows.Point point = PointToScreen(e.GetPosition(this));
				PresentationSource presentationSource = PresentationSource.FromVisual(this);
				pendingTarget = ((presentationSource == null) ? point : presentationSource.CompositionTarget.TransformFromDevice.Transform(point));
				pressedPoint = PointToScreen(e.GetPosition(this));
				pressedLeft = base.Left;
				pressedTop = base.Top;
				dragged = false;
				double now = elapsed.Elapsed.TotalSeconds;
                physics.Grab(new System.Windows.Point(Left, Top), now);
                if (pendingZone == PetZone.Body)
                {
                    pokeCount = now - lastPoke < .85 ? pokeCount + 1 : 1;
                    lastPoke = now;
                    if (pokeCount >= 5)
                    {
                        clickDelay.Stop();
                        StopInteraction();
                        pokeCount = 0;
                        actionStarted = now;
                        upsetUntil = now + 2.4;
                        e.Handled = true;
                        return;
                    }
                }
                else pokeCount = 0;
                doubleClick = e.ClickCount == 2 && pendingZone == PetZone.Body;
				if (doubleClick)
				{
					clickDelay.Stop();
					Laugh();
					e.Handled = true;
				}
				else
				{
					pressed = true;
					CaptureMouse();
					e.Handled = true;
				}
			}
		}

		private void OnMove(object sender, System.Windows.Input.MouseEventArgs e)
		{
			if (pressed && e.LeftButton == MouseButtonState.Pressed)
			{
				System.Windows.Point point = PointToScreen(e.GetPosition(this));
				Vector vector = point - pressedPoint;
				PresentationSource presentationSource = PresentationSource.FromVisual(this);
				if (presentationSource != null)
				{
					vector = presentationSource.CompositionTarget.TransformFromDevice.Transform(vector);
				}
				if (dragged || !(Math.Abs(vector.X) < SystemParameters.MinimumHorizontalDragDistance) || !(Math.Abs(vector.Y) < SystemParameters.MinimumVerticalDragDistance))
				{
					if (!dragged) StopInteraction();
                    dragged = true;
                    pokeCount = 0;
                    if (Settings.Locked) return;
					clickDelay.Stop();
					base.Left = pressedLeft + vector.X;
					base.Top = pressedTop + vector.Y;
                    physics.Track(new System.Windows.Point(Left, Top), elapsed.Elapsed.TotalSeconds);
				}
			}
		}

		private void OnUp(object sender, MouseButtonEventArgs e)
		{
			if (!FromSwitcher(e.OriginalSource as DependencyObject))
			{
				bool flag = pressed;
				pressed = false;
				ReleaseMouseCapture();
				if (flag && dragged)
				{
					stickerResumeAt = elapsed.Elapsed.TotalSeconds + 1.5;
					ClampPosition();
                    if (!Settings.Locked && Settings.Physics)
                        physics.Release(new System.Windows.Point(Left, Top), elapsed.Elapsed.TotalSeconds);
                    if (!physics.Active) Save();
				}
				else if (flag && !doubleClick)
				{
					clickDelay.Stop();
					clickDelay.Start();
				}
			}
		}

		private bool FromSwitcher(DependencyObject source)
		{
			while (source != null)
			{
				if (source == Switcher)
				{
					return true;
				}
				source = ((source is Visual) ? VisualTreeHelper.GetParent(source) : LogicalTreeHelper.GetParent(source));
			}
			return false;
		}

		public Rect WorkArea()
		{
			PresentationSource presentationSource = PresentationSource.FromVisual(this);
			if (presentationSource == null)
			{
				return SystemParameters.WorkArea;
			}
			Rectangle workingArea = Screen.FromHandle(new WindowInteropHelper(this).Handle).WorkingArea;
			Matrix transformFromDevice = presentationSource.CompositionTarget.TransformFromDevice;
			return new Rect(transformFromDevice.Transform(new System.Windows.Point(workingArea.Left, workingArea.Top)), transformFromDevice.Transform(new System.Windows.Point(workingArea.Right, workingArea.Bottom)));
		}

		internal Rect StrollArea()
		{
			Rect result = WorkArea();
			result.Height = Math.Max(base.Width, result.Height - 36.0);
			return result;
		}

		public void ClampPosition()
		{
			Rect rect = WorkArea();
			base.Left = Math.Max(rect.Left, Math.Min(base.Left, rect.Right - base.Width));
			base.Top = Math.Max(rect.Top, Math.Min(base.Top, rect.Bottom - base.Height));
		}

		public void Save()
		{
			Settings.X = base.Left;
			Settings.Y = base.Top;
			Settings.HasPosition = true;
			Storage.Save("settings.json", Settings);
		}

		private void Recall()
		{
			Show();
			base.WindowState = WindowState.Normal;
			ClampPosition();
			Activate();
		}

		private PetMenu CreateMenu()
		{
			var menu = new PetMenu {
				FontFamily = new System.Windows.Media.FontFamily("Microsoft YaHei UI"),
				FontSize = 13, Padding = new Thickness(8), Background = Theme.Cream
			};
			Add(menu, "捧腹大笑", Laugh);
			Add(menu, "戳戳肚子", PokeBelly);
			Add(menu, "停止当前动作", StopInteraction);
			Add(menu, "待机表情包", ShowStickers);
			stickerToggle = new PetItem { Header = "显示头顶表情包", IsCheckable = true, IsChecked = Settings.PlayStickers };
			stickerToggle.Click += delegate { SetStickerVisibility(stickerToggle.IsChecked); };
			menu.Items.Add(stickerToggle);
			menu.Items.Add(new Separator());
			var formsMenu = new PetItem { Header = "切换形态" };
			menu.Items.Add(formsMenu);
			foreach (var form in PetForm.All)
			{
				var item = Add(formsMenu, form.Name + "  ·  " + form.Description, () => SetForm(form.Id));
				item.Icon = new System.Windows.Controls.Image { Source=GetForm(form.Id).Idle, Width=24, Height=26 };
				formsMenu.SubmenuOpened += delegate { item.IsChecked = Settings.Form == form.Id; };
			}
			Add(menu, "召唤伙伴 / 翻倍", SummonCompanions);
			Add(menu, "收回所有伙伴", RecallCompanions);
			menu.Items.Add(new Separator());
			Add(menu, "全局音量", ShowVolume);
			Toggle(menu, "静音", Settings.Muted, muted => {
				Settings.Muted = muted;
				if (muted) Audio.Stop();
			});
			Toggle(menu, "总在最前", Settings.Topmost, top => {
				Settings.Topmost = Topmost = top;
				if (companions != null) companions.Topmost = top;
			});
			Toggle(menu, "暂停待机动作", Settings.Paused, paused => Settings.Paused = paused);
			Toggle(menu, "物理效果", Settings.Physics, enabled => {
                Settings.Physics = enabled;
                physics.Stop();
            });
            Toggle(menu, "锁定位置", Settings.Locked, locked => {
                Settings.Locked = locked;
                physics.Stop();
                commandedWalk = false;
                stroll.Interrupt(.5);
            });
            Toggle(menu, "桌面散步", Settings.Wander, wander => {
				Settings.Wander = wander;
				stroll.Interrupt(.5);
			});
			var sizeMenu = new PetItem { Header = "奶蛙大小" };
			menu.Items.Add(sizeMenu);
			foreach (int size in new[] {180,250,330})
			{
				var item = Add(sizeMenu, size==180 ? "小只" : size==250 ? "标准" : "大只", () => SetSize(size));
				sizeMenu.SubmenuOpened += delegate { item.IsChecked = Width == size; };
			}
			menu.Items.Add(new Separator());
			Add(menu, "隐藏到托盘", Hide);
			Add(menu, "退出奶蛙", Close);
			Theme.StyleMenu(menu, this);
			return menu;
		}

		private void SetSize(int size)
		{
			double bottom = Top + Height;
			Settings.Size = Width = size;
			Height = size + 36;
			Top = bottom - Height;
			ClampPosition();
			Save();
		}

		private static PetItem Add(ItemsControl menu, string label, Action action)
		{
			var item = new PetItem { Header = label };
			item.Click += delegate { action(); };
			menu.Items.Add(item);
			return item;
		}

		private void Toggle(PetMenu menu, string label, bool initial, Action<bool> change)
		{
			var item = new PetItem { Header = label, IsCheckable = true, IsChecked = initial };
			item.Click += delegate { change(item.IsChecked); Save(); };
			menu.Items.Add(item);
		}
	}
}
