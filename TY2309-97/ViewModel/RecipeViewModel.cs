using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TK_Library.TK_Task;
using TK_WPF;
using TY2309_97.Model;

namespace TY2309_97.ViewModel
{
    public partial class RecipeViewModel : ObservableObject, IDialogViewModel
    {
        private CyclicTask cyclic = new CyclicTask();
        private float jogSpeed1 = 1;

        public float JogSpeed1
        {
            get { return jogSpeed1; }
            set { base.SetProperty(ref jogSpeed1, value); }
        }
        private float jogSpeed2 = 1;

        public float JogSpeed2
        {
            get { return jogSpeed2; }
            set { base.SetProperty(ref jogSpeed2, value); }
        }
        private Recipe recipe;

        public Recipe Recipe
        {
            get { return recipe; }
            set { base.SetProperty(ref recipe, value); }
        }
        private float dpos1;

        public float Dpos1
        {
            get { return dpos1; }
            set { base.SetProperty(ref dpos1, value); }
        }
        private float dpos2;

        public float Dpos2
        {
            get { return dpos2; }
            set { base.SetProperty(ref dpos2, value); }
        }
    
        private int name = 0;

        public string Title { get; }

        public event Action<object> RequestClose;

        public void OnDialogOpened(object parameters)
        {
            if (parameters is Recipe rp)
            {
                this.Recipe = rp;
                this.name = this.Recipe.RecipeName;
            }
            cyclic.Start((e) =>
            {
                this.Dpos1 = HomeViewModel.motor.GetMpos(0);
                this.Dpos2 = HomeViewModel.motor.GetMpos(1);
            }, 10);
        }

        private IRelayCommand oK;

        public IRelayCommand OK
        {
            get
            {
                if (oK == null)
                {
                    oK = new RelayCommand(this.OKCommand);
                }
                return oK;
            }
        }
        private void OKCommand()
        {
            if (this.name == 0)
            {
                if (!TY2309_97.Model.Recipe.RecipeNameIsOnly(this.Recipe.RecipeName))
                {
                    TK_Message.Warning("配方编号重复！！");
                }
                else
                {
                    this.SaveRecipe();
                }
            }
            else
            {
                if (this.name == this.Recipe.RecipeName || (this.name != this.Recipe.RecipeName && TY2309_97.Model.Recipe.RecipeNameIsOnly(this.Recipe.RecipeName)))
                {
                    this.SaveRecipe();
                }
            }
        }

        private void SaveRecipe()
        {
            if (Recipe.RecipeName > 0)
            {
                this.Recipe.Save();
                this.cyclic.Stop(() =>
                {

                });
                this.RequestClose(this.Recipe);
            }
            else
            {
                TK_Message.Warning("配方名称必须大于0！！");
            }
        }
        private IRelayCommand no;

        public IRelayCommand No
        {
            get
            {
                if (no == null)
                {
                    no = new RelayCommand(this.NoCommand);
                }
                return no;
            }
        }
        private void NoCommand()
        {
            this.cyclic.Stop(() =>
            {

            });
            this.RequestClose(this.Recipe);
        }



        private IRelayCommand<string> run1;

        public IRelayCommand<string> Run1
        {
            get
            {
                if (run1 == null)
                {
                    run1 = new RelayCommand<string>(this.Run1Command);
                }
                return run1;
            }
        }
        private async void Run1Command(string value)
        {
            bool enable = value == "True" ? true : false;
            await HomeViewModel.motor.StartRun(1000, 1000, this.JogSpeed1, 0, 0, enable);
        }
        private IRelayCommand<string> stop;

        public IRelayCommand<string> Stop
        {
            get
            {
                if (stop == null)
                {
                    stop = new RelayCommand<string>(this.StopCommand);
                }
                return stop;
            }
        }
        private async void StopCommand(string onj)
        {
            int index = onj == "0" ? 0 : 1;
            await HomeViewModel.motor.StopRun(index);
        }

        private IRelayCommand<string> run2;

        public IRelayCommand<string> Run2
        {
            get
            {
                if (run2 == null)
                {
                    run2 = new RelayCommand<string>(this.Run2Command);
                }
                return run2;
            }
        }
        private async void Run2Command(string value)
        {
            bool enable = value == "True" ? true : false;
            await HomeViewModel.motor.StartRun(1000, 1000, this.JogSpeed2, 1, 0, enable);
        }

    }
}
