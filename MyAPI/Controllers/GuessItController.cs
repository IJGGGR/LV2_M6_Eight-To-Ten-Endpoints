using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MyAPI.Services;

namespace MyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GuessItController(GuessItService svc) : ControllerBase
    {
        private readonly GuessItService _svc = svc;

        [HttpGet("EasyMode/{YourGuess:int}")]
        public ActionResult<string> EasyMode(
            [FromRoute(Name = "YourGuess")]
            int num
        )
        {
            if (num < 1 || num > 10) return BadRequest("Out of range.");
            return _svc.Run(num, 1, 10);
        }

        [HttpGet("MediumMode/{YourGuess:int}")]
        public ActionResult<string> MediumMode(
            [FromRoute(Name = "YourGuess")]
            int num
        )
        {
            if (num < 1 || num > 50) return BadRequest("Out of range.");
            return _svc.Run(num, 1, 50);
        }

        [HttpGet("HardMode/{YourGuess:int}")]
        public ActionResult<string> HardMode(
            [FromRoute(Name = "YourGuess")]
            int num
        )
        {
            if (num < 1 || num > 100) return BadRequest("Out of range.");
            return _svc.Run(num, 1, 100);
        }
    }
}
