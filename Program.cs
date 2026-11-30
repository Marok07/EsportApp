using EsportApp;

List<Jatekos> jatekosok = new List<Jatekos>();
foreach (var line in File.ReadAllLines("jatekosok.txt").Skip(1))
{
    string[] data = line.Split('|');
    jatekosok.Add(new Jatekos(data[0], data[1], data[2], data[3], int.Parse(data[4]), int.Parse(data[5]), bool.Parse(data[6])));
}
Console.WriteLine($"Beolvasott játékosok száma: {jatekosok.Count()} fő");

Console.WriteLine("Szűrés és egyedi értékek");
var szurtek = jatekosok.Select(x => x).Where(x => x.Aktiv == true && x.Pontszam >= 2500);
Console.WriteLine($"Aktív, legalább 2500 pontos játékosok: {szurtek.Count()} fő");
var games = jatekosok.Select(x => x.Jatek).Distinct();
Console.Write("Versenyben szereplő játékok: ");
int ctr = 0;
foreach(string game in games)
{
    if (ctr == games.Count()-1)
    {
        Console.Write(game + "\n");
    }
    else Console.Write(game + ", ");
    ctr++;
}
