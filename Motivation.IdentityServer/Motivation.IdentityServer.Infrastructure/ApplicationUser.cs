using Microsoft.AspNetCore.Identity;

namespace Motivation.IdentityServer.Infrastructure
{
    /// <summary>
    /// Default user for application.
    /// Add profile data for application users by adding properties to the ApplicationUser class
    /// </summary>
    public class ApplicationUser : IdentityUser<Guid>
    {
        /// <summary>
        /// FirstName
        /// </summary>
        public string? FirstName { get; set; }

        /// <summary>
        /// SecondName (Middle name / Patronymic)
        /// </summary>
        public string? SecondName { get; set; }

        /// <summary>
        /// LastName
        /// </summary>
        public string? LastName { get; set; }

        /// <summary>
        /// Employee code in HRService
        /// </summary>
        public string? EmployeeCode { get; set; }

        /// <summary>
        /// Profile identity
        /// </summary>
        public Guid? ApplicationUserProfileId { get; set; }

        /// <summary>
        /// User Profile
        /// </summary>
        public virtual ApplicationUserProfile? ApplicationUserProfile { get; set; }
    }
}