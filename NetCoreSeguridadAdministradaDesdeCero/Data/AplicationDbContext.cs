using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace NetCoreSeguridadAdministradaDesdeCero.Data
{
    public class AplicationDbContext : IdentityDbContext
    {


        public AplicationDbContext(DbContextOptions<AplicationDbContext> options) : base(options)
        {

        }


    }
}
