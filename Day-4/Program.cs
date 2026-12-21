//int[] marks = new int[4];
//marks[0] = 60;
//marks[1] = 50;
//marks[2] = 40;
//marks[3] = 30;

//int[] marks = new int[4];
//int[] marks = new int[] {1, 2, 3, 4}


//Console.WriteLine($"first student marks :{marks[0]}");




//int[] prices = { 450, 120, 890, 300 };
//Array.Sort(prices);
//int n=prices.Length;
//Console.WriteLine($"largest value {prices[3]}");

//for  (int i = 0; i <n; i++)
//{
//    Console.WriteLine( $"largest value {prices[3]}");
//}


/// list in c#
/// 


var cities = new List<string> { "jaipur", " patna", "goa" };

Console.WriteLine($"{cities}");

foreach (var c in cities)
{
    Console.WriteLine(c);
}


cities.Add("bgs");
cities.Remove("goa");
foreach (var c in cities)
{
    Console.WriteLine(c);
}


var studnetScores = new Dictionary<string, int>()
{
    { "aarav" , 88},
    { "ujjwal" , 94},
    { "ujjwal" , 94}
};


foreach(var e in studnetScores)
{
    Console.WriteLine($"{e.Key}:{e.Value}");
}
