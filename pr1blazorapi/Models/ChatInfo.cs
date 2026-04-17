namespace pr1blazorapi.Models
{
    public class ChatInfo
    {
        public int user_id { get; set; }
        public string email { get; set; }
        public string? last_message { get; set; }
        public DateTime last_message_date { get; set; }
    }
}
