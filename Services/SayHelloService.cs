using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EstradaBBestTAsControllersQuiz.Services
{
    public class SayHelloService
    {
        public string GreetUser(string name)
        {
            return $"Hello {name}, hope you had a good morning.";
        }
    }
}