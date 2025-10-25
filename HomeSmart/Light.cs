using System;

namespace ADP_HW07.HomeSmart
{
    public class Light
    {
        public string Location { get; }
        public bool IsOn { get; private set; }
        public Light(string location) { Location = location; }
        public void On() { IsOn = true; Console.WriteLine($"Light [{Location}] ON"); }
        public void Off() { IsOn = false; Console.WriteLine($"Light [{Location}] OFF"); }
    }
}
