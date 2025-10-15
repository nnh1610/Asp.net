using Abp.AspNetCore.Mvc.Views;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Mvc.Razor.Internal;

namespace My-Project.Web.Views
{
    public abstract class My-ProjectRazorPage<TModel> : AbpRazorPage<TModel>
    {
        [RazorInject]
        public IAbpSession AbpSession { get; set; }

        protected My-ProjectRazorPage()
        {
            LocalizationSourceName = My-ProjectConsts.LocalizationSourceName;
        }
    }
}
