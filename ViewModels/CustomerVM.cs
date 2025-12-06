using System.ComponentModel.DataAnnotations;

namespace DFA_EF_COREMVC.ViewModels
{
    public class CustomerVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Email must be valid")]
        public string Email { get; set; } = "";

        public bool IsActive { get; set; } = true;
    }
}
