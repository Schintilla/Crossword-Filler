using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text;
using System.Text.Json;

namespace Crossword_Manager.McpServer;

[McpServerToolType]
public static class PuzzleTools
{
	[McpServerTool,
	 Description("Loads a .puz or .ipuz crossword file and returns its title, dimensions, metadata, and clue counts.")]
	public static async Task<string> InspectPuzzleFile(string path)
	{
		var puzzle = await LoadPuzzleAsync(path);
		var result = new
		{
			title = puzzle.Title,
			author = puzzle.Author,
			copyright = puzzle.Copyright,
			width = puzzle.Width,
			height = puzzle.Height,
			acrossClueCount = puzzle.Across.Count,
			downClueCount = puzzle.Down.Count,
			path = Path.GetFullPath(path)
		};

		return JsonSerializer.Serialize(result, JsonOptions());
	}

	[McpServerTool,
	 Description("Returns across and down clues from a .puz or .ipuz crossword file.")]
	public static async Task<string> GetPuzzleClues(string path)
	{
		var puzzle = await LoadPuzzleAsync(path);
		var result = new
		{
			across = puzzle.Across,
			down = puzzle.Down
		};

		return JsonSerializer.Serialize(result, JsonOptions());
	}

	[McpServerTool,
	 Description("Searches clue text and clue numbers in a .puz or .ipuz crossword file.")]
	public static async Task<string> SearchPuzzleClues(string path, string query)
	{
		if (string.IsNullOrWhiteSpace(query))
		{
			throw new ArgumentException("The query cannot be empty.", nameof(query));
		}

		var puzzle = await LoadPuzzleAsync(path);
		var matches = puzzle.Across
			.Where(clue => Contains(clue, query))
			.Select(clue => new { direction = "Across", clue.Number, clue.Text })
			.Concat(puzzle.Down
				.Where(clue => Contains(clue, query))
				.Select(clue => new { direction = "Down", clue.Number, clue.Text }))
			.ToList();

		return JsonSerializer.Serialize(matches, JsonOptions());
	}

	private static bool Contains(PuzzleClue clue, string query) =>
		clue.Number.Contains(query, StringComparison.OrdinalIgnoreCase)
		|| clue.Text.Contains(query, StringComparison.OrdinalIgnoreCase);

	private static async Task<PuzzleData> LoadPuzzleAsync(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			throw new ArgumentException("A puzzle file path is required.", nameof(path));
		}

		var fullPath = Path.GetFullPath(path);
		if (!File.Exists(fullPath))
		{
			throw new FileNotFoundException("Puzzle file not found.", fullPath);
		}

