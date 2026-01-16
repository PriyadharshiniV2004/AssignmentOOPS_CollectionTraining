using System;
using System.Collections.Generic;
using System.Text;

namespace HRLib
{
    public  class ConfirmEmployee : Employee
    {
		private double basic;

		public double Basic
		{
			get { return basic; }
			set {
				if (Basic < 5000)
				{
					throw new MinimumBasicException("Basic pay is very low! Donot expect withdraw");
				}
				else
				{ basic = value; } 
			}
		}

			


		private string designation;

		public string Designation
		{
			get { return designation; }
			set { designation = value; }
		}

		public ConfirmEmployee() : base() 
		{
			Designation = "Manager";
			Basic = 100000;
		}

		public ConfirmEmployee(string name, string address, string designation, double basic) : base(name, address) 
		{

                this.Designation = designation;
                this.Basic = basic;
            


        }


		double Salary;
        public sealed override double CalculateSalary()
        {
			if (Basic >= 30000)
			{
				double Hra = 0.3 * Basic;
				double Conv = 0.3 * Basic;
				double Pf = 0.1 * Basic;
				Salary = Basic + Hra + Conv - Pf;
				
			}
			else
			{
                if (Basic >= 20000)
                {
                    double Hra = 0.2 * Basic;
                    double Conv = 0.2 * Basic;
                    double Pf = 0.1 * Basic;
                    Salary = Basic + Hra + Conv - Pf;
                    
                }
				else
			{
                double Hra = 0.1 * Basic;
                double Conv = 0.1 * Basic;
                double Pf = 0.1 * Basic;
                Salary = Basic + Hra + Conv - Pf;
                
            }

            }
            return Salary;


        }

		public override string ToString()
		{
			return base.ToString() + " " + $"Salary is {CalculateSalary()} ";
		}


    }
}
