namespace DemoPPLT.Models
{
    public class AccessLog
    {
        public int Id { get; set; }
        public string? Username { get; set; }
        public string? Role { get; set; }
        public string? ActionName { get; set; }
        public DateTime Time { get; set; }
        public string? Result { get; set; }
    }
}
