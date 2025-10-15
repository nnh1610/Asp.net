using Abp.AspNetCore.Mvc.Controllers;
using Abp.IdentityFramework;
using Microsoft.AspNetCore.Identity;

namespace My-Project.Controllers
{
    public abstract class My-ProjectControllerBase: AbpController
    {
        protected My-ProjectControllerBase()
        {
            LocalizationSourceName = My-ProjectConsts.LocalizationSourceName;
        }

        protected void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
