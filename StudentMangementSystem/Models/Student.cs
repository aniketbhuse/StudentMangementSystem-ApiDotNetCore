namespace StudentMangementSystem.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string PRN_Number { get; set; }
        public string FName { get; set; }
        public string MName  { get; set; }
        public string LName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}
