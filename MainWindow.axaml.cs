using Avalonia.Controls;
using Avalonia.Interactivity;

namespace HomeAutomationRemote;

public partial class MainWindow : Window
{
    RemoteControl remote = new RemoteControl();

    public MainWindow()
    {
        InitializeComponent();

        On0.Click += (_,__) => remote.PressOn(0);
        Off0.Click += (_,__) => remote.PressOff(0);

        On1.Click += (_,__) => remote.PressOn(1);
        Off1.Click += (_,__) => remote.PressOff(1);

        On2.Click += (_,__) => remote.PressOn(2);
        Off2.Click += (_,__) => remote.PressOff(2);

        On3.Click += (_,__) => remote.PressOn(3);
        Off3.Click += (_,__) => remote.PressOff(3);

        On4.Click += (_,__) => remote.PressOn(4);
        Off4.Click += (_,__) => remote.PressOff(4);

        On5.Click += (_,__) => remote.PressOn(5);
        Off5.Click += (_,__) => remote.PressOff(5);

        On6.Click += (_,__) => remote.PressOn(6);
        Off6.Click += (_,__) => remote.PressOff(6);

        UndoButton.Click += UndoPressed;
    }

    private void UndoPressed(object? sender, RoutedEventArgs e)
    {
        remote.Undo();
    }
}