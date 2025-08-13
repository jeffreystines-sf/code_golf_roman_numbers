var p = File.ReadAllLines(args[0]);

var x = new[]
{
	new[] { "I", "IV", "V", "I" },
	new[] { "X", "XL", "L", "X", "X" },
	new[] { "C", "CD", "D", "C", "C" },
	new[] { "M" }
};

p.ToList().ForEach(l =>
{
	List<string> op = [];
	var i = 1;
	foreach (var h in l.Reverse())
	{
		var lt=h-'0';
		op.Add(string.Join("",
			lt switch
			{
				1 when i != 1 => [x[i-1][4]],
				< 4 when lt != 0 => Enumerable.Repeat(x[i-1][0], lt),
				4 => [x[i-1][1]],
				< 10 when lt != 0 => [x[i-1][2], ..Enumerable.Repeat(x[i-1][3], lt - 5)],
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
