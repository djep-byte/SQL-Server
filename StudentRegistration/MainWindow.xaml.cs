using System;
using System.Windows;
using StudentRegistration.Repositories;

namespace StudentRegistration
{
    public partial class MainWindow : Window
    {
        private readonly StudentRepository repository =
            new StudentRepository();

        public MainWindow()
        {
            InitializeComponent();

            RefreshButton.Click += RefreshButton_Click;

            LoadStudents();
        }

        private void LoadStudents()
        {
            try
            {
                var students = repository.GetAllStudents();

                StudentsDataGrid.ItemsSource = students;

                TotalStudentsText.Text = students.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load student data.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        private void RefreshButton_Click(
            object sender, RoutedEventArgs e)
        {
            LoadStudents();
        }
    }
}