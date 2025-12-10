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

namespace WpfApp3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void TasksList_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed)
                return;

            if (TasksList.SelectedItem is TaskItem task)
            {
                string text =
                    $"{task.Title}\n\n{task.Description}\n\n" +
                    $"Status: {task.Status}\n" +
                    $"Termin: {task.DueDate}";

                var data = new DataObject(DataFormats.UnicodeText, text);
                DragDrop.DoDragDrop(TasksList, data, DragDropEffects.Copy);
            }
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                System.Console.WriteLine("Escape pressed - closing window.");
            }
        }

        
    }
}