namespace David.Models
{
    public class StudentModel
    {
        public int Id { get; set; } = 0;

        public String FirstName { get; set; } = string.Empty;

        public String MiddleName { get; set; } = string.Empty;

        public String LastName { get; set; } = string.Empty;

        public String Gender { get; set; } = string.Empty;

        public String Address { get; set; } = string.Empty;

        public int Age { get; set; } = 0;

        public String Birthday { get; set; } = string.Empty;

        public String Citizenship { get; set; } = string.Empty;

        public String CivilStatus { get; set; } = string.Empty;

        public String Course { get; set; } = string.Empty;

        public String Block {  get; set; } = string.Empty;

        public String University { get; set; } = string.Empty;

        public String Scholar { get; set; } = string.Empty;

        public String Email { get; set; } = string.Empty;

        public String Github { get; set; } = string.Empty;

        public String Discord { get; set; } = string.Empty;

        public String ContactNum { get; set; } = string.Empty;

        public String Sports { get; set; } = string.Empty;

        public String Hobbies { get; set; } = string.Empty;

        public String FullName
        {
            get
            {
                return this.FirstName + " " + this.MiddleName + " " + this.LastName;
            }
        }
    }
}
