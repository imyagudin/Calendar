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

namespace Calendar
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
    }
    public partial class AddNoteWindow : Window
    {
        public string NoteText { get; private set; }

        public AddNoteWindow(DateTime date)
        {
            InitializeComponent();
            Title = $"Заметка на {date:dd.MM.yyyy}";
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            NoteText = NoteBox.Text;
            DialogResult = true;
            Close();
        }
    }
}