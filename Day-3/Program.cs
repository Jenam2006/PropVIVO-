// Console.WriteLine("Hello, World!");
//  att=78;
// if (att >= 75)
// {
//     Console.WriteLine("Eligible for exam");
// }
// else
// {
//     Console.WriteLine("Attendance shortage");
// }



// String status = (att >= 75) ? "Pass" : "Detained";

// Console.WriteLine("Your status is: " + status);



// var name = "jenam";
// Console.WriteLine("Hello {name}");


// for (int i = 1; i <= 3; i++)
// {
//     Console.WriteLine($"Attempt{i}");
// }



// var b = 10;
// while (b >= 0)
// {
//     Console.WriteLine($"your battery percentage is : {b}");
//     b--;
// }


// string[] squads = {"qc","ss","bm","vc"};
// foreach(var squad in squads)
// {
//     Console.WriteLine(squad);
// }


Console.Write("Enter Your name");
String ? name = Console.ReadLine();
 Console.Write("Enter Your birth year");
int.TryParse(Console.ReadLine(), out int birthYear);

 Console.WriteLine($"Hii {name}, you are roughly {2026 - birthYear} years old");
