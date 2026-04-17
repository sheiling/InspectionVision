using System;
using System.Windows.Forms;
using Yoga.Units;
using Yoga.Common;


namespace Yoga.Frame
{
    public partial class frmLogin : Form
    {
        private string password = "";
        private string checkerPassword = "";
        public frmLogin()
        {
            InitializeComponent();
        }

        private void Btn_Ok_Click(object sender, EventArgs e)
        {
            string passwordInput = Text_PassWord.Text.Trim();
            //Util.writelogsss("IniStatus.word_all：" + IniStatus.word_all.ToString());
            //Util.writelogsss("IniStatus.word_fqc：" + IniStatus.word_fqc.ToString());
            //Util.writelogsss("passwordInput：" + passwordInput);


            if (drpOperator.SelectedIndex == 2 && (passwordInput == IniStatus.word_fqc.Trim() && textBox3.Text == ""))
            {
                //if (passwordInput == checkerPassword.Trim())
                //{
                //    StatusManger.Instance.IsChecker = true;
                //    Common.Util.WriteLog(this.GetType(),"可以开始点检");
                //}

                StatusManger.Instance.IsChecker = true;

                this.DialogResult = DialogResult.Cancel;
            }
            else if (drpOperator.SelectedIndex == 0)
            {
                StatusManger.Instance.IsChecker = false;

                this.DialogResult = DialogResult.Cancel;


            }
            else if (drpOperator.SelectedIndex == 1 && (passwordInput == password.Trim()))
            {
                //this.DialogResult = DialogResult.Cancel;
                //string re = AutoUnit.yanzheng(IniStatus.szUser, IniStatus.szPassword, IniStatus.szDatabase, textBox3.Text, Text_PassWord.Text);

                //if (re.Contains("true"))
                //{
                //    this.DialogResult = DialogResult.OK;
                //    Common.Util.WriteLog(this.GetType(), "Mes账号登录成功！");
                //    //AutoUnit.SetNotifyMessage("Mes账号登录成功！");
                //}
                //else
                //{
                //    MessageBox.Show("账户或密码错误！");
                //}
                //if (passwordInput == checkerPassword.Trim())
                //{
                //    StatusManger.Instance.IsChecker = true;
                //    Common.Util.WriteLog(this.GetType(), "可以开始点检");
                //}
                StatusManger.Instance.IsChecker = false;

                this.DialogResult = DialogResult.OK;



            }
            else if (drpOperator.SelectedIndex == 3 && (passwordInput == IniStatus.word_all.Trim()))
            {
                //this.DialogResult = DialogResult.Cancel;
                //string re = AutoUnit.yanzheng(IniStatus.szUser, IniStatus.szPassword, IniStatus.szDatabase, textBox3.Text, Text_PassWord.Text);

                //if (re.Contains("true"))
                //{
                //    this.DialogResult = DialogResult.OK;
                //    Common.Util.WriteLog(this.GetType(), "Mes账号登录成功！");
                //    //AutoUnit.SetNotifyMessage("Mes账号登录成功！");
                //}
                //else
                //{
                //    MessageBox.Show("账户或密码错误！");
                //}
                //if (passwordInput == checkerPassword.Trim())
                //{
                //    StatusManger.Instance.IsChecker = true;
                //    Common.Util.WriteLog(this.GetType(), "可以开始点检");
                //}
                StatusManger.Instance.IsChecker = true;

                this.DialogResult = DialogResult.OK;



            }
            else
            {
                MessageBox.Show("账户或密码错误！");
            }
        }

        private void Btn_Cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            drpOperator.SelectedIndex = 1;
            password = IniStatus.Instance.Password;
            checkerPassword = IniStatus.Instance.CheckPassword;
            //this.DialogResult = DialogResult.Cancel;

        }

        private void Btn_Change_Click(object sender, EventArgs e)
        {
            if(textBox1.Visible == false)
            {
                label3.Visible = true;
                label4.Visible = true;
                textBox1.Visible = true;
                textBox2.Visible = true;

            }
            else
            {
                string passwordInput = Text_PassWord.Text.Trim();

                if (drpOperator.SelectedIndex == 1
                && passwordInput == password.Trim() && textBox1.Text== textBox2.Text)
                {
                    if (textBox1.Text == null)
                    {
                        MessageBox.Show("新密码不得为空！");
                    }
                    else
                    {
                        IniStatus.Instance.WritePassWordINI(textBox1.Text);
                        password = IniStatus.Instance.Password;
                        this.DialogResult = DialogResult.OK;

                    }
                }
                else
                {
                    MessageBox.Show("请在管理员模式下输入旧密码并确保两次新密码一致！！");

                }
            }
        }
    }
}