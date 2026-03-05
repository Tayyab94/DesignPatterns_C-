using ChainResponsibityPattern.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChainResponsibityPattern.Handlers
{
    public abstract class DiscountHandler
    {
        protected DiscountHandler _nextHandler;

        public DiscountHandler SetNextHandler(DiscountHandler nextHandler)
        {
            _nextHandler = nextHandler;
            return this;
        }

        public abstract decimal CalculateDiscount(Customer customer, decimal orderTotal);
    }
}
