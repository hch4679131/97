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
    public class ConfigViewModel:ObservableObject
    {
        public ConfigViewModel()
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
        private string oldPass;

        public string OldPass
        {
            get { return oldPass; }
            set { base.SetProperty(ref oldPass, value); }
        }
        private string newPass;

        public string NewPass
        {
            get { return newPass; }
            set { base.SetProperty(ref newPass, value); }
        }
        private IRelayCommand ok;

        public IRelayCommand OK
        {
            get
            {
                if (ok == null)
                {
                    ok = new RelayCommand(this.OKCommand);
                }
                return ok;
            }
        }
        private void OKCommand()
        {
            if (App.Admin.ID != "管理员")
            {
                TK_WPF.TK_Message.Warning("需要管理员权限！");
                return;
            }
            if (string.IsNullOrEmpty(this.ID))
            {
                TK_Message.Warning("请选择用户！");
                return;
            }
            if (string.IsNullOrEmpty(this.OldPass))
            {
                TK_Message.Warning("请输入旧密码！");
                return;
            }
            if (string.IsNullOrEmpty(this.NewPass))
            {
                TK_Message.Warning("请输入新密码！");
                return;
            }
            Admin admin = new Admin(this.ID);
            if(admin.PassWord==this.OldPass)
            {
                admin.PassWord = this.NewPass;
                admin.Save();
                this.OldPass = "";
                this.NewPass = "";
                TK_Message.Success("修改成功！");
            }
            else
            {
                TK_Message.Error("旧密码错误！");
                return;
            }
        }

    }
}
