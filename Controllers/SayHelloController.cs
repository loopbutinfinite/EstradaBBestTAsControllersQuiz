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
    public class SayHelloController : ControllerBase
    {
        private readonly SayHelloService _SayHelloService;
        public SayHelloController(SayHelloService sayHelloService)
        {
            _SayHelloService = sayHelloService;
        }

        [HttpGet]
        [Route("greeting/{name}")]
        public string TheGreetTheUserBackWithHelloinator(string name)
        {
            return _SayHelloService.GreetUser(name);
        }
    }
}