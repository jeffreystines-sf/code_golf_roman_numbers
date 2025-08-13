if (args.Length == 0)
{
	Console.WriteLine("Please provide a file path as an argument.");
	return;
}

var filePath = args[0];
if (!File.Exists(filePath))
{
	Console.WriteLine($"File not found: {filePath}");
	return;
}
// TODO: Remove Above code
var content = File.ReadAllText(filePath);
var lines = content.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

foreach (var line in lines)
{
	Console.WriteLine(line);  // TODO: Remove

	var outputLine = new List<string>();
	var characters = line.AsSpan();
	var place = 1;
	for (var i = characters.Length - 1; i >= 0; i--)
	{
		var character = (int)char.GetNumericValue(characters[i]);
		var outputCharacter = new List<string>();
		if (place == 1)
		{
			if (character < 4)
			{
				for (var j = 0; j < character; j++)
				{
					outputCharacter.Add("I");
				}
			}
			else if (character == 4)
			{
				outputCharacter.Add("IV");
			}
			else if(character < 10)
			{
				outputCharacter.Add("V");
				for (var h = 5; h < character; h++)
				{
					outputCharacter.Add("I");
				}
			}
		}
		else if (place == 2)
		{
			if (character < 4)
			{
				for (var j = 0; j < character; j++)
				{
					outputCharacter.Add("X");
				}
			}
			else if(character == 4)
			{
				outputCharacter.Add("XL");
			}
			else if(character == 5)
			{
				outputCharacter.Add("L");
			}
			else if(character < 10)
			{
				outputCharacter.Add("L");
				for (var h = 5; h < character; h++)
				{
					outputCharacter.Add("X");
				}
			}
			else
			{
				outputCharacter.Add("X");
			}
		}
		else if (place == 3)
		{
			if (character < 4)
			{
				for (var j = 0; j < character; j++)
				{
					outputCharacter.Add("C");
				}
			}
			else if(character == 4)
			{
				outputCharacter.Add("CD");
			}
			else if(character == 5)
			{
				outputCharacter.Add("D");
			}
			else if(character < 10)
			{
				outputCharacter.Add("D");
				for (var h = 5; h < character; h++)
				{
					outputCharacter.Add("C");
				}
			}
			else
			{
				outputCharacter.Add("C");
			}
		}
		else if (place == 4)
		{
			for (var j = 0; j < character; j++)
			{
				outputCharacter.Add("M");
			}
		}

		outputLine.Add(string.Join("", outputCharacter));
		if (place == characters.Length)
		{
			outputLine.Reverse();
			Console.Write(string.Join("", outputLine));
			break;
		}
		place++;
	}
	Console.Write('\n');
}