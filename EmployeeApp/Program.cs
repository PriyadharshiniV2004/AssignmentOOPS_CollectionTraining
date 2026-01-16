using HRLib;
namespace EmployeeApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Git Demo
            Console.WriteLine("Testing git chnages");
            #endregion
            try
            {
                ConfirmEmployee ce = new ConfirmEmployee("Kaviya", "Chennai", "Manager", 1000);
                Console.WriteLine(ce);
               
            }
            catch (MinimumBasicException ex )
            {
                Console.WriteLine(ex.Message);
            }

            try
            {
                Trainee trainee = new Trainee("Priya", "Chennai", 15, 500);
                Console.WriteLine(trainee);
            }
            catch (Exception ex) 
            {
                Console.WriteLine(ex.Message);
            }


        }
    }
}
