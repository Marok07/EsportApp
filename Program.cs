using EsportApp;

List<Jatekos> jatekosok = new List<Jatekos>();
foreach (var line in File.ReadAllLines("jatekosok.txt").Skip(1))
{
    string[] data = line.Split('|');
    jatekosok.Add(new Jatekos(data[0], data[1], data[2], data[3], int.Parse(data[4]), int.Parse(data[5]), bool.Parse(data[6])));
}
Console.WriteLine($"Beolvasott játékosok száma: {jatekosok.Count()} fő");

Console.WriteLine("\n1. Szűrés és egyedi értékek");
var szurtek = jatekosok.Select(x => x).Where(x => x.Aktiv == true && x.Pontszam >= 2500);
Console.WriteLine($"Aktív, legalább 2500 pontos játékosok: {szurtek.Count()} fő");
var games = jatekosok.Select(x => x.Jatek).Distinct();
Console.WriteLine($"Versenyben szereplő játékok: {string.Join(", ", games)}");
//int ctr = 0;
/*
foreach(string game in games)
{
    if (ctr == games.Count()-1)
    {
        Console.Write(game + "\n");
    }
    else Console.Write(game + ", ");
    ctr++;
}*/

Console.WriteLine("\n2. Top 3 ranglista pontszám szerint:");
var top3 = jatekosok.Select(x => x).OrderByDescending(x => x.Pontszam).Take(3);
foreach(var player in top3)
{
Console.WriteLine(player);
}

Console.WriteLine("\n3. Aggregációs statisztikák:");
Console.WriteLine($"Összes győzelem a bajnokságban: {jatekosok.Sum(x => x.Gyozelmek)} db");
Console.WriteLine($"Átlagos pontszám: {Math.Round(jatekosok.Average(x => x.Pontszam), 1)} pont");
Console.WriteLine($"Legmagasabb pontszám: {jatekosok.Max(x => x.Pontszam)} pont");
Console.WriteLine($"Legalacsonyabb pontszám: {jatekosok.Min(x => x.Pontszam)} pont");




