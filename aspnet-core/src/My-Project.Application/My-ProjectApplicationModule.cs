using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
using My-Project.Authorization;

namespace My-Project
{
    [DependsOn(
        typeof(My-ProjectCoreModule), 
        typeof(AbpAutoMapperModule))]
    public class My-ProjectApplicationModule : AbpModule
    {
        public override void PreInitialize()
        {
            Configuration.Authorization.Providers.Add<My-ProjectAuthorizationProvider>();
        }

        public override void Initialize()
        {
            var thisAssembly = typeof(My-ProjectApplicationModule).GetAssembly();

            IocManager.RegisterAssemblyByConvention(thisAssembly);

            Configuration.Modules.AbpAutoMapper().Configurators.Add(
                // Scan the assembly for classes which inherit from AutoMapper.Profile
                cfg => cfg.AddMaps(thisAssembly)
            );
        }
    }
}
