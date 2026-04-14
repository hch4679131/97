using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TK_WPF;
using TY2309_97.Model;

namespace TY2309_97.ViewModel
{
    public partial class RecipeConfigViewModel : ObservableObject, IDialogViewModel
    {

        private ObservableCollection<Recipe> recipes;

        public ObservableCollection<Recipe> Recipes
        {
            get { return recipes; }
            set { base.SetProperty(ref recipes, value); }
        }

        public event Action<object> RequestClose;

        public string Title { get; set; }

        public RecipeConfigViewModel()
        {
            this.Recipes = new ObservableCollection<Recipe>(Recipe.SelectAll(this.Update, this.Delete, this.Select));
        }

        private IRelayCommand add;

        public IRelayCommand Add
        {
            get
            {
                if (add == null)
                {
                    add = new RelayCommand(this.AddCommand);
                }
                return add;
            }
        }
        private async void AddCommand()
        {
            if (App.Admin.ID != "管理员")
            {
                TK_WPF.TK_Message.Warning("需要管理员权限！");
                return;
            }
            var result = await TK_WPF.TK_Dialog.Show("Recipe", new TY2309_97.View.Recipe(), parameters: new Recipe(), title: "添加配方数据");
            this.Recipes = new ObservableCollection<Recipe>(Recipe.SelectAll(this.Update, this.Delete, this.Select));
        }

        private IRelayCommand<object> update;

        public IRelayCommand<object> Update
        {
            get
            {
                if (update == null)
                {
                    update = new RelayCommand<object>(this.UpdateCommand);
                }
                return update;
            }
        }
        private async void UpdateCommand(object value)
        {
            if (App.Admin.ID == "操作员")
            {
                TK_WPF.TK_Message.Warning("需要管理员/工程师权限！");
                return;
            }
            if (value is Recipe cp)
            {
                var result = await TK_WPF.TK_Dialog.Show("Recipe", new TY2309_97.View.Recipe(), parameters: cp, title: "修改配方数据",showCloseButton:false);
                this.Recipes = new ObservableCollection<Recipe>(Recipe.SelectAll(this.Update, this.Delete, this.Select));
            }
        }

        private IRelayCommand<object> delete;

        public IRelayCommand<object> Delete
        {
            get
            {
                if (delete == null)
                {
                    delete = new RelayCommand<object>(this.DeleteCommand);
                }
                return delete;
            }
        }
        private async void DeleteCommand(object value)
        {
            if (App.Admin.ID != "管理员")
            {
                TK_WPF.TK_Message.Warning("需要管理员权限！");
                return;
            }
            if (value is Recipe cp)
            {

                if ((await TK_WPF.TK_MessageBox.Question("Recipe", $"请确认是否删除配方数据：{cp.RecipeName}")) == System.Windows.MessageBoxResult.OK)
                {
                    Recipe.DeleteRecipe(cp.RecipeName);
                    this.Recipes = new ObservableCollection<Recipe>(Recipe.SelectAll(this.Update, this.Delete, this.Select));
                }
            }
        }

        private IRelayCommand<object> select;

        public IRelayCommand<object> Select
        {
            get
            {
                if (select == null)
                {
                    select = new RelayCommand<object>(this.SelectCommand);
                }
                return select;
            }
        }
        private async void SelectCommand(object value)
        {
            if (value is Recipe cp)
            {
                if ((await TK_WPF.TK_MessageBox.Question("Recipe", $"请确认是否选定该配方数据：{cp.RecipeName}")) == System.Windows.MessageBoxResult.OK)
                {
                    this.RequestClose(cp);
                }
            }
        }
        private IRelayCommand chanel;

        public IRelayCommand Chanel
        {
            get
            {
                if (chanel == null)
                {
                    chanel = new RelayCommand(this.ChanelCommand);
                }
                return chanel;
            }
        }
        private void ChanelCommand()
        {
            this.RequestClose(null);
        }


        public void OnDialogOpened(object parameters)
        {

        }
    }
}
