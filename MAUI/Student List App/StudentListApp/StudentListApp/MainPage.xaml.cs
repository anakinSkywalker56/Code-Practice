using System.Collections.ObjectModel;
using StudentListApp.Model;

namespace StudentListApp
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<Student> Students { get; set; } = new ();
        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
        }
        public void RemoveStudent(Student student) { 
            Students.Remove(student);
        }
        private async void AddStudent(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(StudentName.Text) || string.IsNullOrWhiteSpace(StudentCourse.Text)) {
                await DisplayAlert("Error", "Please complete all fields", "OK");
                return;
            }

            Students.Add(new Student
            {
                Name = StudentName.Text,
                Course = StudentCourse.Text,
            });

            StudentName.Text = string.Empty;
            StudentCourse.Text = string.Empty;
        }

            
    }
}
