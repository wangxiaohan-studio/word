using Client.Networking;
using Shared.Messages;
using System;
using System.Windows.Forms;

namespace Client.Forms
{
    public partial class LoginForm : Form
    {
        private readonly TcpClientHelper _tcpClient;
        public event Action<int, string>? LoginSuccess;

        // 所有控件字段都加 ?
        private Button? btnConnect;
        private TextBox? txtServerIp;
        private TextBox? txtServerPort;
        private Label? lblStatus;
        private TabControl? tabControl1;
        private TabPage? tabPageLogin;
        private TabPage? tabPageRegister;
        private Button? btnLogin;
        private TextBox? txtLoginPassword;
        private TextBox? txtLoginUsername;
        private Label? label3;
        private Label? label2;
        private Button? btnRegister;
        private TextBox? txtRegisterEmail;
        private TextBox? txtRegisterConfirmPassword;
        private TextBox? txtRegisterPassword;
        private TextBox? txtRegisterUsername;
        private Label? label7;
        private Label? label6;
        private Label? label5;
        private Label? label4;
        private Label? label1;
        private Label? label8;

        public LoginForm()
        {
            InitializeComponent();
            _tcpClient = new TcpClientHelper();
            _tcpClient.MessageReceived += OnMessageReceived;
            _tcpClient.Disconnected += OnDisconnected;
        }

        private async void btnConnect_Click(object? sender, EventArgs e)
        {
            if (txtServerIp == null || txtServerPort == null || btnConnect == null || lblStatus == null || tabControl1 == null)
                return;

            string ip = txtServerIp.Text.Trim();
            int port = int.TryParse(txtServerPort.Text.Trim(), out int p) ? p : 8888;

            btnConnect.Enabled = false;
            lblStatus.Text = "正在连接...";

            bool connected = await _tcpClient.Connect(ip, port);

            if (connected)
            {
                lblStatus.Text = "已连接";
                lblStatus.ForeColor = Color.Green;
                tabControl1.Enabled = true;
            }
            else
            {
                lblStatus.Text = "连接失败";
                lblStatus.ForeColor = Color.Red;
                btnConnect.Enabled = true;
            }
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            if (txtLoginUsername == null || txtLoginPassword == null || btnLogin == null)
                return;

            if (!_tcpClient.IsConnected)
            {
                MessageBox.Show("请先连接服务器");
                return;
            }

            string username = txtLoginUsername.Text.Trim();
            string password = txtLoginPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("请输入用户名和密码");
                return;
            }

            _tcpClient.SendMessage(new LoginRequest { Username = username, Password = password });
        }

        private void btnRegister_Click(object? sender, EventArgs e)
        {
            if (txtRegisterUsername == null || txtRegisterPassword == null || txtRegisterConfirmPassword == null || txtRegisterEmail == null)
                return;

            if (!_tcpClient.IsConnected)
            {
                MessageBox.Show("请先连接服务器");
                return;
            }

            string username = txtRegisterUsername.Text.Trim();
            string password = txtRegisterPassword.Text;
            string confirmPassword = txtRegisterConfirmPassword.Text;
            string email = txtRegisterEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("请输入用户名和密码");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("两次输入的密码不一致");
                return;
            }

