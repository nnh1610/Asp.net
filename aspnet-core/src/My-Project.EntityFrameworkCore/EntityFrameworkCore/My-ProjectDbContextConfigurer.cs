using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace My-Project.EntityFrameworkCore
{
    public static class My-ProjectDbContextConfigurer
    {
        public static void Configure(DbContextOptionsBuilder<My-ProjectDbContext> builder, string connectionString)
        {
            builder.UseSqlServer(connectionString);
        }

        public static void Configure(DbContextOptionsBuilder<My-ProjectDbContext> builder, DbConnection connection)
        {
            builder.UseSqlServer(connection);
        }
    }
}
