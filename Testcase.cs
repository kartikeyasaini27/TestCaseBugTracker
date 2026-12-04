
using System.ComponentModel.DataAnnotations;

namespace TestCaseBugTracker.Models
{
    public class TestCase
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string TestSteps { get; set; } = string.Empty;

        public string ExpectedResult { get; set; } = string.Empty;

        public string ActualResult { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";
    }
}
