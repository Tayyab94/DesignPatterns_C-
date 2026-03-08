using FacadeDesignPattern.Interfaces;
using FacadeDesignPattern.Repos;
using System;
using System.Collections.Generic;
using System.Text;

namespace FacadeDesignPattern
{
    public class RestaurantFacade
    {
        private IPizza _PizzaProvider;
        private IBread _BreadProvider;

        public RestaurantFacade()
        {
            _PizzaProvider = new PizzaProvider();
            _BreadProvider = new BreadProvider();
        }

        public void GetNonVegPizza()
        {
            _PizzaProvider.GetNonVegPize();
        }

        public void GetVegPizza()
        {
            _PizzaProvider.GetVegPize();
        }

        public void GetGarlicBread()
        {
            _BreadProvider.GetGarlicBread();
        }

        public void GetCheesyGarlicBread()
        {
            _BreadProvider.GetCheesyGarlicBread();
        }
    }


}
