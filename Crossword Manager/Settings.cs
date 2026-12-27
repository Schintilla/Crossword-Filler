using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Crossword_Filler
{
	public partial class Settings : Form
	{
		private DataGridView dgv;
		private float scaleFactor;

		public Settings()
		{
			InitializeComponent();
			this.AutoScaleMode = AutoScaleMode.Dpi;
			scaleFactor = this.DeviceDpi / 96f;
			this.DpiChanged += Settings_DpiChanged;
			this.StartPosition = FormStartPosition.Manual;
			dgv = DgvSettings;
			dgv.CurrentCellDirtyStateChanged += DgvSettings_CurrentCellDirtyStateChanged;
			dgv.CellClick += DgvSettings_CellClick;
			dgv.DpiChangedAfterParent += DgvSettings_DpiChangedAfterParent;
			//dgv.CellContentClick += DgvSettings_CellContentClick;
			//dgv.CellValueChanged += DgvSettings_CellValueChanged;
			Font newFont = new("Segue UI", 9 * scaleFactor, FontStyle.Regular);
			dgv.DefaultCellStyle.Font = newFont;
			dgv.BackgroundColor = Color.White;
			dgv.EnableHeadersVisualStyles = false;
			dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.Aqua;
			dgv.RowHeadersVisible = false;
			dgv.AllowUserToResizeRows = false;
			dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
			dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
		}
		private void SettingsForm_Load(object sender, EventArgs e)
		{
			Form1 parentForm = (Form1)this.Owner;
			this.Top = parentForm.Top + (int)(50 * scaleFactor);
			this.Left = parentForm.Left + (int)(50 * scaleFactor);
			this.FormBorderStyle = FormBorderStyle.FixedSingle;
			var settingsList = new BindingList<SettingItem>();

			foreach (System.Configuration.SettingsProperty settingsProperty in Properties.Settings.Default.Properties)
			{
				string catName = settingsProperty.Name;
				int splitIndex = catName.IndexOf("_"); //Underscore implies a user setting
				if (splitIndex < 0) continue;
				string btnTxt = "Paste";
				if (catName.Contains("Colour"))
				{
					btnTxt = "...";
				}
				settingsList.Add(new SettingItem
				{
					Category = catName.Substring(0, splitIndex),
					Name = catName.Substring(splitIndex + 1),
					DefaultValue = settingsProperty.DefaultValue,
					Set = false,
					CurrentValue = Properties.Settings.Default[settingsProperty.Name],
					ButtonText = btnTxt,
					Fullname = catName
				});
			}
			var sortedSettingsList = settingsList.OrderBy(item => item.Category)
									 .ThenBy(item => item.Name)
									 .ToList();
			string prevCat = "";
			foreach (var item in sortedSettingsList)
			{
				string newCat = item.Category;
				if (prevCat == newCat)
				{
					item.Category = "";
				}
				else
				{
					prevCat = newCat;
				}
			}
			dgv.DataSource = sortedSettingsList;
			DataGridViewButtonColumn btnColumn = new()
			{
				Name = "Select",
				Width = 50,
				HeaderText = "Pick",
				ToolTipText = "Click to select",
				UseColumnTextForButtonValue = false,
				//Text = "...",
				//FlatStyle = FlatStyle.Flat,
				DataPropertyName = "ButtonText",
			};
			dgv.Columns.Add(btnColumn);
			dgv.Columns["Category"].ReadOnly = true;
			dgv.Columns["Name"].ReadOnly = true;
			dgv.Columns["DefaultValue"].ReadOnly = true;
			dgv.Columns["ButtonText"].Visible = false;
			dgv.Columns["Fullname"].Visible = false;
			dgv.Columns[4].DefaultCellStyle.BackColor = System.Drawing.Color.LightGray;
			DgvFontDpiAdjustment();
			dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
			SizeFormToDGVWidth();
		}



		public class SettingItem
		{
			public string Category { get; set; }
			public string Name { get; set; }
			public object DefaultValue { get; set; }
			public bool Set { get; set; }
			public object CurrentValue { get; set; }
			public string ButtonText { get; set; }
			public string Fullname { get; set; }
		}
		private void SizeFormToDGVWidth()
		{
			int dgvWidth = 0;
			foreach (DataGridViewColumn column in dgv.Columns)
			{
				if (column.Visible)
				{
					dgvWidth += column.Width;
				}
			}
			if (dgv.Rows.GetRowsHeight(DataGridViewElementStates.Visible) > dgv.Height)
			{
				dgvWidth += SystemInformation.VerticalScrollBarWidth;
			}
			float currentScaleFactor = this.DeviceDpi / 96f;
			dgvWidth += (int)(16* currentScaleFactor);
			this.Width = dgvWidth;
		}
		public static bool IsValidUrl(string url)
		{
			// UriKind.Absolute ensures it's a complete URI (e.g., http://example.com)
			// UriKind.RelativeOrAbsolute allows for relative paths (e.g., /path/to/resource)
			return Uri.TryCreate(url, UriKind.Absolute, out Uri uriResult) &&
				   (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
		}
		private void Settings_DpiChanged(object sender, DpiChangedEventArgs e)
		{

		}
		private void DgvSettings_DpiChangedAfterParent(object sender, EventArgs e)
		{
			DgvFontDpiAdjustment();
			dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
			SizeFormToDGVWidth();
		}
		private void DgvFontDpiAdjustment()
		{
			scaleFactor = (float)DeviceDpi / 96F;
			Font newFont = new("Segue UI", 9 * scaleFactor, FontStyle.Regular);
			dgv.DefaultCellStyle.Font = newFont;
			newFont = new("Segue UI", 9 * scaleFactor, FontStyle.Bold);
			foreach (DataGridViewColumn column in dgv.Columns)
			{
				column.HeaderCell.Style.Font = newFont;
			}
			dgv.Columns[0].DefaultCellStyle.Font = newFont;
			BtnDefault.Anchor = AnchorStyles.None;
			BtnCancel.Anchor = AnchorStyles.None;
			BtnSave.Anchor = AnchorStyles.None;
			BtnDefault.Left=(this.Width-BtnDefault.Width)/2;
			BtnCancel.Left=BtnDefault.Left+BtnDefault.Width+(int)(20*scaleFactor);
			BtnSave.Left = BtnDefault.Left-BtnSave.Width - (int)(20 * scaleFactor);
			//BtnDefault.Top = dgv.Top + dgv.Height + (int)(20 * scaleFactor);

		}
		private void DgvSettings_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.ColumnIndex == 3 && e.RowIndex >= 0)
			{
				DataGridViewCheckBoxCell cell = dgv.Rows[e.RowIndex].Cells[e.ColumnIndex] as DataGridViewCheckBoxCell;
				if (cell != null)
				{
					bool isChecked = (bool)cell.Value;
					if (isChecked)
					{
						dgv.Rows[e.RowIndex].Cells[e.ColumnIndex + 1].Style.BackColor = Color.White;
					}
					else
					{
						dgv.Rows[e.RowIndex].Cells[e.ColumnIndex + 1].Style.BackColor = Color.LightGray;
					}
					//e.Handled = true;
				}
			}
		}
		private void DgvSettings_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.ColumnIndex == 7 && e.RowIndex >= 0)
			{
				if (e.RowIndex >= 4 && e.RowIndex <= 13)
				{
					DataGridViewButtonCell clickedCell = (DataGridViewButtonCell)dgv.Rows[e.RowIndex].Cells[e.ColumnIndex];
					ColorDialog colorDialog = new ColorDialog();
					if (colorDialog.ShowDialog() == DialogResult.OK)
					{
						//clickedCell.Style.BackColor=colorDialog.Color;
						clickedCell.FlatStyle = FlatStyle.Flat;
						clickedCell.Style.BackColor = colorDialog.Color;
						clickedCell.Style.ForeColor = System.Drawing.Color.Black;
						dgv.ClearSelection();
					}
				}
			}
		}
		private void DgvSettings_CellValueChanged(object sender, DataGridViewCellEventArgs e)
		{
			if (e.ColumnIndex == 3 && e.RowIndex >= 0)
			{
				// Get the updated value
				bool isChecked = (bool)dgv.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
				if (isChecked)
				{
					dgv.Rows[e.RowIndex].Cells[e.ColumnIndex + 1].Style.BackColor = Color.White;
				}
				else
				{
					dgv.Rows[e.RowIndex].Cells[e.ColumnIndex + 1].Style.BackColor = Color.LightGray;
				}
				//e.Handled = true;
			}
		}
		private void DgvSettings_CurrentCellDirtyStateChanged(object sender, EventArgs e)
		{
			if (dgv.IsCurrentCellDirty)
			{
				// Commit the edit to update the cell's value
				dgv.CommitEdit(DataGridViewDataErrorContexts.Commit);
				if (dgv.CurrentCell is DataGridViewCheckBoxCell cell)
				{
					bool isChecked = (bool)cell.Value;
					int r = dgv.CurrentCell.RowIndex;
					int c = dgv.CurrentCell.ColumnIndex;
					if (isChecked)
					{
						dgv.Rows[r].Cells[c + 1].Style.BackColor = Color.White;
					}
					else
					{
						dgv.Rows[r].Cells[c + 1].Style.BackColor = Color.LightGray;
					}
				}
			}
		}
		private void Settings_FormClosing(object sender, FormClosingEventArgs e)
		{

		}
		private void BtnSave_Click_1(object sender, EventArgs e)
		{
			// Ensure that any active edits in the DGV are committed to the underlying data source list
			DgvSettings.EndEdit();
			var editedSettingsList = DgvSettings.DataSource as List<SettingItem>;
			if (editedSettingsList != null)
			{
				foreach (var item in editedSettingsList)
				{
					if (item.Name.StartsWith("X")) continue;
					// Note: We must handle type conversion because CurrentValue is an 'object'.
					try
					{
						string cVal = editedSettingsList.FirstOrDefault(p => p.Fullname.Contains(item.Name)).CurrentValue.ToString();
						// The Properties.Settings.Default indexer handles the type internally based on the name
						Properties.Settings.Default[item.Name] = cVal;
					}
					catch (Exception ex)
					{
						MessageBox.Show($"Error saving setting '{item.Name}': {ex.Message}", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
				Properties.Settings.Default.Save();
				MessageBox.Show("Changes saved");
				//reload Crossword
				this.DialogResult = DialogResult.OK;
				this.Close();
			}
		}
		private void BtnDefault_Click_1(object sender, EventArgs e)
		{
			MessageBox.Show("Reverting all to default");
			//this.Close();
		}
		private void BtnCancel_Click_1(object sender, EventArgs e)
		{
			MessageBox.Show("Any changes made will be lost");
			this.Close();
		}


	}
}
