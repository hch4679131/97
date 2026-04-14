using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using TK_Library.TK_FileConfig.Ini;

namespace TY2309_97.Model
{
    public class Recipe : ObservableObject
    {
        private int tag = 0;
        private static string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "UW", "TY2309-97", "Config", "Recipe.ini");

        #region 基础配方
        /// <summary>
        /// 配方编号
        /// </summary>
        private int recipeName = 0;

        public int RecipeName
        {
            get { return recipeName; }
            set
            {
                base.SetProperty(ref recipeName, value);
            }
        }
        /// <summary>
        /// 产品名称
        /// </summary>
        public string ProductName { get; set; } = "继电器弹簧座";
        /// <summary>
        /// 产品型号
        /// </summary>
        public string ProductModel { get; set; } = "Node";
        /// <summary>
        /// 起始点N上限
        /// </summary>
        public float BeginNUp { get; set; } = 0.0f;
        /// <summary>
        /// 起始点N下限
        /// </summary>
        public float BeginNDown { get; set; } = 0.0f;
        /// <summary>
        /// 起始点拐点力
        /// </summary>
        public float BeginN { get; set; } = 0.0f;
        /// <summary>
        /// G点N上限
        /// </summary>
        public float GNUp { get; set; } = 0.0f;
        /// <summary>
        /// G点N下限
        /// </summary>
        public float GNDown { get; set; } = 0.0f;
        /// <summary>
        /// G点拐点力
        /// </summary>
        public float GN { get; set; } = 0.0f;
        /// <summary>
        /// F点N上限
        /// </summary>
        public float FNUp { get; set; } = 0.0f;
        /// <summary>
        /// F点N下限
        /// </summary>
        public float FNDown { get; set; } = 0.0f;
        /// <summary>
        /// F点拐点力
        /// </summary>
        public float FN { get; set; } = 0.0f;

        //
        /// <summary>
        /// 测试次数
        /// </summary>
        public int TestCount { get; set; } = 3;
        #endregion

        #region 测试配方
        /// <summary>
        /// G点上限
        /// </summary>
        public float GPosUp { get; set; } = 0.0f;
        /// <summary>
        /// G点下限
        /// </summary>
        public float GPosDown { get; set; } = 0.0f;
        /// <summary>
        /// F点上限
        /// </summary>
        public float FPosUp { get; set; } = 0.0f;
        /// <summary>
        /// F点下限
        /// </summary>
        public float FPosDown { get; set; } = 0.0f;
        /// <summary>
        /// 总行程上限
        /// </summary>
        public float TotalPosUp { get; set; } = 0.0f;
        /// <summary>
        /// 总行程下限
        /// </summary>
        public float TotalPosDown { get; set; } = 0.0f;
        #endregion

        #region 轴配方
        /// <summary>
        /// 轴配方
        /// </summary>
        public List<DeviceRecipe> DeviceRecipes { get; set; } = new List<DeviceRecipe>();
        #endregion

        /// <summary>
        /// 修改命令
        /// </summary>
        public ICommand Update { get; set; }
        /// <summary>
        /// 删除命令
        /// </summary>
        public ICommand Delete { get; set; }
        /// <summary>
        /// 选定命令
        /// </summary>
        public ICommand Select { get; set; }
     
        

