using pr1blazorapi.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pr1blazorapi.Requests
{
    public class CreateNewUser
    {
        public string name { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string? description { get; set; }

    }
}
