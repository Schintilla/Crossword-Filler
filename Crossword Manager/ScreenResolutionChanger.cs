using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace Crossword_Filler
{
	public class ScreenResolutionChanger
	{
		[DllImport("user32.dll")]
		private static extern int ChangeDisplaySettingsEx(string deviceName, ref DevMode devMode, IntPtr hwnd, uint flags, IntPtr lParam);

		[DllImport("user32.dll")]
		private static extern bool EnumDisplaySettings(string deviceName, int modeNum, ref DevMode devMode);

		[StructLayout(LayoutKind.Sequential)]
		public struct DevMode
		{
			public const int CCHDEVICENAME = 0x20;
			public const int CCHFORMNAME = 0x20;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = CCHDEVICENAME)]
			public string dmDeviceName;
			public short dmSpecVersion;
			public short dmDriverVersion;
			public short dmSize;
			public short dmDriverExtra;

			public int dmFields;
			public int dmPositionX;
			public int dmPositionY;
			public int dmDisplayOrientation;
			public int dmDisplayFixedOutput;

			public short dmColor;
			public short dmDuplex;
			public short dmYResolution;
			public short dmTTOption;
			public short dmCollate;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = CCHFORMNAME)]
			public string dmFormName;
			public short dmLogPixels;
			public int dmBitsPerPel;
			public int dmPelsWidth;
			public int dmPelsHeight;
			public int dmDisplayFlags;
			public int dmDisplayFrequency;
			public int dmICMMethod;
			public int dmICMIntent;
			public int dmMediaType;
			public int dmDitherType;
			public int dmReserved1;
			public int dmReserved2;
			//public int dmPelsHeight;
		}

		public void ChangeResolution(string deviceName, int width, int height)
		{
			DevMode dm = new DevMode();
			dm.dmSize = (short)Marshal.SizeOf(typeof(DevMode));

			// Retrieve the current settings
			bool success = EnumDisplaySettings(deviceName, 0, ref dm);
			if (success)
			{
				// Set the new resolution
				dm.dmPelsWidth = width;
				dm.dmPelsHeight = height;
				dm.dmFields = 0x00080000 | 0x00040000; // DM_PELSWIDTH | DM_PELSHEIGHT

				// Change the display settings
				int result = ChangeDisplaySettingsEx(deviceName, ref dm, IntPtr.Zero, 0, IntPtr.Zero);
				if (result != 0)
				{
					MessageBox.Show("Failed to change screen resolution. Error code: " + result);
				}
				else
				{
					MessageBox.Show("Screen resolution changed successfully!");
				}
			}
			else
			{
				MessageBox.Show("Failed to retrieve display settings.");
			}
		}
		public class DisplayScaleChanger
		{
			public void SetDisplayScaling(int scalingPercentage)
			{
				if (scalingPercentage <= 0 || scalingPercentage > 500)
				{
					MessageBox.Show("Scaling percentage must be between 1 and 500.");
					return;
				}

				// Modify registry key for display scaling
				try
				{
					using (var key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop", writable: true))
					{
						if (key != null)
						{
							key.SetValue("LogPixels", scalingPercentage / 100, RegistryValueKind.DWord);
						}
					}
					MessageBox.Show("Display scale set. Please log off or restart for changes to take effect.");
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Failed to set display scale: {ex.Message}");
				}
			}
		}
		public static class DisplayScaling
		{
			// DPI values Windows uses:
			// 96 = 100%   120 = 125%   144 = 150%
			// 168 = 175%  192 = 200%

			public static void SetMonitorScale(string monitorKey, int dpiValue)
			{
				string basePath = @"HKEY_CURRENT_USER\Control Panel\Desktop\PerMonitorSettings\" + monitorKey;

				// Apply DPI values to registry
				Registry.SetValue(basePath, "DpiValue", dpiValue, RegistryValueKind.DWord);
				Registry.SetValue(basePath, "DpiValuePrevious", dpiValue, RegistryValueKind.DWord);

				// Scaling flags (usually 0)
				Registry.SetValue(basePath, "Flags", 0, RegistryValueKind.DWord);

				// Optional: Scaling value (Windows may ignore this)
				Registry.SetValue(basePath, "Scaling", dpiValue, RegistryValueKind.DWord);
			}
			public static void RestartExplorer()
			{
				// Close explorer.exe
				foreach (var process in Process.GetProcessesByName("explorer"))
				{
					try { process.Kill(); } catch { }
				}

				// Start explorer again
				Process.Start("explorer.exe");
			}
			public static void RestartExplorerMinimized()
			{
				// Kill explorer.exe
				foreach (var process in Process.GetProcessesByName("explorer"))
				{
					try { process.Kill(); } catch { }
				}

				// Start explorer minimized (avoids Explorer window popping)
				ProcessStartInfo psi = new ProcessStartInfo
				{
					FileName = "explorer.exe",
					Arguments = "/factory,{682159D9-C321-47CA-B3F1-30E36B82C6F1}",
					WindowStyle = ProcessWindowStyle.Minimized,
					UseShellExecute = false
				};

				Process.Start(psi);
			}
		}

	}
}
