using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Assignment3
{
    /// <summary>
    /// Interaction logic for StudentsPage.xaml
    /// </summary>
    public partial class StudentsPage : Page
    {
        private readonly StudentContext dx = new();
        public StudentsPage()
        {
            InitializeComponent();
            LoadData();
        }

        public void LoadData()
        {
            StudentDataGrid.ItemsSource = dx.Students.Where(s => s.Grades.Any()).ToList();

            // put courses into combo box
            CoursesComboBox.ItemsSource = dx.Courses
                .OrderBy(c => c.Coursename)
                .ToList();
        }

        public void QuackSearch(object sender, RoutedEventArgs e)
        {
            string search = SearchBox.Text.ToLower();

            if (string.IsNullOrWhiteSpace(search))
            {
                StudentDataGrid.ItemsSource = dx.Students
                    .Where(s => s.Grades.Any())
                    .ToList();
                return;
            }

            StudentDataGrid.ItemsSource = dx.Students
                .Where(s => s.Studentname
                    .ToLower()
                    .Contains(search))
                .ToList();
        }

        private List<string> GetGrades(string grade)
        {
            return grade switch
            {
                "A" => new List<string> { "A" },
                "B" => new List<string> { "A", "B" },
                "C" => new List<string> { "A", "B", "C" },
                "D" => new List<string> { "A", "B", "C", "D" },
                "F" => new List<string> { "F" },
                "Any Grade" => new List<string> { "A", "B", "C", "D", "F" },
                _ => new List<string>()
            };
        }

        public void QuackGrade(object sender, RoutedEventArgs e)
        {
            if (GradesComboBox.SelectedItem is not ComboBoxItem item)
                return;

            string grade = item.Content.ToString();
            var validGrades = GetGrades(grade);

            if (validGrades == null || validGrades.Count == 0)
                return;

            //MessageBox.Show($"Selected grade: '{grade}'");
            //Random r = new Random();

            StudentDataGrid.ItemsSource = dx.Grades
                .Where(g => validGrades.Contains(g.Grade1))
                .Select(g => new
                {
                    g.Student.Id,
                    g.Student.Studentname,
                    g.Student.Studentage,
                    Course = g.CoursecodeNavigation.Coursename,
                    Grade = g.Grade1,
                    //Quacks = (int) (r.NextDouble() * 1000)
                })
                .ToList();
        }

        public void QuackCourse(object sender, RoutedEventArgs e)
        {
            if (CoursesComboBox.SelectedItem is not Course course)
                return;

            StudentDataGrid.ItemsSource = dx.Grades
                .Where(g => g.Coursecode == course.Coursecode)
                .Select(g => new
                {
                    g.Student.Id,
                    g.Student.Studentname,
                    g.Student.Studentage,
                    Course = g.CoursecodeNavigation.Coursename,
                    Grade = g.Grade1
                })
                .ToList();
        }

        // ---

        public void QuackStudent(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AddStudentPage());
        }

        public void HonkStudent(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new RemoveStudentPage());
        }
    }
}
