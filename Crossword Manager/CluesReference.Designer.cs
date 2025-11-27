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
			LbClueSelect = new System.Windows.Forms.ListBox();
			toolTip1 = new System.Windows.Forms.ToolTip(components);
			TbLookup = new System.Windows.Forms.TextBox();
			tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
			tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
			tableLayoutPanel2.SuspendLayout();
			tableLayoutPanel3.SuspendLayout();
			SuspendLayout();
			// 
			// BtnDelete
			// 
			BtnDelete.Dock = System.Windows.Forms.DockStyle.Left;
			BtnDelete.Location = new System.Drawing.Point(3, 52);
			BtnDelete.Name = "BtnDelete";
			BtnDelete.Size = new System.Drawing.Size(66, 24);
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
			label13.Size = new System.Drawing.Size(57, 14);
			label13.TabIndex = 53;
			label13.Text = "Meaning:";
			// 
			// TbClueLookUp
			// 
			TbClueLookUp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			TbClueLookUp.Dock = System.Windows.Forms.DockStyle.Fill;
			TbClueLookUp.Location = new System.Drawing.Point(3, 17);
			TbClueLookUp.Multiline = true;
			TbClueLookUp.Name = "TbClueLookUp";
			tableLayoutPanel3.SetRowSpan(TbClueLookUp, 2);
			TbClueLookUp.Size = new System.Drawing.Size(150, 29);
			TbClueLookUp.TabIndex = 52;
			toolTip1.SetToolTip(TbClueLookUp, "Shows the meanings(s)");
			// 
			// label9
			// 
			label9.AutoSize = true;
			label9.Dock = System.Windows.Forms.DockStyle.Left;
			label9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			label9.Location = new System.Drawing.Point(3, 87);
			label9.Name = "label9";
			label9.Size = new System.Drawing.Size(116, 16);
			label9.TabIndex = 51;
			label9.Text = "New Clue Defintion";
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Dock = System.Windows.Forms.DockStyle.Left;
			label7.Location = new System.Drawing.Point(3, 143);
			label7.Name = "label7";
			label7.Size = new System.Drawing.Size(57, 14);
			label7.TabIndex = 49;
			label7.Text = "Meaning:";
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Dock = System.Windows.Forms.DockStyle.Left;
			label6.Location = new System.Drawing.Point(3, 103);
			label6.Name = "label6";
			label6.Size = new System.Drawing.Size(58, 14);
			label6.TabIndex = 48;
			label6.Text = "Clue Text:";
			// 
			// BtnAddClue
			// 
			BtnAddClue.Dock = System.Windows.Forms.DockStyle.Left;
			BtnAddClue.Location = new System.Drawing.Point(3, 186);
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
			TbClueDefinition.Location = new System.Drawing.Point(3, 160);
			TbClueDefinition.Name = "TbClueDefinition";
			TbClueDefinition.Size = new System.Drawing.Size(150, 23);
			TbClueDefinition.TabIndex = 45;
			toolTip1.SetToolTip(TbClueDefinition, "Add meaning");
			// 
			// TbClueText
			// 
			TbClueText.Dock = System.Windows.Forms.DockStyle.Fill;
			TbClueText.Location = new System.Drawing.Point(3, 120);
			TbClueText.Name = "TbClueText";
			TbClueText.Size = new System.Drawing.Size(150, 23);
			TbClueText.TabIndex = 44;
			toolTip1.SetToolTip(TbClueText, "Add new clue text");
			// 
			// BtnClose
			// 
			BtnClose.Dock = System.Windows.Forms.DockStyle.Left;
			BtnClose.Location = new System.Drawing.Point(3, 237);
			BtnClose.Name = "BtnClose";
			BtnClose.Size = new System.Drawing.Size(75, 25);
			BtnClose.TabIndex = 55;
			BtnClose.Text = "Close";
			BtnClose.UseVisualStyleBackColor = true;
			BtnClose.Click += BtnClose_Click;
			// 
			// LbClueSelect
			// 
			LbClueSelect.Dock = System.Windows.Forms.DockStyle.Fill;
			LbClueSelect.FormattingEnabled = true;
			LbClueSelect.ItemHeight = 15;
			LbClueSelect.Location = new System.Drawing.Point(3, 26);
			LbClueSelect.Name = "LbClueSelect";
			tableLayoutPanel2.SetRowSpan(LbClueSelect, 11);
			LbClueSelect.Size = new System.Drawing.Size(140, 236);
			LbClueSelect.TabIndex = 56;
			LbClueSelect.SelectedIndexChanged += LbClueSelect_SelectedIndexChanged;
			// 
			// TbLookup
			// 
			TbLookup.Dock = System.Windows.Forms.DockStyle.Fill;
			TbLookup.Location = new System.Drawing.Point(3, 3);
			TbLookup.Name = "TbLookup";
			TbLookup.Size = new System.Drawing.Size(140, 23);
			TbLookup.TabIndex = 57;
			TbLookup.Text = "Enter Search";
			toolTip1.SetToolTip(TbLookup, "Enter lookup word");
			TbLookup.WordWrap = false;
			TbLookup.TextChanged += TbLookup_TextChanged;
			// 
			// tableLayoutPanel2
			// 
			tableLayoutPanel2.ColumnCount = 1;
			tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
			tableLayoutPanel2.Controls.Add(TbLookup, 0, 0);
			tableLayoutPanel2.Controls.Add(LbClueSelect, 0, 1);
			tableLayoutPanel2.Location = new System.Drawing.Point(3, 5);
			tableLayoutPanel2.Name = "tableLayoutPanel2";
			tableLayoutPanel2.RowCount = 12;
			tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
			tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0000019F));
			tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0000019F));
			tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 14F));
			tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 18F));
			tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 19.9999962F));
			tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 14F));
			tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 19.9999962F));
			tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
			tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
			tableLayoutPanel2.Size = new System.Drawing.Size(146, 265);
			tableLayoutPanel2.TabIndex = 59;
			// 
			// tableLayoutPanel3
			// 
			tableLayoutPanel3.ColumnCount = 1;
			tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			tableLayoutPanel3.Controls.Add(BtnAddClue, 0, 10);
			tableLayoutPanel3.Controls.Add(BtnClose, 0, 12);
			tableLayoutPanel3.Controls.Add(TbClueDefinition, 0, 9);
			tableLayoutPanel3.Controls.Add(label13, 0, 0);
			tableLayoutPanel3.Controls.Add(BtnDelete, 0, 3);
			tableLayoutPanel3.Controls.Add(label9, 0, 5);
			tableLayoutPanel3.Controls.Add(label6, 0, 6);
			tableLayoutPanel3.Controls.Add(TbClueText, 0, 7);
			tableLayoutPanel3.Controls.Add(label7, 0, 8);
			tableLayoutPanel3.Controls.Add(TbClueLookUp, 0, 1);
			tableLayoutPanel3.Location = new System.Drawing.Point(152, 5);
			tableLayoutPanel3.Name = "tableLayoutPanel3";
			tableLayoutPanel3.RowCount = 13;
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 46.6666679F));
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 53.3333321F));
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 19F));
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 8F));
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 14F));
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 14F));
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
			tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
			tableLayoutPanel3.Size = new System.Drawing.Size(156, 265);
			tableLayoutPanel3.TabIndex = 60;
			// 
			// CluesReference
			// 
			AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			ClientSize = new System.Drawing.Size(315, 273);
			Controls.Add(tableLayoutPanel3);
			Controls.Add(tableLayoutPanel2);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "CluesReference";
			ShowInTaskbar = false;
			SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			Text = "Clues Lookup Reference";
			Load += CluesReference_Load;
			SizeChanged += CluesReference_SizeChanged;
			tableLayoutPanel2.ResumeLayout(false);
			tableLayoutPanel2.PerformLayout();
			tableLayoutPanel3.ResumeLayout(false);
			tableLayoutPanel3.PerformLayout();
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
	}
}