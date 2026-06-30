using contact_crud.Models;
using Microsoft.EntityFrameworkCore;

namespace contact_crud.Data
{
    public class ContactApiDBContext : DbContext
    {
        public ContactApiDBContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Contact> Contacts{ get; set; }
    }
}
