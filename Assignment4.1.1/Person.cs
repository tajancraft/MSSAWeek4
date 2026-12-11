using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment4._1._1
{
    public class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MobilePhone { get; set; }
        public string WorkPhone { get; set; }
        public string Address { get; set; }

        public Person(string FirstName, string LastName, string MobilePhone, string WorkPhone, string Address)
        {
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.MobilePhone = MobilePhone;
            this.WorkPhone = WorkPhone;
            this.Address = Address;
        }

        public override string ToString()
        {
            return $"{FirstName} {LastName} - mobile: {MobilePhone}";
        }

    }
}
