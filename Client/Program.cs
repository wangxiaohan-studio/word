using Client.Forms;
using Client.Networking;
using System.Windows.Forms;

namespace Client
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            var loginForm = new LoginForm();
            loginForm.LoginSuccess += (userId, username) =>
            {
                var tcpClient = new TcpClientHelper();
                tcpClient.Connect("127.0.0.1", 8888).Wait();
                
                var mainForm = new MainForm(tcpClient, userId, username);
                Application.Run(mainForm);
            };
            
            Application.Run(loginForm);
        }
    }
}