using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TodoApp.ViewModel;
using TodoLib;

namespace TodoApp.Views
{
    /// <summary>
    /// Interaction logic for TodoListControl.xaml
    /// </summary>
    public partial class TodoListControl : UserControl
    {
        TodoListViewModel listVM;
        public TodoListControl()
        {
            listVM = new TodoListViewModel();
            DataContext = listVM;
            InitializeComponent();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void RaisePropertyChanged([CallerMemberName] string propertyName = null)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if(viewCalCal.SelectedDate is DateTime selDate)
            {
                viewResponceField.Content = listVM.Create(viewName.Text, viewDesc.Text, selDate);
                RaisePropertyChanged(viewResponceField.Name);
            }
            else
            {
                viewResponceField.Content = "Please Enter date.";
            }
        }
    }
}
