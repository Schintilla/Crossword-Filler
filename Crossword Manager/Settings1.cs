using System;
using System.IO;
using System.Windows.Forms;

namespace Crossword_Filler.Properties {


    // This class allows you to handle specific events on the settings class:
    //  The SettingChanging event is raised before a setting's value is changed.
    //  The PropertyChanged event is raised after a setting's value is changed.
    //  The SettingsLoaded event is raised after the setting values are loaded.
    //  The SettingsSaving event is raised before the setting values are saved.
    internal sealed partial class Settings {
        
        public Settings() {
            UpgradeFromPreviousVersion();

            // // To add event handlers for saving and changing settings, uncomment the lines below:
            //
            // this.SettingChanging += this.SettingChangingEventHandler;
            //
            // this.SettingsSaving += this.SettingsSavingEventHandler;
            //
        }

        private void UpgradeFromPreviousVersion()
        {
            string localApplicationData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string markerDirectory = Path.Combine(localApplicationData, "Crossword Manager", "Settings");
            string markerFile = Path.Combine(markerDirectory, Application.ProductVersion + ".upgraded");

            if (File.Exists(markerFile)) return;

            Directory.CreateDirectory(markerDirectory);
            this.Upgrade();
            this.Save();
            File.WriteAllText(markerFile, DateTime.UtcNow.ToString("O"));
        }
        
        private void SettingChangingEventHandler(object sender, System.Configuration.SettingChangingEventArgs e) {
            // Add code to handle the SettingChangingEvent event here.
        }
        
        private void SettingsSavingEventHandler(object sender, System.ComponentModel.CancelEventArgs e) {
            // Add code to handle the SettingsSaving event here.
        }
    }
}
