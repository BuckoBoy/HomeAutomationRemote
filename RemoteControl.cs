using System;

namespace HomeAutomationRemote
{
    public class RemoteControl
    {
        Command[] onCommands;
        Command[] offCommands;

        public void putDevice(int slot, Command on, Command off)
        {
            onCommands[slot] = on;
            offCommands[slot] = off;
        }

        public RemoteControl(int slotNum)
        {
            onCommands = new Command[slotNum];
            offCommands = new Command[slotNum];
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