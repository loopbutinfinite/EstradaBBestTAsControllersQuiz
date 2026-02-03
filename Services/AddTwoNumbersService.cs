using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EstradaBBestTAsControllersQuiz.Services
{
    public class AddTwoNumbersService
    {
        public string AddTwoNumbers(string userInput1, string userInput2)
        {
            if(int.TryParse(userInput1, out int num1) && int.TryParse(userInput2, out int num2))
            {
                return $"The sume of both {num1} and {num2} is equal to {num1 + num2}";
            }
            return "Invalid input. Please enter valid numbers.";
        }
    }
}