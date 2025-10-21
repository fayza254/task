using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using T_Management.data;
using T_Management.model;

namespace T_Management
{
    /// <summary>
    /// Interaction logic for Employee.xaml
    /// </summary>
    public partial class Employee : Window
    {
        private Context context = new Context();
        private int currentUserId;
        private string currentUserName;
        private Tasks selectedTask;

        public Employee(int userId, string userName)
        {
            InitializeComponent();
            currentUserId = userId;
            currentUserName = userName;
            txtCurrentEmployee.Text = userName;
            LoadTasks();
        }

        private void LoadTasks()
        {
            var employeeTasks = context.Tasks.Where(t => t.id_user == currentUserId).ToList();

            if (!employeeTasks.Any())
            {

                var noTasksMessage = new TextBlock
                {
                    Text = "No tasks assigned to you yet.",
                    FontSize = 16,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };


                PendingTasksDataGrid.ItemsSource = null;
                CompletedTasksDataGrid.ItemsSource = null;

                var grid = PendingTasksDataGrid.Parent as StackPanel;
                if (grid != null)
                {
                    grid.Children.Add(noTasksMessage);
                }
            }
            else
            {
                var pendingTasks = employeeTasks.Where(t => t.Tstatus != "Completed").ToList();
                PendingTasksDataGrid.ItemsSource = pendingTasks;

                var completedTasks = employeeTasks.Where(t => t.Tstatus == "Completed").ToList();
                CompletedTasksDataGrid.ItemsSource = completedTasks;
            }

            selectedTask = null;
            SelectedTaskIdText.Text = "-";
            SaveButton.IsEnabled = false;
        }

        private void PendingTasksDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedTask = PendingTasksDataGrid.SelectedItem as Tasks;
            if (selectedTask != null)
            {
                SelectedTaskIdText.Text = selectedTask.TID.ToString();
                SetComboBoxStatus(selectedTask.Tstatus);
                SaveButton.IsEnabled = true;
            }
            else
            {
                SelectedTaskIdText.Text = "-";
                SaveButton.IsEnabled = false;
            }
        }

        private void SetComboBoxStatus(string status)
        {
            foreach (ComboBoxItem item in StatusComboBox.Items)
            {
                if (item.Content.ToString() == status)
                {
                    StatusComboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void StatusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (selectedTask != null && StatusComboBox.SelectedItem != null)
            {
                string newStatus = (StatusComboBox.SelectedItem as ComboBoxItem).Content.ToString();
                if (selectedTask.Tstatus != newStatus)
                {
                    SaveButton.IsEnabled = true;
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedTask != null && StatusComboBox.SelectedItem != null)
            {
                string newStatus = (StatusComboBox.SelectedItem as ComboBoxItem).Content.ToString();

                var dbTask = context.Tasks.FirstOrDefault(t => t.TID == selectedTask.TID);
                if (dbTask != null)
                {
                    dbTask.Tstatus = newStatus;
                    context.SaveChanges();
                }

                MessageBox.Show($"Task {selectedTask.TID} status updated to {newStatus}", "Success",
                              MessageBoxButton.OK, MessageBoxImage.Information);

                LoadTasks();
            }
        }
    }
}
