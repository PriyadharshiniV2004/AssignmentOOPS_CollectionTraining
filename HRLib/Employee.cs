namespace HRLib
{
    public abstract class Employee
    {
		private string name;

		public string Name
		{
			get { return name; }
			set { name = value; }
		}

		private string address;
        public static int Eno = 0;
        public string Address
		{
			get { return address; }
			set { address = value; }
		}

		public Employee()
		{
			name = "Priya";
			address = "Chennai";
			Eno++;
		}

		public Employee( string nam, string addres) : this()
		{
			name = nam;
			address = addres;
		}

		public abstract double CalculateSalary();

		public override string ToString()
		{
			return $"the name of the employee is {Name} , the address is {Address} , Empno is {Eno}";
		}
		
		




	}
}
