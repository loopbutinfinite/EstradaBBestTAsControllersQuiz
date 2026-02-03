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
    public class AddTwoNumbersController : ControllerBase
    {
        private readonly AddTwoNumbersService _AddTwoNumbers;
        public AddTwoNumbersController(AddTwoNumbersService addTwoNumbersService)
        {
            _AddTwoNumbers = addTwoNumbersService;
        }

        [HttpGet]
        [Route("sum/{userInput1}/{userInput2}")]
        public string AddTwoNumbersAndReturnSuminator(string userInput1, string userInput2)
        {
            return _AddTwoNumbers.AddTwoNumbers(userInput1, userInput2);
        }
    }
}