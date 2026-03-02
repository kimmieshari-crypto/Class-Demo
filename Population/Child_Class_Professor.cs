using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Population
{

    // We need to inherit from our parent class which in this case is population
    [DebuggerDisplay("{" + nameof(GetDebuggerDisplay) + "(),nq}")]
    public class Child_Class_Professor : Parent_Class_Person
    {
        private string v1;
        private string v2;

        // Call base constructor to provide required firstName and lastName parameters
        public Child_Class_Professor(string v1, string v2) : base(v1, v2)
        {
            this.v1 = v1;
            this.v2 = v2;
        }

        // Create a constructor to take in the first and last name
        // What is going on here? When a new object is created of the Profess class, it will require the dev
        // to put in the values for the first and last names! Child_Class_Professor(string firstName, string lastName)
        // Now what C# is doing for us with those values is here they are shipping the off to the parent class person 
        // that requires them. base(firstName, lastName)
        public Child_Class_Professor(string firstName, string lastName, string v, Child_Class_Professor child_Class_Professor) : base(firstName, lastName)
        {
           
        }

        private string GetDebuggerDisplay()
        {
            return ToString();
        }
    }
}
