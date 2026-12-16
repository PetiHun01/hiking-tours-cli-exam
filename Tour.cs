using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
internal class Tour
  {
    string name;
    string mountain;
    DateTime date;
    double distance_km;
    int height_m;
    int participants;
    string leader;

    public override string ToString()
    {
        return $"Vezető: {leader} | {name} - {mountain} - {date.ToShortDateString()} | Távolság: {distance_km}km - Magasság: {height_m}m - Résztvevők száma: {participants}";
    }
    public Tour(string line)
    {
        var parts = line.Split(',');
        
        name = parts[0];
        mountain = parts[1];
        date = DateTime.Parse(parts[2]);
        distance_km = double.Parse(parts[3], CultureInfo.InvariantCulture);
        height_m = int.Parse(parts[4]);
        participants = int.Parse(parts[5]);
        leader = parts[6];
    }

    public string Name { get => name; set => name = value; }
    public string Mountain { get => mountain; set => mountain = value; }
    public DateTime Date { get => date; set => date = value; }
    public double Distance_km { get => distance_km; set => distance_km = value; }
    public int Height_m { get => height_m; set => height_m = value; }
    public int Participants { get => participants; set => participants = value; }
    public string Leader { get => leader; set => leader = value; }
}