using System.ComponentModel.DataAnnotations;

namespace Webapi1.Dto
{
    public class DoctorDto
    {
        public string Name { get; set; }
        [Required]
        public string specialization { get; set; }
        [Required]
        public string email { get; set; }
    }
}
