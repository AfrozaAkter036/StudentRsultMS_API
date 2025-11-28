using System.ComponentModel.DataAnnotations.Schema;

namespace AFP.Models
{
    public class Students
    {
        [DatabaseGenerated (DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public required string Name { get; set; }
        public int Age { get; set; }
        public bool IsCurrentStudent { get; set; }
        public DateOnly DOB { get; set; }
        public virtual ICollection<Result>Results { get; set; }
        public Students()
        { 
            Results = new List<Result>();
        }
    }
}
