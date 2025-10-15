using System.Collections.Generic;
using My-Project.Roles.Dto;

namespace My-Project.Web.Models.Users
{
    public class UserListViewModel
    {
        public IReadOnlyList<RoleDto> Roles { get; set; }
    }
}
