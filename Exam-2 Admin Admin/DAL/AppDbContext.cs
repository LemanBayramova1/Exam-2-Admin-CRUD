using Exam_2_Admin_Admin.Models;
using Microsoft.EntityFrameworkCore;

namespace Exam_2_Admin_Admin.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Slider> Sliders { get; set; }
    }
}
