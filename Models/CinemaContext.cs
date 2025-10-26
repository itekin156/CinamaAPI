using Microsoft.EntityFrameworkCore;

namespace cinamaAPI.Models
{
    public class CinemaContext : DbContext
    {
        public CinemaContext(DbContextOptions<CinemaContext> options) : base(options)
        {
        }

        // هذا الجدول سيمثل مثلاً الأفلام داخل قاعدة البيانات
        public DbSet<Movie> Movies { get; set; } = null!;
    }

    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Genre { get; set; } = "";
        public int Year { get; set; }
    }
}
