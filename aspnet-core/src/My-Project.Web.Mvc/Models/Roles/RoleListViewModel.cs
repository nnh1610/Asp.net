using System.Collections.Generic;
using My-Project.Roles.Dto;

namespace My-Project.Web.Models.Roles
{
    public class RoleListViewModel
    {
        public IReadOnlyList<PermissionDto> Permissions { get; set; }
    }
}
