using Microsoft.EntityFrameworkCore;
using Server.Data;
using Shared.Models;

namespace Server.Services
{
    public class DbService
    {
        private readonly WordStudyContext _context;

        public DbService()
        {
            _context = new WordStudyContext();
            _context.Database.EnsureCreated();
            InitializeData();
        }

        private void InitializeData()
        {
            if (!_context.Words.Any())
            {
                var words = new List<Word>
                {
                    new Word { English = "apple", Chinese = "苹果", Example = "I eat an apple every day.", Difficulty = 1 },
                    new Word { English = "banana", Chinese = "香蕉", Example = "Bananas are yellow.", Difficulty = 1 },
                    new Word { English = "computer", Chinese = "电脑", Example = "I use my computer every day.", Difficulty = 2 },
                    new Word { English = "development", Chinese = "发展", Example = "Economic development is important.", Difficulty = 3 },
                    new Word { English = "environment", Chinese = "环境", Example = "We should protect the environment.", Difficulty = 2 },
                    new Word { English = "family", Chinese = "家庭", Example = "Family is very important.", Difficulty = 1 },
                    new Word { English = "government", Chinese = "政府", Example = "The government made new laws.", Difficulty = 2 },
                    new Word { English = "hospital", Chinese = "医院", Example = "She works at a hospital.", Difficulty = 1 },
                    new Word { English = "important", Chinese = "重要的", Example = "This is very important.", Difficulty = 1 },
                    new Word { English = "journey", Chinese = "旅程", Example = "The journey was long.", Difficulty = 2 },
                    new Word { English = "knowledge", Chinese = "知识", Example = "Knowledge is power.", Difficulty = 2 },
                    new Word { English = "language", Chinese = "语言", Example = "English is a global language.", Difficulty = 1 },
                    new Word { English = "mountain", Chinese = "山", Example = "The mountain is very high.", Difficulty = 1 },
                    new Word { English = "necessary", Chinese = "必要的", Example = "It is necessary to study hard.", Difficulty = 2 },
                    new Word { English = "opportunity", Chinese = "机会", Example = "This is a great opportunity.", Difficulty = 3 },
                    new Word { English = "programming", Chinese = "编程", Example = "Programming is fun.", Difficulty = 2 },
                    new Word { English = "question", Chinese = "问题", Example = "Do you have any questions?", Difficulty = 1 },
                    new Word { English = "restaurant", Chinese = "餐厅", Example = "We ate at a nice restaurant.", Difficulty = 2 },
                    new Word { English = "science", Chinese = "科学", Example = "Science is interesting.", Difficulty = 2 },
                    new Word { English = "technology", Chinese = "技术", Example = "Technology is advancing rapidly.", Difficulty = 2 }
                };
                _context.Words.AddRange(words);
                _context.SaveChanges();
            }
        }

        // 1. 标记为可空类型，消除CS8603警告
        public User? GetUserByUsername(string username)
        {
            return _context.Users.FirstOrDefault(u => u.Username == username);
        }

        public User? GetUserById(int id)
        {
            return _context.Users.FirstOrDefault(u => u.Id == id);
        }

        public bool UsernameExists(string username)
        {
            return _context.Users.Any(u => u.Username == username);
        }

        public void AddUser(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public void UpdateUser(User user)
        {
            _context.Users.Update(user);
            _context.SaveChanges();
        }

        public List<Word> GetRandomWords(int count, int? categoryId = null)
        {
            var query = _context.Words.AsQueryable();
            if (categoryId.HasValue)
            {
                query = query.Where(w => w.CategoryId == categoryId.Value);
            }
            return query.OrderBy(r => Guid.NewGuid()).Take(count).ToList();
        }

        public void AddCheckInRecord(CheckInRecord record)
        {
            _context.CheckInRecords.Add(record);
            _context.SaveChanges();
        }

        public int GetTotalCheckInDays(int userId)
        {
            return _context.CheckInRecords
                .Where(c => c.UserId == userId)
                .Select(c => c.CheckInTime.Date)
                .Distinct()
                .Count();
        }

        public int GetCurrentStreak(int userId)
        {
            var records = _context.CheckInRecords
                .Where(c => c.UserId == userId)
                .Select(c => c.CheckInTime.Date)
                .Distinct()
                .OrderByDescending(d => d)
                .ToList();

            if (!records.Any()) return 0;

            int streak = 1;
            DateTime prevDate = records[0];

            for (int i = 1; i < records.Count; i++)
            {
                if (records[i] == prevDate.AddDays(-1))
                {
                    streak++;
                    prevDate = records[i];
                }
                else
                {
                    break;
                }
            }

            return streak;
        }

        public bool HasCheckedInToday(int userId)
        {
            var today = DateTime.Today;
            return _context.CheckInRecords.Any(c => c.UserId == userId &&
                c.CheckInTime.Date == today);
        }

        public List<CheckInRecord> GetTodayCheckInRecords()
        {
            var today = DateTime.Today;
            return _context.CheckInRecords
                .Include(c => c.User)
                .Where(c => c.CheckInTime.Date == today)
                .OrderByDescending(c => c.CheckInTime)
                .ToList();
        }

        public List<User> GetOnlineUsers()
        {
            return _context.Users.Where(u => u.IsOnline).ToList();
        }

        public List<User> GetAllUsers()
        {
            return _context.Users.ToList();
        }

        public Dictionary<int, int> GetUserTotalScores()
        {
            return _context.CheckInRecords
                .GroupBy(c => c.UserId)
                .ToDictionary(g => g.Key, g => g.Sum(c => c.Score));
        }

        public Dictionary<int, int> GetUserCheckInDays()
        {
            return _context.CheckInRecords
                .GroupBy(c => c.UserId)
                .ToDictionary(g => g.Key, g => g.Select(c => c.CheckInTime.Date).Distinct().Count());
        }
    }
}