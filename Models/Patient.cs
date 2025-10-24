using System.ComponentModel.DataAnnotations;

namespace Webapi1.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string FullName {  get; set; }
        public string Phonenumber {  get; set; }
        [Required]
        public DateTime Date { get; set; }
        public string Disease {  get; set; }
        public int Age {  get; set; }
        public int DoctorId {  get; set; }
        public Doctor Doctor { get; set; }
    }
}
