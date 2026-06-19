using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonModel
{
    public class ClockRecord
    {
        public int Id { get; set; }
        // 用户外键
        public int UserId { get; set; }
        // 今天背了多少单词
        public int MemorizeNum { get; set; }
        // 打卡日期（只存年月日）
        public DateTime ClockDay { get; set; }
        // 关联用户
        public User User { get; set; }
    }
}
