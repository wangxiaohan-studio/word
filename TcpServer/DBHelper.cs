using CommonModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TcpServer;

public class DBHelper
{
    // 注册用户
    public (bool ok, string msg, User? user) Register(string username, string pwd, string nick)
    {
        try
        {
            using var db = new WordDbContext();
            var exist = db.Users.Any(u => u.UserName == username);
            if (exist)
                return (false, "账号已存在", null);

            var newUser = new User()
            {
                UserName = username,
                Password = pwd,
                NickName = nick,
                CreateTime = DateTime.Now
            };
            db.Users.Add(newUser);
            db.SaveChanges();
            return (true, "注册成功", newUser);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"注册异常：{ex.Message}");
            return (false, "数据库操作失败", null);
        }
    }

    // 登录校验
    public (bool ok, string msg, User? user) Login(string username, string pwd)
    {
        try
        {
            using var db = new WordDbContext();
            var u = db.Users.FirstOrDefault(x => x.UserName == username && x.Password == pwd);
            if (u == null)
                return (false, "账号或密码错误", null);
            return (true, "登录成功", u);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"登录查询异常：{ex.Message}");
            return (false, "数据库查询失败", null);
        }
    }

    // 获取全部单词
    public List<WordBank> GetAllWords()
    {
        try
        {
            using var db = new WordDbContext();
            return db.WordBanks.ToList();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"查询单词异常：{ex.Message}");
            return new List<WordBank>();
        }
    }

    // 获取全部注册用户（客户端下拉框需要，你原代码缺失，新增）
    public List<User> GetAllUser()
    {
        try
        {
            using var db = new WordDbContext();
            return db.Users.ToList();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"查询全部用户异常：{ex.Message}");
            return new List<User>();
        }
    }

    // 提交/更新今日打卡
    public bool SubmitClock(int userId, int num)
    {
        try
        {
            using var db = new WordDbContext();
            var today = DateTime.Now.Date;
            var record = db.ClockRecords.FirstOrDefault(r => r.UserId == userId && r.ClockDay == today);
            if (record == null)
            {
                db.ClockRecords.Add(new ClockRecord()
                {
                    UserId = userId,
                    MemorizeNum = num,
                    ClockDay = today
                });
            }
            else
            {
                record.MemorizeNum += num;
            }
            db.SaveChanges();
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"打卡提交异常：{ex.Message}");
            return false;
        }
    }

    // 获取今日排行榜（背诵数量从高到低）
    public List<ClockRecord> GetTodayRank()
    {
        try
        {
            using var db = new WordDbContext();
            var day = DateTime.Now.Date;
            return db.ClockRecords
                .Include(x => x.User)
                .Where(r => r.ClockDay == day)
                .OrderByDescending(r => r.MemorizeNum)
                .ToList();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"排行榜查询异常：{ex.Message}");
            return new List<ClockRecord>();
        }
    }

    // 查询单个用户全部打卡记录
    public List<ClockRecord> GetUserAllClock(int userId)
    {
        try
        {
            using var db = new WordDbContext();
            return db.ClockRecords.Where(r => r.UserId == userId).ToList();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"用户打卡查询异常：{ex.Message}");
            return new List<ClockRecord>();
        }
    }
}