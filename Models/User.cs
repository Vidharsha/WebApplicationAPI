namespace WebApplicationAPI.Models
{
    public class User
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        [System.Text.Json.Serialization.JsonIgnore]
        public string PasswordHash { get; set; }


    }
}
