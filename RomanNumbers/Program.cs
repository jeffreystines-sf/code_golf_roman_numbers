var p = File.ReadAllLines(args[0]);

string[][] x =
[
	["I", "IV", "V", "I"],
	["X", "XL", "L", "X", "X"],
	["C", "CD", "D", "C", "C"],
	["M"]
];

p.ToList().ForEach(l =>
{
	List<string> o = [];
	var i = 1;
	foreach (var h in l.Reverse())
	{
		var e=h-'0';
		o.Add(string.Join("",
			e switch
			{
				1 when i != 1 => [x[i-1][4]],
				< 4 when e != 0 => Enumerable.Repeat(x[i-1][0], e),
				4 => [x[i-1][1]],
				< 10 when e != 0 => [x[i-1][2], ..Enumerable.Repeat(x[i-1][3], e - 5)],
				_ => []
			}));
		if (i == l.Length)
		{
			o.Reverse();
			Console.Write(string.Join("", o));
		}
		i++;
	}
	Console.Write('\n');
});
