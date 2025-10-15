using Abp.Application.Services;
using My-Project.MultiTenancy.Dto;

namespace My-Project.MultiTenancy
{
    public interface ITenantAppService : IAsyncCrudAppService<TenantDto, int, PagedTenantResultRequestDto, CreateTenantDto, TenantDto>
    {
    }
}

