using System;

namespace ADP_HW07.HomeSmart
{
    public class Door
    {
        public string Location { get; }
        public bool IsOpen { get; private set; }
        public Door(string location) { Location = location; }
        public void Open() { IsOpen = true; Console.WriteLine($"DOOOR [{Location}] OPEN"); }
        public void Close() { IsOpen = false; Console.WriteLine($"DOOOR [{Location}] closed"); }
    }
}
