using CommonModel;
using Microsoft.EntityFrameworkCore;

namespace TcpServer;

public class WordDbContext : DbContext
{
    // 三张数据库表映射
    public DbSet<User> Users { get; set; }
    public DbSet<WordBank> WordBanks { get; set; }
    public DbSet<ClockRecord> ClockRecords { get; set; }

    // 配置SQLite数据库文件
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // 数据库文件生成在exe同一文件夹
        optionsBuilder.UseSqlite("Data Source=WordData.db");
    }

    // 表约束配置
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 账号唯一
        modelBuilder.Entity<User>().HasIndex(u => u.UserName).IsUnique();
        // 同一个用户同一天只能一条打卡记录
        modelBuilder.Entity<ClockRecord>()
            .HasIndex(r => new { r.UserId, r.ClockDay })
            .IsUnique();
    }
}
