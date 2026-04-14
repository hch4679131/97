using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TK_Library.TK_Communication;
using TK_WPF;
using TY2309_97.ZYD;

namespace TY2309_97.ViewModel
{
    public partial class DeviceConfigViewModel : ObservableObject, IDialogViewModel
    {
        private ZConfig config;

        public ZConfig Config
        {
            get { return config; }
            set { base.SetProperty(ref config, value); }
        }

        /// <summary>
        /// 轴配置
        /// </summary>
        private List<ZConfig> zconfigs = new List<ZConfig>() { new ZConfig("工位1"), new ZConfig("工位2") };

        public string Title { get; }

        public event Action<object> RequestClose;


        public void OnDialogOpened(object parameters)
        {
            this.Config = this.zconfigs[0];
        }

        private IRelayCommand<string> change;

        public IRelayCommand<string> Change
        {
            get
            {
                if (change == null)
                {
                    change = new RelayCommand<string>(this.ChangeCommand);
                }
                return change;
            }
        }
        private void ChangeCommand(string value)
        {
            if(value=="1")
            {
                this.Config = this.zconfigs[0];
            }
            else
            {
                this.Config = this.zconfigs[1];
            }
        }


        private IRelayCommand save;

        public IRelayCommand Save
        {
            get
            {
                if (save == null)
                {
                    save = new RelayCommand(this.SaveCommand);
                }
                return save;
            }
        }
        private void SaveCommand()
        {
            for (int i = 0; i < zconfigs.Count; i++)
            {
                zconfigs[i].Save();
            }
            this.RequestClose(this.zconfigs);
        }
    }

}
