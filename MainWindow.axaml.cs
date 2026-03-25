using Avalonia.Controls;
using Avalonia.Interactivity;

namespace HomeAutomationRemote;

public partial class MainWindow : Window
{
    RemoteControl remote = new RemoteControl(7);

    public MainWindow()
    {
        LivingRoomLight livingRoom = new LivingRoomLight();
        KitchenLight kitchen = new KitchenLight();
        BedroomLight bedroom = new BedroomLight();
        GarageDoor garage = new GarageDoor();
        CeilingFan fan = new CeilingFan();
        Heater heater = new Heater();
        Sprinkler sprinkler = new Sprinkler();

        LivingRoomLightOnCommand lrOn = new LivingRoomLightOnCommand(livingRoom);
        LivingRoomLightOffCommand lrOff = new LivingRoomLightOffCommand(livingRoom);
        remote.putDevice(0, lrOn, lrOff);

        KitchenLightOnCommand kitchenOn = new KitchenLightOnCommand(kitchen);
        KitchenLightOffCommand kitchenOff = new KitchenLightOffCommand(kitchen);
        remote.putDevice(1, kitchenOn, kitchenOff);

        BedroomLightOnCommand bedroomOn = new BedroomLightOnCommand(bedroom);
        BedroomLightOffCommand bedroomOff = new BedroomLightOffCommand(bedroom);
        remote.putDevice(2, bedroomOn, bedroomOff);

        GarageDoorOnCommand garageOn = new GarageDoorOnCommand(garage);
        GarageDoorOffCommand garageOff = new GarageDoorOffCommand(garage);
        remote.putDevice(3, garageOn, garageOff);

        CeilingFanOnCommand ceilingOn = new CeilingFanOnCommand(fan);
        CeilingFanOffCommand ceilingOff = new CeilingFanOffCommand(fan);
        remote.putDevice(4, ceilingOn, ceilingOff);

        HeaterOnCommand heaterOn = new HeaterOnCommand(heater);
        HeaterOffCommand heaterOff = new HeaterOffCommand(heater);
        remote.putDevice(5, heaterOn, heaterOff);

        SprinklerOnCommand sprinklerOn = new SprinklerOnCommand(sprinkler);
        SprinklerOffCommand sprinklerOff = new SprinklerOffCommand(sprinkler);
        remote.putDevice(6, sprinklerOn, sprinklerOff);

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