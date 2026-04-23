using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Brush = System.Drawing.Brush;
using Color = System.Drawing.Color;

namespace Task2;

public partial class HorseControl : UserControl
{
    private int _totalTime;
    private readonly Random _random;
    public HorseControl()
    {
        InitializeComponent();
        _random = new Random();
        SetHorseColor();
    }

    public void Start()
    {
        var newThread = new Thread(() =>
        {
            bool horseMoved = true;
            while (horseMoved)
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    if (HorseBar.Value < 100)
                    {
                        HorseBar.Value += _random.Next(1, 3);
                    }
                    else
                    {
                        horseMoved = false;
                    }
                });
                int pauseTime = _random.Next(50, 200);
                Thread.Sleep(pauseTime);
                
                _totalTime += pauseTime;
            }
            OnFinish();
        });
        newThread.Start();
    }

    private void OnFinish()
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            TimeBlock.Text = _totalTime.ToString() + " ms";
            PlaceBlock.Text = PlaceCounter.counter.ToString();
            PlaceCounter.counter++;
        });
    }
    
    // Ці смішні обмеження на ргб зроблені щоб кольори були коричневі і схожі на реальні кольори коня
    private void SetHorseColor()
    {
        byte r = (byte)_random.Next(40, 140);
        byte g = (byte)_random.Next(20, r);
        byte b = (byte)_random.Next(0, 40);
        
        HorseBar.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(r, g, b));
    }
}