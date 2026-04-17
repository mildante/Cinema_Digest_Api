using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pr1blazorapi.Models
{
    public class MovieMessage
    {
        [Key]
        public int id_message { get; set; }
        public string text { get; set; }
        public DateTime created_at { get; set; } = DateTime.UtcNow;
        public DateTime? updated_at { get; set; }
        public bool is_edited { get; set; } = false;

        [Required]
        [ForeignKey("sender")]
        public int id_user { get; set; }
        public User sender { get; set; }

        [Required]
        [ForeignKey("movie")]
        public int id_movie { get; set; }
        public Movie movie { get; set; }
    }
}