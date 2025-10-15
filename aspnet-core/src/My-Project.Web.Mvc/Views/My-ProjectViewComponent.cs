using Abp.AspNetCore.Mvc.ViewComponents;

namespace My-Project.Web.Views
{
    public abstract class My-ProjectViewComponent : AbpViewComponent
    {
        protected My-ProjectViewComponent()
        {
            LocalizationSourceName = My-ProjectConsts.LocalizationSourceName;
        }
    }
}
