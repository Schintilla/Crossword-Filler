namespace Crossword_Filler
{
	partial class Settings
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			DgvSettings = new System.Windows.Forms.DataGridView();
			BtnCancel = new System.Windows.Forms.Button();
			BtnSave = new System.Windows.Forms.Button();
			BtnDefault = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)DgvSettings).BeginInit();
			SuspendLayout();
			// 
			// DgvSettings
			// 
			DgvSettings.AllowUserToDeleteRows = false;
			DgvSettings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			DgvSettings.Location = new System.Drawing.Point(9, 2);
			DgvSettings.Name = "DgvSettings";
			DgvSettings.Size = new System.Drawing.Size(918, 376);
			DgvSettings.TabIndex = 0;
			DgvSettings.DpiChangedAfterParent += DgvSettings_DpiChangedAfterParent;
			// 
			// BtnCancel
			// 
			BtnCancel.Location = new System.Drawing.Point(464, 394);
			BtnCancel.Name = "BtnCancel";
			BtnCancel.Size = new System.Drawing.Size(75, 23);
			BtnCancel.TabIndex = 1;
			BtnCancel.Text = "Cancel";
			BtnCancel.UseVisualStyleBackColor = true;
			BtnCancel.Click += BtnCancel_Click_1;
			// 
			// BtnSave
			// 
			BtnSave.Location = new System.Drawing.Point(262, 394);
			BtnSave.Name = "BtnSave";
			BtnSave.Size = new System.Drawing.Size(75, 23);
			BtnSave.TabIndex = 2;
			BtnSave.Text = "Save";
			BtnSave.UseVisualStyleBackColor = true;
			BtnSave.Click += BtnSave_Click_1;
			// 
			// BtnDefault
			// 
			BtnDefault.Location = new System.Drawing.Point(361, 394);
			BtnDefault.Name = "BtnDefault";
			BtnDefault.Size = new System.Drawing.Size(75, 23);
			BtnDefault.TabIndex = 3;
			BtnDefault.Text = "Default";
			BtnDefault.UseVisualStyleBackColor = true;
			BtnDefault.Click += BtnDefault_Click_1;
			// 
			// Settings
			// 
			AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			ClientSize = new System.Drawing.Size(936, 424);
			Controls.Add(BtnDefault);
			Controls.Add(BtnSave);
			Controls.Add(BtnCancel);
			Controls.Add(DgvSettings);
			FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "Settings";
			Text = "Settings";
			Load += SettingsForm_Load;
			((System.ComponentModel.ISupportInitialize)DgvSettings).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private System.Windows.Forms.DataGridView DgvSettings;
		private System.Windows.Forms.Button BtnCancel;
		private System.Windows.Forms.Button BtnSave;
		private System.Windows.Forms.Button BtnDefault;
	}
}