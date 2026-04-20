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
    /// Interaction logic for AddStudentPage.xaml
    /// </summary>
    public partial class AddStudentPage : Page
    {
        private readonly StudentContext dx = new();

        public AddStudentPage()
        {
            InitializeComponent();

            StudentComboBox.ItemsSource = dx.Students
                .OrderBy(s => s.Studentname)
                .ToList();

            CourseComboBox.ItemsSource = dx.Courses
                .OrderBy(c => c.Coursename)
                .ToList();

            GradeComboBox.SelectedIndex = 0;
        }

        public void QuackStudent(object sender, RoutedEventArgs e)
        {
            try
            {
                if (StudentComboBox.SelectedValue == null ||
                    CourseComboBox.SelectedValue == null ||
                    GradeComboBox.SelectedItem is not ComboBoxItem gradeItem)
                {
                    MessageBox.Show("Fill in all fields.");
                    return;
                }

                int studentId = (int)StudentComboBox.SelectedValue;
                string courseCode = CourseComboBox.SelectedValue.ToString();
                string grade = gradeItem.Content.ToString();

                bool exists = dx.Grades.Any(g =>
                    g.Studentid == studentId && g.Coursecode == courseCode);

                if (exists)
                {
                    MessageBox.Show("This duck is already registered in that course.");
                    return;
                }

                Grade newGrade = new Grade
                {
                    Studentid = studentId,
                    Coursecode = courseCode,
                    Grade1 = grade
                };

                dx.Grades.Add(newGrade);
                dx.SaveChanges();

                MessageBox.Show("Duck added to course.");
            }
            catch (Exception ex)
            {
                // debug msgbox
                MessageBox.Show(ex.ToString());
            }
        }

        public void GoBack(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new StudentsPage());
        }
    }
}
