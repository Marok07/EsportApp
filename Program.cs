using EsportApp;

List<Jatekos> jatekosok = new List<Jatekos>;
foreach (var line in File.ReadAllLines("jatekosok.txt").Skip(1))
{
    string[] data = line.Split('|');
    jatekosok.Add(new Jatekos(data[0], data[1], data[2], data[3], int.Parse(data[4]), int.Parse(data[5]), bool.Parse(data[6])));
}