using System.ComponentModel.DataAnnotations;

namespace Webapi1.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string specialization {  get; set; }
        [Required]
        public string email {  get; set; }
    }
}
