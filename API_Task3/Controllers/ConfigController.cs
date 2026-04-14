using API_Task3.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace API_Task3.Controllers
{
    [ApiController]
    [Route("Config/Controller")]
    public class ConfigController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        public ConfigController (IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        [Route("")]
        public ActionResult GetConfig()
        {
            var config = new
            {
                SystemName = _configuration["SystemSettings:SystemName"]
            };
            return Ok(config);
        }

        [HttpPost]
        [Route("")]
        public ActionResult AddFeedback([FromQuery] int rate , [FromBody] string comment)
        {
            return Ok(new
            {
                Rate = rate,
                Comment = comment
            });
        }
    }
}
