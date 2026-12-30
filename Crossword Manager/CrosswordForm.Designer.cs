namespace Crossword_Filler
{
	partial class CrosswordForm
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
			btnLoad = new System.Windows.Forms.Button();
			btnLoad2 = new System.Windows.Forms.Button();
			txtJsonOutput = new System.Windows.Forms.TextBox();
			rtbAcrossClues = new System.Windows.Forms.RichTextBox();
			rtbDownClues = new System.Windows.Forms.RichTextBox();
			openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
			btnSavePuz = new System.Windows.Forms.Button();
			label1 = new System.Windows.Forms.Label();
			label2 = new System.Windows.Forms.Label();
			label3 = new System.Windows.Forms.Label();
			txtJsonOutput2 = new System.Windows.Forms.TextBox();
			BtnRawRTF = new System.Windows.Forms.Button();
			DGVSolution1 = new System.Windows.Forms.DataGridView();
			DGVUser1 = new System.Windows.Forms.DataGridView();
			label4 = new System.Windows.Forms.Label();
			rtbAcrossClues2 = new System.Windows.Forms.RichTextBox();
			rtbDownClues2 = new System.Windows.Forms.RichTextBox();
			label5 = new System.Windows.Forms.Label();
			label6 = new System.Windows.Forms.Label();
			DGVSolution2 = new System.Windows.Forms.DataGridView();
			DGVUser2 = new System.Windows.Forms.DataGridView();
			BtnRawRTF2 = new System.Windows.Forms.Button();
			LblUserGrid1 = new System.Windows.Forms.Label();
			LblUserGrid2 = new System.Windows.Forms.Label();
			LblSolGrid1 = new System.Windows.Forms.Label();
			LblSolGrid2 = new System.Windows.Forms.Label();
			label11 = new System.Windows.Forms.Label();
			label7 = new System.Windows.Forms.Label();
			label12 = new System.Windows.Forms.Label();
			hexViewerRichTextBox = new System.Windows.Forms.RichTextBox();
			hexViewerRichTextBox2 = new System.Windows.Forms.RichTextBox();
			BtnShowClueHex = new System.Windows.Forms.Button();
			BtnParseHex = new System.Windows.Forms.Button();
			BtnParseHexAcross = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)DGVSolution1).BeginInit();
			((System.ComponentModel.ISupportInitialize)DGVUser1).BeginInit();
			((System.ComponentModel.ISupportInitialize)DGVSolution2).BeginInit();
			((System.ComponentModel.ISupportInitialize)DGVUser2).BeginInit();
			SuspendLayout();
			// 
			// btnLoad
			// 
			btnLoad.Location = new System.Drawing.Point(42, 591);
			btnLoad.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			btnLoad.Name = "btnLoad";
			btnLoad.Size = new System.Drawing.Size(130, 29);
			btnLoad.TabIndex = 0;
			btnLoad.Text = "Load";
			btnLoad.UseVisualStyleBackColor = true;
			btnLoad.Click += btnLoad_Click;
			// 
			// btnLoad2
			// 
			btnLoad2.Location = new System.Drawing.Point(761, 591);
			btnLoad2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			btnLoad2.Name = "btnLoad2";
			btnLoad2.Size = new System.Drawing.Size(130, 29);
			btnLoad2.TabIndex = 13;
			btnLoad2.Text = "Load";
			btnLoad2.Click += btnLoad2_Click;
			// 
			// txtJsonOutput
			// 
			txtJsonOutput.Location = new System.Drawing.Point(16, 25);
			txtJsonOutput.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			txtJsonOutput.Multiline = true;
			txtJsonOutput.Name = "txtJsonOutput";
			txtJsonOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			txtJsonOutput.Size = new System.Drawing.Size(206, 558);
			txtJsonOutput.TabIndex = 4;
			// 
			// rtbAcrossClues
			// 
			rtbAcrossClues.BorderStyle = System.Windows.Forms.BorderStyle.None;
			rtbAcrossClues.CausesValidation = false;
			rtbAcrossClues.HideSelection = false;
			rtbAcrossClues.Location = new System.Drawing.Point(231, 159);
			rtbAcrossClues.Margin = new System.Windows.Forms.Padding(0);
			rtbAcrossClues.Name = "rtbAcrossClues";
			rtbAcrossClues.Size = new System.Drawing.Size(234, 200);
			rtbAcrossClues.TabIndex = 5;
			rtbAcrossClues.Text = "";
			// 
			// rtbDownClues
			// 
			rtbDownClues.BorderStyle = System.Windows.Forms.BorderStyle.None;
			rtbDownClues.Location = new System.Drawing.Point(231, 382);
			rtbDownClues.Margin = new System.Windows.Forms.Padding(0);
			rtbDownClues.Name = "rtbDownClues";
			rtbDownClues.Size = new System.Drawing.Size(234, 200);
			rtbDownClues.TabIndex = 6;
			rtbDownClues.Text = "";
			// 
			// openFileDialog1
			// 
			openFileDialog1.FileName = "openFileDialog1";
			// 
			// btnSavePuz
			// 
			btnSavePuz.Location = new System.Drawing.Point(652, 658);
			btnSavePuz.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			btnSavePuz.Name = "btnSavePuz";
			btnSavePuz.Size = new System.Drawing.Size(94, 36);
			btnSavePuz.TabIndex = 8;
			btnSavePuz.Text = "SaveAs";
			btnSavePuz.UseVisualStyleBackColor = true;
			btnSavePuz.Click += btnSavePuz_Click;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			label1.Location = new System.Drawing.Point(281, 1);
			label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label1.Name = "label1";
			label1.Size = new System.Drawing.Size(150, 20);
			label1.TabIndex = 16;
			label1.Text = "Load puz or ipuz";
			// 
			// label2
			// 
			label2.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			label2.Location = new System.Drawing.Point(240, 141);
			label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label2.Name = "label2";
			label2.Size = new System.Drawing.Size(230, 20);
			label2.TabIndex = 17;
			label2.Text = "ACROSS";
			label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// label3
			// 
			label3.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			label3.Location = new System.Drawing.Point(240, 362);
			label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label3.Name = "label3";
			label3.Size = new System.Drawing.Size(234, 20);
			label3.TabIndex = 18;
			label3.Text = "DOWN";
			label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// txtJsonOutput2
			// 
			txtJsonOutput2.Location = new System.Drawing.Point(724, 25);
			txtJsonOutput2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			txtJsonOutput2.Multiline = true;
			txtJsonOutput2.Name = "txtJsonOutput2";
			txtJsonOutput2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			txtJsonOutput2.Size = new System.Drawing.Size(206, 558);
			txtJsonOutput2.TabIndex = 19;
			// 
			// BtnRawRTF
			// 
			BtnRawRTF.Location = new System.Drawing.Point(371, 591);
			BtnRawRTF.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			BtnRawRTF.Name = "BtnRawRTF";
			BtnRawRTF.Size = new System.Drawing.Size(154, 29);
			BtnRawRTF.TabIndex = 20;
			BtnRawRTF.Text = "Down Extracted Text";
			BtnRawRTF.Click += BtnRawRTF_Click;
			// 
			// DGVSolution1
			// 
			DGVSolution1.AllowUserToAddRows = false;
			DGVSolution1.AllowUserToDeleteRows = false;
			DGVSolution1.AllowUserToResizeColumns = false;
			DGVSolution1.AllowUserToResizeRows = false;
			DGVSolution1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			DGVSolution1.Location = new System.Drawing.Point(474, 389);
			DGVSolution1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			DGVSolution1.Name = "DGVSolution1";
			DGVSolution1.RowHeadersWidth = 51;
			DGVSolution1.ScrollBars = System.Windows.Forms.ScrollBars.None;
			DGVSolution1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
			DGVSolution1.Size = new System.Drawing.Size(230, 188);
			DGVSolution1.TabIndex = 22;
			// 
			// DGVUser1
			// 
			DGVUser1.AllowUserToAddRows = false;
			DGVUser1.AllowUserToDeleteRows = false;
			DGVUser1.AllowUserToResizeColumns = false;
			DGVUser1.AllowUserToResizeRows = false;
			DGVUser1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			DGVUser1.Location = new System.Drawing.Point(474, 164);
			DGVUser1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			DGVUser1.Name = "DGVUser1";
			DGVUser1.RowHeadersWidth = 51;
			DGVUser1.ScrollBars = System.Windows.Forms.ScrollBars.None;
			DGVUser1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
			DGVUser1.Size = new System.Drawing.Size(230, 188);
			DGVUser1.TabIndex = 23;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			label4.Location = new System.Drawing.Point(1001, 1);
			label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label4.Name = "label4";
			label4.Size = new System.Drawing.Size(150, 20);
			label4.TabIndex = 24;
			label4.Text = "Load puz or ipuz";
			// 
			// rtbAcrossClues2
			// 
			rtbAcrossClues2.BorderStyle = System.Windows.Forms.BorderStyle.None;
			rtbAcrossClues2.CausesValidation = false;
			rtbAcrossClues2.HideSelection = false;
			rtbAcrossClues2.Location = new System.Drawing.Point(939, 161);
			rtbAcrossClues2.Margin = new System.Windows.Forms.Padding(0);
			rtbAcrossClues2.Name = "rtbAcrossClues2";
			rtbAcrossClues2.Size = new System.Drawing.Size(234, 200);
			rtbAcrossClues2.TabIndex = 5;
			rtbAcrossClues2.Text = "";
			// 
			// rtbDownClues2
			// 
			rtbDownClues2.BorderStyle = System.Windows.Forms.BorderStyle.None;
			rtbDownClues2.Location = new System.Drawing.Point(939, 386);
			rtbDownClues2.Margin = new System.Windows.Forms.Padding(0);
			rtbDownClues2.Name = "rtbDownClues2";
			rtbDownClues2.Size = new System.Drawing.Size(234, 200);
			rtbDownClues2.TabIndex = 6;
			rtbDownClues2.Text = "";
			// 
			// label5
			// 
			label5.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			label5.Location = new System.Drawing.Point(939, 141);
			label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label5.Name = "label5";
			label5.Size = new System.Drawing.Size(230, 20);
			label5.TabIndex = 17;
			label5.Text = "ACROSS";
			label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// label6
			// 
			label6.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			label6.Location = new System.Drawing.Point(939, 362);
			label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label6.Name = "label6";
			label6.Size = new System.Drawing.Size(234, 20);
			label6.TabIndex = 18;
			label6.Text = "DOWN";
			label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// DGVSolution2
			// 
			DGVSolution2.AllowUserToAddRows = false;
			DGVSolution2.AllowUserToDeleteRows = false;
			DGVSolution2.AllowUserToResizeColumns = false;
			DGVSolution2.AllowUserToResizeRows = false;
			DGVSolution2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			DGVSolution2.Location = new System.Drawing.Point(1182, 389);
			DGVSolution2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			DGVSolution2.Name = "DGVSolution2";
			DGVSolution2.RowHeadersWidth = 51;
			DGVSolution2.ScrollBars = System.Windows.Forms.ScrollBars.None;
			DGVSolution2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
			DGVSolution2.Size = new System.Drawing.Size(230, 188);
			DGVSolution2.TabIndex = 22;
			// 
			// DGVUser2
			// 
			DGVUser2.AllowUserToAddRows = false;
			DGVUser2.AllowUserToDeleteRows = false;
			DGVUser2.AllowUserToResizeColumns = false;
			DGVUser2.AllowUserToResizeRows = false;
			DGVUser2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			DGVUser2.Location = new System.Drawing.Point(1182, 164);
			DGVUser2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			DGVUser2.Name = "DGVUser2";
			DGVUser2.RowHeadersWidth = 51;
			DGVUser2.ScrollBars = System.Windows.Forms.ScrollBars.None;
			DGVUser2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
			DGVUser2.Size = new System.Drawing.Size(230, 188);
			DGVUser2.TabIndex = 23;
			// 
			// BtnRawRTF2
			// 
			BtnRawRTF2.Location = new System.Drawing.Point(1029, 592);
			BtnRawRTF2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			BtnRawRTF2.Name = "BtnRawRTF2";
			BtnRawRTF2.Size = new System.Drawing.Size(94, 29);
			BtnRawRTF2.TabIndex = 20;
			BtnRawRTF2.Text = "Raw RTF";
			BtnRawRTF2.Click += BtnRawRTF2_Click;
			// 
			// LblUserGrid1
			// 
			LblUserGrid1.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			LblUserGrid1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			LblUserGrid1.Location = new System.Drawing.Point(478, 141);
			LblUserGrid1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			LblUserGrid1.Name = "LblUserGrid1";
			LblUserGrid1.Size = new System.Drawing.Size(234, 20);
			LblUserGrid1.TabIndex = 25;
			LblUserGrid1.Text = "PuzUserGrid";
			LblUserGrid1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// LblUserGrid2
			// 
			LblUserGrid2.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			LblUserGrid2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			LblUserGrid2.Location = new System.Drawing.Point(1182, 141);
			LblUserGrid2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			LblUserGrid2.Name = "LblUserGrid2";
			LblUserGrid2.Size = new System.Drawing.Size(234, 20);
			LblUserGrid2.TabIndex = 26;
			LblUserGrid2.Text = "User - Not Defined";
			LblUserGrid2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// LblSolGrid1
			// 
			LblSolGrid1.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			LblSolGrid1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			LblSolGrid1.Location = new System.Drawing.Point(478, 365);
			LblSolGrid1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			LblSolGrid1.Name = "LblSolGrid1";
			LblSolGrid1.Size = new System.Drawing.Size(234, 20);
			LblSolGrid1.TabIndex = 27;
			LblSolGrid1.Text = "PuzSolutionGrid";
			LblSolGrid1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// LblSolGrid2
			// 
			LblSolGrid2.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			LblSolGrid2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			LblSolGrid2.Location = new System.Drawing.Point(1182, 365);
			LblSolGrid2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			LblSolGrid2.Name = "LblSolGrid2";
			LblSolGrid2.Size = new System.Drawing.Size(234, 20);
			LblSolGrid2.TabIndex = 28;
			LblSolGrid2.Text = "Solution";
			LblSolGrid2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// label11
			// 
			label11.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
			label11.Location = new System.Drawing.Point(4, 2);
			label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label11.Name = "label11";
			label11.Size = new System.Drawing.Size(708, 628);
			label11.TabIndex = 29;
			// 
			// label7
			// 
			label7.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			label7.Location = new System.Drawing.Point(716, 4);
			label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label7.Name = "label7";
			label7.Size = new System.Drawing.Size(708, 628);
			label7.TabIndex = 30;
			// 
			// label12
			// 
			label12.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
			label12.AutoSize = true;
			label12.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			label12.ForeColor = System.Drawing.Color.Red;
			label12.Location = new System.Drawing.Point(649, 642);
			label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			label12.Name = "label12";
			label12.Size = new System.Drawing.Size(109, 20);
			label12.TabIndex = 31;
			label12.Text = "Active puzzle";
			label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// hexViewerRichTextBox
			// 
			hexViewerRichTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			hexViewerRichTextBox.Font = new System.Drawing.Font("Baskerville Old Face", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			hexViewerRichTextBox.Location = new System.Drawing.Point(231, 25);
			hexViewerRichTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			hexViewerRichTextBox.Name = "hexViewerRichTextBox";
			hexViewerRichTextBox.Size = new System.Drawing.Size(472, 112);
			hexViewerRichTextBox.TabIndex = 34;
			hexViewerRichTextBox.Text = "";
			// 
			// hexViewerRichTextBox2
			// 
			hexViewerRichTextBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			hexViewerRichTextBox2.Location = new System.Drawing.Point(940, 26);
			hexViewerRichTextBox2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			hexViewerRichTextBox2.Name = "hexViewerRichTextBox2";
			hexViewerRichTextBox2.Size = new System.Drawing.Size(472, 112);
			hexViewerRichTextBox2.TabIndex = 35;
			hexViewerRichTextBox2.Text = "";
			// 
			// BtnShowClueHex
			// 
			BtnShowClueHex.Location = new System.Drawing.Point(231, 591);
			BtnShowClueHex.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			BtnShowClueHex.Name = "BtnShowClueHex";
			BtnShowClueHex.Size = new System.Drawing.Size(132, 29);
			BtnShowClueHex.TabIndex = 36;
			BtnShowClueHex.Text = "Raw Clues Bytes";
			BtnShowClueHex.Click += BtnShowClueHex_Click;
			// 
			// BtnParseHex
			// 
			BtnParseHex.Location = new System.Drawing.Point(414, 634);
			BtnParseHex.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			BtnParseHex.Name = "BtnParseHex";
			BtnParseHex.Size = new System.Drawing.Size(190, 29);
			BtnParseHex.TabIndex = 37;
			BtnParseHex.Text = "Down Formatted Clue Bytes";
			BtnParseHex.Click += BtnParseHex_Click;
			// 
			// BtnParseHexAcross
			// 
			BtnParseHexAcross.Location = new System.Drawing.Point(198, 634);
			BtnParseHexAcross.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			BtnParseHexAcross.Name = "BtnParseHexAcross";
			BtnParseHexAcross.Size = new System.Drawing.Size(209, 29);
			BtnParseHexAcross.TabIndex = 38;
			BtnParseHexAcross.Text = "Across Formatted Clue Bytes";
			BtnParseHexAcross.Click += BtnParseHexAcross_Click;
			// 
			// CrosswordForm
			// 
			AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			ClientSize = new System.Drawing.Size(1423, 710);
			Controls.Add(BtnParseHexAcross);
			Controls.Add(BtnParseHex);
			Controls.Add(BtnShowClueHex);
			Controls.Add(hexViewerRichTextBox2);
			Controls.Add(hexViewerRichTextBox);
			Controls.Add(label12);
			Controls.Add(LblSolGrid2);
			Controls.Add(LblSolGrid1);
			Controls.Add(LblUserGrid2);
			Controls.Add(LblUserGrid1);
			Controls.Add(label4);
			Controls.Add(DGVUser2);
			Controls.Add(DGVSolution2);
			Controls.Add(DGVUser1);
			Controls.Add(DGVSolution1);
			Controls.Add(BtnRawRTF2);
			Controls.Add(BtnRawRTF);
			Controls.Add(txtJsonOutput2);
			Controls.Add(label6);
			Controls.Add(label3);
			Controls.Add(label5);
			Controls.Add(label2);
			Controls.Add(label1);
			Controls.Add(btnSavePuz);
			Controls.Add(rtbDownClues2);
			Controls.Add(rtbAcrossClues2);
			Controls.Add(rtbDownClues);
			Controls.Add(rtbAcrossClues);
			Controls.Add(txtJsonOutput);
			Controls.Add(btnLoad2);
			Controls.Add(btnLoad);
			Controls.Add(label11);
			Controls.Add(label7);
			FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			Name = "CrosswordForm";
			Text = "Puz & IPuz Import & Export";
			Load += CrosswordForm_Load;
			((System.ComponentModel.ISupportInitialize)DGVSolution1).EndInit();
			((System.ComponentModel.ISupportInitialize)DGVUser1).EndInit();
			((System.ComponentModel.ISupportInitialize)DGVSolution2).EndInit();
			((System.ComponentModel.ISupportInitialize)DGVUser2).EndInit();
			ResumeLayout(false);
			PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Button btnLoad;
		private System.Windows.Forms.Button btnLoad2;
		private System.Windows.Forms.TextBox txtJsonOutput;
		private System.Windows.Forms.OpenFileDialog openFileDialog1;
		private System.Windows.Forms.SaveFileDialog saveFileDialog1;
		private System.Windows.Forms.Button btnSavePuz;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.TextBox txtJsonOutput2;
		private System.Windows.Forms.Button BtnRawRTF;
		private System.Windows.Forms.DataGridView DGVSolution1;
		private System.Windows.Forms.DataGridView DGVUser1;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.DataGridView DGVSolution2;
		private System.Windows.Forms.DataGridView DGVUser2;
		private System.Windows.Forms.Button BtnRawRTF2;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Label label8;
		private System.Windows.Forms.Label label9;
		private System.Windows.Forms.Label label10;
		private System.Windows.Forms.Label LblUserGrid1;
		private System.Windows.Forms.Label LblUserGrid2;
		private System.Windows.Forms.Label LblSolGrid1;
		private System.Windows.Forms.Label LblSolGrid2;
		private System.Windows.Forms.Label label11;
		private System.Windows.Forms.Label label12;
		private System.Windows.Forms.RichTextBox hexViewerRichTextBox;
		private System.Windows.Forms.RichTextBox hexViewerRichTextBox2;
		public System.Windows.Forms.RichTextBox rtbAcrossClues;
		public System.Windows.Forms.RichTextBox rtbDownClues;
		public System.Windows.Forms.RichTextBox rtbAcrossClues2;
		public System.Windows.Forms.RichTextBox rtbDownClues2;
		private System.Windows.Forms.Button BtnShowClueHex;
		private System.Windows.Forms.Button BtnParseHex;
		private System.Windows.Forms.Button BtnParseHexAcross;
	}
}