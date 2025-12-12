namespace AutoteenindusNet.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Nimi { get; set; } = "";     

        public string Password { get; set; } = "";

        public bool IsAdmin { get; set; } = false;
    }
}
