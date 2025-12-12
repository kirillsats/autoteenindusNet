namespace AutoteenindusNet.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public string Date { get; set; } = "";      // "yyyy-MM-dd"
        public string Time { get; set; } = "";      // "HH:mm"

        public string CustomerName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string CarNumber { get; set; } = "";

        public int ServiceId { get; set; }
        public Service? Service { get; set; }

        // --- Новое: кто сделал бронь ---
        public int? UserId { get; set; }
        public User? User { get; set; }
    }
}