		return Path.GetExtension(fullPath).ToLowerInvariant() switch
		{
			".ipuz" => await ParseIpuzAsync(fullPath),
			".puz" => await ParsePuzAsync(fullPath),
			_ => throw new NotSupportedException("Supported puzzle formats are .puz and .ipuz.")
		};
	}

	private static async Task<PuzzleData> ParseIpuzAsync(string path)
	{
		using var document = JsonDocument.Parse(await File.ReadAllTextAsync(path));
		var root = document.RootElement;

		var dimensions = root.GetProperty("dimensions");
		var puzzle = new PuzzleData
		{
			Title = GetString(root, "title"),
			Author = GetString(root, "author"),
			Copyright = GetString(root, "copyright"),
			Width = dimensions.GetProperty("width").GetInt32(),
			Height = dimensions.GetProperty("height").GetInt32()
		};

		if (root.TryGetProperty("clues", out var clues))
		{
			puzzle.Across = ParseIpuzClues(clues, "Across");
			puzzle.Down = ParseIpuzClues(clues, "Down");
		}

		return puzzle;
	}

	private static List<PuzzleClue> ParseIpuzClues(JsonElement clues, string direction)
	{
		if (!clues.TryGetProperty(direction, out var items) || items.ValueKind != JsonValueKind.Array)
		{
			return [];
		}

		var result = new List<PuzzleClue>();
		foreach (var item in items.EnumerateArray())
		{
			if (item.ValueKind != JsonValueKind.Array)
			{
				continue;
			}

			var values = item.EnumerateArray().ToList();
			if (values.Count < 2)
			{
				continue;
			}

			result.Add(new PuzzleClue
			{
				Number = values[0].ToString(),
				Text = values[1].ToString()
			});
		}

		return result;
	}

	private static async Task<PuzzleData> ParsePuzAsync(string path)
	{
		return await Task.Run(() =>
		{
			using var reader = new BinaryReader(File.OpenRead(path), Encoding.Latin1);
			reader.BaseStream.Seek(0x2C, SeekOrigin.Begin);
			var width = reader.ReadByte();
			var height = reader.ReadByte();
			var clueCount = reader.ReadInt16();

			reader.BaseStream.Seek(0x34, SeekOrigin.Begin);
			var solutionBytes = reader.ReadBytes(width * height);
			reader.ReadBytes(width * height);

			var solution = new char[height, width];
			for (var row = 0; row < height; row++)
			{
				for (var column = 0; column < width; column++)
				{
					solution[row, column] = (char)solutionBytes[row * width + column];
				}
			}

			var title = ReadNullTerminatedString(reader);
			var author = ReadNullTerminatedString(reader);
			var copyright = ReadNullTerminatedString(reader);
			var clueTexts = new string[clueCount];
			for (var index = 0; index < clueCount; index++)
			{
				clueTexts[index] = ReadNullTerminatedString(reader);
			}

			var across = new List<PuzzleClue>();
			var down = new List<PuzzleClue>();
			var clueIndex = 0;
			var clueNumber = 1;

			for (var row = 0; row < height; row++)
			{
				for (var column = 0; column < width; column++)
				{
					var isAcrossStart = (column == 0 || solution[row, column - 1] == '.')
						&& column < width - 1
						&& solution[row, column] != '.'
						&& solution[row, column + 1] != '.';
					var isDownStart = (row == 0 || solution[row - 1, column] == '.')
						&& row < height - 1
						&& solution[row, column] != '.'
						&& solution[row + 1, column] != '.';

					if (!isAcrossStart && !isDownStart)
					{
						continue;
					}

					var number = clueNumber.ToString();
					if (isAcrossStart && clueIndex < clueTexts.Length)
					{
						across.Add(new PuzzleClue { Number = number, Text = clueTexts[clueIndex++] });
					}
					if (isDownStart && clueIndex < clueTexts.Length)
					{
						down.Add(new PuzzleClue { Number = number, Text = clueTexts[clueIndex++] });
					}

					clueNumber++;
				}
			}

			return new PuzzleData
			{
				Title = title,
				Author = author,
				Copyright = copyright,
				Width = width,
				Height = height,
				Across = across,
				Down = down
			};
		});
	}

	private static string ReadNullTerminatedString(BinaryReader reader)
	{
		var value = new StringBuilder();
		while (true)
		{
			var current = reader.ReadChar();
			if (current == '\0')
			{
				return value.ToString();
			}
			value.Append(current);
		}
	}

	private static string GetString(JsonElement root, string propertyName) =>
		root.TryGetProperty(propertyName, out var value) ? value.ToString() : "";

	private static JsonSerializerOptions JsonOptions() => new() { WriteIndented = true };
}

public sealed class PuzzleData
{
	public string Title { get; set; } = "";
	public string Author { get; set; } = "";
	public string Copyright { get; set; } = "";
	public int Width { get; set; }
	public int Height { get; set; }
	public List<PuzzleClue> Across { get; set; } = [];
	public List<PuzzleClue> Down { get; set; } = [];
}

public sealed class PuzzleClue
{
	public string Number { get; set; } = "";
	public string Text { get; set; } = "";
}
