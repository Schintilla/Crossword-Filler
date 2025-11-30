namespace Crossword_Filler
{
	partial class CluesReference
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>


		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			BtnDelete = new System.Windows.Forms.Button();
			label13 = new System.Windows.Forms.Label();
			TbClueLookUp = new System.Windows.Forms.TextBox();
			label9 = new System.Windows.Forms.Label();
			label7 = new System.Windows.Forms.Label();
			label6 = new System.Windows.Forms.Label();
			BtnAddClue = new System.Windows.Forms.Button();
			TbClueDefinition = new System.Windows.Forms.TextBox();
			TbClueText = new System.Windows.Forms.TextBox();
			BtnClose = new System.Windows.Forms.Button();
			toolTip1 = new System.Windows.Forms.ToolTip(components);
			TbLookup = new System.Windows.Forms.TextBox();
			tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
			LbClueSelect = new System.Windows.Forms.ListBox();
			tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
			tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			tableLayoutPanel2.SuspendLayout();
			tableLayoutPanel3.SuspendLayout();
			tableLayoutPanel1.SuspendLayout();
			SuspendLayout();
			// 
			// BtnDelete
			// 
			BtnDelete.Dock = System.Windows.Forms.DockStyle.Left;
			BtnDelete.Location = new System.Drawing.Point(3, 55);
			BtnDelete.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			BtnDelete.Name = "BtnDelete";
			BtnDelete.Size = new System.Drawing.Size(66, 25);
			BtnDelete.TabIndex = 54;
			BtnDelete.Text = "Delete";
			toolTip1.SetToolTip(BtnDelete, "Delete any duplicate or incorrect/updated meanings");
			BtnDelete.UseVisualStyleBackColor = true;
			BtnDelete.Click += BtnDelete_Click;
			// 
			// label13
			// 
			label13.AutoSize = true;
			label13.Dock = System.Windows.Forms.DockStyle.Left;
			label13.Location = new System.Drawing.Point(3, 0);
			label13.Name = "label13";
			label13.Size = new System.Drawing.Size(62, 17);
			label13.TabIndex = 53;
			label13.Text = "Meaning:";
			// 
			// TbClueLookUp
			// 
			TbClueLookUp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			TbClueLookUp.Dock = System.Windows.Forms.DockStyle.Fill;
			TbClueLookUp.Location = new System.Drawing.Point(3, 20);
			TbClueLookUp.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
			TbClueLookUp.Multiline = true;
			TbClueLookUp.Name = "TbClueLookUp";
			tableLayoutPanel3.SetRowSpan(TbClueLookUp, 2);
			TbClueLookUp.Size = new System.Drawing.Size(150, 35);
			TbClueLookUp.TabIndex = 52;
			toolTip1.SetToolTip(TbClueLookUp, "Shows the meanings(s)");
			// 
			// label9
			// 
			label9.AutoSize = true;
			label9.Dock = System.Windows.Forms.DockStyle.Left;
			label9.Font = new System.Drawing.Font("Segoe UI", 7.20000029F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			label9.Location = new System.Drawing.Point(3, 103);
			label9.Name = "label9";
			label9.Size = new System.Drawing.Size(137, 17);
			label9.TabIndex = 51;
			label9.Text = "New Clue Definition:";
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Dock = System.Windows.Forms.DockStyle.Left;
			label7.Location = new System.Drawing.Point(3, 163);
			label7.Name = "label7";
			label7.Size = new System.Drawing.Size(62, 17);
			label7.TabIndex = 49;
			label7.Text = "Meaning:";
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Dock = System.Windows.Forms.DockStyle.Left;
			label6.Location = new System.Drawing.Point(3, 120);
			label6.Name = "label6";
			label6.Size = new System.Drawing.Size(63, 17);
			label6.TabIndex = 48;
			label6.Text = "Clue Text:";
			// 
			// BtnAddClue
			// 
			BtnAddClue.Dock = System.Windows.Forms.DockStyle.Left;
			BtnAddClue.Location = new System.Drawing.Point(3, 209);
			BtnAddClue.Name = "BtnAddClue";
			BtnAddClue.Size = new System.Drawing.Size(75, 25);
			BtnAddClue.TabIndex = 46;
			BtnAddClue.Text = "Add";
			toolTip1.SetToolTip(BtnAddClue, "Add to the master list. Will request confirmation is it already exists");
			BtnAddClue.UseVisualStyleBackColor = true;
			BtnAddClue.Click += btnAdd_Click;
			// 
			// TbClueDefinition
			// 
			TbClueDefinition.Dock = System.Windows.Forms.DockStyle.Fill;
			TbClueDefinition.Location = new System.Drawing.Point(3, 180);
			TbClueDefinition.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			TbClueDefinition.Name = "TbClueDefinition";
			TbClueDefinition.Size = new System.Drawing.Size(150, 23);
			TbClueDefinition.TabIndex = 45;
			toolTip1.SetToolTip(TbClueDefinition, "Add meaning");
			// 
			// TbClueText
			// 
			TbClueText.Dock = System.Windows.Forms.DockStyle.Fill;
			TbClueText.Location = new System.Drawing.Point(3, 137);
			TbClueText.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			TbClueText.Name = "TbClueText";
			TbClueText.Size = new System.Drawing.Size(150, 23);
			TbClueText.TabIndex = 44;
			toolTip1.SetToolTip(TbClueText, "Add new clue text");
			// 
			// BtnClose
			// 
			BtnClose.Dock = System.Windows.Forms.DockStyle.Left;
			BtnClose.Location = new System.Drawing.Point(3, 257);
			BtnClose.Margin = new System.Windows.Forms.Padding(3, 20, 3, 3);
			BtnClose.Name = "BtnClose";
			BtnClose.Size = new System.Drawing.Size(75, 27);
			BtnClose.TabIndex = 55;
			BtnClose.Text = "Close";
			BtnClose.UseVisualStyleBackColor = true;
			BtnClose.Click += BtnClose_Click;
			// 
			// TbLookup
			// 
			TbLookup.Dock = System.Windows.Forms.DockStyle.Fill;
			TbLookup.Location = new System.Drawing.Point(3, 3);
			TbLookup.Name = "TbLookup";
			TbLookup.Size = new System.Drawing.Size(150, 23);
			TbLookup.TabIndex = 57;
			TbLookup.Text = "Enter Search";
			toolTip1.SetToolTip(TbLookup, "Enter lookup word");
			TbLookup.WordWrap = false;
			TbLookup.TextChanged += TbLookup_TextChanged;
			// 
			// tableLayoutPanel2
			// 
			tableLayoutPanel2.AutoSize = true;
			tableLayoutPanel2.BackColor = System.Drawing.SystemColors.Control;
			tableLayoutPanel2.ColumnCount = 1;
			tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			tableLayoutPanel2.Controls.Add(TbLookup, 0, 0);
			tableLayoutPanel2.Controls.Add(LbClueSelect, 0, 1);
			tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Left;
			tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
			tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
			tableLayoutPanel2.Name = "tableLayoutPanel2";
			tableLayoutPanel2.RowCount = 2;
			tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
			tableLayoutPanel2.Size = new System.Drawing.Size(156, 287);
			tableLayoutPanel2.TabIndex = 59;
			// 
			// LbClueSelect
			// 
			LbClueSelect.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			LbClueSelect.FormattingEnabled = true;
			LbClueSelect.ItemHeight = 15;
			LbClueSelect.Location = new System.Drawing.Point(3, 29);
			LbClueSelect.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			LbClueSelect.Name = "LbClueSelect";
			LbClueSelect.Size = new System.Drawing.Size(150, 229);
			LbClueSelect.TabIndex = 56;
			LbClueSelect.SelectedIndexChanged += LbClueSelect_SelectedIndexChanged;
			// 
			// tableLayoutPanel3
			// 
			tableLayoutPanel3.ColumnCount = 1;
			tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			tableLayoutPanel3.Controls.Add(BtnAddClue, 0, 10);
			tableLayoutPanel3.Controls.Add(BtnClose, 0, 11);
			tableLayoutPanel3.Controls.Add(TbClueDefinition, 0, 9);
			tableLayoutPanel3.Controls.Add(label13, 0, 0);
			tableLayoutPanel3.Controls.Add(BtnDelete, 0, 3);
			tableLayoutPanel3.Controls.Add(label9, 0, 5);
			tableLayoutPanel3.Controls.Add(label6, 0, 6);
			tableLayoutPanel3.Controls.Add(TbClueText, 0, 7);
			tableLayoutPanel3.Controls.Add(label7, 0, 8);
			tableLayoutPanel3.Controls.Add(TbClueLookUp, 0, 1);
			tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Left;
			tableLayoutPanel3.Location = new System.Drawing.Point(157, 0);
			tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(0);
			tableLayoutPanel3.Name = "tableLayoutPanel3";
			tableLayoutPanel3.RowCount = 12;
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 29.5061035F));
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 70.4939F));
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
			tableLayoutPanel3.Size = new System.Drawing.Size(156, 287);
			tableLayoutPanel3.TabIndex = 60;
			// 
			// tableLayoutPanel1
			// 
			tableLayoutPanel1.ColumnCount = 2;
			tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
			tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
			tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 0);
			tableLayoutPanel1.Controls.Add(tableLayoutPanel3, 1, 0);
			tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
			tableLayoutPanel1.Name = "tableLayoutPanel1";
			tableLayoutPanel1.RowCount = 1;
			tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
			tableLayoutPanel1.Size = new System.Drawing.Size(314, 287);
			tableLayoutPanel1.TabIndex = 61;
			// 
			// CluesReference
			// 
			AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			ClientSize = new System.Drawing.Size(317, 287);
			Controls.Add(tableLayoutPanel1);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "CluesReference";
			Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
			ShowInTaskbar = false;
			SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			Text = "Clues Lookup Reference";
			Load += CluesReference_Load;
			SizeChanged += CluesReference_SizeChanged;
			DpiChangedAfterParent += CluesReference_DpiChangedAfterParent;
			tableLayoutPanel2.ResumeLayout(false);
			tableLayoutPanel2.PerformLayout();
			tableLayoutPanel3.ResumeLayout(false);
			tableLayoutPanel3.PerformLayout();
			tableLayoutPanel1.ResumeLayout(false);
			tableLayoutPanel1.PerformLayout();
			ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button BtnDelete;
		private System.Windows.Forms.Label label13;
		private System.Windows.Forms.TextBox TbClueLookUp;
		private System.Windows.Forms.Label label9;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Button BtnAddClue;
		private System.Windows.Forms.TextBox TbClueDefinition;
		private System.Windows.Forms.TextBox TbClueText;
		public System.Windows.Forms.Button BtnClose;
		private System.Windows.Forms.ListBox LbClueSelect;
		private System.Windows.Forms.ToolTip toolTip1;
		private System.Windows.Forms.TextBox TbLookup;
		private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
		private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
		private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
	}
}