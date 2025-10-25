using System;
namespace ADP_HW07.DrinkTemplate
{
    public class HotChocolate : Beverage
    {
        protected override void Brew() => Console.WriteLine("Dissolving cocoa powder...");
        protected override void AddCondiments() => Console.WriteLine("Adding Waffles...");
        protected override bool CustomerWantsCondiments() => true;
    }
}
