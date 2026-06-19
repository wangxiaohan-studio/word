using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonModel
{
    public class WordBank
    {
        public int Id { get; set; }
        // 英文单词
        public string English { get; set; }
        // 中文释义
        public string Chinese { get; set; }
        // 难度 1初中 2高中 3四级
        public int Level { get; set; }
    }
}
