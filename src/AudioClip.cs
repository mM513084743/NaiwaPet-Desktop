using System.IO;

namespace MilkFrog
{
	public sealed class AudioClip
	{
		public string Id;

		public string Name;

		public bool Exclusive;

		public byte[] Bytes;

		public double Duration;

		public int DataOffset;

		public int DataLength;

		public override string ToString()
		{
			return Name;
		}

		public static AudioClip Read(string id, string name, bool exclusive, Stream stream)
		{
			AudioClip audioClip = new AudioClip();
			audioClip.Id = id;
			audioClip.Name = name;
			audioClip.Exclusive = exclusive;
			AudioClip audioClip2 = audioClip;
			using (stream)
			{
				using (MemoryStream memoryStream = new MemoryStream())
				{
					stream.CopyTo(memoryStream);
					audioClip2.Bytes = memoryStream.ToArray();
				}
			}
			using (BinaryReader binaryReader = new BinaryReader(new MemoryStream(audioClip2.Bytes)))
			{
				binaryReader.ReadBytes(12);
				int num = 0;
				while (binaryReader.BaseStream.Position + 8 <= binaryReader.BaseStream.Length)
				{
					string text = new string(binaryReader.ReadChars(4));
					int num2 = binaryReader.ReadInt32();
					long num3 = binaryReader.BaseStream.Position + num2 + (num2 & 1);
					if (num2 < 0 || num3 > binaryReader.BaseStream.Length)
					{
						throw new InvalidDataException("音频格式不正确");
					}
					if (text == "fmt ")
					{
						int num4 = binaryReader.ReadInt16();
						binaryReader.ReadInt16();
						binaryReader.ReadInt32();
						num = binaryReader.ReadInt32();
						binaryReader.ReadInt16();
						int num5 = binaryReader.ReadInt16();
						if (num4 != 1 || num5 != 16)
						{
							throw new InvalidDataException("需要16位 PCM WAV");
						}
					}
					if (text == "data")
					{
						audioClip2.DataOffset = (int)binaryReader.BaseStream.Position;
						audioClip2.DataLength = num2;
					}
					binaryReader.BaseStream.Position = num3;
				}
				if (num <= 0 || audioClip2.DataLength == 0)
				{
					throw new InvalidDataException("空音频");
				}
				audioClip2.Duration = (double)audioClip2.DataLength / (double)num;
				return audioClip2;
			}
		}
	}
}
