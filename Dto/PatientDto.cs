using System.ComponentModel.DataAnnotations;
using Webapi1.Models;

namespace Webapi1.Dto
{
    public class PatientDto
    {
        public string FullName { get; set; }
        public string Phonenumber { get; set; }
        [Required]
        public DateTime Date { get; set; }
        public string Disease { get; set; }
        public int Age { get; set; }
        public int DoctorId { get; set; }
      
    }
}
