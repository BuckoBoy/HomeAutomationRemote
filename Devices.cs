using System;

namespace HomeAutomationRemote
{
    public class LivingRoomLight
    {
        public void On() => Console.WriteLine("Living Room Light is ON");
        public void Off() => Console.WriteLine("Living Room Light is OFF");
    }

    public class LivingRoomLightOnCommand : Command
    {
        LivingRoomLight light;

        public LivingRoomLightOnCommand(LivingRoomLight light)
        {
            this.light = light;
        }
        public void execute()
        {
            light.On();
        }
    }

    public class LivingRoomLightOffCommand : Command
    {
        LivingRoomLight light;

        public LivingRoomLightOffCommand(LivingRoomLight light)
        {
            this.light = light;
        }
        public void execute()
        {
            light.Off();
        }
    }

    public class KitchenLight
    {
        public void On() => Console.WriteLine("Kitchen Light is ON");
        public void Off() => Console.WriteLine("Kitchen Light is OFF");
    }

    public class KitchenLightOnCommand : Command
    {
        KitchenLight light;

        public KitchenLightOnCommand(KitchenLight light)
        {
            this.light = light;
        }
        public void execute()
        {
            light.On();
        }
    }

    public class KitchenLightOffCommand : Command
    {
        KitchenLight light;

        public KitchenLightOffCommand(KitchenLight light)
        {
            this.light = light;
        }
        public void execute()
        {
            light.Off();
        }
    }

    public class BedroomLight
    {
        public void On() => Console.WriteLine("Bedroom Light is ON");
        public void Off() => Console.WriteLine("Bedroom Light is OFF");
    }

    public class BedroomLightOnCommand : Command
    {
        BedroomLight light;

        public BedroomLightOnCommand(BedroomLight light)
        {
            this.light = light;
        }
        public void execute()
        {
            light.On();
        }
    }

    public class BedroomLightOffCommand : Command
    {
        BedroomLight light;

        public BedroomLightOffCommand(BedroomLight light)
        {
            this.light = light;
        }
        public void execute()
        {
            light.Off();
        }
    }

    public class GarageDoor
    {
        public void On() => Console.WriteLine("Garage Door OPENED");
        public void Off() => Console.WriteLine("Garage Door CLOSED");
    }

    public class GarageDoorOnCommand : Command
    {
        GarageDoor door;

        public GarageDoorOnCommand(GarageDoor door)
        {
            this.door = door;
        }
        public void execute()
        {
            door.On();
        }
    }

    public class GarageDoorOffCommand : Command
    {
        GarageDoor door;

        public GarageDoorOffCommand(GarageDoor door)
        {
            this.door = door;
        }
        public void execute()
        {
            door.Off();
        }
    }

    public class CeilingFan
    {
        public void On() => Console.WriteLine("Ceiling Fan is ON");
        public void Off() => Console.WriteLine("Ceiling Fan is OFF");
    }

    public class CeilingFanOnCommand : Command
    {
        CeilingFan fan;

        public CeilingFanOnCommand(CeilingFan fan)
        {
            this.fan = fan;
        }
        public void execute()
        {
            fan.On();
        }
    }

    public class CeilingFanOffCommand : Command
    {
        CeilingFan fan;

        public CeilingFanOffCommand(CeilingFan fan)
        {
            this.fan = fan;
        }
        public void execute()
        {
            fan.Off();
        }
    }

    public class Heater
    {
        public void On() => Console.WriteLine("Heater is ON");
        public void Off() => Console.WriteLine("Heater is OFF");
    }

    public class HeaterOnCommand : Command
    {
        Heater heater;

        public HeaterOnCommand(Heater heater)
        {
            this.heater = heater;
        }
        public void execute()
        {
            heater.On();
        }
    }

    public class HeaterOffCommand : Command
    {
        Heater heater;

        public HeaterOffCommand(Heater heater)
        {
            this.heater = heater;
        }
        public void execute()
        {
            heater.Off();
        }
    }

    public class Sprinkler
    {
        public void On() => Console.WriteLine("Sprinkler is ON");
        public void Off() => Console.WriteLine("Sprinkler is OFF");
    }

    public class SprinklerOnCommand : Command
    {
        Sprinkler sprinkler;

        public SprinklerOnCommand(Sprinkler sprinkler)
        {
            this.sprinkler = sprinkler;
        }
        public void execute()
        {
            sprinkler.On();
        }
    }

    public class SprinklerOffCommand : Command
    {
        Sprinkler sprinkler;

        public SprinklerOffCommand(Sprinkler sprinkler)
        {
            this.sprinkler = sprinkler;
        }
        public void execute()
        {
            sprinkler.Off();
        }
    }
}