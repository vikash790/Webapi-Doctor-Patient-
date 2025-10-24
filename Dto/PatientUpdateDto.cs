using System.ComponentModel.DataAnnotations;

namespace Webapi1.Dto
{
    public class PatientUpdateDto
    {
        public string FullName { get; set; }
        public string Phonenumber { get; set; }
        [Required]
        public DateTime Date { get; set; }
    }
}
