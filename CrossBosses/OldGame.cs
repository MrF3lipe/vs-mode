using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using BepInEx;
using BepInEx.Configuration;

namespace CrossBosses;

internal static class OldGame
{
	private static ConfigEntry<string> folder = null;

	private static string found = "";

	public static string Folder => found;

	public static string Data { get; private set; } = "";

	public static bool Here => found != "";

	public static void Bind(ConfigFile c)
	{
		folder = c.Bind("General", "HollowKnightFolder", "", "Folder containing your Hollow Knight install. Only read from. Empty: look for it in the usual places. The word none: play without it. Without it, everything from Hollow Knight stays hidden.");
		string text = folder.Value.Trim().Trim('"');
		string text2;
		if (text.ToLowerInvariant() == "none")
		{
			text2 = "";
		}
		else
		{
			text2 = (Good(text) ? text : (Likely().FirstOrDefault(Good) ?? ""));
		}
		found = text2;
		Data = (Here ? Files(found) : "");
		string text3 = "?";
		try
		{
			if (Here)
			{
				text3 = OldJournal.Made(Path.Combine(Data, "globalgamemanagers"));
			}
		}
		catch (Exception ex)
		{
			Game.Log.LogWarning(ex.Message);
		}
		Game.Log.LogInfo(Here ? ("Hollow Knight found in " + found + ", made with Unity " + text3) : "no Hollow Knight on this computer; its bosses, characters and rooms are left out");
		if (Here && !OldJournal.Known(text3))
		{
			Game.Log.LogWarning("This version of Hollow Knight is not one that VS Mode knows. Its bosses may not work.");
		}
	}

	private static bool Good(string path)
	{
		try
		{
			return path != "" && Files(path) != "";
		}
		catch
		{
			return false;
		}
	}

	private static string Files(string game)
	{
		string text;
		if (Directory.Exists(game))
		{
			text = Directory.GetDirectories(game, "*_Data").Concat(from a in Directory.GetDirectories(game, "*.app").Append(game)
				select Path.Combine(a, "Contents", "Resources", "Data")).FirstOrDefault((string d) => File.Exists(Path.Combine(d, "globalgamemanagers")) && d.IndexOf("Silksong", game.Length, StringComparison.OrdinalIgnoreCase) < 0);
			if (text == null)
			{
				return "";
			}
		}
		else
		{
			text = "";
		}
		return text;
	}

	private static IEnumerable<string> Likely()
	{
		string common = Path.GetDirectoryName(Paths.GameRootPath) ?? "";
		yield return Path.Combine(common, "Hollow Knight");
		string path = Path.Combine(Path.GetDirectoryName(common) ?? "", "libraryfolders.vdf");
		string input = "";
		try
		{
			if (File.Exists(path))
			{
				input = File.ReadAllText(path);
			}
		}
		catch
		{
		}
		foreach (Match item in Regex.Matches(input, "\"path\"\\s+\"([^\"]+)\""))
		{
			yield return Path.Combine(item.Groups[1].Value.Replace("\\\\", "\\"), "steamapps", "common", "Hollow Knight");
		}
		string[] array = new string[0];
		try
		{
			array = (from driveInfo in DriveInfo.GetDrives()
				where driveInfo.DriveType == DriveType.Fixed && driveInfo.IsReady
				select driveInfo.Name).ToArray();
		}
		catch
		{
		}
		string[] array2 = array;
		foreach (string d in array2)
		{
			string[] array3 = new string[7] { "Games", "GOG Games", "Program Files (x86)\\Steam\\steamapps\\common", "Program Files\\Steam\\steamapps\\common", "SteamLibrary\\steamapps\\common", "Program Files (x86)\\GOG Galaxy\\Games", "GOG Galaxy\\Games" };
			foreach (string path2 in array3)
			{
				yield return Path.Combine(d, path2, "Hollow Knight");
			}
		}
	}
}
