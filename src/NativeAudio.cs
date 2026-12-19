using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Reflection;

namespace MilkFrog
{
	public sealed class NativeAudio : IDisposable
	{
		public readonly List<AudioClip> Common = new List<AudioClip>();

		public readonly List<AudioClip> Chicken = new List<AudioClip>();

		public readonly List<AudioClip> Mouse = new List<AudioClip>();

		private readonly HashSet<int> clickedForms = new HashSet<int>();

		private readonly Random random = new Random();

		private SoundPlayer player;

		private MemoryStream stream;

		public string LastId;

		public AudioClip Summon { get; private set; }

		public AudioClip Laugh { get; private set; }

		public NativeAudio()
		{
			const string prefix = "MilkFrog.Library.";
			var assembly = Assembly.GetExecutingAssembly();
			foreach (var resource in assembly.GetManifestResourceNames().OrderBy(n => n))
			{
				if (!resource.StartsWith(prefix, StringComparison.Ordinal)) continue;
				string id = resource.Substring(prefix.Length);
				int split = id.IndexOf('.');
				string group = id.Substring(0, split);
				string name = Path.GetFileNameWithoutExtension(id.Substring(split + 1));
				var clip = AudioClip.Read(id, name, group == "chicken" || group == "mouse",
					assembly.GetManifestResourceStream(resource));
				switch (group)
				{
					case "chicken": Chicken.Add(clip); break;
					case "mouse": Mouse.Add(clip); break;
					case "summon": Summon = clip; break;
					case "common":
						Common.Add(clip);
						if (name == "捧腹大笑") Laugh = clip;
						break;
				}
			}
			if (Laugh == null) throw new InvalidDataException("缺少捧腹大笑音频");
		}

		public AudioClip ChooseClick(int form)
		{
			var special = form == 1 ? Mouse : (form == 2 ? Chicken : null);
			// The first click on either animal always plays its own greeting.
			bool hasSpecial = special != null && special.Count > 0;
			AudioClip clip;
			if (hasSpecial && clickedForms.Add(form)) clip = special[0];
			else
			{
				var pool = hasSpecial && random.NextDouble() < .5 ? special : Common;
				if (pool.Count > 1) pool = pool.Where(c => c.Id != LastId).ToList();
				clip = pool[random.Next(pool.Count)];
			}
			LastId = clip.Id;
			return clip;
		}

		public void Play(AudioClip clip, double volume)
		{
			Stop();
			if (clip != null)
			{
				LastId = clip.Id;
				byte[] array = (byte[])clip.Bytes.Clone();
				volume = Math.Max(0.0, Math.Min(1.0, volume));
				for (int i = clip.DataOffset; i + 1 < clip.DataOffset + clip.DataLength; i += 2)
				{
					short num = (short)(array[i] | (array[i + 1] << 8));
					short num2 = (short)((double)num * volume);
					array[i] = (byte)num2;
					array[i + 1] = (byte)(num2 >> 8);
				}
				stream = new MemoryStream(array);
				player = new SoundPlayer(stream);
				player.Load();
				player.Play();

			}
		}

		public void Stop()
		{
			if (player != null)
			{
				player.Stop();
				player.Dispose();
				player = null;
			}
			if (stream != null)
			{
				stream.Dispose();
				stream = null;
			}
		}

		public void Dispose()
		{
			Stop();
		}
	}
}
