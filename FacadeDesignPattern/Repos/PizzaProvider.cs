using FacadeDesignPattern.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace FacadeDesignPattern.Repos
{
    public class PizzaProvider : IPizza
    {
        public void GetNonVegPize()
        {
            GetNonVegToppings();
            Console.WriteLine("Getting Non Veg Pizza.");
        }

        public void GetVegPize()
        {
            Console.WriteLine("Getting Veg Pizza.");
        }

        private void GetNonVegToppings()
        {
            Console.WriteLine("Getting Non Veg Pizza Toppings.");
        }
    }
}
