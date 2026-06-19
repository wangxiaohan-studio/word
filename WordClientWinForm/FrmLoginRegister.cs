using CommonModel;
using Newtonsoft.Json;

namespace WordClientWinForm
{
    public partial class FrmLoginRegister : Form
    {
        public FrmLoginRegister()
        {
            InitializeComponent();
        }

        private void FrmLoginRegister_Load(object sender, EventArgs e)
        {
            bool connectOk = TcpClientHelper.Instance.ConnectServer();
            if (!connectOk)
            {
                lblTip.ForeColor = System.Drawing.Color.Red;
                lblTip.Text = "连接服务端失败！请先启动TcpServer服务端";
            }
            else
            {
                lblTip.ForeColor = System.Drawing.Color.Green;
                lblTip.Text = "服务端连接正常，可以登录/注册";
            }
        }

        private void tabLogin_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string userName = txtUser.Text.Trim();
            string pwd = txtPwd.Text.Trim();

            // 2. 基础非空校验
            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(pwd))
            {
                lblTip.ForeColor = System.Drawing.Color.Red;
                lblTip.Text = "账号和密码不能为空！";
                return;
            }

            // 3. 组装登录请求报文
            TcpMessage sendMsg = new TcpMessage()
            {
                Cmd = CommandType.Login,
                UserId = 0,
                DataJson = JsonConvert.SerializeObject(new User()
                {
                    UserName = userName,
                    Password = pwd
                })
            };

            // 4. 发送请求，接收服务端返回
            TcpMessage resMsg = TcpClientHelper.Instance.SendAndReceive(sendMsg);

            // 5. 判断登录结果
            if (!resMsg.Success)
            {
                lblTip.ForeColor = System.Drawing.Color.Red;
                lblTip.Text = resMsg.Msg;
                return;
            }

            // 6. 登录成功：保存当前登录用户到全局TCP工具
            User loginUser = JsonConvert.DeserializeObject<User>(resMsg.DataJson);
            TcpClientHelper.Instance.CurrentLoginUser = loginUser;

            // 7. 跳转主窗体，关闭登录窗口
            FrmMain mainForm = new FrmMain();
            mainForm.Show();
            this.Close();
        }

        private void btnReg_Click(object sender, EventArgs e)
        {
            string regName = txtRegUser.Text.Trim();
            string regPwd = txtRegPwd.Text.Trim();
            string regNick = txtRegNick.Text.Trim();

            // 校验空值
            if (string.IsNullOrEmpty(regName) || string.IsNullOrEmpty(regPwd) || string.IsNullOrEmpty(regNick))
            {
                lblRegTip.ForeColor = System.Drawing.Color.Red;
                lblRegTip.Text = "账号、密码、昵称全部不能为空！";
                return;
            }

            // 组装注册报文
            TcpMessage sendMsg = new TcpMessage()
            {
                Cmd = CommandType.Register,
                UserId = 0,
                DataJson = JsonConvert.SerializeObject(new User()
                {
                    UserName = regName,
                    Password = regPwd,
                    NickName = regNick,
                    CreateTime = DateTime.Now
                })
            };

            TcpMessage resMsg = TcpClientHelper.Instance.SendAndReceive(sendMsg);

            if (resMsg.Success)
            {
                lblRegTip.ForeColor = System.Drawing.Color.Green;
                lblRegTip.Text = resMsg.Msg;
                // 清空注册输入框
                txtRegUser.Clear();
                txtRegPwd.Clear();
                txtRegNick.Clear();
                // 自动切换到登录标签页
                tabLoginReg.SelectedTab = tabLogin;
            }
            else
            {
                lblRegTip.ForeColor = System.Drawing.Color.Red;
                lblRegTip.Text = resMsg.Msg;
            }
        }
    }
}
