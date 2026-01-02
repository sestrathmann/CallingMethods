using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Create a class. In that class, create three methods, each of which will take one integer parameter in and return an integer. The methods should do some math operation on the received parameter. Put this class in a separate .cs file in the application.
namespace CallingMethods
{
    internal class OtherClass
    {
        // Method that multiplies the input by 3 
        public int AddFive(int number)
        {
            return number + 5;
        }

        // Method that divides the input by 2
        public int DivideByTwo(int number)
        {
            return number / 2;
        }

        // Method that multiplies the input by 10
        public int MultiplyByTen(int number)
        {
            return number * 10;
        }
    }
}
