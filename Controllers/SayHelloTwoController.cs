using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EstradaBBestTAsControllersQuiz.Services;
using Microsoft.AspNetCore.Mvc;

namespace EstradaBBestTAsControllersQuiz.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SayHelloTwoController : ControllerBase
    {
        private readonly ISayHelloTwoService _ISayHelloTwoService;
        public SayHelloTwoController(ISayHelloTwoService sayHelloTwoService)
        {
            _ISayHelloTwoService = sayHelloTwoService;
        }

        [HttpGet]
        [Route("sayhellotwo")]
        public string Greetinginator(string userName)
        {
            return _ISayHelloTwoService.GreetUser(userName);
        }
    }
}