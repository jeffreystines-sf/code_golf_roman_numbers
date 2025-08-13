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
	var w = l.AsSpan();
	var ix = 1;
	for (var i = w.Length - 1; i >= 0; i--)
	{
		var lt = (int)char.GetNumericValue(w[i]);
		op.Add(string.Join("", ToRomain(cfgs[ix], lt, ix)));
		if (ix == w.Length)
		{
			op.Reverse();
			Console.Write(string.Join("", op));
		}
		ix++;
	}
	Console.Write('\n');
});

List<string> ToRomain(Config cfg, int lt, int ix)
{
	var oplt = new List<string>();
	if (ix != 1 && lt == 1 )
	{
		oplt.Add(cfg.Tn);
	}
	else if (lt < 4 && lt != 0)
		for (var j = 0; j < lt; j++)
			oplt.Add(cfg.Fst);
	else if (lt == 4)
		oplt.Add(cfg.Fth);
	else if(lt < 10 && lt != 0)
	{
		oplt.Add(cfg.Ffh);
		for (var h = 5; h < lt; h++) oplt.Add(cfg.Sx);
	}
	return oplt;
}

record Config { public string Fst; public string Fth; public string Ffh; public string Sx; public string Tn; }