using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day06
{
    public struct Employee
    {

        private int _empId;
        private string _name;
        private double _salary;

        
        public Employee(int id, string name, double salary)
        {
            _empId = id;
            _name = name;
            _salary = salary;
        }

        
        public string GetName() => _name;

        public void SetName(string newName)
        {
            if (!string.IsNullOrWhiteSpace(newName))
                _name = newName;
        }

        
        public int EmpId
        {
            get => _empId;
            
            private set => _empId = value;
        }

        public double Salary
        {
            get => _salary;
            set
            {

                if (value >= 0)
                    _salary = value;
                else
                    Console.WriteLine("Warning: Salary cannot be negative!");

            }
        }

    }
}
