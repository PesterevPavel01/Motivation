using System.ComponentModel.DataAnnotations;

namespace Motivation.IdentityServer.Web.Application.Messaging.ProfileMessages.ViewModels
{
    /// <summary>
    /// Data transfer object for user registration
    /// </summary>
    public class RegisterViewModel
    {
        /// <summary>
        /// UserName (login)
        /// </summary>
        [Required]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 2)]
        [Display(Name = "User Name")]
        public string UserName { get; set; } = null!;

        /// <summary>
        /// FirstName
        /// </summary>
        [Required]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 2)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = null!;

        /// <summary>
        /// SecondName (Patronymic)
        /// </summary>
        [StringLength(50, ErrorMessage = "The {0} must be at max {1} characters long.")]
        [Display(Name = "Second Name")]
        public string? SecondName { get; set; }

        /// <summary>
        /// LastName
        /// </summary>
        [Required]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 2)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = null!;

        /// <summary>
        /// Employee code in HRService
        /// </summary>
        [Required]
        [StringLength(50)]
        [Display(Name = "Employee Code")]
        public string EmployeeCode { get; set; } = null!;

        /// <summary>
        /// Password
        /// </summary>
        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 8)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = null!;

        /// <summary>
        /// Password confirmation
        /// </summary>
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = null!;
    }
}