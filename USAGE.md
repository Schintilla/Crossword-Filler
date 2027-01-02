# Crossword Manager — User Guide

Welcome to **Crossword Manager**, a Windows application for scanning, importing, storing, and solving crosswords.

## 1. Loading and Creating Crosswords

### Open a Crossword Library File
1. Select **File > Open**.
2. Choose a `.cjz` Crossword Manager library file.
3. The current grid, clue text or clue images, saved answers, and other stored crossword data are loaded.

**File > New** creates a blank crossword library entry. It does not open the scan window.

### Import a Puzzle File
Select **File > Import Crossword** and choose a `.cjz`, `.puz`, or `.ipuz` crossword file.

During import, review or complete the crossword information and grid before saving the imported data into the library.

## 2. Scanning a Hardcopy or On-Screen Crossword

Select **Tools > New Scan** to open the image-capture window.

Set the required grid size, then load the source using:

* **File** — open a local image.
* **Clipboard** — paste an image copied to the clipboard.
* **Screen** — capture an area visible on the monitor.

### Define the Grid
1. Adjust the black-level slider if required.
2. Click the centre of the top-left grid square and the centre of the bottom-right grid square.
3. Review the selected area.
4. Select **Fill Grid** to detect the grid.

Use **Reset Area** to clear the selection and try again.

### Add Clue Images or OCR Text
* Select **Snip Clues** to copy the clue-list area as an image.
* Select **OCR Clues** to capture and extract editable clue text.
* Select **Image** after the grid and clues are ready to add the scan to the library.

Use **Close** to leave the scan window. It may request confirmation if data has not been added or saved.

## 3. Working with OCR Clues

The OCR window supports Tesseract and Windows OCR. Tesseract runs locally using the bundled `tessdata`. Windows OCR uses the Windows language packs installed on the computer.

Use the OCR controls to:

* Review separate Across and Down clue text.
* Apply scale, sharpen, block-size, and adaptive-C pre-processing settings.
* Switch between available pre-processing profiles.
* Show or hide clue numbers and line-feed markers.
* Check spelling and missing clue numbers.
* Copy corrected text back to the crossword record.

OCR accuracy depends heavily on image quality. If the extraction is incomplete, try a different OCR engine, adjust pre-processing, or capture a cleaner source image.

The Help topic list also includes OCR **Overview**, **Manual editing**, **OCR and Pre-processing**, and **Pre-processing Overview**. These explain the OCR workflow and the available pre-processing controls.

## 4. Filling and Managing the Crossword

### Grid Editing
* Enter letters directly into the crossword grid.
* Use **Pen** or **Pencil** to change the entry mode.
* Use the image or text clue panels to review Across and Down clues.
* Use **Crossword** navigation to move between crossword records.
* Select **Save** to save the current crossword data.

The library is stored as `.cjz` data. Use **File > Save As** to save a copy under another filename.

### Crossword Information
Use the crossword information button to review or edit fields such as title, author, version, copyright, and reference.

### Solutions and Hints
* Use **Tools > All Solution** to open or display stored solution data or load a solution image.
* Use the solution and hint controls to view embedded puzzle information.
* The app can copy a stored solution into the solution grid after confirmation.

### File Maintenance
* **File > Delete** removes the current crossword from the library after its normal confirmation checks.
* **File > Close** closes the current application session.
* **File > Recent Files** reopens a previously opened `.cjz` file.

## 5. Using the Solving Tools

Select **Tools > Cryptic Explorer** to open **Clue Explorer**.

The Clue Explorer can:

* Display the selected clue and answer-length information.
* Switch between Across and Down directions.
* Check likely solutions against the crossword grid.
* Search meanings and synonyms.
* Generate and compare anagrams.
* Match known letters and fill missing positions.
* Scramble unmatched letters.
* Enter a confirmed solution into the crossword.
* Copy a text clue for review.
* Open the local clue database.
* Send the selected clue to an external LLM AI website.

Use the **AI Solve** button on the main window to ask OpenCode to solve the loaded puzzle. The app sends its Across and Down clue text and current grid to OpenCode, which may forward them to the configured model provider. OpenCode's standard output and error messages appear live in an app window and remain available after the run. Valid answers are applied automatically and saved through the normal save flow; existing entries may be corrected, and multi-word answers use `/` in the AI response to place the matching grid separators. Invalid or mutually conflicting answers are skipped. A new unsaved crossword may prompt for a filename. OpenCode CLI must be installed and available on `PATH`. The app uses `skill.md` from `%USERPROFILE%\\.agents\\skills\\crossword-manager\\` for solving guidance. Before each solve, choose from your OpenCode favorite models; the selection applies only to that run and does not change OpenCode's default model.

Use the **Scratchpad** button on the main window for free-text notes while solving.

Use **Tools > Clue Database** to search the local clue-reference database or add new clue text and meanings.

The clue-reference database is stored in the current Windows user's Local AppData folder at `Crossword Manager\CluesReference\clue reference.csv`. On first use, the app copies the repository default into this location. Later updates and application updates preserve the user's editable copy. The packaged default remains only as the initial template.

Use the main-window lookup button to search an external dictionary or phrase reference.

## 6. Settings

Select **Tools > Settings** to view and edit application settings.

Settings include OCR and processing options, colours, external lookup URLs, AI options, file paths, and other application preferences. Use **Save** in the Settings window to apply changes.

Application settings are user-scoped and stored by Windows in the current user's application settings area. When the application version changes, Crossword Manager performs a one-time upgrade migration so values from the previous installed version remain current. The migration marker is stored separately in Local AppData and prevents repeated upgrades for the same product version.

## 7. Importing and Exporting

### Save the Application Library Copy
* **File > Save** saves changes to the current Crossword Manager record.
* **File > Save As** creates a `.cjz` library copy.

### Export Crosswords
Select **File > Export Crossword** to open the export dialog. Choose:

* The current crossword.
* From the current crossword through the last record.
* All crossword records.
* A custom number range.

Then choose `.puz` or `.ipuz` export and whether to include answers, solution cells, and hints. The export dialog creates the selected puzzle-format file through the Windows Save dialog.

### Import a Digital Puzzle
**File > Import Crossword** can open `.cjz`, `.puz`, and `.ipuz` puzzle files directly. Imported puzzle content is converted into the application library for editing and saving.

## 8. Help

Select **Help > Help** to open the two-column guide. Choose a topic in the **Contents** column to see its instructions in **Details**. It brings together the main workflows, keyboard and mouse guidance, and explanations previously spread across tooltips.

* **Help > Features** describes the application's purpose and supported workflows.
* **Help > Download Help** saves every help topic and description to an editable `.txt` file. The **Download Help** button in the Help window provides the same export.
* **OpenCV** explains adaptive thresholding, CLAHE, denoising, and median filtering parameters used by image preprocessing.
* **Help > About** shows application and build information.
* Hover over controls for short, context-specific tooltip guidance.

## Need Help or Found a Bug?

Test the workflow using the files in the [`Samples`](./Crossword%20Manager/Samples/) folder first. If you encounter an issue, open an issue in this GitHub repository and include the Windows version, application build, and steps to reproduce it.
