using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EstradaBBestTAsControllersQuiz.Services
{
    public class ReverseItService
    {
        public string ReverseIt(string userInput)
        {
            string userInputReversed = "";
            for(int i = userInput.Length - 1; i >= 0; i--)
            {
                userInputReversed += userInput[i];
            }
            return userInputReversed;
        }
    }
}