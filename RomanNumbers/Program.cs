var p = File.ReadAllLines(args[0]);

string[][] x =
[
	["I", "IV", "V", "I"],
	["X", "XL", "L", "X", "X"],
	["C", "CD", "D", "C", "C"],
	["M"]
];

foreach (var l in p)
{
	List<string> o = [];
	var i = 1;
	foreach (var h in l.Reverse())
	{
		var e=h-'0';
		o.Add(
			e == 1 && i != 1 ? x[i - 1][4] :
			e < 4 && e != 0 ? new string(x[i - 1][0][0], e) :
			e == 4 ? x[i - 1][1] :
			e < 10 && e != 0 ? x[i - 1][2] + new string(x[i - 1][3][0], e - 5) :
			""
		);
		if (i == l.Length)
		{
			o.Reverse();
			Console.Write(string.Join("", o));
		}
		i++;
	}
	Console.Write('\n');
}
