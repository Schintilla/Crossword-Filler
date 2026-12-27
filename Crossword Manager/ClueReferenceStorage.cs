using System;
using System.IO;
using System.Windows.Forms;

namespace Crossword_Filler
{
	internal static class ClueReferenceStorage
	{
		private const string FileName = "clue reference.csv";
		private const string ApplicationDataFolder = "Crossword Manager";

		public static string GetUserFilePath()
		{
			string localApplicationData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
			return Path.Combine(localApplicationData, ApplicationDataFolder, "CluesReference", FileName);
		}

		public static string EnsureUserFile()
		{
			string userFilePath = GetUserFilePath();
			string userDirectory = Path.GetDirectoryName(userFilePath);
			if (!Directory.Exists(userDirectory))
			{
				Directory.CreateDirectory(userDirectory);
			}

			if (!File.Exists(userFilePath))
			{
				string defaultFilePath = GetDefaultFilePath();
				if (defaultFilePath != null)
				{
					File.Copy(defaultFilePath, userFilePath, false);
				}
				else
				{
					File.WriteAllText(userFilePath, "Index,Value" + Environment.NewLine);
				}
			}

			return userFilePath;
		}

		private static string GetDefaultFilePath()
		{
			string packagedSubdirectory = Path.Combine(Application.StartupPath, "CluesReference", FileName);
			if (File.Exists(packagedSubdirectory))
			{
				return packagedSubdirectory;
			}

			string packagedRoot = Path.Combine(Application.StartupPath, FileName);
			return File.Exists(packagedRoot) ? packagedRoot : null;
		}
	}
}
