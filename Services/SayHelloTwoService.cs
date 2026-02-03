using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EstradaBBestTAsControllersQuiz.Services
{
    public class SayHelloTwoService : ISayHelloTwoService
    {
        public string GreetUser(string userName)
        {
            return $"Hello {userName}, my creator got the models to work.";
        }
    }
}