// See https://aka.ms/new-console-template for more information
using FacadeDesignPattern;

Console.WriteLine("----------------------CLIENT ORDERS FOR PIZZA----------------------------\n");

var facadeForClient = new RestaurantFacade();
facadeForClient.GetNonVegPizza();
facadeForClient.GetVegPizza();

Console.WriteLine("\n----------------------CLIENT ORDERS FOR BREAD----------------------------\n");

facadeForClient.GetGarlicBread();
facadeForClient.GetCheesyGarlicBread();