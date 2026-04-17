using pr1blazorapi.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pr1blazorapi.Requests
{
    public class CreateNewMovie
    {
        public string name { get; set; }
        public string description { get; set; }
        public int year { get; set; }
        public double rating { get; set; }
        public string imageUrl { get; set; }
        public int genre_id { get; set; }
    }
}
