using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace pr1blazorapi.Models
{
    public class Genre
    {
        [Key] public int id_genre { get; set; }
        public string name { get; set; }

        [JsonIgnore]
        public ICollection<Movie> movies { get; set; }

    }
}
