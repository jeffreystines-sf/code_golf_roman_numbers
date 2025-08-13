var content = File.ReadAllText(args[0]);
var lines = content.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

foreach (var l in lines)
{
	var op = new List<string>();
	var lts = l.AsSpan();
	var ix = 1;
	for (var i = lts.Length - 1; i >= 0; i--)
	{
		var lt = (int)char.GetNumericValue(lts[i]);
		var cfg = new Dictionary<int, Config>
		{
			{ 1, new () { First = "I", Forth = "IV", Fifth = "V", Sixth = "I"}},
			{ 2, new() { First = "X", Forth = "XL", Fifth = "L", Sixth = "X", Ten = "X"}},
			{ 3, new() { First = "C", Forth = "CD", Fifth = "D", Sixth = "C", Ten = "C"}},
			{ 4, new () { First = "M"}}
		};

		var opChar = ToRomain(cfg[ix], lt, ix);

		op.Add(string.Join("", opChar));
		if (ix == lts.Length)
		{
			op.Reverse();
			Console.Write(string.Join("", op));
		}
		ix++;
	}
	Console.Write('\n');
}

static List<string> ToRomain(Config cfg, int lt, int ix)
{
	var oplt = new List<string>();
	if (ix != 1 && lt == 1 )
	{
		oplt.Add(cfg.Ten);
	}
	else if (lt < 4 && lt != 0)
		for (var j = 0; j < lt; j++)
			oplt.Add(cfg.First);
	else if (lt == 4)
		oplt.Add(cfg.Forth);
	else if(lt < 10 && lt != 0)
	{
		oplt.Add(cfg.Fifth);
		for (var h = 5; h < lt; h++) oplt.Add(cfg.Sixth);
	}
	
	return oplt;
}

record Config
{
	public string First;
	public string Forth;
	public string Fifth;
	public string Sixth;
	public string Ten;
}