
using System.ComponentModel.DataAnnotations.Schema;

namespace MoviesApis.Models
{
    public class Genera
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public byte Id { get; set; }
        [MaxLength(100)]
        public string Name { get; set; }
    }
}
