using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment06
{
    class FlatDiscount : Discount
    {
        private decimal flatAmount;
        public FlatDiscount(decimal amount)
        {
            this.flatAmount = amount;
            this.Name = "Flat Discount";
        }

        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return flatAmount * System.Math.Min(quantity, 1);
        }
    }
}
