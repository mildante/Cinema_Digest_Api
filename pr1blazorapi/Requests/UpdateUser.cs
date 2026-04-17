namespace pr1blazorapi.Requests
{
    public class UpdateUser
    {
        public int id_user {  get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string? description { get; set; }
    }
}
