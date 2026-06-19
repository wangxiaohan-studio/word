using Client.Networking;
using Shared.Messages;
using Shared.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Client.Forms
{
    public partial class MainForm : Form
    {
        private readonly TcpClientHelper _tcpClient;
        private readonly int _userId;
        private readonly string _username;
        private List<Word> _currentWords = new List<Word>();
        private int _currentWordIndex = 0;
        private int _correctCount = 0;
        private int _totalCount = 0;

        // 控件字段全部加 ?
        private TabControl? tabControl1;
        private TabPage? tabPageStudy;
        private TabPage? tabPageRankings;
        private TabPage? tabPageFriends;
        private Panel? panelWord;
        private Label? lblWord;
        private Label? lblChinese;
        private Label? lblExample;
        private TextBox? txtAnswer;
        private Button? btnCheck;
        private Button? btnNext;
        private Panel? panelResult;
        private Label? lblResult;
        private Button? btnCheckIn;
        private Button? btnRestart;
        private ProgressBar? progressBar;
        private Label? lblProgress;
        private NumericUpDown? nudWordCount;
        private Button? btnRefreshWords;
        private Label? label1;
        private ListView? listViewRankings;
        private ColumnHeader? columnHeader1;
        private ColumnHeader? columnHeader2;
        private ColumnHeader? columnHeader3;
        private ColumnHeader? columnHeader4;
        private ColumnHeader? columnHeader5;
        private Button? btnGetRankings;
        private ListView? listViewFriends;
        private ColumnHeader? columnHeader6;
        private ColumnHeader? columnHeader7;
        private ColumnHeader? columnHeader8;
        private ColumnHeader? columnHeader9;
        private Button? btnGetFriendsCheckIn;
        private StatusStrip? statusStrip1;
        private ToolStripStatusLabel? lblUsername;

        public MainForm(TcpClientHelper tcpClient, int userId, string username)
        {
            InitializeComponent();
            _tcpClient = tcpClient;
            _userId = userId;
            _username = username;
            _tcpClient.MessageReceived += OnMessageReceived;
            _tcpClient.Disconnected += OnDisconnected;

            if (lblUsername != null)
                lblUsername.Text = $"用户: {username}";

            LoadWords();
        }

        private async void LoadWords()
        {
            if (nudWordCount == null) return;
            int count = (int)nudWordCount.Value;
            _tcpClient.SendMessage(new GetWordsRequest { Count = count });
        }

        private void ShowWord()
        {
            if (panelWord == null || lblWord == null || lblChinese == null || lblExample == null || txtAnswer == null || btnCheck == null || btnNext == null)
                return;

            if (_currentWords.Count == 0)
            {
                lblWord.Text = "暂无单词";
                lblChinese.Text = "";
                lblExample.Text = "";
                txtAnswer.Clear();
                btnCheck.Enabled = false;
                return;
            }

            var word = _currentWords[_currentWordIndex];
            lblWord.Text = word.English;
            lblChinese.Text = "";
            lblExample.Text = "";
            txtAnswer.Clear();
            btnCheck.Enabled = true;
            btnNext.Enabled = false;
        }

        private void btnCheck_Click(object? sender, EventArgs e)
        {
            if (_currentWords.Count == 0 || txtAnswer == null || lblChinese == null || lblExample == null || btnCheck == null || btnNext == null)
                return;

            var word = _currentWords[_currentWordIndex];
            string userAnswer = txtAnswer.Text.Trim().ToLower();
            string correctAnswer = word.Chinese.Trim().ToLower();

            _totalCount++;

            if (userAnswer == correctAnswer)
            {
                _correctCount++;
                lblChinese.Text = $"✓ {word.Chinese}";
                lblChinese.ForeColor = Color.Green;
            }
            else
            {
                lblChinese.Text = $"✗ {word.Chinese}";
                lblChinese.ForeColor = Color.Red;
            }

            lblExample.Text = $"例句: {word.Example}";
            btnCheck.Enabled = false;
            btnNext.Enabled = true;

            UpdateProgress();
        }

        private void btnNext_Click(object? sender, EventArgs e)
        {
            if (_currentWordIndex < _currentWords.Count - 1)
            {
                _currentWordIndex++;
                ShowWord();
            }
            else
            {
                FinishStudy();
            }
        }

        private void FinishStudy()
        {
            if (panelWord == null || panelResult == null || lblResult == null || btnCheckIn == null)
                return;

            int score = _correctCount * 10;
            lblResult.Text = $"学习完成！\n正确: {_correctCount}/{_totalCount}\n得分: {score}";
            panelWord.Visible = false;
            panelResult.Visible = true;
            btnCheckIn.Enabled = true;
        }

        private void btnCheckIn_Click(object? sender, EventArgs e)
        {
            int score = _correctCount * 10;
            _tcpClient.SendMessage(new CheckInRequest
            {
                UserId = _userId,
                WordsCount = _totalCount,
                Score = score
            });
        }

        private void btnRestart_Click(object? sender, EventArgs e)
        {
            _currentWordIndex = 0;
            _correctCount = 0;
            _totalCount = 0;

            if (panelResult != null) panelResult.Visible = false;
            if (panelWord != null) panelWord.Visible = true;

            LoadWords();
        }

        private void btnRefreshWords_Click(object? sender, EventArgs e)
        {
            _currentWordIndex = 0;
            _correctCount = 0;
            _totalCount = 0;
            LoadWords();
        }

        private void UpdateProgress()
        {
            if (lblProgress == null || progressBar == null) return;

            lblProgress.Text = $"{_currentWordIndex + 1}/{_currentWords.Count}";
            if (_currentWords.Count > 0)
            {
                progressBar.Value = (_currentWordIndex + 1) * 100 / _currentWords.Count;
            }
            else
            {
                progressBar.Value = 0;
            }
        }

        private void OnMessageReceived(BaseMessage message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<BaseMessage>(OnMessageReceived), message);
                return;
            }

            switch (message.Type)
            {
                case MessageType.GetWordsResponse:
                    HandleGetWordsResponse((GetWordsResponse)message);
                    break;
                case MessageType.CheckInResponse:
                    HandleCheckInResponse((CheckInResponse)message);
                    break;
                case MessageType.GetRankingsResponse:
                    HandleGetRankingsResponse((GetRankingsResponse)message);
                    break;
                case MessageType.GetFriendsCheckInResponse:
                    HandleGetFriendsCheckInResponse((GetFriendsCheckInResponse)message);
                    break;
                case MessageType.Error:
                    MessageBox.Show(((ErrorMessage)message).Error);
                    break;
            }
        }

        private void HandleGetWordsResponse(GetWordsResponse response)
        {
            _currentWords = response.Words;
            _currentWordIndex = 0;
            _correctCount = 0;
            _totalCount = 0;
            ShowWord();
            UpdateProgress();
        }

        private void HandleCheckInResponse(CheckInResponse response)
        {
            if (response.Success)
            {
                MessageBox.Show($"{response.Message}\n累计打卡: {response.TotalDays}天\n连续打卡: {response.Streak}天");
                if (btnCheckIn != null) btnCheckIn.Enabled = false;
            }
            else
            {
                MessageBox.Show(response.Message);
            }
        }

        private void HandleGetRankingsResponse(GetRankingsResponse response)
        {
            if (listViewRankings == null) return;
            listViewRankings.Items.Clear();
            foreach (var item in response.Rankings)
            {
                var listItem = new ListViewItem(item.Rank.ToString());
                listItem.SubItems.Add(item.Username);
                listItem.SubItems.Add(item.TotalScore.ToString());
                listItem.SubItems.Add(item.CheckInDays.ToString());
                listItem.SubItems.Add(item.IsOnline ? "在线" : "离线");
                listViewRankings.Items.Add(listItem);
            }
        }

        private void HandleGetFriendsCheckInResponse(GetFriendsCheckInResponse response)
        {
            if (listViewFriends == null) return;
            listViewFriends.Items.Clear();
            foreach (var item in response.FriendsCheckIn)
            {
                var listItem = new ListViewItem(item.Username);
                listItem.SubItems.Add(item.WordsCount.ToString());
                listItem.SubItems.Add(item.CheckInTime.ToString("HH:mm"));
                listItem.SubItems.Add(item.IsOnline ? "在线" : "离线");
                listViewFriends.Items.Add(listItem);
            }
        }

        private void OnDisconnected()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(OnDisconnected));
                return;
            }

            MessageBox.Show("与服务器断开连接");
            this.Close();
        }

        private void btnGetRankings_Click(object? sender, EventArgs e)
        {
            _tcpClient.SendMessage(new GetRankingsRequest { TopN = 10 });
        }

        private void btnGetFriendsCheckIn_Click(object? sender, EventArgs e)
        {
            _tcpClient.SendMessage(new GetFriendsCheckInRequest());
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _tcpClient.Disconnect();
        }

        #region 自动生成的InitializeComponent（原样保留）
        private void InitializeComponent()
        {
            this.tabControl1 = new TabControl();
            this.tabPageStudy = new TabPage();
            this.panelResult = new Panel();
            this.btnRestart = new Button();
            this.btnCheckIn = new Button();
            this.lblResult = new Label();
            this.panelWord = new Panel();
            this.btnNext = new Button();
            this.btnCheck = new Button();
            this.txtAnswer = new TextBox();
            this.lblExample = new Label();
            this.lblChinese = new Label();
            this.lblWord = new Label();
            this.progressBar = new ProgressBar();
            this.lblProgress = new Label();
            this.nudWordCount = new NumericUpDown();
            this.btnRefreshWords = new Button();
            this.label1 = new Label();
            this.tabPageRankings = new TabPage();
            this.btnGetRankings = new Button();
            this.listViewRankings = new ListView();
            this.columnHeader1 = new ColumnHeader();
            this.columnHeader2 = new ColumnHeader();
            this.columnHeader3 = new ColumnHeader();
            this.columnHeader4 = new ColumnHeader();
            this.columnHeader5 = new ColumnHeader();
            this.tabPageFriends = new TabPage();
            this.btnGetFriendsCheckIn = new Button();
            this.listViewFriends = new ListView();
            this.columnHeader6 = new ColumnHeader();
            this.columnHeader7 = new ColumnHeader();
            this.columnHeader8 = new ColumnHeader();
            this.columnHeader9 = new ColumnHeader();
            this.statusStrip1 = new StatusStrip();
            this.lblUsername = new ToolStripStatusLabel();
            this.tabControl1.SuspendLayout();
            this.tabPageStudy.SuspendLayout();
            this.panelResult.SuspendLayout();
            this.panelWord.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudWordCount)).BeginInit();
            this.tabPageRankings.SuspendLayout();
            this.tabPageFriends.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageStudy);
            this.tabControl1.Controls.Add(this.tabPageRankings);
            this.tabControl1.Controls.Add(this.tabPageFriends);
            this.tabControl1.Location = new Point(10, 10);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new Size(560, 400);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPageStudy
            // 
            this.tabPageStudy.Controls.Add(this.panelResult);
            this.tabPageStudy.Controls.Add(this.panelWord);
            this.tabPageStudy.Controls.Add(this.progressBar);
            this.tabPageStudy.Controls.Add(this.lblProgress);
            this.tabPageStudy.Controls.Add(this.nudWordCount);
            this.tabPageStudy.Controls.Add(this.btnRefreshWords);
            this.tabPageStudy.Controls.Add(this.label1);
            this.tabPageStudy.Location = new Point(4, 24);
            this.tabPageStudy.Name = "tabPageStudy";
            this.tabPageStudy.Padding = new Padding(3);
            this.tabPageStudy.Size = new Size(552, 372);
            this.tabPageStudy.TabIndex = 0;
            this.tabPageStudy.Text = "单词背诵";
            this.tabPageStudy.UseVisualStyleBackColor = true;
            // 
            // panelResult
            // 
            this.panelResult.Controls.Add(this.btnRestart);
            this.panelResult.Controls.Add(this.btnCheckIn);
            this.panelResult.Controls.Add(this.lblResult);
            this.panelResult.Location = new Point(30, 80);
            this.panelResult.Name = "panelResult";
            this.panelResult.Size = new Size(480, 220);
            this.panelResult.TabIndex = 6;
            this.panelResult.Visible = false;
            // 
            // btnRestart
            // 
            this.btnRestart.Location = new Point(250, 150);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new Size(100, 30);
            this.btnRestart.TabIndex = 2;
            this.btnRestart.Text = "重新学习";
            this.btnRestart.UseVisualStyleBackColor = true;
            this.btnRestart.Click += new EventHandler(this.btnRestart_Click);
            // 
            // btnCheckIn
            // 
            this.btnCheckIn.Location = new Point(130, 150);
            this.btnCheckIn.Name = "btnCheckIn";
            this.btnCheckIn.Size = new Size(100, 30);
            this.btnCheckIn.TabIndex = 1;
            this.btnCheckIn.Text = "打卡";
            this.btnCheckIn.UseVisualStyleBackColor = true;
            this.btnCheckIn.Click += new EventHandler(this.btnCheckIn_Click);
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new Font("宋体", 18F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblResult.Location = new Point(150, 60);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new Size(180, 24);
            this.lblResult.TabIndex = 0;
            this.lblResult.Text = "学习完成！";
            // 
            // panelWord
            // 
            this.panelWord.Controls.Add(this.btnNext);
            this.panelWord.Controls.Add(this.btnCheck);
            this.panelWord.Controls.Add(this.txtAnswer);
            this.panelWord.Controls.Add(this.lblExample);
            this.panelWord.Controls.Add(this.lblChinese);
            this.panelWord.Controls.Add(this.lblWord);
            this.panelWord.Location = new Point(30, 80);
            this.panelWord.Name = "panelWord";
            this.panelWord.Size = new Size(480, 220);
            this.panelWord.TabIndex = 5;
            // 
            // btnNext
            // 
            this.btnNext.Location = new Point(250, 170);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new Size(100, 30);
            this.btnNext.TabIndex = 5;
            this.btnNext.Text = "下一个";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new EventHandler(this.btnNext_Click);
            this.btnNext.Enabled = false;
            // 
            // btnCheck
            // 
            this.btnCheck.Location = new Point(130, 170);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new Size(100, 30);
            this.btnCheck.TabIndex = 4;
            this.btnCheck.Text = "检查答案";
            this.btnCheck.UseVisualStyleBackColor = true;
            this.btnCheck.Click += new EventHandler(this.btnCheck_Click);
            // 
            // txtAnswer
            // 
            this.txtAnswer.Location = new Point(120, 120);
            this.txtAnswer.Name = "txtAnswer";
            this.txtAnswer.Size = new Size(240, 23);
            this.txtAnswer.TabIndex = 3;
            // 
            // lblExample
            // 
            this.lblExample.AutoSize = true;
            this.lblExample.Location = new Point(60, 90);
            this.lblExample.Name = "lblExample";
            this.lblExample.Size = new Size(53, 15);
            this.lblExample.TabIndex = 2;
            this.lblExample.Text = "例句:";
            // 
            // lblChinese
            // 
            this.lblChinese.AutoSize = true;
            this.lblChinese.Font = new Font("宋体", 14F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblChinese.Location = new Point(60, 60);
            this.lblChinese.Name = "lblChinese";
            this.lblChinese.Size = new Size(60, 19);
            this.lblChinese.TabIndex = 1;
            // 
            // lblWord
            // 
            this.lblWord.Font = new Font("宋体", 24F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblWord.Location = new Point(60, 20);
            this.lblWord.Name = "lblWord";
            this.lblWord.Size = new Size(350, 35);
            this.lblWord.TabIndex = 0;
            // 
            // progressBar
            // 
            this.progressBar.Location = new Point(30, 320);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new Size(480, 20);
            this.progressBar.TabIndex = 4;
            // 
            // lblProgress
            // 
            this.lblProgress.AutoSize = true;
            this.lblProgress.Location = new Point(250, 345);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new Size(30, 15);
            this.lblProgress.TabIndex = 3;
            this.lblProgress.Text = "0/0";
            // 
            // nudWordCount
            // 
            this.nudWordCount.Location = new Point(100, 30);
            this.nudWordCount.Name = "nudWordCount";
            this.nudWordCount.Size = new Size(60, 23);
            this.nudWordCount.TabIndex = 2;
            this.nudWordCount.Value = 10;
            // 
            // btnRefreshWords
            // 
            this.btnRefreshWords.Location = new Point(180, 28);
            this.btnRefreshWords.Name = "btnRefreshWords";
            this.btnRefreshWords.Size = new Size(100, 25);
            this.btnRefreshWords.TabIndex = 1;
            this.btnRefreshWords.Text = "刷新单词";
            this.btnRefreshWords.UseVisualStyleBackColor = true;
            this.btnRefreshWords.Click += new EventHandler(this.btnRefreshWords_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new Point(30, 33);
            this.label1.Name = "label1";
            this.label1.Size = new Size(63, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "单词数量:";
            // 
            // tabPageRankings
            // 
            this.tabPageRankings.Controls.Add(this.btnGetRankings);
            this.tabPageRankings.Controls.Add(this.listViewRankings);
            this.tabPageRankings.Location = new Point(4, 24);
            this.tabPageRankings.Name = "tabPageRankings";
            this.tabPageRankings.Padding = new Padding(3);
            this.tabPageRankings.Size = new Size(552, 372);
            this.tabPageRankings.TabIndex = 1;
            this.tabPageRankings.Text = "排行榜";
            this.tabPageRankings.UseVisualStyleBackColor = true;
            // 
            // btnGetRankings
            // 
            this.btnGetRankings.Location = new Point(220, 20);
            this.btnGetRankings.Name = "btnGetRankings";
            this.btnGetRankings.Size = new Size(100, 25);
            this.btnGetRankings.TabIndex = 1;
            this.btnGetRankings.Text = "刷新排行榜";
            this.btnGetRankings.UseVisualStyleBackColor = true;
            this.btnGetRankings.Click += new EventHandler(this.btnGetRankings_Click);
            // 
            // listViewRankings
            // 
            this.listViewRankings.Columns.AddRange(new ColumnHeader[] { this.columnHeader1, this.columnHeader2, this.columnHeader3, this.columnHeader4, this.columnHeader5 });
            this.listViewRankings.Location = new Point(20, 60);
            this.listViewRankings.Name = "listViewRankings";
            this.listViewRankings.Size = new Size(510, 290);
            this.listViewRankings.TabIndex = 0;
            this.listViewRankings.UseCompatibleStateImageBehavior = false;
            this.listViewRankings.View = View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "排名";
            this.columnHeader1.Width = 60;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "用户名";
            this.columnHeader2.Width = 120;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "总得分";
            this.columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "打卡天数";
            this.columnHeader4.Width = 100;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "状态";
            this.columnHeader5.Width = 80;
            // 
            // tabPageFriends
            // 
            this.tabPageFriends.Controls.Add(this.btnGetFriendsCheckIn);
            this.tabPageFriends.Controls.Add(this.listViewFriends);
            this.tabPageFriends.Location = new Point(4, 24);
            this.tabPageFriends.Name = "tabPageFriends";
            this.tabPageFriends.Padding = new Padding(3);
            this.tabPageFriends.Size = new Size(552, 372);
            this.tabPageFriends.TabIndex = 2;
            this.tabPageFriends.Text = "好友打卡";
            this.tabPageFriends.UseVisualStyleBackColor = true;
            // 
            // btnGetFriendsCheckIn
            // 
            this.btnGetFriendsCheckIn.Location = new Point(220, 20);
            this.btnGetFriendsCheckIn.Name = "btnGetFriendsCheckIn";
            this.btnGetFriendsCheckIn.Size = new Size(100, 25);
            this.btnGetFriendsCheckIn.TabIndex = 1;
            this.btnGetFriendsCheckIn.Text = "刷新打卡";
            this.btnGetFriendsCheckIn.UseVisualStyleBackColor = true;
            this.btnGetFriendsCheckIn.Click += new EventHandler(this.btnGetFriendsCheckIn_Click);
            // 
            // listViewFriends
            // 
            this.listViewFriends.Columns.AddRange(new ColumnHeader[] { this.columnHeader6, this.columnHeader7, this.columnHeader8, this.columnHeader9 });
            this.listViewFriends.Location = new Point(20, 60);
            this.listViewFriends.Name = "listViewFriends";
            this.listViewFriends.Size = new Size(510, 290);
            this.listViewFriends.TabIndex = 0;
            this.listViewFriends.UseCompatibleStateImageBehavior = false;
            this.listViewFriends.View = View.Details;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "用户名";
            this.columnHeader6.Width = 150;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "背诵单词数";
            this.columnHeader7.Width = 120;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "打卡时间";
            this.columnHeader8.Width = 120;
            // 
            // columnHeader9
            // 
            this.columnHeader9.Text = "状态";
            this.columnHeader9.Width = 80;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new ToolStripItem[] { this.lblUsername });
            this.statusStrip1.Location = new Point(0, 412);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new Size(584, 22);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblUsername
            // 
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new Size(100, 17);
            this.lblUsername.Text = "用户:";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(584, 434);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.tabControl1);
            this.Name = "MainForm";
            this.Text = "单词背诵打卡系统";
            this.FormClosing += new FormClosingEventHandler(this.MainForm_FormClosing);
            this.tabControl1.ResumeLayout(false);
            this.tabPageStudy.ResumeLayout(false);
            this.tabPageStudy.PerformLayout();
            this.panelResult.ResumeLayout(false);
            this.panelResult.PerformLayout();
            this.panelWord.ResumeLayout(false);
            this.panelWord.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudWordCount)).EndInit();
            this.tabPageRankings.ResumeLayout(false);
            this.tabPageFriends.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion
    }
}