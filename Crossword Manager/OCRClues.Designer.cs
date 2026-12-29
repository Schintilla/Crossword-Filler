namespace Crossword_Filler
{
	partial class OCRClues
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
			components = new System.ComponentModel.Container();
			TbRichTextDownClues = new System.Windows.Forms.RichTextBox();
			TbRichTextAcrossClues = new System.Windows.Forms.RichTextBox();
			BtnScreenAcross = new System.Windows.Forms.Button();
			BtnScreenDown = new System.Windows.Forms.Button();
			BtnPictureBox = new System.Windows.Forms.Button();
			BtnClose = new System.Windows.Forms.Button();
			BtnClear = new System.Windows.Forms.Button();
			BtnFinalFormat = new System.Windows.Forms.Button();
			toolTip1 = new System.Windows.Forms.ToolTip(components);
			CbBracket = new System.Windows.Forms.CheckBox();
			BtnReset = new System.Windows.Forms.Button();
			chkMedian = new System.Windows.Forms.CheckBox();
			chkKMeans = new System.Windows.Forms.CheckBox();
			chkDenoise = new System.Windows.Forms.CheckBox();
			trackScale = new System.Windows.Forms.TrackBar();
			trackBlockSize = new System.Windows.Forms.TrackBar();
			trackC = new System.Windows.Forms.TrackBar();
			trackSharpen = new System.Windows.Forms.TrackBar();
			BtnShowLF = new System.Windows.Forms.Button();
			BtnRemoveLF = new System.Windows.Forms.Button();
			BtnSetDefault = new System.Windows.Forms.Button();
			BtnLoadDefault = new System.Windows.Forms.Button();
			BtnWordLengths = new System.Windows.Forms.Button();
			PictureBoxDown = new System.Windows.Forms.PictureBox();
			PictureBoxAcross = new System.Windows.Forms.PictureBox();
			chkClahe = new System.Windows.Forms.CheckBox();
			chkAdaptive = new System.Windows.Forms.CheckBox();
			label5 = new System.Windows.Forms.Label();
			label6 = new System.Windows.Forms.Label();
			label1 = new System.Windows.Forms.Label();
			labelNoTess = new System.Windows.Forms.Label();
			LabMissingA = new System.Windows.Forms.Label();
			groupBox1 = new System.Windows.Forms.GroupBox();
			tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			tableLayoutPanel1RowDivider = new System.Windows.Forms.Panel();
			RadioWinOCR = new System.Windows.Forms.RadioButton();
			RadioPSMBlock = new System.Windows.Forms.RadioButton();
			RadioPSMColumn = new System.Windows.Forms.RadioButton();
			RadioPSMAuto = new System.Windows.Forms.RadioButton();
			groupBox2 = new System.Windows.Forms.GroupBox();
			lblScale = new System.Windows.Forms.Label();
			BtnInfo5 = new System.Windows.Forms.Button();
			BtnInfo4 = new System.Windows.Forms.Button();
			BtnIPUpdate = new System.Windows.Forms.Button();
			BtnUpdateIP = new System.Windows.Forms.Button();
			BtnPreProcessing = new System.Windows.Forms.Button();
			lblSharpen = new System.Windows.Forms.Label();
			lblBlockSize = new System.Windows.Forms.Label();
			lblC = new System.Windows.Forms.Label();
			flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
			BtnNumbers = new System.Windows.Forms.Button();
			BtnInfo2 = new System.Windows.Forms.Button();
			LblSpellChkA = new System.Windows.Forms.Label();
			LblMissingQtyA = new System.Windows.Forms.Label();
			LblMissingWdLenA = new System.Windows.Forms.Label();
			LblLFErrorA = new System.Windows.Forms.Label();
			BtnCheckAllErrors = new System.Windows.Forms.Button();
			tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
			BtnInfo1 = new System.Windows.Forms.Button();
			label13 = new System.Windows.Forms.Label();
			label10 = new System.Windows.Forms.Label();
			label14 = new System.Windows.Forms.Label();
			label3 = new System.Windows.Forms.Label();
			LblStart = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)trackScale).BeginInit();
			((System.ComponentModel.ISupportInitialize)trackBlockSize).BeginInit();
			((System.ComponentModel.ISupportInitialize)trackC).BeginInit();
			((System.ComponentModel.ISupportInitialize)trackSharpen).BeginInit();
			((System.ComponentModel.ISupportInitialize)PictureBoxDown).BeginInit();
			((System.ComponentModel.ISupportInitialize)PictureBoxAcross).BeginInit();
			groupBox1.SuspendLayout();
			tableLayoutPanel1.SuspendLayout();
			groupBox2.SuspendLayout();
			flowLayoutPanel1.SuspendLayout();
			tableLayoutPanel4.SuspendLayout();
			SuspendLayout();
			// 
			// TbRichTextDownClues
			// 
			TbRichTextDownClues.BorderStyle = System.Windows.Forms.BorderStyle.None;
			TbRichTextDownClues.Location = new System.Drawing.Point(388, 37);
			TbRichTextDownClues.Margin = new System.Windows.Forms.Padding(0);
			TbRichTextDownClues.Name = "TbRichTextDownClues";
			TbRichTextDownClues.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
			TbRichTextDownClues.Size = new System.Drawing.Size(183, 521);
			TbRichTextDownClues.TabIndex = 28;
			TbRichTextDownClues.Text = "";
			TbRichTextDownClues.Click += TbRichTextDownClues_Click;
			// 
			// TbRichTextAcrossClues
			// 
			TbRichTextAcrossClues.BorderStyle = System.Windows.Forms.BorderStyle.None;
			TbRichTextAcrossClues.Location = new System.Drawing.Point(9, 37);
			TbRichTextAcrossClues.Margin = new System.Windows.Forms.Padding(0);
			TbRichTextAcrossClues.Name = "TbRichTextAcrossClues";
			TbRichTextAcrossClues.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
			TbRichTextAcrossClues.Size = new System.Drawing.Size(183, 521);
			TbRichTextAcrossClues.TabIndex = 26;
			TbRichTextAcrossClues.Text = "";
			TbRichTextAcrossClues.Click += TbRichTextClues_Click;
			// 
			// BtnScreenAcross
			// 
			BtnScreenAcross.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
			BtnScreenAcross.Location = new System.Drawing.Point(32, 2);
			BtnScreenAcross.Name = "BtnScreenAcross";
			BtnScreenAcross.Size = new System.Drawing.Size(136, 33);
			BtnScreenAcross.TabIndex = 29;
			BtnScreenAcross.Text = "Across OCR";
			toolTip1.SetToolTip(BtnScreenAcross, "Select for scaning the Across List. Exclude any heading");
			BtnScreenAcross.UseVisualStyleBackColor = true;
			BtnScreenAcross.Click += BtnScreenAcross_Click;
			// 
			// BtnScreenDown
			// 
			BtnScreenDown.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
			BtnScreenDown.Location = new System.Drawing.Point(419, 2);
			BtnScreenDown.Name = "BtnScreenDown";
			BtnScreenDown.Size = new System.Drawing.Size(126, 33);
			BtnScreenDown.TabIndex = 30;
			BtnScreenDown.Text = "Down OCR";
			toolTip1.SetToolTip(BtnScreenDown, "Select Down List. Exclude any heading");
			BtnScreenDown.UseVisualStyleBackColor = true;
			BtnScreenDown.Click += BtnScreenDown_Click;
			// 
			// BtnPictureBox
			// 
			BtnPictureBox.BackgroundImage = Properties.Resources.add;
			BtnPictureBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			BtnPictureBox.Location = new System.Drawing.Point(794, 607);
			BtnPictureBox.Name = "BtnPictureBox";
			BtnPictureBox.Size = new System.Drawing.Size(85, 38);
			BtnPictureBox.TabIndex = 33;
			toolTip1.SetToolTip(BtnPictureBox, "Add the Clues to the Crossword");
			BtnPictureBox.UseVisualStyleBackColor = true;
			BtnPictureBox.Click += BtnPictureBox_Click;
			// 
			// BtnClose
			// 
			BtnClose.Location = new System.Drawing.Point(920, 604);
			BtnClose.Name = "BtnClose";
			BtnClose.Size = new System.Drawing.Size(75, 38);
			BtnClose.TabIndex = 34;
			BtnClose.Text = "Close";
			toolTip1.SetToolTip(BtnClose, "Back to ImageDisplay Form");
			BtnClose.UseVisualStyleBackColor = true;
			BtnClose.Click += BtnClose_Click;
			// 
			// BtnClear
			// 
			BtnClear.Location = new System.Drawing.Point(10, 597);
			BtnClear.Name = "BtnClear";
			BtnClear.Size = new System.Drawing.Size(75, 42);
			BtnClear.TabIndex = 37;
			BtnClear.Text = "Clear All";
			BtnClear.UseVisualStyleBackColor = true;
			BtnClear.Click += BtnClear_Click;
			// 
			// BtnFinalFormat
			// 
			BtnFinalFormat.Location = new System.Drawing.Point(508, 49);
			BtnFinalFormat.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
			BtnFinalFormat.Name = "BtnFinalFormat";
			BtnFinalFormat.Size = new System.Drawing.Size(103, 25);
			BtnFinalFormat.TabIndex = 40;
			BtnFinalFormat.Text = "Final Format";
			toolTip1.SetToolTip(BtnFinalFormat, "Select after comparing OCR with the original and correcting the text\r\nThsi will do the final parsing and ready to be added");
			BtnFinalFormat.UseVisualStyleBackColor = true;
			BtnFinalFormat.Click += BtnFinalFormat_Click;
			// 
			// CbBracket
			// 
			CbBracket.Anchor = System.Windows.Forms.AnchorStyles.Left;
			CbBracket.AutoSize = true;
			CbBracket.Font = new System.Drawing.Font("Segoe UI", 9F);
			CbBracket.Location = new System.Drawing.Point(137, 0);
			CbBracket.Margin = new System.Windows.Forms.Padding(0);
			CbBracket.Name = "CbBracket";
			CbBracket.Size = new System.Drawing.Size(84, 24);
			CbBracket.TabIndex = 67;
			CbBracket.Text = "Use \" ) \"";
			toolTip1.SetToolTip(CbBracket, "Instead of the /n added by the OCR this overrides it and uses the \r\nfinal bracket as the end of the clue line. May help");
			CbBracket.UseVisualStyleBackColor = true;
			// 
			// BtnReset
			// 
			BtnReset.Font = new System.Drawing.Font("Segoe UI", 9F);
			BtnReset.Location = new System.Drawing.Point(8, 318);
			BtnReset.Name = "BtnReset";
			BtnReset.Size = new System.Drawing.Size(68, 28);
			BtnReset.TabIndex = 71;
			BtnReset.Text = "Default";
			toolTip1.SetToolTip(BtnReset, "Displays scanned image data");
			BtnReset.UseVisualStyleBackColor = true;
			BtnReset.Click += BtnReset_Click;
			// 
			// chkMedian
			// 
			chkMedian.AutoSize = true;
			chkMedian.Font = new System.Drawing.Font("Segoe UI", 9F);
			chkMedian.Location = new System.Drawing.Point(0, 48);
			chkMedian.Margin = new System.Windows.Forms.Padding(0);
			chkMedian.Name = "chkMedian";
			chkMedian.Size = new System.Drawing.Size(207, 24);
			chkMedian.TabIndex = 68;
			chkMedian.Text = "Median Blur/Despeckle (3)";
			toolTip1.SetToolTip(chkMedian, "Smaller less bluring and for fine isolated noise");
			chkMedian.UseVisualStyleBackColor = true;
			// 
			// chkKMeans
			// 
			chkKMeans.AutoSize = true;
			chkKMeans.Font = new System.Drawing.Font("Segoe UI", 9F);
			chkKMeans.Location = new System.Drawing.Point(0, 24);
			chkKMeans.Margin = new System.Windows.Forms.Padding(0);
			chkKMeans.Name = "chkKMeans";
			chkKMeans.Size = new System.Drawing.Size(207, 24);
			chkKMeans.TabIndex = 82;
			chkKMeans.Text = "KMeans - Lower Colour (4)";
			toolTip1.SetToolTip(chkKMeans, "Lower reduces colors more. Reduced number of colours to k value");
			chkKMeans.UseVisualStyleBackColor = true;
			// 
			// chkDenoise
			// 
			chkDenoise.AutoSize = true;
			chkDenoise.Font = new System.Drawing.Font("Segoe UI", 9F);
			chkDenoise.Location = new System.Drawing.Point(0, 72);
			chkDenoise.Margin = new System.Windows.Forms.Padding(0);
			chkDenoise.Name = "chkDenoise";
			chkDenoise.Size = new System.Drawing.Size(107, 24);
			chkDenoise.TabIndex = 84;
			chkDenoise.Text = "Denoise (8)";
			toolTip1.SetToolTip(chkDenoise, "Higher smooths more but blurs text");
			chkDenoise.UseVisualStyleBackColor = true;
			// 
			// trackScale
			// 
			trackScale.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			trackScale.LargeChange = 20;
			trackScale.Location = new System.Drawing.Point(6, 144);
			trackScale.Margin = new System.Windows.Forms.Padding(0);
			trackScale.Maximum = 300;
			trackScale.Minimum = 100;
			trackScale.Name = "trackScale";
			trackScale.Size = new System.Drawing.Size(202, 56);
			trackScale.SmallChange = 20;
			trackScale.TabIndex = 72;
			toolTip1.SetToolTip(trackScale, "Block pixel size for calculating the threshld. \r\nSmaller means more sensitive");
			trackScale.Value = 100;
			// 
			// trackBlockSize
			// 
			trackBlockSize.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			trackBlockSize.Location = new System.Drawing.Point(6, 288);
			trackBlockSize.Name = "trackBlockSize";
			trackBlockSize.Size = new System.Drawing.Size(202, 56);
			trackBlockSize.TabIndex = 73;
			toolTip1.SetToolTip(trackBlockSize, "Block pixel size for calculating the threshld.\r\nSmaller means more sensitive");
			// 
			// trackC
			// 
			trackC.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			trackC.Location = new System.Drawing.Point(6, 246);
			trackC.Name = "trackC";
			trackC.Size = new System.Drawing.Size(202, 56);
			trackC.TabIndex = 74;
			toolTip1.SetToolTip(trackC, "Subtracts from the adaptive threshold for the final threshold value.\r\nA positive c is higher threshold and more pixels black. Neg more pixels white");
			// 
			// trackSharpen
			// 
			trackSharpen.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			trackSharpen.Location = new System.Drawing.Point(6, 186);
			trackSharpen.Name = "trackSharpen";
			trackSharpen.Size = new System.Drawing.Size(202, 56);
			trackSharpen.TabIndex = 75;
			toolTip1.SetToolTip(trackSharpen, "Higher creates halos");
			// 
			// BtnShowLF
			// 
			BtnShowLF.Location = new System.Drawing.Point(417, 0);
			BtnShowLF.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
			BtnShowLF.Name = "BtnShowLF";
			BtnShowLF.Size = new System.Drawing.Size(85, 24);
			BtnShowLF.TabIndex = 72;
			BtnShowLF.Text = "Show LF";
			toolTip1.SetToolTip(BtnShowLF, "Add the Clues to the Crossword");
			BtnShowLF.UseVisualStyleBackColor = true;
			BtnShowLF.Click += BtnShowLF_Click;
			// 
			// BtnRemoveLF
			// 
			BtnRemoveLF.Location = new System.Drawing.Point(417, 24);
			BtnRemoveLF.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
			BtnRemoveLF.Name = "BtnRemoveLF";
			BtnRemoveLF.Size = new System.Drawing.Size(85, 25);
			BtnRemoveLF.TabIndex = 73;
			BtnRemoveLF.Text = "Remove LF";
			toolTip1.SetToolTip(BtnRemoveLF, "Add the Clues to the Crossword");
			BtnRemoveLF.UseVisualStyleBackColor = true;
			BtnRemoveLF.Click += BtnRemoveLF_Click;
			// 
			// BtnSetDefault
			// 
			BtnSetDefault.Font = new System.Drawing.Font("Segoe UI", 9F);
			BtnSetDefault.Location = new System.Drawing.Point(80, 318);
			BtnSetDefault.Name = "BtnSetDefault";
			BtnSetDefault.Size = new System.Drawing.Size(52, 28);
			BtnSetDefault.TabIndex = 86;
			BtnSetDefault.Text = "Save";
			toolTip1.SetToolTip(BtnSetDefault, "Displays scanned image data");
			BtnSetDefault.UseVisualStyleBackColor = true;
			BtnSetDefault.Click += BtnSetDefault_Click;
			// 
			// BtnLoadDefault
			// 
			BtnLoadDefault.Font = new System.Drawing.Font("Segoe UI", 9F);
			BtnLoadDefault.Location = new System.Drawing.Point(136, 318);
			BtnLoadDefault.Name = "BtnLoadDefault";
			BtnLoadDefault.Size = new System.Drawing.Size(60, 28);
			BtnLoadDefault.TabIndex = 87;
			BtnLoadDefault.Text = "Load";
			toolTip1.SetToolTip(BtnLoadDefault, "Displays scanned image data");
			BtnLoadDefault.UseVisualStyleBackColor = true;
			BtnLoadDefault.Click += BtnLoadDefault_Click;
			// 
			// BtnWordLengths
			// 
			BtnWordLengths.Location = new System.Drawing.Point(508, 24);
			BtnWordLengths.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
			BtnWordLengths.Name = "BtnWordLengths";
			BtnWordLengths.Size = new System.Drawing.Size(103, 25);
			BtnWordLengths.TabIndex = 94;
			BtnWordLengths.Text = "Word Lengths";
			toolTip1.SetToolTip(BtnWordLengths, "Select after comparing OCR with the original and correcting the text\r\nThsi will do the final parsing and ready to be added");
			BtnWordLengths.UseVisualStyleBackColor = true;
			BtnWordLengths.Click += BtnWordLengths_Click;
			// 
			// PictureBoxDown
			// 
			PictureBoxDown.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			PictureBoxDown.Location = new System.Drawing.Point(580, 37);
			PictureBoxDown.Margin = new System.Windows.Forms.Padding(0);
			PictureBoxDown.Name = "PictureBoxDown";
			PictureBoxDown.Size = new System.Drawing.Size(183, 521);
			PictureBoxDown.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			PictureBoxDown.TabIndex = 42;
			PictureBoxDown.TabStop = false;
			// 
			// PictureBoxAcross
			// 
			PictureBoxAcross.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			PictureBoxAcross.Location = new System.Drawing.Point(198, 37);
			PictureBoxAcross.Margin = new System.Windows.Forms.Padding(0);
			PictureBoxAcross.Name = "PictureBoxAcross";
			PictureBoxAcross.Size = new System.Drawing.Size(183, 521);
			PictureBoxAcross.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			PictureBoxAcross.TabIndex = 43;
			PictureBoxAcross.TabStop = false;
			// 
			// chkClahe
			// 
			chkClahe.AutoSize = true;
			chkClahe.Font = new System.Drawing.Font("Segoe UI", 9F);
			chkClahe.Location = new System.Drawing.Point(0, 0);
			chkClahe.Margin = new System.Windows.Forms.Padding(0);
			chkClahe.Name = "chkClahe";
			chkClahe.Size = new System.Drawing.Size(212, 24);
			chkClahe.TabIndex = 81;
			chkClahe.Text = "CLAHE - Local Contrast Enh";
			chkClahe.UseVisualStyleBackColor = true;
			// 
			// chkAdaptive
			// 
			chkAdaptive.AutoSize = true;
			chkAdaptive.Font = new System.Drawing.Font("Segoe UI", 9F);
			chkAdaptive.Location = new System.Drawing.Point(9, 213);
			chkAdaptive.Name = "chkAdaptive";
			chkAdaptive.Size = new System.Drawing.Size(156, 24);
			chkAdaptive.TabIndex = 83;
			chkAdaptive.Text = "AdaptiveThreshold";
			chkAdaptive.UseVisualStyleBackColor = true;
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			label5.ForeColor = System.Drawing.Color.Brown;
			label5.Location = new System.Drawing.Point(602, 12);
			label5.Name = "label5";
			label5.Size = new System.Drawing.Size(171, 23);
			label5.TabIndex = 47;
			label5.Text = "Down Clues - Image";
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			label6.ForeColor = System.Drawing.SystemColors.HotTrack;
			label6.Location = new System.Drawing.Point(218, 11);
			label6.Name = "label6";
			label6.Size = new System.Drawing.Size(175, 23);
			label6.TabIndex = 48;
			label6.Text = "Across Clues - Image";
			// 
			// label1
			// 
			label1.BackColor = System.Drawing.Color.Transparent;
			label1.Location = new System.Drawing.Point(764, 563);
			label1.Margin = new System.Windows.Forms.Padding(0);
			label1.Name = "label1";
			label1.Size = new System.Drawing.Size(144, 44);
			label1.TabIndex = 50;
			label1.Text = "Do a final review before clicking Add";
			label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			label1.Click += label1_Click;
			// 
			// labelNoTess
			// 
			labelNoTess.Anchor = System.Windows.Forms.AnchorStyles.Left;
			labelNoTess.AutoSize = true;
			labelNoTess.Font = new System.Drawing.Font("Segoe UI", 9F);
			labelNoTess.Location = new System.Drawing.Point(137, 78);
			labelNoTess.Margin = new System.Windows.Forms.Padding(0);
			labelNoTess.Name = "labelNoTess";
			labelNoTess.Size = new System.Drawing.Size(70, 20);
			labelNoTess.TabIndex = 70;
			labelNoTess.Text = "(No Tess)";
			labelNoTess.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// LabMissingA
			// 
			LabMissingA.BackColor = System.Drawing.Color.White;
			LabMissingA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			tableLayoutPanel4.SetColumnSpan(LabMissingA, 8);
			LabMissingA.Dock = System.Windows.Forms.DockStyle.Fill;
			LabMissingA.Font = new System.Drawing.Font("Segoe UI", 9F);
			LabMissingA.ForeColor = System.Drawing.Color.Black;
			LabMissingA.Location = new System.Drawing.Point(12, 27);
			LabMissingA.Margin = new System.Windows.Forms.Padding(12, 3, 0, 0);
			LabMissingA.Name = "LabMissingA";
			LabMissingA.Size = new System.Drawing.Size(402, 22);
			LabMissingA.TabIndex = 57;
			LabMissingA.Text = "Missing: None";
			LabMissingA.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// groupBox1
			// 
			groupBox1.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			groupBox1.Controls.Add(tableLayoutPanel1);
			groupBox1.Font = new System.Drawing.Font("Segoe UI", 7.20000029F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			groupBox1.Location = new System.Drawing.Point(767, 10);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new System.Drawing.Size(235, 126);
			groupBox1.TabIndex = 62;
			groupBox1.TabStop = false;
			groupBox1.Text = "OCR Options";
			// 
			// tableLayoutPanel1
			// 
			tableLayoutPanel1.ColumnCount = 2;
			tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
			tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
			tableLayoutPanel1.Controls.Add(tableLayoutPanel1RowDivider, 0, 2);
			tableLayoutPanel1.Controls.Add(RadioWinOCR, 0, 3);
			tableLayoutPanel1.Controls.Add(RadioPSMBlock, 0, 0);
			tableLayoutPanel1.Controls.Add(RadioPSMColumn, 0, 1);
			tableLayoutPanel1.Controls.Add(RadioPSMAuto, 0, 2);
			tableLayoutPanel1.Controls.Add(CbBracket, 1, 0);
			tableLayoutPanel1.Controls.Add(labelNoTess, 1, 3);
			tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			tableLayoutPanel1.Location = new System.Drawing.Point(3, 19);
			tableLayoutPanel1.Name = "tableLayoutPanel1";
			tableLayoutPanel1.RowCount = 4;
			tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
			tableLayoutPanel1.Size = new System.Drawing.Size(229, 104);
			tableLayoutPanel1.TabIndex = 97;
			// 
			// tableLayoutPanel1RowDivider
			// 
			tableLayoutPanel1RowDivider.BackColor = System.Drawing.Color.Gray;
			tableLayoutPanel1.SetColumnSpan(tableLayoutPanel1RowDivider, 2);
			tableLayoutPanel1RowDivider.Dock = System.Windows.Forms.DockStyle.Bottom;
			tableLayoutPanel1RowDivider.Location = new System.Drawing.Point(0, 72);
			tableLayoutPanel1RowDivider.Margin = new System.Windows.Forms.Padding(0);
			tableLayoutPanel1RowDivider.Name = "tableLayoutPanel1RowDivider";
			tableLayoutPanel1RowDivider.Size = new System.Drawing.Size(229, 1);
			tableLayoutPanel1RowDivider.TabIndex = 71;
			// 
			// RadioWinOCR
			// 
			RadioWinOCR.Anchor = System.Windows.Forms.AnchorStyles.Left;
			RadioWinOCR.AutoSize = true;
			RadioWinOCR.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			RadioWinOCR.Location = new System.Drawing.Point(0, 76);
			RadioWinOCR.Margin = new System.Windows.Forms.Padding(0);
			RadioWinOCR.Name = "RadioWinOCR";
			RadioWinOCR.Size = new System.Drawing.Size(124, 24);
			RadioWinOCR.TabIndex = 68;
			RadioWinOCR.TabStop = true;
			RadioWinOCR.Text = "Windows OCR";
			RadioWinOCR.UseVisualStyleBackColor = true;
			RadioWinOCR.CheckedChanged += RadioWinOCR_CheckedChanged;
			RadioWinOCR.Click += RadioWinOCR_Click;
			// 
			// RadioPSMBlock
			// 
			RadioPSMBlock.Anchor = System.Windows.Forms.AnchorStyles.Left;
			RadioPSMBlock.AutoSize = true;
			RadioPSMBlock.Font = new System.Drawing.Font("Segoe UI", 9F);
			RadioPSMBlock.Location = new System.Drawing.Point(0, 0);
			RadioPSMBlock.Margin = new System.Windows.Forms.Padding(0);
			RadioPSMBlock.Name = "RadioPSMBlock";
			RadioPSMBlock.Size = new System.Drawing.Size(137, 24);
			RadioPSMBlock.TabIndex = 69;
			RadioPSMBlock.TabStop = true;
			RadioPSMBlock.Text = "Tess Single Block";
			RadioPSMBlock.UseVisualStyleBackColor = true;
			// 
			// RadioPSMColumn
			// 
			RadioPSMColumn.Anchor = System.Windows.Forms.AnchorStyles.Left;
			RadioPSMColumn.AutoSize = true;
			RadioPSMColumn.Font = new System.Drawing.Font("Segoe UI", 9F);
			RadioPSMColumn.Location = new System.Drawing.Point(0, 24);
			RadioPSMColumn.Margin = new System.Windows.Forms.Padding(0);
			RadioPSMColumn.Name = "RadioPSMColumn";
			RadioPSMColumn.Size = new System.Drawing.Size(128, 24);
			RadioPSMColumn.TabIndex = 52;
			RadioPSMColumn.TabStop = true;
			RadioPSMColumn.Text = "Tess Single Col";
			RadioPSMColumn.UseVisualStyleBackColor = true;
			RadioPSMColumn.Click += RadioPSMColumn_Click;
			// 
			// RadioPSMAuto
			// 
			RadioPSMAuto.Anchor = System.Windows.Forms.AnchorStyles.Left;
			RadioPSMAuto.AutoSize = true;
			RadioPSMAuto.Checked = true;
			RadioPSMAuto.Font = new System.Drawing.Font("Segoe UI", 9F);
			RadioPSMAuto.Location = new System.Drawing.Point(0, 48);
			RadioPSMAuto.Margin = new System.Windows.Forms.Padding(0);
			RadioPSMAuto.Name = "RadioPSMAuto";
			RadioPSMAuto.Size = new System.Drawing.Size(93, 24);
			RadioPSMAuto.TabIndex = 53;
			RadioPSMAuto.TabStop = true;
			RadioPSMAuto.Text = "Tess Auto";
			RadioPSMAuto.UseVisualStyleBackColor = true;
			RadioPSMAuto.Click += RadioPSMAuto_Click;
			// 
			// groupBox2
			// 
			groupBox2.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			groupBox2.Controls.Add(lblScale);
			groupBox2.Controls.Add(BtnInfo5);
			groupBox2.Controls.Add(BtnInfo4);
			groupBox2.Controls.Add(BtnLoadDefault);
			groupBox2.Controls.Add(BtnSetDefault);
			groupBox2.Controls.Add(BtnReset);
			groupBox2.Controls.Add(trackBlockSize);
			groupBox2.Controls.Add(BtnIPUpdate);
			groupBox2.Controls.Add(BtnUpdateIP);
			groupBox2.Controls.Add(BtnPreProcessing);
			groupBox2.Controls.Add(lblSharpen);
			groupBox2.Controls.Add(lblBlockSize);
			groupBox2.Controls.Add(chkAdaptive);
			groupBox2.Controls.Add(lblC);
			groupBox2.Controls.Add(trackSharpen);
			groupBox2.Controls.Add(trackC);
			groupBox2.Controls.Add(flowLayoutPanel1);
			groupBox2.Controls.Add(trackScale);
			groupBox2.Font = new System.Drawing.Font("Segoe UI", 7.20000029F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			groupBox2.Location = new System.Drawing.Point(766, 142);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new System.Drawing.Size(233, 416);
			groupBox2.TabIndex = 63;
			groupBox2.TabStop = false;
			groupBox2.Text = "Image Pre-processing";
			// 
			// lblScale
			// 
			lblScale.AutoSize = true;
			lblScale.BackColor = System.Drawing.Color.Transparent;
			lblScale.Font = new System.Drawing.Font("Segoe UI", 9F);
			lblScale.Location = new System.Drawing.Point(6, 122);
			lblScale.Name = "lblScale";
			lblScale.Size = new System.Drawing.Size(85, 20);
			lblScale.TabIndex = 80;
			lblScale.Text = "Scale: 1.00x";
			// 
			// BtnInfo5
			// 
			BtnInfo5.BackgroundImage = Properties.Resources.information_348__1_;
			BtnInfo5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			BtnInfo5.Font = new System.Drawing.Font("Script MT Bold", 14.4000006F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			BtnInfo5.Location = new System.Drawing.Point(153, 0);
			BtnInfo5.Margin = new System.Windows.Forms.Padding(0);
			BtnInfo5.Name = "BtnInfo5";
			BtnInfo5.Size = new System.Drawing.Size(24, 20);
			BtnInfo5.TabIndex = 98;
			BtnInfo5.Text = "i";
			BtnInfo5.UseVisualStyleBackColor = true;
			BtnInfo5.Click += BtnInfo5_Click;
			// 
			// BtnInfo4
			// 
			BtnInfo4.BackgroundImage = Properties.Resources.information_348__1_;
			BtnInfo4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			BtnInfo4.Font = new System.Drawing.Font("Script MT Bold", 14.4000006F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			BtnInfo4.Location = new System.Drawing.Point(19, 381);
			BtnInfo4.Margin = new System.Windows.Forms.Padding(0);
			BtnInfo4.Name = "BtnInfo4";
			BtnInfo4.Size = new System.Drawing.Size(24, 20);
			BtnInfo4.TabIndex = 97;
			BtnInfo4.Text = "i";
			BtnInfo4.UseVisualStyleBackColor = true;
			BtnInfo4.Click += BtnInfo4_Click;
			// 
			// BtnIPUpdate
			// 
			BtnIPUpdate.Font = new System.Drawing.Font("Segoe UI", 9F);
			BtnIPUpdate.Location = new System.Drawing.Point(105, 350);
			BtnIPUpdate.Name = "BtnIPUpdate";
			BtnIPUpdate.Size = new System.Drawing.Size(74, 28);
			BtnIPUpdate.TabIndex = 88;
			BtnIPUpdate.Text = "Update";
			BtnIPUpdate.UseVisualStyleBackColor = true;
			BtnIPUpdate.Click += BtnIPUpdate_Click;
			// 
			// BtnUpdateIP
			// 
			BtnUpdateIP.Font = new System.Drawing.Font("Segoe UI", 9F);
			BtnUpdateIP.Location = new System.Drawing.Point(16, 350);
			BtnUpdateIP.Name = "BtnUpdateIP";
			BtnUpdateIP.Size = new System.Drawing.Size(83, 28);
			BtnUpdateIP.TabIndex = 85;
			BtnUpdateIP.Text = "New Profile";
			BtnUpdateIP.UseVisualStyleBackColor = true;
			BtnUpdateIP.Click += BtnUpdateIP_Click;
			// 
			// BtnPreProcessing
			// 
			BtnPreProcessing.Font = new System.Drawing.Font("Segoe UI", 9F);
			BtnPreProcessing.Location = new System.Drawing.Point(66, 378);
			BtnPreProcessing.Name = "BtnPreProcessing";
			BtnPreProcessing.Size = new System.Drawing.Size(96, 28);
			BtnPreProcessing.TabIndex = 70;
			BtnPreProcessing.Text = "Original";
			BtnPreProcessing.UseVisualStyleBackColor = true;
			BtnPreProcessing.Click += BtnPreProcessing_Click;
			// 
			// lblSharpen
			// 
			lblSharpen.AutoSize = true;
			lblSharpen.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			lblSharpen.Font = new System.Drawing.Font("Segoe UI", 9F);
			lblSharpen.Location = new System.Drawing.Point(6, 172);
			lblSharpen.Name = "lblSharpen";
			lblSharpen.Size = new System.Drawing.Size(97, 20);
			lblSharpen.TabIndex = 79;
			lblSharpen.Text = "Sharpen: 0.80";
			// 
			// lblBlockSize
			// 
			lblBlockSize.AutoSize = true;
			lblBlockSize.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			lblBlockSize.Font = new System.Drawing.Font("Segoe UI", 9F);
			lblBlockSize.Location = new System.Drawing.Point(6, 271);
			lblBlockSize.Name = "lblBlockSize";
			lblBlockSize.Size = new System.Drawing.Size(95, 20);
			lblBlockSize.TabIndex = 78;
			lblBlockSize.Text = "BlockSize: 15";
			// 
			// lblC
			// 
			lblC.AutoSize = true;
			lblC.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			lblC.Font = new System.Drawing.Font("Segoe UI", 9F);
			lblC.Location = new System.Drawing.Point(6, 233);
			lblC.Name = "lblC";
			lblC.Size = new System.Drawing.Size(97, 20);
			lblC.TabIndex = 77;
			lblC.Text = "Adaptive C: 9";
			// 
			// flowLayoutPanel1
			// 
			flowLayoutPanel1.AutoSize = true;
			flowLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			flowLayoutPanel1.Controls.Add(chkClahe);
			flowLayoutPanel1.Controls.Add(chkKMeans);
			flowLayoutPanel1.Controls.Add(chkMedian);
			flowLayoutPanel1.Controls.Add(chkDenoise);
			flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
			flowLayoutPanel1.Location = new System.Drawing.Point(7, 19);
			flowLayoutPanel1.Name = "flowLayoutPanel1";
			flowLayoutPanel1.Size = new System.Drawing.Size(212, 96);
			flowLayoutPanel1.TabIndex = 97;
			flowLayoutPanel1.WrapContents = false;
			// 
			// BtnNumbers
			// 
			BtnNumbers.Location = new System.Drawing.Point(417, 49);
			BtnNumbers.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
			BtnNumbers.Name = "BtnNumbers";
			BtnNumbers.Size = new System.Drawing.Size(85, 25);
			BtnNumbers.TabIndex = 68;
			BtnNumbers.Text = "Show Nos";
			BtnNumbers.UseVisualStyleBackColor = true;
			BtnNumbers.Click += BtnNumbers_Click;
			// 
			// BtnInfo2
			// 
			BtnInfo2.BackgroundImage = Properties.Resources.information_348__1_;
			BtnInfo2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			BtnInfo2.Font = new System.Drawing.Font("Script MT Bold", 14.4000006F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			BtnInfo2.Location = new System.Drawing.Point(186, 52);
			BtnInfo2.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
			BtnInfo2.Name = "BtnInfo2";
			BtnInfo2.Size = new System.Drawing.Size(24, 20);
			BtnInfo2.TabIndex = 100;
			BtnInfo2.Text = "i";
			BtnInfo2.UseVisualStyleBackColor = true;
			BtnInfo2.Click += BtnInfo2_Click;
			// 
			// LblSpellChkA
			// 
			LblSpellChkA.BackColor = System.Drawing.Color.White;
			LblSpellChkA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			LblSpellChkA.Dock = System.Windows.Forms.DockStyle.Left;
			LblSpellChkA.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			LblSpellChkA.Location = new System.Drawing.Point(87, 0);
			LblSpellChkA.Margin = new System.Windows.Forms.Padding(0);
			LblSpellChkA.Name = "LblSpellChkA";
			LblSpellChkA.Size = new System.Drawing.Size(30, 24);
			LblSpellChkA.TabIndex = 75;
			LblSpellChkA.Text = "0";
			LblSpellChkA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// LblMissingQtyA
			// 
			LblMissingQtyA.BackColor = System.Drawing.Color.White;
			LblMissingQtyA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			LblMissingQtyA.Dock = System.Windows.Forms.DockStyle.Left;
			LblMissingQtyA.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
			LblMissingQtyA.Location = new System.Drawing.Point(186, 0);
			LblMissingQtyA.Margin = new System.Windows.Forms.Padding(0);
			LblMissingQtyA.Name = "LblMissingQtyA";
			LblMissingQtyA.Size = new System.Drawing.Size(30, 24);
			LblMissingQtyA.TabIndex = 76;
			LblMissingQtyA.Text = "0";
			LblMissingQtyA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// LblMissingWdLenA
			// 
			LblMissingWdLenA.BackColor = System.Drawing.Color.White;
			LblMissingWdLenA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			LblMissingWdLenA.Dock = System.Windows.Forms.DockStyle.Left;
			LblMissingWdLenA.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
			LblMissingWdLenA.Location = new System.Drawing.Point(285, 0);
			LblMissingWdLenA.Margin = new System.Windows.Forms.Padding(0);
			LblMissingWdLenA.Name = "LblMissingWdLenA";
			LblMissingWdLenA.Size = new System.Drawing.Size(30, 24);
			LblMissingWdLenA.TabIndex = 77;
			LblMissingWdLenA.Text = "0";
			LblMissingWdLenA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// LblLFErrorA
			// 
			LblLFErrorA.BackColor = System.Drawing.Color.White;
			LblLFErrorA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			LblLFErrorA.Dock = System.Windows.Forms.DockStyle.Left;
			LblLFErrorA.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
			LblLFErrorA.Location = new System.Drawing.Point(384, 0);
			LblLFErrorA.Margin = new System.Windows.Forms.Padding(0);
			LblLFErrorA.Name = "LblLFErrorA";
			LblLFErrorA.Size = new System.Drawing.Size(30, 24);
			LblLFErrorA.TabIndex = 78;
			LblLFErrorA.Text = "0";
			LblLFErrorA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// BtnCheckAllErrors
			// 
			BtnCheckAllErrors.Location = new System.Drawing.Point(219, 52);
			BtnCheckAllErrors.Name = "BtnCheckAllErrors";
			BtnCheckAllErrors.Size = new System.Drawing.Size(63, 24);
			BtnCheckAllErrors.TabIndex = 96;
			BtnCheckAllErrors.Text = "Check";
			BtnCheckAllErrors.UseVisualStyleBackColor = true;
			BtnCheckAllErrors.Click += BtnCheckAllErrors_Click;
			// 
			// tableLayoutPanel4
			// 
			tableLayoutPanel4.ColumnCount = 10;
			tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.4719086F));
			tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17.9775276F));
			tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17.9775276F));
			tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17.9775276F));
			tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23.5955067F));
			tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			tableLayoutPanel4.Controls.Add(LblLFErrorA, 7, 0);
			tableLayoutPanel4.Controls.Add(LblMissingQtyA, 3, 0);
			tableLayoutPanel4.Controls.Add(LblMissingWdLenA, 5, 0);
			tableLayoutPanel4.Controls.Add(LblSpellChkA, 1, 0);
			tableLayoutPanel4.Controls.Add(BtnFinalFormat, 9, 2);
			tableLayoutPanel4.Controls.Add(BtnNumbers, 8, 2);
			tableLayoutPanel4.Controls.Add(BtnCheckAllErrors, 4, 2);
			tableLayoutPanel4.Controls.Add(BtnRemoveLF, 8, 1);
			tableLayoutPanel4.Controls.Add(BtnShowLF, 8, 0);
			tableLayoutPanel4.Controls.Add(BtnInfo1, 9, 0);
			tableLayoutPanel4.Controls.Add(BtnInfo2, 3, 2);
			tableLayoutPanel4.Controls.Add(BtnWordLengths, 9, 1);
			tableLayoutPanel4.Controls.Add(label13, 6, 0);
			tableLayoutPanel4.Controls.Add(label10, 2, 0);
			tableLayoutPanel4.Controls.Add(label14, 4, 0);
			tableLayoutPanel4.Controls.Add(label3, 0, 0);
			tableLayoutPanel4.Controls.Add(LabMissingA, 0, 1);
			tableLayoutPanel4.Location = new System.Drawing.Point(145, 566);
			tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
			tableLayoutPanel4.Name = "tableLayoutPanel4";
			tableLayoutPanel4.RowCount = 3;
			tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 31.2499981F));
			tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 31.2500019F));
			tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 37.5000038F));
			tableLayoutPanel4.Size = new System.Drawing.Size(618, 80);
			tableLayoutPanel4.TabIndex = 99;
			// 
			// BtnInfo1
			// 
			BtnInfo1.Anchor = System.Windows.Forms.AnchorStyles.None;
			BtnInfo1.BackgroundImage = Properties.Resources.information_348__1_;
			BtnInfo1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			BtnInfo1.Font = new System.Drawing.Font("Script MT Bold", 14.4000006F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			BtnInfo1.Location = new System.Drawing.Point(549, 2);
			BtnInfo1.Margin = new System.Windows.Forms.Padding(0);
			BtnInfo1.Name = "BtnInfo1";
			BtnInfo1.Size = new System.Drawing.Size(24, 20);
			BtnInfo1.TabIndex = 71;
			BtnInfo1.Text = "i";
			BtnInfo1.UseVisualStyleBackColor = true;
			BtnInfo1.Click += BtnInfo1_Click;
			// 
			// label13
			// 
			label13.AutoSize = true;
			label13.BackColor = System.Drawing.Color.FromArgb(0, 192, 192);
			label13.Dock = System.Windows.Forms.DockStyle.Right;
			label13.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
			label13.ForeColor = System.Drawing.Color.Yellow;
			label13.Location = new System.Drawing.Point(339, 0);
			label13.Margin = new System.Windows.Forms.Padding(0);
			label13.Name = "label13";
			label13.Size = new System.Drawing.Size(45, 24);
			label13.TabIndex = 82;
			label13.Text = "Extra LFs:";
			label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// label10
			// 
			label10.AutoSize = true;
			label10.BackColor = System.Drawing.Color.FromArgb(0, 192, 192);
			label10.Dock = System.Windows.Forms.DockStyle.Right;
			label10.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
			label10.ForeColor = System.Drawing.Color.Yellow;
			label10.Location = new System.Drawing.Point(145, 0);
			label10.Margin = new System.Windows.Forms.Padding(0);
			label10.Name = "label10";
			label10.Size = new System.Drawing.Size(41, 24);
			label10.TabIndex = 80;
			label10.Text = "Clue Nos:";
			label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// label14
			// 
			label14.AutoSize = true;
			label14.BackColor = System.Drawing.Color.FromArgb(0, 192, 192);
			label14.Dock = System.Windows.Forms.DockStyle.Right;
			label14.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
			label14.ForeColor = System.Drawing.Color.Yellow;
			label14.Location = new System.Drawing.Point(216, 0);
			label14.Margin = new System.Windows.Forms.Padding(0);
			label14.Name = "label14";
			label14.Size = new System.Drawing.Size(69, 24);
			label14.TabIndex = 81;
			label14.Text = "Brackets:";
			label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.BackColor = System.Drawing.Color.FromArgb(0, 192, 192);
			label3.Dock = System.Windows.Forms.DockStyle.Right;
			label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
			label3.ForeColor = System.Drawing.Color.Yellow;
			label3.Location = new System.Drawing.Point(32, 0);
			label3.Margin = new System.Windows.Forms.Padding(0);
			label3.Name = "label3";
			label3.Size = new System.Drawing.Size(55, 24);
			label3.TabIndex = 79;
			label3.Text = "Word Errors:";
			label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// LblStart
			// 
			LblStart.AutoSize = true;
			LblStart.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			LblStart.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
			LblStart.ForeColor = System.Drawing.SystemColors.AppWorkspace;
			LblStart.Location = new System.Drawing.Point(157, 153);
			LblStart.Name = "LblStart";
			LblStart.Size = new System.Drawing.Size(541, 46);
			LblStart.TabIndex = 100;
			LblStart.Text = "Click Across OCR and Down OCR";
			// 
			// OCRClues
			// 
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			ClientSize = new System.Drawing.Size(1007, 657);
			Controls.Add(LblStart);
			Controls.Add(tableLayoutPanel4);
			Controls.Add(groupBox2);
			Controls.Add(groupBox1);
			Controls.Add(label6);
			Controls.Add(label5);
			Controls.Add(BtnClear);
			Controls.Add(BtnClose);
			Controls.Add(BtnPictureBox);
			Controls.Add(BtnScreenDown);
			Controls.Add(BtnScreenAcross);
			Controls.Add(TbRichTextDownClues);
			Controls.Add(TbRichTextAcrossClues);
			Controls.Add(PictureBoxDown);
			Controls.Add(PictureBoxAcross);
			Controls.Add(label1);
			FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			MaximizeBox = false;
			Name = "OCRClues";
			ShowInTaskbar = false;
			SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			Text = "OCR Clues List";
			Load += OCRClues_Load;
			((System.ComponentModel.ISupportInitialize)trackScale).EndInit();
			((System.ComponentModel.ISupportInitialize)trackBlockSize).EndInit();
			((System.ComponentModel.ISupportInitialize)trackC).EndInit();
			((System.ComponentModel.ISupportInitialize)trackSharpen).EndInit();
			((System.ComponentModel.ISupportInitialize)PictureBoxDown).EndInit();
			((System.ComponentModel.ISupportInitialize)PictureBoxAcross).EndInit();
			groupBox1.ResumeLayout(false);
			tableLayoutPanel1.ResumeLayout(false);
			tableLayoutPanel1.PerformLayout();
			groupBox2.ResumeLayout(false);
			groupBox2.PerformLayout();
			flowLayoutPanel1.ResumeLayout(false);
			flowLayoutPanel1.PerformLayout();
			tableLayoutPanel4.ResumeLayout(false);
			tableLayoutPanel4.PerformLayout();
			ResumeLayout(false);
			PerformLayout();

		}

		#endregion

		private System.Windows.Forms.RichTextBox TbRichTextDownClues;
		private System.Windows.Forms.RichTextBox TbRichTextAcrossClues;
		private System.Windows.Forms.Button BtnScreenAcross;
		private System.Windows.Forms.Button BtnScreenDown;
		private System.Windows.Forms.Button BtnPictureBox;
		private System.Windows.Forms.Button BtnClose;
		private System.Windows.Forms.Button BtnClear;
		private System.Windows.Forms.Button BtnFinalFormat;
		private System.Windows.Forms.ToolTip toolTip1;
		private System.Windows.Forms.PictureBox PictureBoxDown;
		private System.Windows.Forms.PictureBox PictureBoxAcross;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label labelNoTess;
		private System.Windows.Forms.Label LabMissingA;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.GroupBox groupBox2;
		private System.Windows.Forms.CheckBox CbBracket;
		private System.Windows.Forms.Button BtnPreProcessing;
		private System.Windows.Forms.Button BtnImageProcessing;
		private System.Windows.Forms.Button BtnReset;
		private System.Windows.Forms.TrackBar trackScale;
		private System.Windows.Forms.TrackBar trackBlockSize;
		private System.Windows.Forms.TrackBar trackC;
		private System.Windows.Forms.TrackBar trackSharpen;
		private System.Windows.Forms.Label lblC;
		private System.Windows.Forms.Label lblBlockSize;
		private System.Windows.Forms.Label lblSharpen;
		private System.Windows.Forms.Label lblScale;
		private System.Windows.Forms.CheckBox chkDenoise;
		private System.Windows.Forms.CheckBox chkMedian;
		private System.Windows.Forms.CheckBox chkAdaptive;
		private System.Windows.Forms.CheckBox chkClahe;
		private System.Windows.Forms.CheckBox chkKMeans;
		private System.Windows.Forms.Button BtnUpdateIP;
		private System.Windows.Forms.Button BtnNumbers;
		public System.Windows.Forms.Button BtnInfo2;
		public System.Windows.Forms.Button BtnInfo1;
		private System.Windows.Forms.Button BtnShowLF;
		private System.Windows.Forms.Button BtnRemoveLF;
		private System.Windows.Forms.Label LblSpellChkA;
		private System.Windows.Forms.Label LblMissingQtyA;
		private System.Windows.Forms.Label LblMissingWdLenA;
		private System.Windows.Forms.Label LblLFErrorA;
		private System.Windows.Forms.Button BtnLoadDefault;
		private System.Windows.Forms.Button BtnSetDefault;
		private System.Windows.Forms.Button BtnIPUpdate;
		private System.Windows.Forms.Button BtnWordLengths;
		private System.Windows.Forms.Button BtnCheckAllErrors;
		public System.Windows.Forms.Button BtnInfo4;
		public System.Windows.Forms.Button BtnInfo5;
		private System.Windows.Forms.RadioButton RadioWinOCR;
		private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
		private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
		private System.Windows.Forms.Panel tableLayoutPanel1RowDivider;
		private System.Windows.Forms.RadioButton RadioPSMAuto;
		private System.Windows.Forms.RadioButton RadioPSMBlock;
		private System.Windows.Forms.RadioButton RadioPSMColumn;
		private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label10;
		private System.Windows.Forms.Label label13;
		private System.Windows.Forms.Label label14;
		private System.Windows.Forms.Button button4;
		private System.Windows.Forms.Label LblStart;
	}
}