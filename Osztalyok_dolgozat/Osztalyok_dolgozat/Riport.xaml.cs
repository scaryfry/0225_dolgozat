namespace Osztalyok_dolgozat;

public partial class Riport : ContentPage
{
	public List<Student> Students = [];
	public Riport()
	{
		InitializeComponent();
	}
	protected override void OnAppearing()
	{
		base.OnAppearing();
		LoadData();
		LoadReports();
	}
	public void LoadData()
	{
		FileService.ReadStudentsFromCsv();
		foreach (var student in FileService.Students)
		{
			Students.Add(student);
		}
	}
	public void LoadReports()
	{
		var avgWeight = Students.Average(x => x.Testsuly_kg);
		var avgeight = Students.Average(x => x.Magassag_cm);
		var maxHeightGirl = Students.Where(x => x.Nem == "Nõ").MaxBy(x => x.Magassag_cm);
        var hevaviestBoy = Students.Where(x => x.Nem == "Férfi").MaxBy(x => x.Testsuly_kg);

        AvarageWeight.Text = avgWeight.ToString();
		AvarageHeight.Text = maxHeightGirl.ToString();
        HighestGirl.Text = maxHeightGirl.Nev.ToString();
		HeaviestBoy.Text = hevaviestBoy.Nev.ToString();
    }
}