using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Crossword_Filler
{
	public partial class HelpForm : Form
	{
		private readonly ListBox contentsList = new ListBox();
		private readonly Label detailHeading = new Label();
		private readonly RichTextBox detailText = new RichTextBox();
		private readonly HelpTopic[] topics;

		public HelpForm(string shortcutList, string initialTopicTitle = null)
		{
			Text = "Crossword Manager Help";
			StartPosition = FormStartPosition.CenterParent;
			Size = new Size(980, 660);
			MinimumSize = new Size(760, 520);
			AutoScaleDimensions = new SizeF(96F, 96F);
			AutoScaleMode = AutoScaleMode.Dpi;
			Font = SystemFonts.MessageBoxFont;
			ShowIcon = false;
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			SizeGripStyle = SizeGripStyle.Hide;

			var layout = new TableLayoutPanel
			{
				ColumnCount = 1,
				RowCount = 2,
				Dock = DockStyle.Fill,
				Padding = new Padding(12)
			};
			layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
			layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));

			var panes = new SplitContainer
			{
				Dock = DockStyle.Fill,
				Orientation = Orientation.Vertical,
				Size = new Size(940, 570),
				SplitterDistance = 235,
				Panel1MinSize = 190,
				Panel2MinSize = 400
			};

			var contentsLayout = new TableLayoutPanel
			{
				ColumnCount = 1,
				RowCount = 2,
				Dock = DockStyle.Fill,
				Padding = new Padding(8)
			};
			contentsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
			contentsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
			contentsLayout.Controls.Add(CreateColumnHeading("Contents"), 0, 0);

			contentsList.Dock = DockStyle.Fill;
			contentsList.IntegralHeight = false;
			contentsList.BorderStyle = BorderStyle.FixedSingle;
			contentsList.AccessibleName = "Help contents";
			contentsList.SelectedIndexChanged += ContentsList_SelectedIndexChanged;
			contentsLayout.Controls.Add(contentsList, 0, 1);
			panes.Panel1.Controls.Add(contentsLayout);

			var detailLayout = new TableLayoutPanel
			{
				ColumnCount = 1,
				RowCount = 2,
				Dock = DockStyle.Fill,
				Padding = new Padding(8)
			};
			detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
			detailLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

			detailHeading.Dock = DockStyle.Fill;
			detailHeading.TextAlign = ContentAlignment.MiddleLeft;
			detailHeading.Padding = new Padding(6, 0, 0, 0);
			detailLayout.Controls.Add(detailHeading, 0, 0);

			detailText.Dock = DockStyle.Fill;
			detailText.Margin = new Padding(3, 3, 16, 3);
			detailText.ReadOnly = true;
			detailText.BorderStyle = BorderStyle.FixedSingle;
			detailText.BackColor = SystemColors.Window;
			detailText.AccessibleName = "Help topic details";
			detailLayout.Controls.Add(detailText, 0, 1);
			panes.Panel2.Controls.Add(detailLayout);
			layout.Controls.Add(panes, 0, 0);

			var buttonRow = new FlowLayoutPanel
			{
				Dock = DockStyle.Fill,
				FlowDirection = FlowDirection.RightToLeft,
				Padding = new Padding(0, 8, 0, 0)
			};
			var downloadButton = new Button
			{
				Text = "Download Help",
				AutoSize = true
			};
			downloadButton.Click += (sender, e) => DownloadHelp(this);
			buttonRow.Controls.Add(downloadButton);

			var closeButton = new Button
			{
				Text = "Close",
				AutoSize = true,
				DialogResult = DialogResult.OK
			};
			buttonRow.Controls.Add(closeButton);
			layout.Controls.Add(buttonRow, 0, 1);

			Controls.Add(layout);
			AcceptButton = closeButton;
			CancelButton = closeButton;

			string keyboardDetails =
				"In the crossword grid, type A to Z to enter uppercase letters. Use the arrow keys to move and Space to delete a letter.\r\n\r\n" +
				"Shift-click a clue to start entering a solution. Shift-click a clue number on the clue image to add or remove its tick mark.\r\n\r\n" +
				"Configured shortcuts:\r\n" + (string.IsNullOrWhiteSpace(shortcutList) ? "No shortcuts are currently configured." : shortcutList);

			topics = new HelpTopic[]
			{
				new HelpTopic("Getting started", "Open a Crossword Manager library with File > Open. File > New creates a blank crossword entry; it does not open the scan window.\r\n\r\n" +
					"To start from a digital puzzle, choose File > Import Crossword. To scan a paper or on-screen puzzle, choose Tools > New Scan.\r\n\r\n" +
					"Save your work with File > Save. Use File > Save As to create a separate .cjz library file, and File > Recent Files to reopen a recently used library."),
				new HelpTopic("Crossword grid and clues", "Select a grid square and type a letter; letters are converted to uppercase. Arrow keys move between squares and Space deletes the current letter.\r\n\r\n" +
					"Use the Across and Down clue panels to review clue text. Select a clue or clue number to navigate to its answer. The keyboard and mouse shortcuts topic describes Shift-click actions.\r\n\r\n" +
					"Use the crossword navigation buttons to move between entries in the current library. Save after making changes."),
				new HelpTopic("Keyboard and Mouse", keyboardDetails),
				new HelpTopic("Scan a crossword", "Choose Tools > New Scan and set the grid size. Load a source with File, Clipboard, or Screen. For a screen capture, keep the crossword visible behind the capture window.\r\n\r\n" +
					"Select the centres of the top-left and bottom-right grid squares, then choose Fill Grid. If the grid is not detected cleanly, adjust the black-level setting and try again. Use Reset Area to redo the selection.\r\n\r\n" +
					"Select Snip Clues to capture the clue list as an image, or OCR Clues to capture editable text. Once the grid and clues are ready, choose Image to add the scan to the library. Save first when the app asks before filling the grid or copying clues."),
				new HelpTopic("OCR Overview", "Fully check OCR against the raw. Repeat as necessary.\r\n\r\n" +
					"Use OCR PSM options to reduce errors. Then try pre-processing.\r\n\r\n" +
					"Start with scaling and sharpening.\r\n\r\n" +
					"Once largely optimised, proceed to manual correction.\r\n\r\n" +
					"Add word lengths if the scan has none. Only add them after all corrections.\r\n\r\n" +
					"When everything is correct, proceed to Format for the final layout."),
				new HelpTopic("OCR Manual Editing", "Word errors will show joined-up words. Re-check after edits.\r\n\r\n" +
					"Clue errors will show clue numbers not detected by the OCR. Manually edit, then add a number or line feed. Clue errors can then show bracket errors.\r\n\r\n" +
					"LF errors indicate incorrect line-feed detection and may mean bracket errors. Use Show/Remove to remove line feeds, then re-check and re-edit.\r\n\r\n" +
					"Click Format for the final layout."),
				new HelpTopic("OCR and Pre-processing", "Start with Tesseract PSM options and use ' (' ' for poor paragraph detection. Windows OCR uses '(' as its delimiter and may be better than Tesseract.\r\n\r\n" +
					"Then try the pre-processing options. You can keep up to three separate profiles. Update each profile to fine-tune it and switch between profiles.\r\n\r\n" +
					"Original shows no pre-processing. You can still use PSM mode.\r\n\r\n" +
					"Once largely optimised, proceed to manual correction."),
				new HelpTopic("OCR Pre-processing Overview", "Scale is settable; always try x2 first. Sharpen is settable; higher values create halos.\r\n\r\n" +
					"CLAHE uses clipLimit 2.0 and tileGridSize 8. Denoise is set to 8 by default and typically ranges from 5 to 15. Higher values smooth more but can blur text.\r\n\r\n" +
					"Median is set to 3 by default and typically uses 3 or 5. Smaller values blur less and are better for fine, isolated noise.\r\n\r\n" +
					"LMeans is set to 4 by default and typically ranges from 3 to 6. It reduces the number of colours to the selected k value.\r\n\r\n" +
					"Adaptive filtering BlockSize is the pixel size used to calculate the threshold. Smaller values are more sensitive. Adaptive C is subtracted from the adaptive threshold. A positive C raises the threshold and makes more pixels black; a negative C makes more pixels white."),
				new HelpTopic("OCR and Clue Text", "In the OCR window, capture Across and Down clue lists separately and exclude their headings. Compare the extracted text with the original and correct it before choosing Final Format. Then add the clues back to the crossword.\r\n\r\n" +
					"Tesseract runs locally using the bundled English language data. Windows OCR uses the language packs installed on the computer. OCR quality depends on the source image; try a cleaner capture or adjust the preprocessing controls such as scale, sharpening, denoising, and threshold settings.\r\n\r\n" +
					"If line breaks split clues incorrectly, the closing-bracket option can use a final bracket as the clue-line boundary."),
				new HelpTopic("OCR OpenCV Use", "BlockSize parameter is used in adaptive thresholding to determine the size of the local neighborhood area used for calculating the threshold value for each pixel. This locally adaptive approach is crucial for OCR because it helps handle images with varying lighting conditions, shadows, or inconsistent contrast, which are common problems.\r\n\r\n" +
					"The ideal size depends on the size of the characters or features you want to isolate. A good blockSize should be slightly larger than the typical character or word size in the image to ensure the local neighborhood includes both foreground and background pixels, allowing for an effective threshold calculation.\r\n\r\n" +
					"The C parameter is used by the AdaptiveThreshold function. It is a constant that is subtracted from the calculated mean or weighted mean of the local neighborhood pixels. This value is used to fine-tune the thresholding result.\r\n\r\n" +
					"CLAHE implementation uses a setting that is equivalent to block size, which is called tileGridSize. The tileGridSize parameter defines the number of equally sized rectangular regions (or tiles) into which the input image will be divided. CLAHE then performs histogram equalization within each of these small, local blocks.\r\n\r\n" +
					"Denoising functions, particularly those in the cuda module and the standard non-local means functions, use a parameter that is referred to as block_size or the equivalent templateWindowSize.\r\n\r\n" +
					"The median filter is called medianBlur(), and it uses a parameter named ksize to define the size of the neighborhood (kernel or aperture). Median Blur is a specific non-linear filtering algorithm that works by replacing each pixel's value with the median value of its neighboring pixels within a defined kernel (window). It is effective at removing salt-and-pepper noise and reduces speckle and Gaussian noise to some extent, while also preserving edges."),
				new HelpTopic("Import and Export", "File > Import Crossword reads .cjz, .puz, and .ipuz files. The import window can replace the current entry or append one or all imported puzzles. Save the current library first when prompted. Duplicate references are flagged for review.\r\n\r\n" +
					"File > Export Crossword can export the current puzzle, a range, or all entries as .puz or .ipuz. Choose whether to include answers, solution cells, and hints in the export."),
				new HelpTopic("Cryptic Explorer", "Choose Tools > Cryptic Explorer or open the explorer from the main window. Select a clue and enter possible wordplay in Clue Review; enter a candidate answer in Likely Solution. Use Across or Down to select the answer direction.\r\n\r\n" +
					"Meaning and Synonym search the selected clue text or likely solution. Anagram works with a single word, not a phrase. Match checks candidate letters against the crossword; Missing ? helps find letters for blank positions. Scramble rearranges unmatched letters and requires a single word the same length as the candidate.\r\n\r\n" +
					"When the answer is confirmed, choose Enter to put it into the crossword. The Solution and Hint controls show information embedded in the puzzle, if available. The AI option prepares a prompt for an external AI site; review it there and follow that service's account and usage requirements."),
				new HelpTopic("Clue Reference Database", "Choose Tools > Clue Database or Open dB in Cryptic Explorer to search clue meanings. Add clue text and a meaning to build your own reference; existing entries may require confirmation, and incorrect or duplicate meanings can be removed.\r\n\r\n" +
					"Your editable database is stored under the current Windows user's Local AppData and is kept separate from application updates."),
				new HelpTopic("Solutions and Hints", "Use Tools > All Solution to view stored solution data or load a solution image. If the imported puzzle contains an embedded solution or hint, use the Solution and Hint controls in Cryptic Explorer to view it.\r\n\r\n" +
					"Some solution actions can copy answers into the grid after confirmation. Review the crossword before accepting a solution."),
				new HelpTopic("Settings, files, and data", "Tools > Settings contains preferences for OCR, processing, colours, lookup addresses, AI options, and file locations. Use Save in the Settings window to apply changes.\r\n\r\n" +
					"Crossword libraries are saved as .cjz files. Settings and the editable clue-reference database are stored for the current Windows user, separately from the program files, so they remain available after an application update.\r\n\r\n" +
					"A .cjz file is a custom Crossword Manager library format unique to this app. It stores one or more crossword records and the application-specific data needed to reopen and edit them, including the grid, answers, clues, images, hints, and other saved puzzle details. It is primarily used for managing a Crossword Manager collection rather than as a general exchange format.\r\n\r\n" +
					"A .puz file originated with the Across Lite crossword software and is known as the Across Lite puzzle format. It is a compact binary format widely used by newspapers, puzzle publishers, and many desktop, mobile, and web crossword applications. It can contain the grid, clues, title, author, and other puzzle information, including an embedded solution and hints where supported.\r\n\r\n" +
					"An .ipuz file originated with Puzzazz as an open, standardized alternative to older puzzle formats. It is a plain-text format based on JSON and is widely used across platforms because it is portable and flexible. It can describe the grid, clues, answers, metadata, and puzzle-specific information."),
				new HelpTopic("Tooltips and other help", "Hover over a control and wait for its tooltip for a short, context-specific explanation. Help > Features gives an overview of the application; Help > About shows the running application version and build information.\r\n\r\n" +
					"Use the Scratchpad button on the main window for notes. The main-window word lookup searches the configured external reference; it requires an internet connection.")
			};

			contentsList.Items.AddRange(topics);
			if (!string.IsNullOrWhiteSpace(initialTopicTitle))
			{
				for (int i = 0; i < contentsList.Items.Count; i++)
				{
					if (contentsList.Items[i] is HelpTopic topic &&
						string.Equals(topic.Title, initialTopicTitle, StringComparison.OrdinalIgnoreCase))
					{
						contentsList.SelectedIndex = i;
						break;
					}
				}
			}
			if (contentsList.SelectedIndex < 0 && contentsList.Items.Count > 0)
			{
				contentsList.SelectedIndex = 0;
			}
		}

		public void DownloadHelp(IWin32Window owner)
		{
			using (var saveFileDialog = new SaveFileDialog())
			{
				saveFileDialog.Title = "Download Help";
				saveFileDialog.FileName = "Crossword Manager Help.txt";
				saveFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
				saveFileDialog.DefaultExt = "txt";
				saveFileDialog.AddExtension = true;

				string userFolder = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
				string downloadsFolder = Path.Combine(userFolder, "Downloads");
				if (Directory.Exists(downloadsFolder))
				{
					saveFileDialog.InitialDirectory = downloadsFolder;
				}

				if (saveFileDialog.ShowDialog(owner) != DialogResult.OK)
				{
					return;
				}

				var text = new StringBuilder();
				text.AppendLine("Crossword Manager Help");
				text.AppendLine(new string('=', 23));

				foreach (HelpTopic topic in topics)
				{
					text.AppendLine();
					text.Append("Topic: ");
					text.AppendLine(topic.Title);
					text.AppendLine();
					text.AppendLine("Description:");
					text.AppendLine(topic.Detail);
				}

				try
				{
					File.WriteAllText(saveFileDialog.FileName, text.ToString(), Encoding.UTF8);
					MessageBox.Show(owner, "Help downloaded successfully.", "Download Help", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
				{
					MessageBox.Show(owner, "Could not download the help file: " + ex.Message, "Download Help", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		private static Label CreateColumnHeading(string text)
		{
			return new Label
			{
				Dock = DockStyle.Fill,
				Text = text,
				TextAlign = ContentAlignment.MiddleLeft,
				Padding = new Padding(6, 0, 0, 0)
			};
		}

		private void ContentsList_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (contentsList.SelectedItem is HelpTopic topic)
			{
				detailHeading.Text = topic.Title;
				detailText.Text = topic.Detail;
				detailText.SelectionStart = 0;
				detailText.SelectionLength = 0;
			}
		}

		private sealed class HelpTopic
		{
			public HelpTopic(string title, string detail)
			{
				Title = title;
				Detail = detail;
			}

			public string Title { get; }
			public string Detail { get; }

			public override string ToString() => Title;
		}
	}
}
