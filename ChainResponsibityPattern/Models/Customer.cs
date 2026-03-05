using System;
using System.Collections.Generic;
using System.Text;

namespace ChainResponsibityPattern.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal OrderTotal { get; set; }
        public CustomerType Type { get; set; }
    }

    public enum CustomerType
    {
        IsViP,
        IsRegular,
        IsNew,
        IsWalking
    }
}
