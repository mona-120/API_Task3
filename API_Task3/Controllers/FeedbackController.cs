using API_Task3.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace API_Task3.Controllers
{
    [ApiController]
    [Route("feedback/Controller")]
    public class FeedbackController : ControllerBase
    {
        private readonly ILogger<FeedbackController> _logger;
        private readonly IConfiguration _configuration;
        public FeedbackController(ILogger<FeedbackController> logger, IConfiguration configuration)
        {
            _logger = logger;            _configuration = configuration;
        }

        [HttpPost]
        [Route("")]
        public ActionResult AddFeedback(FeedbackRequest feedback)
        {
            _logger.LogInformation($"{feedback.UserName} send a feedback");
            if(feedback.Rate < 3)
            {
                _logger.LogWarning($"{feedback.UserName} isn't satisfied with the service");
            }
            var SystemName = _configuration["SystemSettings:SystemName"];
            var message = $"Feedback received from {SystemName}. Thank you,{feedback.UserName}.";
            return Ok(message);
        }
    }
}
