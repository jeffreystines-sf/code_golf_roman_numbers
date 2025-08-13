var content = File.ReadAllText(args[0]);
var p = content.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

var cfgs = new Dictionary<int, Config>
{
	{ 1, new() { Fst = "I", Fth = "IV", Ffh = "V", Sx = "I" } },
	{ 2, new() { Fst = "X", Fth = "XL", Ffh = "L", Sx = "X", Tn = "X" } },
	{ 3, new() { Fst = "C", Fth = "CD", Ffh = "D", Sx = "C", Tn = "C" } },
	{ 4, new() { Fst = "M" } }
};

p.ToList().ForEach(l =>
{
	var op = new List<string>();
	var ix = 1;
	foreach (var ch in l.ToArray().Reverse().Select(c => c))
	{
		var lt = (int)char.GetNumericValue(ch);
		op.Add(string.Join("", ToRomain(cfgs[ix], lt, ix)));
		if (ix == l.Length)
		{
			op.Reverse();
			Console.Write(string.Join("", op));
		}
		ix++;
	}
	Console.Write('\n');
});

string[] ToRomain(Config cfg, int lt, int ix) =>
	lt switch
	{
		1 when ix != 1 => [cfg.Tn],
		< 4 when lt != 0 => Enumerable.Repeat(cfg.Fst, lt).ToArray(),
		4 => [cfg.Fth],
		< 10 when lt != 0 => (new[] { cfg.Ffh })
			.Concat(Enumerable.Repeat(cfg.Sx, lt - 5)).ToArray(),
		_ => []
	};

record Config { public string Fst; public string Fth; public string Ffh; public string Sx; public string Tn; }