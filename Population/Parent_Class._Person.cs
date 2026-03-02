using System;

namespace Population
{
    public class Parent_Class_Person
    {
        // Use simple private fields to avoid any ambiguity with property syntax
        private string m_first_name;
        private string m_last_name;

        // Constructor
        public Parent_Class_Person(string firstName, string lastName)
        {
            m_first_name = firstName;
            m_last_name = lastName;
        }

        // Methods
        public string Move(string destination)
        {
            return $"{m_first_name} {m_last_name} has moved to {destination}";
        }
    }
}

