namespace WordClientWinForm
{
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // 程序启动先打开登录注册窗体
            Application.Run(new FrmLoginRegister());
        }
    }
}                        