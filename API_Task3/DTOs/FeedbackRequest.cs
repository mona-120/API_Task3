using System.ComponentModel.DataAnnotations;

namespace API_Task3.DTOs
{
    public class FeedbackRequest
    {
        public string UserName { get; set; }
        [Range(1,5)]
        public int Rate { get; set; }
        public string Comment { get; set; }
    }
}
