using System.ComponentModel.DataAnnotations;

namespace Shared.Models
{
    public class CheckInRecord
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public int WordsCount { get; set; }
        public DateTime CheckInTime { get; set; } = DateTime.Now;
        public int Score { get; set; } = 0;

        // 给User设置默认值或声明为可空，这里推荐声明为可空
        public User? User { get; set; }
    }
}