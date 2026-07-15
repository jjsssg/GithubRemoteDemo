using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WpfGitTest.Login
{
    class LoginController
    {
        private void OnLogin()
        {
            //登录成功
            MessageBox.Show("1111111");
        }
        private void ExitLogin()
        {
            //登录退出
            MessageBox.Show("Unlogin");
        }
        private void RegiteUser()
        {
           //注册成功
            MessageBox.Show("RegiteSuccess");  
        }


        private void AddUser()
        {
            //添加成功
        }
    }
}
