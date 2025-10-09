using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Diagnostics.Metrics;
using System.ComponentModel.Design;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //PROMPT user to enter an integer 
            Console.WriteLine("enter an integer: ");
         //READ number 
         int number = Convert.ToInt32(Console.ReadLine());
            //IF number MOD 2 == 0 THEN 
            if (number % 2 == 0)
            //DISPLAY "number is Even"
            {
                Console.WriteLine(number + "is even");
            }
            //ELSE  
            else

            {
                //DISPLAY "number is Odd"
                Console.WriteLine(number + "is odd");
            }     
        
         
         //END
        }
    }
}
