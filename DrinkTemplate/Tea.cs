using System;

namespace ADP_HW07.DrinkTemplate
{
    public class Tea : Beverage
    {
        private readonly bool _hasTeaLeaves;
        public Tea(bool hasTeaLeaves = true) { _hasTeaLeaves = hasTeaLeaves; }
        protected override bool Brew()
        {
            if (!_hasTeaLeaves) return false;
            Console.WriteLine("Brewing tea");
            return true;
        }
        protected override void AddCondiments() => Console.WriteLine("Adding lemon");
    }
}