        public Recipe() { }
        public Recipe(int tag, int deviceCount = 2)
        {
            this.tag = tag;
            string no = this.tag.ToString();
            this.RecipeName = no.ReadIniFile("RecipeName", 0, path);
            this.ProductName = no.ReadIniFile("ProductName", "继电器弹簧座", path);
            this.ProductModel = no.ReadIniFile("ProductModel", "Node", path);
            this.BeginNUp = no.ReadIniFile("BeginNUp", 0.0f, path);
            this.BeginNDown = no.ReadIniFile("BeginNDown", 0.0f, path);
            this.BeginN = no.ReadIniFile("BeginN", 0.0f, path);
            this.GNUp = no.ReadIniFile("GNUp", 0.0f, path);
            this.GNDown = no.ReadIniFile("GNDown", 0.0f, path);
            this.GN = no.ReadIniFile("GN", 0.0f, path);
            this.FN = no.ReadIniFile("FN", 0.0f, path);
            this.FNDown = no.ReadIniFile("FNDown", 0.0f, path);
            this.FNUp = no.ReadIniFile("FNUp", 0.0f, path);
            
            this.GPosDown = no.ReadIniFile("GPosDown", 0.0f, path);
            this.GPosUp = no.ReadIniFile("GPosUp", 0.0f, path);
            this.FPosDown = no.ReadIniFile("FPosDown", 0.0f, path);
            this.FPosUp = no.ReadIniFile("FPosUp", 0.0f, path);
            this.TotalPosDown = no.ReadIniFile("TotalPosDown", 0.0f, path);
            this.TotalPosUp = no.ReadIniFile("TotalPosUp", 0.0f, path);

            //
            this.TestCount = no.ReadIniFile("TestCount",0, path);


            for (int i = 0; i < deviceCount; i++)
            {
                this.DeviceRecipes.Add(new DeviceRecipe()
                {
                    QuickPos = no.ReadIniFile($"QuickPos{i}", 0.0f, path),
                    BeginPos = no.ReadIniFile($"BeginPos{i}", 0.0f, path),
                    EndPos = no.ReadIniFile($"EndPos{i}", 0.0f, path),
                    BeginDelay = no.ReadIniFile($"BeginDelay{i}", 0, path),
                    QuickSpeed = no.ReadIniFile($"QuickSpeed{i}", 0.0f, path),
                    TestSpeed = no.ReadIniFile($"TestSpeed{i}", 0.0f, path)
                });
            }
        }
        public void Save()
        {
            if (this.tag != this.RecipeName)
            {
                IniFileConfig.DeleteSection(this.tag.ToString(), path);
            }
            this.tag = this.RecipeName;
            string no = this.tag.ToString();
            this.BeginN.WriteIniFile(no, "BeginN", path);
            this.BeginNDown.WriteIniFile(no, "BeginNDown", path);
            this.BeginNUp.WriteIniFile(no, "BeginNUp", path);
            this.RecipeName.WriteIniFile(no, "RecipeName", path);
            this.ProductName.WriteIniFile(no, "ProductName", path);
            this.ProductModel.WriteIniFile(no, "ProductModel", path);
            this.GNUp.WriteIniFile(no, "GNUp", path);
            this.GNDown.WriteIniFile(no, "GNDown", path);
            this.GN.WriteIniFile(no, "GN", path);
            this.FNDown.WriteIniFile(no, "FNDown", path);
            this.FN.WriteIniFile(no, "FN", path);
            this.FNUp.WriteIniFile(no, "FNUp", path);

            this.GPosDown.WriteIniFile(no, "GPosDown", path);
            this.GPosUp.WriteIniFile(no, "GPosUp", path);
            this.FPosDown.WriteIniFile(no, "FPosDown", path);
            this.FPosUp.WriteIniFile(no, "FPosUp", path);
            this.TotalPosDown.WriteIniFile(no, "TotalPosDown", path);
            this.TotalPosUp.WriteIniFile(no, "TotalPosUp", path);
            //
            this.TestCount.WriteIniFile(no, "TestCount", path);
            for (int i = 0; i < this.DeviceRecipes.Count; i++)
            {
                this.DeviceRecipes[i].QuickPos.WriteIniFile(no, $"QuickPos{i}", path);
                this.DeviceRecipes[i].QuickSpeed.WriteIniFile(no, $"QuickSpeed{i}", path);
                this.DeviceRecipes[i].BeginDelay.WriteIniFile(no, $"BeginDelay{i}", path);
                this.DeviceRecipes[i].BeginPos.WriteIniFile(no, $"BeginPos{i}", path);
                this.DeviceRecipes[i].EndPos.WriteIniFile(no, $"EndPos{i}", path);
                this.DeviceRecipes[i].TestSpeed.WriteIniFile(no, $"TestSpeed{i}", path);
            }
        }

        public static List<Recipe> SelectAll(ICommand update = null, ICommand delete = null, ICommand select = null)
        {
            List<Recipe> result = new List<Recipe>();
            string[] sections = IniFileConfig.GetSectionNames(path);
            if (sections != null && sections.Length > 0)
            {
                for (int i = 0; i < sections.Length; i++)
                {
                    if (int.TryParse(sections[i], out var section))
                    {
                        result.Add(new Recipe(section, 2)
                        {
                            Update = update,
                            Delete = delete,
                            Select = select
                        });
                    }
                }
            }
            return result;
        }
        public static void DeleteRecipe(int tag)
        {
            IniFileConfig.DeleteSection(tag.ToString(), path);
        }
        public static bool RecipeNameIsOnly(int  tag)
        {
            string[] sections = IniFileConfig.GetSectionNames(path);
            string no = tag.ToString();
            for (int i = 0; i < sections.Length; i++)
            {
                if (sections[i]==no)
                {
                    return false;
                }
            }
            return true;
        }

    }
}
