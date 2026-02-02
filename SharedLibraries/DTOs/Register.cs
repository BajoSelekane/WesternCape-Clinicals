using System.ComponentModel.DataAnnotations;
namespace SharedLibraries.DTOs
{
    public class Register : BaseAccount
    {
        [Required]
        [MinLength(5)]
        [MaxLength(100)]
        public string? FullName { get; set; }
        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        [Required] public string? ConfirmPassword { get; set; }

    }
}
