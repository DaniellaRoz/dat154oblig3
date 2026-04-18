using System;
using System.Collections.Generic;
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
    /// Interaction logic for RemoveStudentPage.xaml
    /// </summary>
    public partial class RemoveStudentPage : Page
    {
        private readonly StudentContext dx = new();

        public RemoveStudentPage()
        {
            InitializeComponent();

            StudentComboBox.ItemsSource = dx.Students
                .OrderBy(s => s.Studentname)
                .ToList();

            CourseComboBox.ItemsSource = dx.Courses
                .OrderBy(c => c.Coursename)
                .ToList();
        }

        public void HonkStudent(object sender, RoutedEventArgs e)
        {
            if (StudentComboBox.SelectedValue == null ||
                CourseComboBox.SelectedValue == null)
            {
                MessageBox.Show("Select both student and course.");
                return;
            }

            int studentId = (int)StudentComboBox.SelectedValue;
            string courseCode = CourseComboBox.SelectedValue.ToString();

            var gradeRow = dx.Grades.FirstOrDefault(g =>
                g.Studentid == studentId && g.Coursecode == courseCode);

            if (gradeRow == null)
            {
                MessageBox.Show("This student is not registered in that course.");
                return;
            }

            dx.Grades.Remove(gradeRow);
            dx.SaveChanges();

            MessageBox.Show("Student removed from course.");
        }

        public void GoBack(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new StudentsPage());
        }
    }
}
