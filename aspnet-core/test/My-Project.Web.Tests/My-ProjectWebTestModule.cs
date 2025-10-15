using Abp.AspNetCore;
using Abp.AspNetCore.TestBase;
using Abp.Modules;
using Abp.Reflection.Extensions;
using My-Project.EntityFrameworkCore;
using My-Project.Web.Startup;
using Microsoft.AspNetCore.Mvc.ApplicationParts;

namespace My-Project.Web.Tests
{
    [DependsOn(
        typeof(My-ProjectWebMvcModule),
        typeof(AbpAspNetCoreTestBaseModule)
    )]
    public class My-ProjectWebTestModule : AbpModule
    {
        public My-ProjectWebTestModule(My-ProjectEntityFrameworkModule abpProjectNameEntityFrameworkModule)
        {
            abpProjectNameEntityFrameworkModule.SkipDbContextRegistration = true;
        } 
        
        public override void PreInitialize()
        {
            Configuration.UnitOfWork.IsTransactional = false; //EF Core InMemory DB does not support transactions.
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(My-ProjectWebTestModule).GetAssembly());
        }
        
        public override void PostInitialize()
        {
            IocManager.Resolve<ApplicationPartManager>()
                .AddApplicationPartsIfNotAddedBefore(typeof(My-ProjectWebMvcModule).Assembly);
        }
    }
}