namespace odev2.Models
{
    public class BtkAkademi
    {
        public string? Email { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? School { get; set; }
        public int? Age { get; set; }
        public string? SelectedCourse { get; set; }
        public DateTime ApplyAt { get; set; }

        public BtkAkademi()
        {
            ApplyAt = DateTime.Now;
        }
    }
}
