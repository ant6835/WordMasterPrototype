using System.ComponentModel.DataAnnotations;

namespace WordMasterPrototype.Models
{
    public class Word
    {
        [Key]
        public int WordId { get; set; }
        public string? Value { get; set; }
        public int Length { get; set; }
    }
}
