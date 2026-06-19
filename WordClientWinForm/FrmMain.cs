using CommonModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace WordClientWinForm
{
    public partial class FrmMain : Form
    {
        // 本地缓存单词列表
        private List<WordBank> _wordAllList = new List<WordBank>();
        // 当前展示单词下标
        private int _currentWordIndex = 0;
        // 今日背诵总数
        private int _todayMemorizeCount = 0;

        public FrmMain()
        {
            InitializeComponent();
        }

        /// <summary>窗体加载初始化全部数据</summary>
        private void FrmMain_Load(object sender, EventArgs e)
        {
            User loginUser = TcpClientHelper.Instance.CurrentLoginUser;
            lblLoginNick.Text = loginUser.NickName;

            LoadAllWordData();
            RefreshCurrentWordView();
            LoadRankData();
            LoadAllUserToComboBox();
            FillPersonalInfo();
        }

        /// <summary>拉取全部单词缓存本地</summary>
        private void LoadAllWordData()
        {
            TcpMessage req = new TcpMessage()
            {
                Cmd = CommonModel.CommandType.GetAllWord,
                UserId = TcpClientHelper.Instance.CurrentLoginUser.Id
            };
            TcpMessage res = TcpClientHelper.Instance.SendAndReceive(req);
            if (res.Success)
            {
                _wordAllList = JsonConvert.DeserializeObject<List<WordBank>>(res.DataJson);
            }
        }

        /// <summary>刷新当前单词界面</summary>
        private void RefreshCurrentWordView()
        {
            if (_wordAllList.Count == 0)
            {
                lblEng.Text = "暂无单词数据，请联系管理员";
                lblCn.Text = "";
                lblCn.Visible = false;
                return;
            }
            WordBank word = _wordAllList[_currentWordIndex];
            lblEng.Text = word.English;
            lblCn.Text = word.Chinese;
            lblCn.Visible = false;
            lblTodayNum.Text = $"今日已背诵：{_todayMemorizeCount} 个";
        }

        /// <summary>加载今日排行榜</summary>
        private void LoadRankData()
        {
            TcpMessage req = new TcpMessage()
            {
                Cmd = CommonModel.CommandType.GetRank,
                UserId = TcpClientHelper.Instance.CurrentLoginUser.Id
            };
            TcpMessage res = TcpClientHelper.Instance.SendAndReceive(req);
            if (res.Success)
            {
                var rankList = JsonConvert.DeserializeObject<List<ClockRecord>>(res.DataJson);
                dgvRank.DataSource = rankList;
            }
        }

        /// <summary>加载全部用户到下拉框</summary>
        private void LoadAllUserToComboBox()
        {
            TcpMessage req = new TcpMessage()
            {
                Cmd = CommonModel.CommandType.GetAllUser,
                UserId = TcpClientHelper.Instance.CurrentLoginUser.Id
            };
            TcpMessage res = TcpClientHelper.Instance.SendAndReceive(req);
            if (res.Success)
            {
                var userList = JsonConvert.DeserializeObject<List<User>>(res.DataJson);
                cbxUserList.DataSource = userList;
                cbxUserList.DisplayMember = "NickName";
                cbxUserList.ValueMember = "Id";
            }
        }

        /// <summary>填充个人信息页面文字</summary>
        private void FillPersonalInfo()
        {
            User u = TcpClientHelper.Instance.CurrentLoginUser;
            lblId.Text = $"账号 ID：{u.Id}";
            lblUserName.Text = $"账号名：{u.UserName}";
            // 此处如果你的昵称标签不是lblInfoNick，修改这里的控件名
            lblInfoNick.Text = $"昵称：{u.NickName}";
            lblCreateTime.Text = $"注册时间：{u.CreateTime:yyyy-MM-dd}";
        }

        /// <summary>显示释义按钮</summary>
        private void btnShowMean_Click(object sender, EventArgs e)
        {
            lblCn.Visible = true;
        }

        /// <summary>下一个单词按钮</summary>
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_wordAllList.Count == 0) return;
            _currentWordIndex++;
            if (_currentWordIndex >= _wordAllList.Count)
                _currentWordIndex = 0;
            _todayMemorizeCount++;
            RefreshCurrentWordView();
        }

        /// <summary>提交今日打卡</summary>
        private void btnClockSubmit_Click(object sender, EventArgs e)
        {
            User currUser = TcpClientHelper.Instance.CurrentLoginUser;
            ClockRecord record = new ClockRecord()
            {
                UserId = currUser.Id,
                MemorizeNum = _todayMemorizeCount,
                ClockDay = DateTime.Now.Date
            };

            TcpMessage sendMsg = new TcpMessage()
            {
                Cmd = CommonModel.CommandType.SubmitClock,
                UserId = currUser.Id,
                DataJson = JsonConvert.SerializeObject(record)
            };

            TcpMessage res = TcpClientHelper.Instance.SendAndReceive(sendMsg);
            if (res.Success)
            {
                MessageBox.Show("今日打卡提交成功！排行榜已更新");
                LoadRankData();
            }
            else
            {
                MessageBox.Show($"打卡失败：{res.Msg}");
            }
        }

        /// <summary>下拉框切换用户，查询打卡记录</summary>
        private void cbxUserList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxUserList.SelectedValue == null) return;
            int selectUserId = Convert.ToInt32(cbxUserList.SelectedValue);
            TcpMessage req = new TcpMessage()
            {
                Cmd = CommonModel.CommandType.QueryUserClock,
                UserId = selectUserId
            };
            TcpMessage res = TcpClientHelper.Instance.SendAndReceive(req);
            if (res.Success)
            {
                var recordList = JsonConvert.DeserializeObject<List<ClockRecord>>(res.DataJson);
                dgvRecord.DataSource = recordList;
            }
        }

        /// <summary>退出登录按钮</summary>
        private void btnExit_Click(object sender, EventArgs e)
        {
            TcpClientHelper.Instance.LogoutAndClose();
            FrmLoginRegister loginForm = new FrmLoginRegister();
            loginForm.Show();
            this.Close();
        }
    }
}
