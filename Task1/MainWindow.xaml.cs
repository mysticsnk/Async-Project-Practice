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

namespace AsyncProcessesPractice;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        
    }

    private void BarAmountButton_OnClick(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(BarAmountTextBox.Text, out int barAmount))
        {
            return;
        }
        
        if (barAmount != 0)
        {
            MainPanel.Children.Remove(InputSection);
        }

        for (int i = 0; i < barAmount; i++)
        {
            var progressControl = new ProgressControl();
            progressControl.Height = MainPanel.Height / barAmount;
            MainPanel.Children.Add(progressControl);
        }
    }
}