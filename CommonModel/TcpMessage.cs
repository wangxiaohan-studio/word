using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonModel
{
    public class TcpMessage
    {
        // 操作指令
        public CommandType Cmd { get; set; }
        // 当前操作用户ID，未登录为0
        public int UserId { get; set; }
        // 业务数据（实体转JSON字符串）
        public string DataJson { get; set; }
        // 是否操作成功
        public bool Success { get; set; }
        // 提示文字
        public string Msg { get; set; }
    }
}
