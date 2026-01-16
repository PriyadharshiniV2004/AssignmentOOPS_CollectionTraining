using System;
using System.Collections.Generic;
using System.Text;

namespace HRLib
{
    public class Trainee : Employee
    {
		private int noofDays;

		public int NoOFDays
		{
			get { return noofDays; }
			set { noofDays = value; }
		}

		private double rateperDay;

		public double RateperDay
		{
			get { return rateperDay; }
			set { rateperDay = value; }
		}

		public Trainee():base()
		{
			NoOFDays= 25;
			RateperDay= 500;
		}

		public Trainee(string name, string address , int noofdays , double rateperday  ) : base(name, address) 
		{ 
			NoOFDays = noofdays;
			RateperDay = rateperday;
		}
		double Salary;
        public sealed override double CalculateSalary()
		{
			Salary = NoOFDays * RateperDay;
			return Salary;
		}

        public override string ToString()
        {
            return base.ToString() + " " +$"The Salary is {CalculateSalary()}";
        }



    }
}
