using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pr1blazorapi.Models
{
    public class Movie
    {
        [Key] public int id_movie {  get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public int year { get; set; }
        public double rating { get; set; }
        public string imageUrl { get; set; }

        [Required]
        [ForeignKey("genre")]
        public int genre_id { get; set; }
        public Genre genre { get; set; }

    }
}
