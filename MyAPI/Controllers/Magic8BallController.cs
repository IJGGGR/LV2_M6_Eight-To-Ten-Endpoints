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
    public class Magic8BallController(Magic8BallService svc) : ControllerBase
    {
        private readonly Magic8BallService _svc = svc;

        [HttpGet("{YourQuestion}")]
        public ActionResult<string> Get(
            [FromRoute(Name = "YourQuestion")]
            string str
        )
        {
            _ = str;
            return _svc.Run();
        }
    }
}
