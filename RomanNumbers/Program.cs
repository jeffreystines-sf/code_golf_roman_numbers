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
	var i = 1;
	foreach (var h in l.Reverse())
	{
		var lt = (int)char.GetNumericValue(h);
		op.Add(string.Join("",
			lt switch
			{
				1 when i != 1 => [x[i][4]],
				< 4 when lt != 0 => Enumerable.Repeat(x[i][0], lt).ToArray(),
				4 => [x[i][1]],
				< 10 when lt != 0 => [x[i][2], ..Enumerable.Repeat(x[i][3], lt - 5)],
				_ => []
			}));
		if (i == l.Length)
		{
			op.Reverse();
			Console.Write(string.Join("", op));
		}
		i++;
	}
	Console.Write('\n');
});
