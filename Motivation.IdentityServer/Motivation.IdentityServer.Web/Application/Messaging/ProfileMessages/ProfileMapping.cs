using Calabonga.Utils.Extensions;
using Motivation.IdentityServer.Infrastructure;
using Motivation.IdentityServer.Web.Application.Messaging.ProfileMessages.ViewModels;
using OpenIddict.Abstractions;
using System.Security.Claims;

namespace Motivation.IdentityServer.Web.Application.Messaging.ProfileMessages
{
    /// <summary>
    /// Mappings for Profile entity
    /// </summary>
    public static class ProfileMapping
    {
        /// <summary>
        /// Creates an ApplicationUser
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static ApplicationUser? MapToApplicationUser(this RegisterViewModel? source)
        {
            if (source is null)
            {
                return null;
            }

            return new ApplicationUser
            {
                UserName = source.UserName,
                EmailConfirmed = true,
                FirstName = source.FirstName,
                SecondName = source.SecondName,
                LastName = source.LastName,
                EmployeeCode = source.EmployeeCode,
                PhoneNumberConfirmed = true
            };
        }

        /// <summary>
        /// Create ApplicationUser Profile
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static ApplicationUserProfile? MapToApplicationUserProfile(this RegisterViewModel? source)
        {
            if (source is null)
            {
                return null;
            }

            return new ApplicationUserProfile();
        }

        public static UserProfileViewModel? MapToProfileViewModel(this ClaimsPrincipal? source)
        {
            if (source?.Identity is null)
            {
                return null;
            }

            return ((ClaimsIdentity)source.Identity).InternalMapToProfileViewModel();

        }

        private static UserProfileViewModel? InternalMapToProfileViewModel(this ClaimsIdentity? source)
        {
            if (source is null)
            {
                return null;
            }

            var id = ClaimsHelper.GetValue<Guid>(source, OpenIddictConstants.Claims.Subject);
            if (id == Guid.Empty)
            {
                id = ClaimsHelper.GetValue<Guid>(source, ClaimTypes.NameIdentifier);
            }

            var roles = ClaimsHelper.GetValues<string>(source, OpenIddictConstants.Claims.Role);
            if (!roles.Any())
            {
                roles = ClaimsHelper.GetValues<string>(source, ClaimTypes.Role);
            }

            return new UserProfileViewModel
            {
                Id = id,
                FirstName = ClaimsHelper.GetValue<string>(source, ClaimTypes.GivenName) ?? string.Empty,
                LastName = ClaimsHelper.GetValue<string>(source, ClaimTypes.Surname) ?? string.Empty,
                Email = ClaimsHelper.GetValue<string>(source, OpenIddictConstants.Claims.Name)
                    ?? ClaimsHelper.GetValue<string>(source, ClaimTypes.Name)
                    ?? string.Empty,
                Roles = roles,
                PhoneNumber = ClaimsHelper.GetValue<string>(source, ClaimTypes.MobilePhone),
                PositionName = ClaimsHelper.GetValue<string>(source, ClaimTypes.Actor)
            };
        }
    }
}
