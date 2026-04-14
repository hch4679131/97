using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TK_Library.TK_Task;
using TY2309_97.Model;
using TY2309_97.View;

namespace TY2309_97.ViewModel
{
    public class MainViewModel : ObservableObject
    {
        #region 字段
        /// <summary>
        /// 循环线程
        /// </summary>
        private CyclicTask runTask = CyclicTaskManager.CreateCyclicTask();
        #endregion

        #region 属性
        /// <summary>
        /// 当前时间
        /// </summary>
        private string timeNow;

        public string TimeNow
        {
            get { return timeNow; }
            set { base.SetProperty(ref timeNow, value); }
        }
        /// <summary>
        /// 所有页面
        /// </summary>
        private ObservableCollection<TK_WPF.TK_WindowMenu> menus;

        public ObservableCollection<TK_WPF.TK_WindowMenu> Menus
        {
            get { return menus; }
            set { base.SetProperty(ref menus, value); }
        }
        /// <summary>
        /// 当前用户
        /// </summary>
        private string user;

        public string User
        {
            get { return user; }
            set { base.SetProperty(ref user, value); }
        }


        #endregion

        #region 方法
        public MainViewModel()
        {

        }

        private IRelayCommand initial;

        public IRelayCommand Initial
        {
            get
            {
                if (initial == null)
                {
                    initial = new RelayCommand(this.InitialCommand);
                }
                return initial;
            }
        }
        
        private async void InitialCommand()
        {
            var user = await TK_WPF.TK_Dialog.Show("Main", new AdminLogin(), showCloseButton: false, title: "请先登录！", width: 800, height: 500);
            string str = user.ToString();
            if (!string.IsNullOrEmpty(str))
            {
                this.User = str;
                App.Admin = new Admin(str);
            }
            await TK_WPF.TK_Loading.Card("MainWindow", "初始化中...", async (e) =>
                 {
                     this.runTask.Start((c) =>
                     {
                         this.TimeNow = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                     }, 50);
                     await App.Current.Dispatcher.InvokeAsync(() =>
                       {
                           this.Menus = new ObservableCollection<TK_WPF.TK_WindowMenu>()
                       {
                         new TK_WPF.TK_WindowMenu("设备视图",new Home(),TK_WPF.IconCode.System_Home),
                         new TK_WPF.TK_WindowMenu("参数配置",new Config(),TK_WPF.IconCode.System_Setting_Fill)
                       };
                       });
                     await Task.Delay(2000);
                     return string.Empty;
                 }, string.Empty);
        }

        private IRelayCommand changeUser;

        public IRelayCommand ChangeUser
        {
            get
            {
                if (changeUser == null)
                {
                    changeUser = new RelayCommand(this.ChangeUserCommand);
                }
                return changeUser;
            }
        }
        private async void ChangeUserCommand()
        {
            var user = await TK_WPF.TK_Dialog.Show("MainWindow", new AdminLogin(), showCloseButton: true, title: "切换用户登录", width: 800, height: 500);
            if (user != null)
            {
                string str = user.ToString();
                if (!string.IsNullOrEmpty(str))
                {
                    this.User = str;
                    App.Admin = new Admin(str);
                }
            }

        }

        #endregion
    }
}
