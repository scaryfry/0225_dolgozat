namespace Osztalyok_dolgozat
{
    public partial class MainPage : ContentPage
    {
        public List<Student> Students= [];
        public MainPage()
        {
            InitializeComponent();
            StudentsView.ItemsSource = Students;
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadData();
        }
        public void LoadData()
        {
            FileService.ReadStudentsFromCsv();
            Students.Clear();
            foreach(var student in FileService.Students)
            {
                Students.Add(student);
            }
        }

        private void DeleteButton_Clicked(object sender, EventArgs e)
        {
            var student = (Student)((Button)sender).BindingContext;

            FileService.Students.Remove(student);
            FileService.WriteStudentsFromCsv();

            LoadData();
        }

        private void EditButton_Clicked(object sender, EventArgs e)
        {
            var student = (Student)((Button)sender).BindingContext;
            Shell.Current.GoToAsync("Edit", new ShellNavigationQueryParameters {{ "Id", student.Id} });
        }

        private void AddButton_Clicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync("Edit");
        }
        private void RiportButton_Clicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync("Riport");
        }
    }
}
