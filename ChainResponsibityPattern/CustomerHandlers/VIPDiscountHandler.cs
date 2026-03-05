using ChainResponsibityPattern.Handlers;
using ChainResponsibityPattern.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChainResponsibityPattern.CustomerHandlers
{
    public class VIPDiscountHandler : DiscountHandler
    {
        public override decimal CalculateDiscount(Customer customer, decimal orderTotal)
        {
            if (customer.Type == CustomerType.IsViP)
                return orderTotal * 0.8m; // 20% Discount

            return _nextHandler?.CalculateDiscount(customer, orderTotal)??orderTotal;
        }
    }

    public class RegularDiscountHandler : DiscountHandler
    {
        public override decimal CalculateDiscount(Customer customer, decimal orderTotal)
        {
            if (customer.Type== CustomerType.IsRegular)
            {
                return orderTotal * 0.9m; // 10% discount
            }

            return _nextHandler?.CalculateDiscount(customer, orderTotal) ?? orderTotal;
        }
    }


    public class NewCustomerDiscountHandler : DiscountHandler
    {
        public override decimal CalculateDiscount(Customer customer, decimal orderTotal)
        {
            if (customer.Type == CustomerType.IsNew)
            {
                return orderTotal * 0.95m; // 5% discount
            }

            return _nextHandler?.CalculateDiscount(customer, orderTotal) ?? orderTotal;
        }
    }


    public class NoDiscountHandler : DiscountHandler
    {
        public override decimal CalculateDiscount(Customer customer, decimal orderTotal)
        {
            return orderTotal; // no discount
        }
    }
}
