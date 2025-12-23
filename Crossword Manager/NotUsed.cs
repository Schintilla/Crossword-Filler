using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.ComponentModel;

namespace Crossword_Filler
{


	internal class NotUsed
	//private Dictionary<string, object> savedState;
	
	// RTB Line Spacing constants and struct
	private const int PFM_LINESPACING = 0x00000100;
	private const int EM_SETPARAFORMAT = 1095;
	private const int SCF_SELECTION = 1;
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 1, Size = 72)]
	private struct PARAFORMAT2
	{
		public int cbSize;
		public uint dwMask;
		public short wNumbering;
		public ushort wReserved;
		public int dxStartIndent;
		public int dyStartIndent;
		public int dxRightIndent;
		public int dyRightIndent;
		public int dyOutdent;
		public short wAlignment;
		public short wShadingWeight;
		public short wShadingStyle;
		public short wBorderSpace;
		public short wBorderWidth;
		public short wBorders;
		public short wCustomFlags;
		public int dyLineSpacing;
		public short sStyle;
		public byte bLineSpacingRule;
		public byte bOutlineLevel;
		public short wHeadingStyle;
		public short wReserved2;
		public int dxOffset;
		public short wEffects;
		public short wWidth;
	}
	{
		// Manual DPI change an scaling
		//float scaleFactor = DeviceDpi / 96f;
		//this.Scale(new SizeF(scaleFactor, scaleFactor));

		//protected override void OnDpiChanged(DpiChangedEventArgs e)
		//{
		//	base.OnDpiChanged(e);

		//	savedState = CaptureState();
		//	BeginInvoke(new Action(() =>
		//	{
		//		// Remember owner
		//		Form owner = this.Owner;
		//		// Location of current modal form
		//		Point loc = this.Location;
		//		// Hide old form (don’t close yet)
		//		this.Hide();
		//		// Create new form (same signature as before)
		//		OCRClues newForm = new OCRClues(mainForm, imageForm);
		//		newForm.StartPosition = FormStartPosition.Manual;
		//		newForm.Location = loc;
		//		newForm.ApplyState(savedState);
		//		//
		//		//  *** IMPORTANT ***
		//		//  Show the new form MODALLY again
		//		//
		//		newForm.Shown += (s, ev) =>
		//		{
		//			newForm.Activate();    // ensure focus after recreation
		//		};

		//		// Show as modal dialog again
		//		newForm.ShowDialog(owner);

		//		// After modal dialog closes, close the old form
		//		this.Close();
		//	}));
		//}
		//private Dictionary<string, object> CaptureState()
		//{
		//	var state = new Dictionary<string, object>();

		//	//foreach (Control ctl in this.Controls)
		//	//	CaptureRecursive(ctl, state);

		//	//return state;
		//	// which highlight, activeProcessingForm, lastProcessedA, lastProcessedD
		//}
		private void CaptureRecursive(Control ctl, Dictionary<string, object> state)
		{
			if (ctl is System.Windows.Forms.TextBox tb)
				state[ctl.Name] = tb.Text;

			else if (ctl is RichTextBox rtb)
				state[ctl.Name] = rtb.Text;

			else if (ctl is CheckBox cb)
				state[ctl.Name] = cb.Checked;

			else if (ctl is System.Windows.Forms.ComboBox cmb)
				state[ctl.Name] = cmb.SelectedIndex;

			else if (ctl is NumericUpDown nud)
				state[ctl.Name] = nud.Value;

			// add more types if needed

			foreach (Control child in ctl.Controls)
				CaptureRecursive(child, state);
		}
		private void ApplyState(Dictionary<string, object> state)
		{
			//if (state == null) return;
			//foreach (Control ctl in this.Controls)
			//	ApplyStateRecursive(ctl, state);
		}
		private void ApplyStateRecursive(Control ctl, Dictionary<string, object> state)
		{
			if (state.TryGetValue(ctl.Name, out var value))
			{
				switch (ctl)
				{
					case System.Windows.Forms.TextBox tb:
						tb.Text = (string)value;
						break;
					case RichTextBox rtb:
						rtb.Text = (string)value;
						break;
					case CheckBox cb:
						cb.Checked = (bool)value;
						break;
					case System.Windows.Forms.ComboBox cmb:
						cmb.SelectedIndex = (int)value;
						break;
					case NumericUpDown nud:
						nud.Value = (decimal)value;
						break;
				}
			}

			foreach (Control child in ctl.Controls)
				ApplyStateRecursive(child, state);
		}
		
		
		// RTB Line spacing
		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, ref PARAFORMAT2 lParam);
		private bool SetRichTextBoxLineSpacing(RichTextBox rtb, int lineSpacingTwips)
		{
			int structSize = Marshal.SizeOf(typeof(PARAFORMAT2));
			PARAFORMAT2 fmt = new PARAFORMAT2();
			//fmt.cbSize = structSize;
			fmt.cbSize = Marshal.SizeOf(fmt);
			fmt.dwMask = (uint)(PFM_LINESPACING | PFM_STARTINDENT);
			//fmt.dwMask = (uint)PFM_LINESPACING;
			fmt.dyLineSpacing = lineSpacingTwips;
			fmt.bLineSpacingRule = 4; // Rule 4 means "exact spacing"
			rtb.SelectAll();
			IntPtr result = SendMessage(rtb.Handle, EM_SETPARAFORMAT, SCF_SELECTION, ref fmt);
			System.Diagnostics.Debug.WriteLine($"SendMessage result: {result}");
			return result != IntPtr.Zero; // Returns true if successful
		}
		private void LoadTextAndApplyRtfSpacing(RichTextBox rtb)
		{
			string plainTextContent = rtb.Text;
			int lineSpacingTwips = 120;
			// Use RTF control words to define the spacing.
			// \sl200 is 200 twips spacing (10pt)
			// \slmult0 means use exactly that height, not a multiple of 1.
			//string rtfPrefix = $@"{\rtf1\ansi\ansicpg1252\deff0\nouicompat\deflang1033{{\fonttbl{{\f0\fnil\fcharset0 Segoe UI;}}}}\pard\f0\fs18\sl{lineSpacingTwips}\slmult0 ";
			string rtfPrefix = String.Format(@"{{\rtf1\ansi\ansicpg1252\deff0\nouicompat\deflang1033{{\fonttbl{{\f0\fnil\fcharset0 Segoe UI;}}}}\pard\f0\fs18\sl{0}\slmult0 ", lineSpacingTwips);

			string rtfSuffix = @"}";

			// Replace newlines with the RTF paragraph break
			string rtfContent = plainTextContent.Replace(Environment.NewLine, @"\par ");

			// Combine everything and assign it
			rtb.Rtf = rtfPrefix + rtfContent + rtfSuffix;

			// Note: This method bypasses the need for the P/Invoke code entirely.
		}
		private void LoadTextAndApplySpacing(RichTextBox rtb, int newSpacing)
		{
			string newTextContent = rtb.Text;
			// 1. Ensure the control is in RTF mode before manipulating formats
			if (string.IsNullOrEmpty(rtb.Rtf))
			{
				rtb.Rtf = "{\\rtf1}";
			}

			// 2. Clear the existing content safely (preserves mode better than setting .Text = "")
			//rtb.Clear();
			rtb.Rtf = "";

			// 3. Add the new plain text using AppendText (avoids reverting to plain text mode defaults)
			rtb.AppendText(newTextContent);

			// 4. Select all the newly added text
			rtb.SelectAll();

			// 5. Apply the specific line spacing (e.g., 200 twips for 9pt Segoe UI)
			bool success = SetRichTextBoxLineSpacing(rtb, newSpacing);

			if (!success)
			{
				System.Diagnostics.Debug.WriteLine("Warning: Failed to set line spacing.");
			}

			// 6. Deselect the text for user interaction
			rtb.SelectionLength = 0;
		}


	}
}
