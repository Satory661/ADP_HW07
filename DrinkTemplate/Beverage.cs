using System;

namespace ADP_HW07.DrinkTemplate
{
    public abstract class Beverage
    {
        public void PrepareRecipe()
        {
            BoilWater();
            Brew();
            PourInCup();
            if (CustomerWantsCondiments())
                AddCondiments();
        }

        private void BoilWater() => Console.WriteLine("Boiling water...");
        private void PourInCup() => Console.WriteLine("Pouring into the cup...");

        protected abstract void Brew();
        protected abstract void AddCondiments();

        protected virtual bool CustomerWantsCondiments()
        {
            Console.Write("Add supplements? (y/n): ");
            var ans = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
            return ans == "y" || ans == "yes" || ans == "daS";
        }
    }
}
