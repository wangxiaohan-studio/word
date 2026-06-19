using CommonModel;
using Newtonsoft.Json;
using System;
using System.Windows.Forms;

namespace WordClientWinForm
{
    partial class FrmLoginRegister
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabLoginReg = new TabControl();
            tabLogin = new TabPage();
            lblTip = new Label();
            btnLogin = new Button();
            txtPwd = new TextBox();
            label2 = new Label();
            txtUser = new TextBox();
            label1 = new Label();
            tabRegister = new TabPage();
            lblRegTip = new Label();
            btnReg = new Button();
            txtRegNick = new TextBox();
            lblRegNick = new Label();
            lblRegPwd = new Label();
            txtRegPwd = new TextBox();
            txtRegUser = new TextBox();
            lblRegUser = new Label();
            tabLoginReg.SuspendLayout();
            tabLogin.SuspendLayout();
            tabRegister.SuspendLayout();
            SuspendLayout();
            // 
            // tabLoginReg
            // 
            tabLoginReg.Controls.Add(tabLogin);
            tabLoginReg.Controls.Add(tabRegister);
            tabLoginReg.Dock = DockStyle.Fill;
            tabLoginReg.Location = new Point(0, 0);
            tabLoginReg.Name = "tabLoginReg";
            tabLoginReg.SelectedIndex = 0;
            tabLoginReg.Size = new Size(578, 423);
            tabLoginReg.TabIndex = 0;
            // 
            // tabLogin
            // 
            tabLogin.Controls.Add(lblTip);
            tabLogin.Controls.Add(btnLogin);
            tabLogin.Controls.Add(txtPwd);
            tabLogin.Controls.Add(label2);
            tabLogin.Controls.Add(txtUser);
            tabLogin.Controls.Add(label1);
            tabLogin.Location = new Point(8, 45);
            tabLogin.Name = "tabLogin";
            tabLogin.Padding = new Padding(3);
            tabLogin.Size = new Size(562, 370);
            tabLogin.TabIndex = 0;
            tabLogin.Text = "登录";
            tabLogin.UseVisualStyleBackColor = true;
            tabLogin.Click += tabLogin_Click;
            // 
            // lblTip
            // 
            lblTip.AutoSize = true;
            lblTip.ForeColor = Color.Red;
            lblTip.Location = new Point(311, 219);
            lblTip.Name = "lblTip";
            lblTip.Size = new Size(38, 31);
            lblTip.TabIndex = 7;
            lblTip.Text = "空";
            lblTip.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(119, 206);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(150, 46);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "登录";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // txtPwd
            // 
            txtPwd.Location = new Point(142, 144);
            txtPwd.Name = "txtPwd";
            txtPwd.PasswordChar = '*';
            txtPwd.Size = new Size(200, 38);
            txtPwd.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(50, 151);
            label2.Name = "label2";
            label2.Size = new Size(86, 31);
            label2.TabIndex = 4;
            label2.Text = "密码：";
            // 
            // txtUser
            // 
            txtUser.Location = new Point(142, 72);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(200, 38);
            txtUser.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(50, 72);
            label1.Name = "label1";
            label1.Size = new Size(86, 31);
            label1.TabIndex = 1;
            label1.Text = "账号：";
            // 
            // tabRegister
            // 
            tabRegister.Controls.Add(lblRegTip);
            tabRegister.Controls.Add(btnReg);
            tabRegister.Controls.Add(txtRegNick);
            tabRegister.Controls.Add(lblRegNick);
            tabRegister.Controls.Add(lblRegPwd);
            tabRegister.Controls.Add(txtRegPwd);
            tabRegister.Controls.Add(txtRegUser);
            tabRegister.Controls.Add(lblRegUser);
            tabRegister.Location = new Point(8, 45);
            tabRegister.Name = "tabRegister";
            tabRegister.Padding = new Padding(3);
            tabRegister.Size = new Size(456, 305);
            tabRegister.TabIndex = 1;
            tabRegister.Text = "注册";
            tabRegister.UseVisualStyleBackColor = true;
            // 
            // lblRegTip
            // 
            lblRegTip.AutoSize = true;
            lblRegTip.ForeColor = Color.Red;
            lblRegTip.Location = new Point(282, 257);
            lblRegTip.Name = "lblRegTip";
            lblRegTip.Size = new Size(38, 31);
            lblRegTip.TabIndex = 7;
            lblRegTip.Text = "无";
            lblRegTip.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnReg
            // 
            btnReg.BackgroundImageLayout = ImageLayout.Zoom;
            btnReg.Location = new Point(87, 258);
            btnReg.Name = "btnReg";
            btnReg.Size = new Size(150, 46);
            btnReg.TabIndex = 6;
            btnReg.Text = "完成注册";
            btnReg.UseVisualStyleBackColor = true;
            btnReg.Click += btnReg_Click;
            // 
            // txtRegNick
            // 
            txtRegNick.Location = new Point(158, 191);
            txtRegNick.Name = "txtRegNick";
            txtRegNick.Size = new Size(200, 38);
            txtRegNick.TabIndex = 5;
            // 
            // lblRegNick
            // 
            lblRegNick.AutoSize = true;
            lblRegNick.Location = new Point(18, 191);
            lblRegNick.Name = "lblRegNick";
            lblRegNick.Size = new Size(134, 31);
            lblRegNick.TabIndex = 4;
            lblRegNick.Text = "用户昵称：";
            // 
            // lblRegPwd
            // 
            lblRegPwd.AutoSize = true;
            lblRegPwd.Location = new Point(18, 129);
            lblRegPwd.Name = "lblRegPwd";
            lblRegPwd.Size = new Size(134, 31);
            lblRegPwd.TabIndex = 3;
            lblRegPwd.Text = "注册密码：";
            // 
            // txtRegPwd
            // 
            txtRegPwd.Location = new Point(158, 129);
            txtRegPwd.Name = "txtRegPwd";
            txtRegPwd.PasswordChar = '*';
            txtRegPwd.Size = new Size(200, 38);
            txtRegPwd.TabIndex = 2;
            // 
            // txtRegUser
            // 
            txtRegUser.Location = new Point(158, 64);
            txtRegUser.Name = "txtRegUser";
            txtRegUser.Size = new Size(200, 38);
            txtRegUser.TabIndex = 1;
            // 
            // lblRegUser
            // 
            lblRegUser.AutoSize = true;
            lblRegUser.Location = new Point(18, 64);
            lblRegUser.Name = "lblRegUser";
            lblRegUser.Size = new Size(134, 31);
            lblRegUser.TabIndex = 0;
            lblRegUser.Text = "注册账号：";
            // 
            // FrmLoginRegister
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(578, 423);
            Controls.Add(tabLoginReg);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmLoginRegister";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "单词背诵系统 - 登录注册";
            Load += FrmLoginRegister_Load;
            tabLoginReg.ResumeLayout(false);
            tabLogin.ResumeLayout(false);
            tabLogin.PerformLayout();
            tabRegister.ResumeLayout(false);
            tabRegister.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabLoginReg;
        private TabPage tabLogin;
        private TabPage tabRegister;
        private Label lblRegPwd;
        private TextBox txtRegPwd;
        private TextBox txtRegUser;
        private Label lblRegUser;
        private Label lblTip;
        private Button btnLogin;
        private TextBox txtPwd;
        private Label label2;
        private TextBox txtUser;
        private Label label1;
        private Label lblRegTip;
        private Button btnReg;
        private TextBox txtRegNick;
        private Label lblRegNick;
    }
}
