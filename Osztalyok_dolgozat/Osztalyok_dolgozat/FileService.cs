namespace Osztalyok_dolgozat;

public class FileService
{
    public static string TanulokPath = "0.csv";
    public static List<Student> Students = [];

    public static void ReadStudentsFromCsv()
    {
        var lines = File.ReadAllLines(TanulokPath);
        Students.Clear();
        foreach (var line in lines.Skip(1))
        {
            var parts = line.Split(',');
            var student = new Student()
            {
                Id = int.Parse(parts[0]),
                Nev = parts[1],
                Nem = parts[2],
                Magassag_cm = int.Parse(parts[3]),
                Testsuly_kg = decimal.Parse(parts[4].Replace(".", ",")),
                Osztaly = parts[5]
            };
            Students.Add(student);
        }
    }
    public static void WriteStudentsFromCsv()
    {
        var lines = new List<string>();
        foreach (var line in Students) 
        {
            lines.Add($"{line.Id},{line.Nev},{line.Nem},{line.Magassag_cm},{line.Testsuly_kg},{line.Osztaly}");
        }
        File.WriteAllLines(TanulokPath, lines);
    }
}
