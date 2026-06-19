namespace WordClientWinForm
{
    partial class FrmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblLoginNick = new Label();
            btnExit = new Button();
            tabMainFunc = new TabControl();
            tabWordStudy = new TabPage();
            btnClockSubmit = new Button();
            btnNext = new Button();
            btnShowMean = new Button();
            lblCn = new Label();
            lblEng = new Label();
            lblTodayNum = new Label();
            tabRank = new TabPage();
            dgvRank = new DataGridView();
            tabClockRecord = new TabPage();
            dgvRecord = new DataGridView();
            cbxUserList = new ComboBox();
            lblSelectUser = new Label();
            tabUserInfo = new TabPage();
            lblCreateTime = new Label();
            lblInfoNick = new Label();
            lblUserName = new Label();
            lblId = new Label();
            lblInfoTitle = new Label();
            tabMainFunc.SuspendLayout();
            tabWordStudy.SuspendLayout();
            tabRank.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRank).BeginInit();
            tabClockRecord.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecord).BeginInit();
            tabUserInfo.SuspendLayout();
            SuspendLayout();
            // 
            // lblLoginNick
            // 
            lblLoginNick.AutoSize = true;
            lblLoginNick.Font = new Font("微软雅黑", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblLoginNick.Location = new Point(15, 10);
            lblLoginNick.Name = "lblLoginNick";
            lblLoginNick.Size = new Size(96, 36);
            lblLoginNick.TabIndex = 0;
            lblLoginNick.Text = "未登录";
            // 
            // btnExit
            // 
            btnExit.Location = new Point(780, 8);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(90, 79);
            btnExit.TabIndex = 1;
            btnExit.Text = "退出登录";
            btnExit.UseVisualStyleBackColor = true;
            // 
            // tabMainFunc
            // 
            tabMainFunc.Controls.Add(tabWordStudy);
            tabMainFunc.Controls.Add(tabRank);
            tabMainFunc.Controls.Add(tabClockRecord);
            tabMainFunc.Controls.Add(tabUserInfo);
            tabMainFunc.Location = new Point(119, 117);
            tabMainFunc.Name = "tabMainFunc";
            tabMainFunc.SelectedIndex = 0;
            tabMainFunc.Size = new Size(522, 321);
            tabMainFunc.TabIndex = 2;
            // 
            // tabWordStudy
            // 
            tabWordStudy.Controls.Add(btnClockSubmit);
            tabWordStudy.Controls.Add(btnNext);
            tabWordStudy.Controls.Add(btnShowMean);
            tabWordStudy.Controls.Add(lblCn);
            tabWordStudy.Controls.Add(lblEng);
            tabWordStudy.Controls.Add(lblTodayNum);
            tabWordStudy.Location = new Point(8, 45);
            tabWordStudy.Name = "tabWordStudy";
            tabWordStudy.Padding = new Padding(3);
            tabWordStudy.Size = new Size(506, 268);
            tabWordStudy.TabIndex = 0;
            tabWordStudy.Text = "单词背诵";
            tabWordStudy.UseVisualStyleBackColor = true;
           
            // 
            // btnClockSubmit
            // 
            btnClockSubmit.Location = new Point(228, 216);
            btnClockSubmit.Name = "btnClockSubmit";
            btnClockSubmit.Size = new Size(248, 46);
            btnClockSubmit.TabIndex = 5;
            btnClockSubmit.Text = "提交今日打卡记录";
            btnClockSubmit.UseVisualStyleBackColor = true;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(216, 175);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(160, 39);
            btnNext.TabIndex = 4;
            btnNext.Text = "下一个单词";
            btnNext.UseVisualStyleBackColor = true;
            // 
            // btnShowMean
            // 
            btnShowMean.Location = new Point(30, 175);
            btnShowMean.Name = "btnShowMean";
            btnShowMean.Size = new Size(169, 39);
            btnShowMean.TabIndex = 3;
            btnShowMean.Text = "显示中文释义";
            btnShowMean.UseVisualStyleBackColor = true;
            // 
            // lblCn
            // 
            lblCn.AutoSize = true;
            lblCn.Location = new Point(240, 117);
            lblCn.Name = "lblCn";
            lblCn.Size = new Size(158, 31);
            lblCn.TabIndex = 2;
            lblCn.Text = "苹果；苹果树";
            lblCn.TextAlign = ContentAlignment.MiddleCenter;
            lblCn.Visible = false;
            // 
            // lblEng
            // 
            lblEng.AutoSize = true;
            lblEng.Font = new Font("微软雅黑", 22.125F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblEng.Location = new Point(30, 80);
            lblEng.Name = "lblEng";
            lblEng.Size = new Size(191, 78);
            lblEng.TabIndex = 1;
            lblEng.Text = "apple";
            lblEng.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTodayNum
            // 
            lblTodayNum.AutoSize = true;
            lblTodayNum.Font = new Font("Microsoft YaHei UI", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblTodayNum.Location = new Point(30, 30);
            lblTodayNum.Name = "lblTodayNum";
            lblTodayNum.Size = new Size(305, 39);
            lblTodayNum.TabIndex = 0;
            lblTodayNum.Text = "今日已背诵单词：0 个";
            // 
            // tabRank
            // 
            tabRank.Controls.Add(dgvRank);
            tabRank.Location = new Point(8, 45);
            tabRank.Name = "tabRank";
            tabRank.Padding = new Padding(3);
            tabRank.Size = new Size(506, 268);
            tabRank.TabIndex = 1;
            tabRank.Text = "今日排行榜";
            tabRank.UseVisualStyleBackColor = true;
            // 
            // dgvRank
            // 
            dgvRank.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRank.Dock = DockStyle.Fill;
            dgvRank.Location = new Point(3, 3);
            dgvRank.Name = "dgvRank";
            dgvRank.RowHeadersWidth = 82;
            dgvRank.Size = new Size(500, 262);
            dgvRank.TabIndex = 0;
            // 
            // tabClockRecord
            // 
            tabClockRecord.Controls.Add(dgvRecord);
            tabClockRecord.Controls.Add(cbxUserList);
            tabClockRecord.Controls.Add(lblSelectUser);
            tabClockRecord.Location = new Point(8, 45);
            tabClockRecord.Name = "tabClockRecord";
            tabClockRecord.Padding = new Padding(3);
            tabClockRecord.Size = new Size(506, 268);
            tabClockRecord.TabIndex = 2;
            tabClockRecord.Text = "好友打卡记录";
            tabClockRecord.UseVisualStyleBackColor = true;
            // 
            // dgvRecord
            // 
            dgvRecord.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecord.Dock = DockStyle.Bottom;
            dgvRecord.Location = new Point(3, 85);
            dgvRecord.Name = "dgvRecord";
            dgvRecord.RowHeadersWidth = 82;
            dgvRecord.Size = new Size(500, 180);
            dgvRecord.TabIndex = 2;
            // 
            // cbxUserList
            // 
            cbxUserList.FormattingEnabled = true;
            cbxUserList.Location = new Point(220, 14);
            cbxUserList.Name = "cbxUserList";
            cbxUserList.Size = new Size(242, 39);
            cbxUserList.TabIndex = 1;
            // 
            // lblSelectUser
            // 
            lblSelectUser.AutoSize = true;
            lblSelectUser.Location = new Point(32, 14);
            lblSelectUser.Name = "lblSelectUser";
            lblSelectUser.Size = new Size(182, 31);
            lblSelectUser.TabIndex = 0;
            lblSelectUser.Text = "选择查看用户：";
            // 
            // tabUserInfo
            // 
            tabUserInfo.Controls.Add(lblCreateTime);
            tabUserInfo.Controls.Add(lblInfoNick);
            tabUserInfo.Controls.Add(lblUserName);
            tabUserInfo.Controls.Add(lblId);
            tabUserInfo.Controls.Add(lblInfoTitle);
            tabUserInfo.Location = new Point(8, 45);
            tabUserInfo.Name = "tabUserInfo";
            tabUserInfo.Padding = new Padding(3);
            tabUserInfo.Size = new Size(506, 268);
            tabUserInfo.TabIndex = 3;
            tabUserInfo.Text = "个人信息";
            tabUserInfo.UseVisualStyleBackColor = true;
            // 
            // lblCreateTime
            // 
            lblCreateTime.AutoSize = true;
            lblCreateTime.Location = new Point(30, 200);
            lblCreateTime.Name = "lblCreateTime";
            lblCreateTime.Size = new Size(134, 31);
            lblCreateTime.TabIndex = 4;
            lblCreateTime.Text = "注册时间：";
            // 
            // lblInfoNick
            // 
            lblInfoNick.AutoSize = true;
            lblInfoNick.Location = new Point(30, 160);
            lblInfoNick.Name = "lblInfoNick";
            lblInfoNick.Size = new Size(86, 31);
            lblInfoNick.TabIndex = 3;
            lblInfoNick.Text = "昵称：";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(30, 120);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(110, 31);
            lblUserName.TabIndex = 2;
            lblUserName.Text = "账号名：";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(30, 80);
            lblId.Name = "lblId";
            lblId.Size = new Size(118, 31);
            lblId.TabIndex = 1;
            lblId.Text = "账号 ID：";
            // 
            // lblInfoTitle
            // 
            lblInfoTitle.AutoSize = true;
            lblInfoTitle.Font = new Font("Microsoft YaHei UI", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblInfoTitle.Location = new Point(30, 30);
            lblInfoTitle.Name = "lblInfoTitle";
            lblInfoTitle.Size = new Size(191, 39);
            lblInfoTitle.TabIndex = 0;
            lblInfoTitle.Text = "个人账号信息";
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(874, 529);
            Controls.Add(tabMainFunc);
            Controls.Add(btnExit);
            Controls.Add(lblLoginNick);
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "单词背诵系统 - 主界面";
            Load += FrmMain_Load;
            tabMainFunc.ResumeLayout(false);
            tabWordStudy.ResumeLayout(false);
            tabWordStudy.PerformLayout();
            tabRank.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRank).EndInit();
            tabClockRecord.ResumeLayout(false);
            tabClockRecord.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecord).EndInit();
            tabUserInfo.ResumeLayout(false);
            tabUserInfo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLoginNick;
        private Button btnExit;
        private TabControl tabMainFunc;
        private TabPage tabWordStudy;
        private TabPage tabRank;
        private TabPage tabClockRecord;
        private TabPage tabUserInfo;
        private Label lblEng;
        private Label lblTodayNum;
        private Button btnClockSubmit;
        private Button btnNext;
        private Button btnShowMean;
        private Label lblCn;
        private DataGridView dgvRank;
        private DataGridView dgvRecord;
        private ComboBox cbxUserList;
        private Label lblSelectUser;
        private Label lblUserName;
        private Label lblId;
        private Label lblInfoTitle;
        private Label lblInfoNick;
        private Label lblCreateTime;
    }
}