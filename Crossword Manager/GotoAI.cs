using System;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace Crossword_Filler
{
	public partial class GotoAI : Form
	{
		private RadioButton RadioPerplexity;
		private RadioButton RadioChatGPT;
		private RadioButton RadioGemini;
		private System.Windows.Forms.Button BtnKnown;
		private System.Windows.Forms.Button BtnGoto;
		private System.Windows.Forms.Button tnCancel;
		private Label label1;
		private Label label2;
		private Label label3;
		private System.Windows.Forms.ToolTip toolTip1;
		private System.ComponentModel.IContainer components;
		private RadioButton RadioCustom;
		private System.Windows.Forms.TextBox TbCustomAI;
		public RichTextBox RtbPrompt;
		private TableLayoutPanel tableLayoutPanel1;
		private RadioButton RadioPoe;

		public GotoAI()
		{
			InitializeComponent();
			this.AutoScaleMode = AutoScaleMode.Dpi;
		}

		private void GotoAI_Load(object sender, EventArgs e)
		{
			SetFocusEnd(RtbPrompt);
		}
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			RadioPerplexity = new RadioButton();
			RadioChatGPT = new RadioButton();
			RadioGemini = new RadioButton();
			RadioPoe = new RadioButton();
			BtnKnown = new Button();
			BtnGoto = new Button();
			tnCancel = new Button();
			label1 = new Label();
			label2 = new Label();
			label3 = new Label();
			toolTip1 = new ToolTip(components);
			TbCustomAI = new TextBox();
			RtbPrompt = new RichTextBox();
			RadioCustom = new RadioButton();
			tableLayoutPanel1 = new TableLayoutPanel();
			tableLayoutPanel1.SuspendLayout();
			SuspendLayout();
			// 
			// RadioPerplexity
			// 
			RadioPerplexity.AutoSize = true;
			RadioPerplexity.Checked = true;
			RadioPerplexity.Dock = DockStyle.Fill;
			RadioPerplexity.Location = new System.Drawing.Point(60, 0);
			RadioPerplexity.Margin = new Padding(0);
			RadioPerplexity.Name = "RadioPerplexity";
			RadioPerplexity.Size = new System.Drawing.Size(96, 20);
			RadioPerplexity.TabIndex = 0;
			RadioPerplexity.TabStop = true;
			RadioPerplexity.Text = "Perplexity";
			RadioPerplexity.UseVisualStyleBackColor = true;
			RadioPerplexity.CheckedChanged += RadioPerplexity_CheckedChanged;
			// 
			// RadioChatGPT
			// 
			RadioChatGPT.AutoSize = true;
			RadioChatGPT.Dock = DockStyle.Fill;
			RadioChatGPT.Location = new System.Drawing.Point(60, 20);
			RadioChatGPT.Margin = new Padding(0);
			RadioChatGPT.Name = "RadioChatGPT";
			RadioChatGPT.Size = new System.Drawing.Size(96, 21);
			RadioChatGPT.TabIndex = 1;
			RadioChatGPT.TabStop = true;
			RadioChatGPT.Text = "Chapt GPT";
			RadioChatGPT.UseVisualStyleBackColor = true;
			RadioChatGPT.CheckedChanged += RadioChatGPT_CheckedChanged;
			// 
			// RadioGemini
			// 
			RadioGemini.AutoSize = true;
			RadioGemini.Dock = DockStyle.Fill;
			RadioGemini.Location = new System.Drawing.Point(60, 41);
			RadioGemini.Margin = new Padding(0);
			RadioGemini.Name = "RadioGemini";
			RadioGemini.Size = new System.Drawing.Size(96, 19);
			RadioGemini.TabIndex = 2;
			RadioGemini.TabStop = true;
			RadioGemini.Text = "Gemini";
			RadioGemini.UseVisualStyleBackColor = true;
			RadioGemini.CheckedChanged += RadioGemini_CheckedChanged;
			// 
			// RadioPoe
			// 
			RadioPoe.AutoSize = true;
			RadioPoe.Dock = DockStyle.Fill;
			RadioPoe.Location = new System.Drawing.Point(60, 60);
			RadioPoe.Margin = new Padding(0);
			RadioPoe.Name = "RadioPoe";
			RadioPoe.Size = new System.Drawing.Size(96, 20);
			RadioPoe.TabIndex = 3;
			RadioPoe.TabStop = true;
			RadioPoe.Text = "Poe";
			RadioPoe.UseVisualStyleBackColor = true;
			RadioPoe.CheckedChanged += RadioPoe_CheckedChanged;
			// 
			// BtnKnown
			// 
			BtnKnown.Location = new System.Drawing.Point(38, 221);
			BtnKnown.Name = "BtnKnown";
			BtnKnown.Size = new System.Drawing.Size(79, 24);
			BtnKnown.TabIndex = 4;
			BtnKnown.Text = "Add Known";
			toolTip1.SetToolTip(BtnKnown, "Will add the solution to date. Edit as necessary");
			BtnKnown.UseVisualStyleBackColor = true;
			BtnKnown.Click += BtnKnown_Click;
			// 
			// BtnGoto
			// 
			BtnGoto.Location = new System.Drawing.Point(146, 221);
			BtnGoto.Name = "BtnGoto";
			BtnGoto.Size = new System.Drawing.Size(63, 24);
			BtnGoto.TabIndex = 5;
			BtnGoto.Text = "Goto AI";
			toolTip1.SetToolTip(BtnGoto, "Will go to the AI website. May need to register. \r\nOnce the Prompt shows CTRL-V to paste the text");
			BtnGoto.UseVisualStyleBackColor = true;
			BtnGoto.Click += BtnGoto_Click;
			// 
			// tnCancel
			// 
			tnCancel.Location = new System.Drawing.Point(235, 221);
			tnCancel.Name = "tnCancel";
			tnCancel.Size = new System.Drawing.Size(63, 24);
			tnCancel.TabIndex = 6;
			tnCancel.Text = "Cancel";
			tnCancel.UseVisualStyleBackColor = true;
			tnCancel.Click += tnCancel_Click;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
			label1.Location = new System.Drawing.Point(71, 201);
			label1.Name = "label1";
			label1.Size = new System.Drawing.Size(204, 15);
			label1.TabIndex = 8;
			label1.Text = "At the AI Prompt press Ctrl-V to paste";
			// 
			// label2
			// 
			label2.Location = new System.Drawing.Point(3, 115);
			label2.Name = "label2";
			label2.Size = new System.Drawing.Size(55, 65);
			label2.TabIndex = 9;
			label2.Text = "Enter/ Edit Clue Prompt:";
			// 
			// label3
			// 
			label3.AutoEllipsis = true;
			label3.Dock = DockStyle.Left;
			label3.Location = new System.Drawing.Point(3, 0);
			label3.Name = "label3";
			tableLayoutPanel1.SetRowSpan(label3, 2);
			label3.Size = new System.Drawing.Size(54, 41);
			label3.TabIndex = 10;
			label3.Text = "Select LLM AI:";
			// 
			// TbCustomAI
			// 
			TbCustomAI.Dock = DockStyle.Fill;
			TbCustomAI.Location = new System.Drawing.Point(156, 80);
			TbCustomAI.Margin = new Padding(0);
			TbCustomAI.Name = "TbCustomAI";
			TbCustomAI.Size = new System.Drawing.Size(122, 23);
			TbCustomAI.TabIndex = 12;
			toolTip1.SetToolTip(TbCustomAI, "Enter URL fr custom AI");
			TbCustomAI.Click += TbCustomAI_Click;
			// 
			// RtbPrompt
			// 
			RtbPrompt.BackColor = System.Drawing.Color.FromArgb(192, 255, 255);
			RtbPrompt.BorderStyle = BorderStyle.FixedSingle;
			RtbPrompt.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			RtbPrompt.ForeColor = System.Drawing.Color.Black;
			RtbPrompt.Location = new System.Drawing.Point(64, 111);
			RtbPrompt.Name = "RtbPrompt";
			RtbPrompt.Size = new System.Drawing.Size(244, 87);
			RtbPrompt.TabIndex = 13;
			RtbPrompt.Text = "Solve crossword clue which may be cryptic: ";
			toolTip1.SetToolTip(RtbPrompt, "Displays the Prompt. Can edit as necessary");
			// 
			// RadioCustom
			// 
			RadioCustom.AutoSize = true;
			RadioCustom.Dock = DockStyle.Fill;
			RadioCustom.Location = new System.Drawing.Point(60, 80);
			RadioCustom.Margin = new Padding(0);
			RadioCustom.Name = "RadioCustom";
			RadioCustom.Size = new System.Drawing.Size(96, 20);
			RadioCustom.TabIndex = 11;
			RadioCustom.TabStop = true;
			RadioCustom.Text = "Custom AI";
			RadioCustom.UseVisualStyleBackColor = true;
			// 
			// tableLayoutPanel1
			// 
			tableLayoutPanel1.ColumnCount = 3;
			tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21.5827332F));
			tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34.5323753F));
			tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43.88489F));
			tableLayoutPanel1.Controls.Add(RadioPerplexity, 1, 0);
			tableLayoutPanel1.Controls.Add(RadioChatGPT, 1, 1);
			tableLayoutPanel1.Controls.Add(label3, 0, 0);
			tableLayoutPanel1.Controls.Add(TbCustomAI, 2, 4);
			tableLayoutPanel1.Controls.Add(RadioGemini, 1, 2);
			tableLayoutPanel1.Controls.Add(RadioCustom, 1, 4);
			tableLayoutPanel1.Controls.Add(RadioPoe, 1, 3);
			tableLayoutPanel1.Location = new System.Drawing.Point(3, 7);
			tableLayoutPanel1.Name = "tableLayoutPanel1";
			tableLayoutPanel1.RowCount = 5;
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 21F));
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 19F));
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
			tableLayoutPanel1.Size = new System.Drawing.Size(278, 100);
			tableLayoutPanel1.TabIndex = 14;
			// 
			// GotoAI
			// 
			AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
			AutoScaleMode = AutoScaleMode.Dpi;
			ClientSize = new System.Drawing.Size(320, 254);
			Controls.Add(tableLayoutPanel1);
			Controls.Add(RtbPrompt);
			Controls.Add(label2);
			Controls.Add(label1);
			Controls.Add(tnCancel);
			Controls.Add(BtnGoto);
			Controls.Add(BtnKnown);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "GotoAI";
			ShowInTaskbar = false;
			SizeGripStyle = SizeGripStyle.Hide;
			StartPosition = FormStartPosition.Manual;
			Text = "Select AI";
			Load += GotoAI_Load;
			tableLayoutPanel1.ResumeLayout(false);
			tableLayoutPanel1.PerformLayout();
			ResumeLayout(false);
			PerformLayout();

		}
		private void tnCancel_Click(object sender, EventArgs e)
		{
			this.Close();
		}
		private void BtnGoto_Click(object sender, EventArgs e)
		{
			string searchURL = "";
			if (RtbPrompt.Text == "")
			{
				SetFocusEnd(RtbPrompt);
				return;
			}
			if (RadioPerplexity.Checked == true)
			{
				//searchURL = "https://www.perplexity.ai/";
				searchURL= Properties.Settings.Default.AIAssist_Perplexity;
			}
			else if (RadioGemini.Checked == true)
			{
				//searchURL = "https://gemini.google.com/app";
				searchURL= Properties.Settings.Default.AIAssist_Gemini;
			}
			else if (RadioPoe.Checked == true)
			{
				//searchURL = "https://poe.com/";
				searchURL= Properties.Settings.Default.AIAssist_Poe;
			}
			else if (RadioChatGPT.Checked == true)
			{
				//searchURL = "https://chatgpt.com/";
				searchURL= Properties.Settings.Default.AIAssist_ChatGPT;
			}
			else if (RadioCustom.Checked == true)
			{
				searchURL = TbCustomAI.Text;
			}
			Clipboard.SetText(RtbPrompt.Text);
			if (searchURL == "")
			{
				MessageBox.Show("No URL for Custom AI", "Custom AI");
				SetFocusEnd(RtbPrompt);
				return;
			}
			Process.Start(new ProcessStartInfo
			{
				FileName = searchURL,
				UseShellExecute = true
			});
		}
		private void BtnKnown_Click(object sender, EventArgs e)
		{
			ClueExplorer clueExplorerForm = Application.OpenForms.OfType<ClueExplorer>().FirstOrDefault();
			string soln = clueExplorerForm.WordFromLetters("TbSoln");
			string solnLen = clueExplorerForm.tbWordLengths.Text;
			if (soln.Replace("_", "") == "" || soln.Replace("_", "").Replace("/", "") == "")
			{
				MessageBox.Show("Nothing known", "Solution");
				SetFocusEnd(RtbPrompt);
				return;
			}
			solnLen = solnLen.Replace("Words", "").Replace("(", "").Replace(")", "").Replace(" ", "");
			if (soln.IndexOf("/") < 0)
			{
				soln = "\r\n" + "\r\n" + "Letters known: '" + soln + "'. Underscore '_' means not known. Word length is " + solnLen;
			}
			else
			{
				soln = "\r\n" + "\r\n" + "Letters known: '" + soln + "'. Underscore '_' means not known and slash '/' is the words divider. Muliple words of length " + solnLen;
			}
			RtbPrompt.Text = RtbPrompt.Text + soln;
		}
		private void RadioPerplexity_CheckedChanged(object sender, EventArgs e)
		{
			SetFocusEnd(RtbPrompt);
		}
		private void RadioChatGPT_CheckedChanged(object sender, EventArgs e)
		{
			SetFocusEnd(RtbPrompt);
		}
		private void RadioGemini_CheckedChanged(object sender, EventArgs e)
		{
			SetFocusEnd(RtbPrompt);
		}
		private void RadioPoe_CheckedChanged(object sender, EventArgs e)
		{
			SetFocusEnd(RtbPrompt);
		}
		private void SetFocusEnd(RichTextBox rtb)
		{
			rtb.Focus();
			rtb.Select(rtb.Text.Length, 0);
			// tb.SelectionStart = tb.Text.Length;
			// tb.SelectionLength = 0;
		}
		private void TbCustomAI_Click(object sender, EventArgs e)
		{
			RadioCustom.Checked = true;
		}


	}
}
