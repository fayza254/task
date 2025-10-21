using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Interaction logic for Manager.xaml
    /// </summary>
    public partial class Manager : Window
    {
        private Context context = new Context();
        private ObservableCollection<Tasks> tasks = new ObservableCollection<Tasks>();
        private List<Users> employees = new List<Users>();

        public Manager()
        {
            InitializeComponent();
            LoadEmployees();
            LoadTasks();
            dgTasks.ItemsSource = tasks;
            Label taskIdLabel = FindName("lblTaskId") as Label;
            if (taskIdLabel != null)
                taskIdLabel.Visibility = Visibility.Collapsed;
        }

        private void LoadEmployees()
        {
            employees = context.Users.Where(u => u.Urole == "Employee").ToList();
            cmbEmployees.ItemsSource = employees;
            if (employees.Count > 0)
                cmbEmployees.SelectedIndex = 0;
        }

        private void LoadTasks()
        {
            tasks.Clear();
            var dbTasks = context.Tasks.ToList();
            foreach (var task in dbTasks)
            {
                task.EmployeeName = context.Users.FirstOrDefault(u => u.UID == task.id_user)?.Uname ?? "Unknown";
                tasks.Add(task);
            }
            dgTasks.Items.Refresh();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtDescription.Text) || cmbEmployees.SelectedItem == null)
            {
                MessageBox.Show("Please fill all fields and select an employee");
                return;
            }

            var selectedEmployee = (Users)cmbEmployees.SelectedItem;

            var newTask = new Tasks
            {

                Title = txtTitle.Text,
                Tdes = txtDescription.Text,
                Tstatus = ((ComboBoxItem)cmbStatus.SelectedItem).Content.ToString(),
                Tdate = DateTime.Now,
                id_user = selectedEmployee.UID,
                EmployeeName = selectedEmployee.Uname
            };

            try
            {
                context.Tasks.Add(newTask);
                context.SaveChanges();


                tasks.Add(newTask);
                ClearInputs();
                MessageBox.Show("Task added successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding task: {ex.Message}");
            }
        }


      
        private void dgTasks_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgTasks.SelectedItem is Tasks selectedTask)
            {

                txtTitle.Text = selectedTask.Title;
                txtDescription.Text = selectedTask.Tdes;

                foreach (ComboBoxItem item in cmbStatus.Items)
                {
                    if (item.Content.ToString() == selectedTask.Tstatus)
                    {
                        cmbStatus.SelectedItem = item;
                        break;
                    }
                }

                var employee = employees.FirstOrDefault(emp => emp.UID == selectedTask.id_user);
                if (employee != null)
                {
                    cmbEmployees.SelectedItem = employee;
                }
            }
        }

        private void ClearInputs()
        {
            txtTitle.Clear();
            txtDescription.Clear();
            cmbStatus.SelectedIndex = 0;
            if (employees.Count > 0)
                cmbEmployees.SelectedIndex = 0;
            dgTasks.SelectedItem = null;
        }

    }
}
