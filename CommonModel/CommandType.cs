using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonModel
{
    public enum CommandType
    {
        // 注册账号
        Register,
        // 登录
        Login,
        // 获取全部单词
        GetAllWord,
        // 提交今日打卡记录
        SubmitClock,
        // 获取当日背诵排行榜
        GetRank,
        // 查询指定用户打卡历史
        QueryUserClock,
        // 获取全部注册用户（下拉框专用，修复报错关键）
        GetAllUser,
        // 心跳包（保持在线）
        HeartBeat,
        // 用户下线
        Logout
    }
}