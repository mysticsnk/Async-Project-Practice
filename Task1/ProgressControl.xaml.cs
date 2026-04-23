using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace AsyncProcessesPractice;

public partial class ProgressControl : UserControl
{
    private readonly ManualResetEventSlim _pauser;
    public ProgressControl()
    {
        InitializeComponent();
        SetRandomColor();
        _pauser = new ManualResetEventSlim(false);
        
        var newThread = new Thread(() =>
        {
            while (true)
            {
                _pauser.Wait();
                if (!ProgressOnTick()) break;
                Thread.Sleep(100);
            }
        });
        
        newThread.Start();
    }

    private bool ProgressOnTick()
    {
        bool progressMade = true;
        Application.Current.Dispatcher.Invoke(() =>
        {
            if (Bar.Value < 100)
            {
                Bar.Value++;
            }
            else
            {
                progressMade = false;
            }
        });
        return progressMade;
    }

    private void StartButton_OnClick(object sender, RoutedEventArgs e)
    {
        _pauser.Set();
    }

    private void StopButton_OnClick(object sender, RoutedEventArgs e)
    {
        _pauser.Reset();
    }

    public void SetRandomColor()
    {
        var rand = new Random();
        byte r = (byte)rand.Next(0, 255);
        byte g = (byte)rand.Next(0, 255);
        byte b = (byte)rand.Next(0, 255);
        Bar.Foreground = new SolidColorBrush(Color.FromRgb(r, g, b));
    }
}