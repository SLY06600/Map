using System;
using System.IO;
using System.Linq;
using System.Windows;

namespace LocalisationApp;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
	protected override void OnStartup(StartupEventArgs e)
	{
		LoadDotEnv();
		base.OnStartup(e);
	}

	private void LoadDotEnv()
	{
		try
		{
			var basePath = AppContext.BaseDirectory;
			var envPath = Path.Combine(basePath, ".env");
			if (!File.Exists(envPath))
				return;

			foreach (var rawLine in File.ReadAllLines(envPath))
			{
				var line = rawLine.Trim();
				if (string.IsNullOrEmpty(line))
					continue;
				if (line.StartsWith("#"))
					continue;

				var idx = line.IndexOf('=');
				if (idx <= 0)
					continue;

				var key = line.Substring(0, idx).Trim();
				var val = line.Substring(idx + 1).Trim();

				// Remove optional surrounding quotes
				if ((val.StartsWith("\"") && val.EndsWith("\"")) || (val.StartsWith("'") && val.EndsWith("'")))
				{
					val = val.Substring(1, val.Length - 2);
				}

				if (string.IsNullOrEmpty(key))
					continue;

				Environment.SetEnvironmentVariable(key, val, EnvironmentVariableTarget.Process);
			}
		}
		catch
		{
			// Do not throw on env load errors; app should continue to start.
		}
	}
}

