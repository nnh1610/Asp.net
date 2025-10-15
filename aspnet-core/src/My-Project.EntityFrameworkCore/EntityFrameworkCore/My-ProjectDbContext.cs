using Microsoft.EntityFrameworkCore;
using Abp.Zero.EntityFrameworkCore;
using My-Project.Authorization.Roles;
using My-Project.Authorization.Users;
using My-Project.MultiTenancy;

namespace My-Project.EntityFrameworkCore
{
    public class My-ProjectDbContext : AbpZeroDbContext<Tenant, Role, User, My-ProjectDbContext>
    {
        /* Define a DbSet for each entity of the application */
        
        public My-ProjectDbContext(DbContextOptions<My-ProjectDbContext> options)
            : base(options)
        {
        }
    }
}
