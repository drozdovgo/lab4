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

namespace lab4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private TextBox currentActiveTextBox;

        public MainWindow()
        {
            InitializeComponent();
            currentActiveTextBox = LeftMain;
            SetActiveStyle(currentActiveTextBox);

        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            var textBox = sender as TextBox;
            if (textBox != null && textBox != currentActiveTextBox)
            {
                if (currentActiveTextBox.Name.Contains("Main"))
                    currentActiveTextBox.Style = (Style)Resources["LargeTextStyle"];
                else
                    currentActiveTextBox.Style = (Style)Resources["SmallTextStyle"];

                currentActiveTextBox = textBox;
                SetActiveStyle(currentActiveTextBox);
            }
        }

        private void SetActiveStyle(TextBox textBox)
        {
            textBox.Style = (Style)Resources["ActiveTextStyle"];
        }
    }
}
