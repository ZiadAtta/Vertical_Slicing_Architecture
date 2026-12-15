using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Vertical_Slicing_Architecture.Common.Vertical_Slicing_Architecture.Common;

namespace Vertical_Slicing_Architecture.Common
{
    public class UserInfoProvider
    {
        private readonly IHttpContextAccessor
            _httpContextAccessor;

        public UserInfoProvider(
            IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public UserInfo UserInfo
        {
            get
            {
                var identity = _httpContextAccessor
                    .HttpContext?.User.Identity as ClaimsIdentity;

                if (identity?.IsAuthenticated != true)
                {
                    return new UserInfo();
                }

                var userId = identity
                    .FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? identity.FindFirst("sub")?.Value;

                if (!Guid.TryParse(userId, out var id)
                    || id == Guid.Empty)
                {
                    return new UserInfo();
                }

                var role = identity
                    .FindFirst(identity.RoleClaimType)?.Value
                    ?? identity.FindFirst("role")?.Value;

                return new UserInfo
                {
                    Id = id,
                    Role = role
                };
            }
        }
    }
}