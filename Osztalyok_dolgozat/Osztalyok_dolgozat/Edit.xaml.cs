using System.Threading.Tasks;

namespace Osztalyok_dolgozat;

public partial class Edit : ContentPage, IQueryAttributable
{
	private Student student;
	public Edit()
	{
		InitializeComponent();
	}
	public void ApplyQueryAttributes(IDictionary<string, object> query) 
	{
		query.TryGetValue("Id", out var idobject);
		var id = (int)(idobject ?? 0);

		if (id == 0)
		{
			student = new Student { Id = 0, Nev = "Új tanuló", Nem = "Férfi", Magassag_cm = 180, Testsuly_kg = 60, Osztaly = "A" };
		}
		else
		{
			student = FileService.Students.Single(x => x.Id == id);
		}
		NameEntry.Text = student.Nev;
		GenderEntry.Text = student.Nem;
		HeightEntry.Text = student.Magassag_cm.ToString();
		WeightEntry.Text = student.Testsuly_kg.ToString();
		ClassEntry.Text = student.Osztaly;
	}

    private async void Save_Clicked(object sender, EventArgs e)
    {
		student.Nev = NameEntry.Text;
		student.Nem = GenderEntry.Text;
		student.Magassag_cm = int.Parse(HeightEntry.Text);
		student.Testsuly_kg = decimal.Parse(WeightEntry.Text.Replace(".", ","));
		student.Osztaly = ClassEntry.Text;

        if (student.Id == 0)
        {
            student.Id = FileService.Students.Count > 0 ? FileService.Students.Max(s => s.Id) + 1 : 1;
            FileService.Students.Add(student);
        }
		FileService.WriteStudentsFromCsv();

		Shell.Current.GoToAsync("Main");
    }
}