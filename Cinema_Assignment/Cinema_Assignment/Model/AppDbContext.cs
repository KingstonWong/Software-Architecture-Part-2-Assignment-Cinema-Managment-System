using Microsoft.EntityFrameworkCore;

namespace Cinema_Assignment.Model
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions option) : base(option)
        {

        }
        public DbSet<Movie> MovieTable { get; set; }
        public DbSet<MovieSchedule> MovieScheduleTable { get; set; }
        public DbSet<Order> OrderTable { get; set; }
        public DbSet<RoomType> RoomTypeTable { get; set; }
        public DbSet<ScheduleSeatRecord> ScheduleSeatRecordTable { get; set; }
        public DbSet<Token> TokenTable { get; set; }
        public DbSet<User> UserTable { get; set; }
        public DbSet<Conversation> ConversationTable { get; set; }
    }
}
