using System;

namespace DeviceMonitor
{
    class TemperatureModule
    {

        public static void Main(string[] args)
        {
            Console.WriteLine("Temperature Module Started...");
            VibrationModule.RunVibrationCheck();
        }
    }
    class VibrationModule
    {
        public static void RunVibrationCheck()
        {
            Console.WriteLine("Running vibration diagnostics...");
        }
    }
}
