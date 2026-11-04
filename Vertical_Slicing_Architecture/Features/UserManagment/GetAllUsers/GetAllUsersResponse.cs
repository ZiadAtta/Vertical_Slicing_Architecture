using Vertical_Slicing_Architecture.Features.UserManagment.DTOs;

namespace Vertical_Slicing_Architecture.Features.UserManagment.GetAllUsers
{
    public class GetAllUsersResponse
    {
        public List<UserDto> Users { get; set; } = new();
        public int TotalCount { get; set; }
    }
}