            _tcpClient.SendMessage(new RegisterRequest { Username = username, Password = password, Email = email });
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
                case MessageType.LoginResponse:
                    HandleLoginResponse((LoginResponse)message);
                    break;
                case MessageType.RegisterResponse:
                    HandleRegisterResponse((RegisterResponse)message);
                    break;
                case MessageType.Error:
                    MessageBox.Show(((ErrorMessage)message).Error);
                    break;
            }
        }

        private void HandleLoginResponse(LoginResponse response)
        {
            if (response.Success)
            {
                MessageBox.Show(response.Message);
                LoginSuccess?.Invoke(response.UserId, response.Username);
                this.Close();
            }
            else
            {
                MessageBox.Show(response.Message);
            }
        }

        private void HandleRegisterResponse(RegisterResponse response)
        {
            if (response.Success)
            {
                MessageBox.Show(response.Message);
                if (tabControl1 != null && tabPageLogin != null)
                {
                    tabControl1.SelectedTab = tabPageLogin;
                }
                txtRegisterUsername?.Clear();
                txtRegisterPassword?.Clear();
                txtRegisterConfirmPassword?.Clear();
                txtRegisterEmail?.Clear();
            }
            else
            {
                MessageBox.Show(response.Message);
            }
        }

        private void OnDisconnected()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(OnDisconnected));
                return;
            }

            if (lblStatus != null)
            {
                lblStatus.Text = "已断开连接";
                lblStatus.ForeColor = Color.Red;
            }
            if (btnConnect != null)
            {
                btnConnect.Enabled = true;
            }
            if (tabControl1 != null)
            {
                tabControl1.Enabled = false;
            }
        }

        private void LoginForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _tcpClient.Disconnect();
        }

        // InitializeComponent 方法保持原样
        private void InitializeComponent()
        {
            btnConnect = new Button();
            txtServerIp = new TextBox();
            txtServerPort = new TextBox();
            lblStatus = new Label();
            tabControl1 = new TabControl();
            tabPageLogin = new TabPage();
            btnLogin = new Button();
            txtLoginPassword = new TextBox();
            txtLoginUsername = new TextBox();
            label3 = new Label();
            label2 = new Label();
            tabPageRegister = new TabPage();
            btnRegister = new Button();
            txtRegisterEmail = new TextBox();
            txtRegisterConfirmPassword = new TextBox();
            txtRegisterPassword = new TextBox();
            txtRegisterUsername = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label1 = new Label();
            label8 = new Label();
            tabControl1.SuspendLayout();
            tabPageLogin.SuspendLayout();
            tabPageRegister.SuspendLayout();
            SuspendLayout();
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(487, 80);
            btnConnect.Margin = new Padding(5, 5, 5, 5);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(118, 37);
            btnConnect.TabIndex = 0;
            btnConnect.Text = "连接";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // txtServerIp
            // 
            txtServerIp.Location = new Point(126, 32);
            txtServerIp.Margin = new Padding(5, 5, 5, 5);
            txtServerIp.Name = "txtServerIp";
            txtServerIp.Size = new Size(233, 30);
            txtServerIp.TabIndex = 1;
            txtServerIp.Text = "127.0.0.1";
            // 
            // txtServerPort
            // 
            txtServerPort.Location = new Point(421, 34);
            txtServerPort.Margin = new Padding(5, 5, 5, 5);
            txtServerPort.Name = "txtServerPort";
            txtServerPort.Size = new Size(147, 30);
            txtServerPort.TabIndex = 2;
            txtServerPort.Text = "8888";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(613, 37);
            lblStatus.Margin = new Padding(5, 0, 5, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(64, 24);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "未连接";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPageLogin);
            tabControl1.Controls.Add(tabPageRegister);
            tabControl1.Enabled = false;
            tabControl1.Location = new Point(31, 128);
            tabControl1.Margin = new Padding(5, 5, 5, 5);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(597, 320);
            tabControl1.TabIndex = 4;
            // 
            // tabPageLogin
            // 
            tabPageLogin.Controls.Add(btnLogin);
            tabPageLogin.Controls.Add(txtLoginPassword);
            tabPageLogin.Controls.Add(txtLoginUsername);
            tabPageLogin.Controls.Add(label3);
            tabPageLogin.Controls.Add(label2);
            tabPageLogin.Location = new Point(4, 33);
            tabPageLogin.Margin = new Padding(5, 5, 5, 5);
            tabPageLogin.Name = "tabPageLogin";
            tabPageLogin.Padding = new Padding(5, 5, 5, 5);
            tabPageLogin.Size = new Size(589, 283);
            tabPageLogin.TabIndex = 0;
            tabPageLogin.Text = "登录";
            tabPageLogin.UseVisualStyleBackColor = true;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(236, 208);
            btnLogin.Margin = new Padding(5, 5, 5, 5);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(118, 37);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "登录";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // txtLoginPassword
            // 
            txtLoginPassword.Location = new Point(189, 128);
            txtLoginPassword.Margin = new Padding(5, 5, 5, 5);
            txtLoginPassword.Name = "txtLoginPassword";
            txtLoginPassword.PasswordChar = '*';
            txtLoginPassword.Size = new Size(281, 30);
            txtLoginPassword.TabIndex = 3;
            // 
            // txtLoginUsername
            // 
            txtLoginUsername.Location = new Point(189, 64);
            txtLoginUsername.Margin = new Padding(5, 5, 5, 5);
            txtLoginUsername.Name = "txtLoginUsername";
            txtLoginUsername.Size = new Size(281, 30);
            txtLoginUsername.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(94, 133);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(50, 24);
            label3.TabIndex = 1;
            label3.Text = "密码:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(94, 69);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(68, 24);
            label2.TabIndex = 0;
            label2.Text = "用户名:";
            // 
            // tabPageRegister
            // 
            tabPageRegister.Controls.Add(btnRegister);
            tabPageRegister.Controls.Add(txtRegisterEmail);
            tabPageRegister.Controls.Add(txtRegisterConfirmPassword);
            tabPageRegister.Controls.Add(txtRegisterPassword);
            tabPageRegister.Controls.Add(txtRegisterUsername);
            tabPageRegister.Controls.Add(label7);
            tabPageRegister.Controls.Add(label6);
            tabPageRegister.Controls.Add(label5);
            tabPageRegister.Controls.Add(label4);
            tabPageRegister.Location = new Point(4, 33);
            tabPageRegister.Margin = new Padding(5, 5, 5, 5);
            tabPageRegister.Name = "tabPageRegister";
            tabPageRegister.Padding = new Padding(5, 5, 5, 5);
            tabPageRegister.Size = new Size(589, 283);
            tabPageRegister.TabIndex = 1;
            tabPageRegister.Text = "注册";
            tabPageRegister.UseVisualStyleBackColor = true;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(236, 208);
            btnRegister.Margin = new Padding(5, 5, 5, 5);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(118, 37);
            btnRegister.TabIndex = 8;
            btnRegister.Text = "注册";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtRegisterEmail
            // 
            txtRegisterEmail.Location = new Point(189, 160);
            txtRegisterEmail.Margin = new Padding(5, 5, 5, 5);
            txtRegisterEmail.Name = "txtRegisterEmail";
            txtRegisterEmail.Size = new Size(281, 30);
            txtRegisterEmail.TabIndex = 7;
            // 
            // txtRegisterConfirmPassword
            // 
            txtRegisterConfirmPassword.Location = new Point(189, 128);
            txtRegisterConfirmPassword.Margin = new Padding(5, 5, 5, 5);
            txtRegisterConfirmPassword.Name = "txtRegisterConfirmPassword";
            txtRegisterConfirmPassword.PasswordChar = '*';
            txtRegisterConfirmPassword.Size = new Size(281, 30);
            txtRegisterConfirmPassword.TabIndex = 6;
            // 
            // txtRegisterPassword
            // 
            txtRegisterPassword.Location = new Point(189, 96);
            txtRegisterPassword.Margin = new Padding(5, 5, 5, 5);
            txtRegisterPassword.Name = "txtRegisterPassword";
            txtRegisterPassword.PasswordChar = '*';
            txtRegisterPassword.Size = new Size(281, 30);
            txtRegisterPassword.TabIndex = 5;
            // 
            // txtRegisterUsername
            // 
            txtRegisterUsername.Location = new Point(189, 64);
            txtRegisterUsername.Margin = new Padding(5, 5, 5, 5);
            txtRegisterUsername.Name = "txtRegisterUsername";
            txtRegisterUsername.Size = new Size(281, 30);
            txtRegisterUsername.TabIndex = 4;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(94, 165);
            label7.Margin = new Padding(5, 0, 5, 0);
            label7.Name = "label7";
            label7.Size = new Size(50, 24);
            label7.TabIndex = 3;
            label7.Text = "邮箱:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(31, 133);
            label6.Margin = new Padding(5, 0, 5, 0);
            label6.Name = "label6";
            label6.Size = new Size(86, 24);
            label6.TabIndex = 2;
            label6.Text = "确认密码:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(94, 101);
            label5.Margin = new Padding(5, 0, 5, 0);
            label5.Name = "label5";
            label5.Size = new Size(50, 24);
            label5.TabIndex = 1;
            label5.Text = "密码:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(94, 69);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(68, 24);
            label4.TabIndex = 0;
            label4.Text = "用户名:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 37);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(68, 24);
            label1.TabIndex = 5;
            label1.Text = "服务器:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(361, 37);
            label8.Margin = new Padding(5, 0, 5, 0);
            label8.Name = "label8";
            label8.Size = new Size(50, 24);
            label8.TabIndex = 6;
            label8.Text = "端口:";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(748, 532);
            Controls.Add(label8);
            Controls.Add(label1);
            Controls.Add(lblStatus);
            Controls.Add(txtServerPort);
            Controls.Add(txtServerIp);
            Controls.Add(btnConnect);
            Controls.Add(tabControl1);
            Margin = new Padding(5, 5, 5, 5);
            Name = "LoginForm";
            Text = "单词背诵打卡系统 - 登录";
            FormClosing += LoginForm_FormClosing;
            tabControl1.ResumeLayout(false);
            tabPageLogin.ResumeLayout(false);
            tabPageLogin.PerformLayout();
            tabPageRegister.ResumeLayout(false);
            tabPageRegister.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}