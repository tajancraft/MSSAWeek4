using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment4._3._1
{
    public class Customer
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int UnitsConsumed { get; set; }

        public Customer(string id, string name, int unitsConsumed)
        {
            Id = id;
            Name = name;
            UnitsConsumed = unitsConsumed;
        }
    }
}
