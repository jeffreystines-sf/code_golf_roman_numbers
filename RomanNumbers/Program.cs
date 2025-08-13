var p = File.ReadAllLines(args[0]);

var x = new Dictionary<int, string[]>
{
	{ 1, ["I", "IV", "V", "I", null] },
	{ 2, ["X", "XL", "L", "X", "X"] },
	{ 3, ["C", "CD", "D", "C", "C"] },
	{ 4, ["M", null, null, null, null] }
};

p.ToList().ForEach(l =>
{
	List<string> op = [];
	var ix = 1;
	foreach (var ch in l.ToArray().Reverse().Select(c => c))
	{
		var lt = (int)char.GetNumericValue(ch);
		op.Add(string.Join("",
			lt switch
			{
				1 when ix != 1 => [x[ix][4]],
				< 4 when lt != 0 => Enumerable.Repeat(x[ix][0], lt).ToArray(),
				4 => [x[ix][1]],
				< 10 when lt != 0 => [x[ix][2], ..Enumerable.Repeat(x[ix][3], lt - 5)],
				_ => []
			}));
		if (ix == l.Length)
		{
			op.Reverse();
			Console.Write(string.Join("", op));
		}
		ix++;
	}
	Console.Write('\n');
});
