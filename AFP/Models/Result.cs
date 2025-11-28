using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace AFP.Models
{
    public class Result
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public required string ExamName { get; set; }
        public double ExamGrade { get; set; }
        [ForeignKey(nameof(Students.Id))]
        [JsonIgnore]
        public int StudentId { get; set; }
    }
}
