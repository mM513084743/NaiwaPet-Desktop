using System;
using System.IO;
using System.Web.Script.Serialization;

namespace MilkFrog
{
	public static class Storage
	{
		public static string DirectoryPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MilkFrogPet");

		public static T Read<T>(string name) where T : class
		{
			try
			{
				return new JavaScriptSerializer().Deserialize<T>(File.ReadAllText(Path.Combine(DirectoryPath, name)));
			}
			catch
			{
				return null;
			}
		}

		public static void Save(string name, object value)
		{
			try
			{
				Directory.CreateDirectory(DirectoryPath);
				string text = Path.Combine(DirectoryPath, name);
				string text2 = text + ".tmp";
				File.WriteAllText(text2, new JavaScriptSerializer().Serialize(value));
				if (File.Exists(text))
				{
					File.Replace(text2, text, null);
				}
				else
				{
					File.Move(text2, text);
				}
			}
			catch (Exception e)
			{
				Log(e);
			}
		}

		public static void Log(Exception e)
		{
			try
			{
				Directory.CreateDirectory(DirectoryPath);
				File.AppendAllText(Path.Combine(DirectoryPath, "error.log"), DateTime.Now.ToString("s") + " " + e.ToString() + Environment.NewLine);
			}
			catch
			{
			}
		}
	}
}
