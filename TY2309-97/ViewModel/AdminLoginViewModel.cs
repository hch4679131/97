using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TK_WPF;
using TY2309_97.Model;

namespace TY2309_97.ViewModel
{
    public class AdminLoginViewModel : ObservableObject, IDialogViewModel
    {
        public string Title { get; }

        public event Action<object> RequestClose;

        public void OnDialogOpened(object parameters)
        {
            this.Admins = Admin.GetAdmins().Select(o => o.ID).ToArray();
        }

        private string[] admins;

        public string[] Admins
        {
            get { return admins; }
            set { base.SetProperty(ref admins, value); }
        }
        private string id;

        public string ID
        {
            get { return id; }
            set { base.SetProperty(ref id, value); }
        }
        private string passWord;

        public string PassWord
        {
            get { return passWord; }
            set { base.SetProperty(ref passWord, value); }
        }
        private IRelayCommand login;

        public IRelayCommand Login
        {
            get
            {
                if (login == null)
                {
                    login = new RelayCommand(this.LoginCommand);
                }
                return login;
            }
        }
        private void LoginCommand()
        {
            if(string.IsNullOrEmpty(this.ID))
            {
                TK_Message.Warning("请选择用户！");
                return;
            }
            if (string.IsNullOrEmpty(this.PassWord))
            {
                TK_Message.Warning("请输入密码！");
                return;
            }
            if(Admin.Login(this.ID,this.PassWord))
            {
                TK_Message.Success("登录成功！");
                this.RequestClose(this.ID);
            }
            else
            {
                TK_Message.Error("登录失败，密码错误！");
            }
        }
    }
}
