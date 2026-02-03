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
    public class ReverseItController : ControllerBase
    {
        private readonly ReverseItService _ReverseItService;
        public ReverseItController(ReverseItService reverseItService)
        {
            _ReverseItService = reverseItService;
        }

        [HttpGet]
        [Route("reversed/{userInput}")]
        public string ReverseTheUsersStringinator(string userInput)
        {
            return _ReverseItService.ReverseIt(userInput);;
        }
    }
}