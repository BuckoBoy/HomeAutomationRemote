using System;

namespace HomeAutomationRemote
{
    public class RemoteControl
    {
        Command[] onCommands;
        Command[] offCommands;
        LivingRoomLight livingRoom = new LivingRoomLight();
        KitchenLight kitchen = new KitchenLight();
        BedroomLight bedroom = new BedroomLight();
        GarageDoor garage = new GarageDoor();
        CeilingFan fan = new CeilingFan();
        Heater heater = new Heater();
        Sprinkler sprinkler = new Sprinkler();

        public void putDevice(int slot, Command on, Command off)
        {
            onCommands[slot] = on;
            offCommands[slot] = off;
        }

        public RemoteControl()
        {
            onCommands = new Command[7];
            offCommands = new Command[7];

            LivingRoomLightOnCommand lrOn = new LivingRoomLightOnCommand(livingRoom);
            LivingRoomLightOffCommand lrOff = new LivingRoomLightOffCommand(livingRoom);
            putDevice(0, lrOn, lrOff);

            KitchenLightOnCommand kitchenOn = new KitchenLightOnCommand(kitchen);
            KitchenLightOffCommand kitchenOff = new KitchenLightOffCommand(kitchen);
            putDevice(1, kitchenOn, kitchenOff);

            BedroomLightOnCommand bedroomOn = new BedroomLightOnCommand(bedroom);
            BedroomLightOffCommand bedroomOff = new BedroomLightOffCommand(bedroom);
            putDevice(2, bedroomOn, bedroomOff);

            GarageDoorOnCommand garageOn = new GarageDoorOnCommand(garage);
            GarageDoorOffCommand garageOff = new GarageDoorOffCommand(garage);
            putDevice(3, garageOn, garageOff);

            CeilingFanOnCommand ceilingOn = new CeilingFanOnCommand(fan);
            CeilingFanOffCommand ceilingOff = new CeilingFanOffCommand(fan);
            putDevice(4, ceilingOn, ceilingOff);

            HeaterOnCommand heaterOn = new HeaterOnCommand(heater);
            HeaterOffCommand heaterOff = new HeaterOffCommand(heater);
            putDevice(5, heaterOn, heaterOff);

            SprinklerOnCommand sprinklerOn = new SprinklerOnCommand(sprinkler);
            SprinklerOffCommand sprinklerOff = new SprinklerOffCommand(sprinkler);
            putDevice(6, sprinklerOn, sprinklerOff);
        }

        int lastSlot = -1;
        bool lastWasOn;

        public void PressOn(int slot)
        {
            lastSlot = slot;
            lastWasOn = false;

            onCommands[slot].execute();

            // switch (slot)
            // {
            //     case 0: livingRoom.On(); break;
            //     case 1: kitchen.On(); break;
            //     case 2: bedroom.On(); break;
            //     case 3: garage.On(); break;
            //     case 4: fan.On(); break;
            //     case 5: heater.On(); break;
            //     case 6: sprinkler.On(); break;
            // }
        }

        public void PressOff(int slot)
        {
            lastSlot = slot;
            lastWasOn = true;

            offCommands[slot].execute();

            // switch (slot)
            // {
            //     case 0: livingRoom.Off(); break;
            //     case 1: kitchen.Off(); break;
            //     case 2: bedroom.Off(); break;
            //     case 3: garage.Off(); break;
            //     case 4: fan.Off(); break;
            //     case 5: heater.Off(); break;
            //     case 6: sprinkler.Off(); break;
            // }
        }

        public void Undo()
        {
            if (lastSlot == -1) return;

            if (lastWasOn)
                PressOn(lastSlot);
            else
                PressOff(lastSlot);
        }
    }
}