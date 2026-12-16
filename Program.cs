#nullable disable
List<Tour> tours = [];
using StreamReader sr = new("../../../data/tours.csv");
_ = sr.ReadLine();
while (!sr.EndOfStream)
{
    string line = sr.ReadLine();
    tours.Add(new Tour(line));
}

//1
Console.WriteLine("1. feladat: Túrák száma: {0} db", tours.Count);
//2
Console.WriteLine("2. Feladat: Összes Résztvevő: {0} fő", tours.Sum(t => t.Participants));
//3
Console.WriteLine("3. Feladat: A leghosszab túra: ");
Console.WriteLine(tours.MaxBy(t => t.Distance_km));
//4
Console.WriteLine("4. Feladat: A túrák átlagos hossza: {0:N2}", tours.Average(t => t.Distance_km));
//5
bool volt = tours.Any(t => t.Participants > 30);
if (volt)
{
    Console.WriteLine("5. Feladat: Volt olyan túra, amelyen több mint 30 fő vett részt");
}
else
{
    Console.WriteLine("5. Feladat: Nem volt olyan túra, amelyen több mint 30 fő vett részt");
}
//6
Console.WriteLine("6. Feladat: A legfeljebb 10km-es túrák: ");
foreach (var tour in tours.Where(t => t.Distance_km <= 10.0).OrderBy(t => t.Distance_km))
{
    Console.WriteLine("{0}: {1}km", tour.Name, tour.Distance_km);
}
//7
Console.WriteLine("7. Feladat: A hegységenkénti túrák száma: ");
foreach(var tour in tours.GroupBy(t => t.Mountain).OrderByDescending(t=>t.Count()).ThenBy(t=>t.Key))
{   
    Console.WriteLine("{0}: {1}db", tour.Key, tour.Count());
}
//8
Console.WriteLine("8. Feladat: A hegységenkénti résztvevők száma: ");
foreach (var tour in tours.GroupBy(t => t.Mountain).OrderByDescending(t=>t.Sum(t=>t.Participants)))
{
    Console.WriteLine("{0}: {1} fő", tour.Key, tour.Sum(t=>t.Participants));
}
//9
//Console.WriteLine("9. Feladat: Túravezetőként a leghosszabb túra: ");
//undorito megoldas incase nem tudom megcsinalni rendesen
//foreach(var Group in tours.GroupBy(t => t.Leader))
//{
//    foreach(var tour in Group)
//    {
//        var item = Group.MaxBy(t => t.Distance_km);
//        Console.WriteLine("{0}: {1} ({2} km)", item.Leader, item.Name, item.Distance_km);
//        break;
//    }
//}
//sikerult xddd
Console.WriteLine("9. Feladat: Túravezetőként a leghosszabb túra: ");
foreach (var tour in tours.GroupBy(t => t.Leader).Select(t=>t.MaxBy(t=>t.Distance_km)))
{
    Console.WriteLine("{0}: {1} ({2} km)", tour.Leader, tour.Name, tour.Distance_km);
}