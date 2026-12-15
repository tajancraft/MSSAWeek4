using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment4._3._1
{
    public class ElecBill
    {
        const double rate1 = 1.20;
        const double rate2 = 1.50;
        const double rate3 = 1.80;
        const double rate4 = 2.00;

        const double surchargeRate = 0.15;
        const double surchargeLimit = 400.00;
        public Customer customer { get; set; }
        public double Rate { get; }
        public double Amount { get; }
        public double Surcharge { get; }
        public double NetAmount { get; }

        public ElecBill(Customer customer)
        {
            this.customer = customer;
            Rate = CalculateRate(customer.UnitsConsumed);
            Amount = Rate * customer.UnitsConsumed;
            Surcharge = Amount > surchargeLimit ? Amount * surchargeRate : 0.0;
            NetAmount = Amount + Surcharge;
        }

        public double CalculateRate(int unitsConsumed)
        {
            if (unitsConsumed < 200) return rate1;
            if (unitsConsumed < 400) return rate2;
            if (unitsConsumed < 600) return rate3;
            return rate4;
        }

        public void DisplayBill()
        {
            Console.WriteLine($"Customer ID : {customer.Id}");
            Console.WriteLine($"Customer Name : {customer.Name}");
            Console.WriteLine($"Unit Consumed : {customer.UnitsConsumed}");
            Console.WriteLine($"Amount Charges @ ${Rate:F2} per unit : {Amount:F2}");
            Console.WriteLine($"Surcharge Amount : {Surcharge:F2}");
            Console.WriteLine($"Net Amount Paid By the Customer : {NetAmount:F2}");
        }
    }
}
