using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonModel
{
    public class User
    {
        /// <summary>
        /// 用户主键ID，自增
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// 登录账号，全局唯一
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 登录密码
        /// </summary>
        public string Password { get; set; }
        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 账号注册时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
