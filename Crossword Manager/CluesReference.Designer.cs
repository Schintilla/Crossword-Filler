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
			LbClueSelect = new System.Windows.Forms.ListBox();
			tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
			tableLayoutPanel4.SuspendLayout();
			SuspendLayout();
			// 
			// BtnDelete
			// 
			BtnDelete.Location = new System.Drawing.Point(147, 69);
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
			label13.Location = new System.Drawing.Point(147, 0);
			label13.Name = "label13";
			label13.Size = new System.Drawing.Size(57, 15);
			label13.TabIndex = 53;
			label13.Text = "Meaning:";
			// 
			// TbClueLookUp
			// 
			TbClueLookUp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			TbClueLookUp.Dock = System.Windows.Forms.DockStyle.Fill;
			TbClueLookUp.Location = new System.Drawing.Point(147, 16);
			TbClueLookUp.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
			TbClueLookUp.Multiline = true;
			TbClueLookUp.Name = "TbClueLookUp";
			TbClueLookUp.Size = new System.Drawing.Size(138, 50);
			TbClueLookUp.TabIndex = 52;
			toolTip1.SetToolTip(TbClueLookUp, "Shows the meanings(s)");
			// 
			// label9
			// 
			label9.AutoSize = true;
			label9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			label9.Location = new System.Drawing.Point(147, 99);
			label9.Name = "label9";
			label9.Size = new System.Drawing.Size(122, 15);
			label9.TabIndex = 51;
			label9.Text = "New Clue Definition:";
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Location = new System.Drawing.Point(147, 156);
			label7.Name = "label7";
			label7.Size = new System.Drawing.Size(57, 15);
			label7.TabIndex = 49;
			label7.Text = "Meaning:";
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Location = new System.Drawing.Point(147, 115);
			label6.Name = "label6";
			label6.Size = new System.Drawing.Size(58, 15);
			label6.TabIndex = 48;
			label6.Text = "Clue Text:";
			// 
			// BtnAddClue
			// 
			BtnAddClue.Location = new System.Drawing.Point(147, 200);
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
			TbClueDefinition.Location = new System.Drawing.Point(147, 172);
			TbClueDefinition.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			TbClueDefinition.Name = "TbClueDefinition";
			TbClueDefinition.Size = new System.Drawing.Size(138, 23);
			TbClueDefinition.TabIndex = 45;
			toolTip1.SetToolTip(TbClueDefinition, "Add meaning");
			// 
			// TbClueText
			// 
			TbClueText.Dock = System.Windows.Forms.DockStyle.Fill;
			TbClueText.Location = new System.Drawing.Point(147, 131);
			TbClueText.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
			TbClueText.Name = "TbClueText";
			TbClueText.Size = new System.Drawing.Size(138, 23);
			TbClueText.TabIndex = 44;
			toolTip1.SetToolTip(TbClueText, "Add new clue text");
			// 
			// BtnClose
			// 
			BtnClose.Location = new System.Drawing.Point(147, 250);
			BtnClose.Margin = new System.Windows.Forms.Padding(3, 20, 3, 0);
			BtnClose.Name = "BtnClose";
			BtnClose.Size = new System.Drawing.Size(75, 27);
			BtnClose.TabIndex = 55;
			BtnClose.Text = "Close";
			BtnClose.UseVisualStyleBackColor = true;
			BtnClose.Click += BtnClose_Click;
			// 
			// TbLookup
			// 
			TbLookup.Location = new System.Drawing.Point(3, 3);
			TbLookup.Name = "TbLookup";
			TbLookup.Size = new System.Drawing.Size(138, 23);
			TbLookup.TabIndex = 57;
			TbLookup.Text = "Enter Search";
			toolTip1.SetToolTip(TbLookup, "Enter lookup word");
			TbLookup.WordWrap = false;
			TbLookup.TextChanged += TbLookup_TextChanged;
			// 
			// LbClueSelect
			// 
			LbClueSelect.Dock = System.Windows.Forms.DockStyle.Top;
			LbClueSelect.FormattingEnabled = true;
			LbClueSelect.ItemHeight = 15;
			LbClueSelect.Location = new System.Drawing.Point(3, 31);
			LbClueSelect.Margin = new System.Windows.Forms.Padding(3, 15, 3, 0);
			LbClueSelect.Name = "LbClueSelect";
			tableLayoutPanel4.SetRowSpan(LbClueSelect, 9);
			LbClueSelect.Size = new System.Drawing.Size(138, 244);
			LbClueSelect.TabIndex = 56;
			LbClueSelect.SelectedIndexChanged += LbClueSelect_SelectedIndexChanged;
			// 
			// tableLayoutPanel4
			// 
			tableLayoutPanel4.ColumnCount = 2;
			tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
			tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
			tableLayoutPanel4.Controls.Add(LbClueSelect, 0, 1);
			tableLayoutPanel4.Controls.Add(BtnAddClue, 1, 8);
			tableLayoutPanel4.Controls.Add(TbLookup, 0, 0);
			tableLayoutPanel4.Controls.Add(BtnDelete, 1, 2);
			tableLayoutPanel4.Controls.Add(label13, 1, 0);
			tableLayoutPanel4.Controls.Add(TbClueLookUp, 1, 1);
			tableLayoutPanel4.Controls.Add(TbClueDefinition, 1, 7);
			tableLayoutPanel4.Controls.Add(label7, 1, 6);
			tableLayoutPanel4.Controls.Add(TbClueText, 1, 5);
			tableLayoutPanel4.Controls.Add(label6, 1, 4);
			tableLayoutPanel4.Controls.Add(label9, 1, 3);
			tableLayoutPanel4.Controls.Add(BtnClose, 1, 9);
			tableLayoutPanel4.Location = new System.Drawing.Point(2, 0);
			tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
			tableLayoutPanel4.Name = "tableLayoutPanel4";
			tableLayoutPanel4.RowCount = 10;
			tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5.952381F));
			tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 17.8571434F));
			tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.9047613F));
			tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5.95238066F));
			tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5.95238066F));
			tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.928572F));
			tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5.95238066F));
			tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.928572F));
			tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.9047613F));
			tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.666666F));
			tableLayoutPanel4.Size = new System.Drawing.Size(288, 280);
			tableLayoutPanel4.TabIndex = 62;
			// 
			// CluesReference
			// 
			AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			ClientSize = new System.Drawing.Size(294, 282);
			Controls.Add(tableLayoutPanel4);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "CluesReference";
			Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
			ShowInTaskbar = false;
			SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			Text = "Clues Lookup Reference";
			Load += CluesReference_Load;
			DpiChanged += CluesReference_DpiChanged;
			tableLayoutPanel4.ResumeLayout(false);
			tableLayoutPanel4.PerformLayout();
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
		private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
	}
}