using System.Collections.Generic;
using My-Project.Roles.Dto;

namespace My-Project.Web.Models.Common
{
    public interface IPermissionsEditViewModel
    {
        List<FlatPermissionDto> Permissions { get; set; }
    }
}