using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TK_Library.TK_DataConvert;
using TK_Library.TK_FileConfig.Ini;

namespace TY2309_97.Model
{
    public class Admin:ObservableObject
    {
        private static string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "UW", "TY2309-97", "Config", "AdminConfig.ini");
        /// <summary>
        /// 用户名
        /// </summary>
        private string id;

        public string ID
        {
            get { return id; }
            set { base.SetProperty(ref id, value); }
        }

        /// <summary>
        /// 密码
        /// </summary>
        private string passWord;

        public string PassWord
        {
            get { return passWord; }
            set { base.SetProperty(ref passWord, value); }
        }

        /// <summary>
        /// 权限
        /// </summary>
        public byte Level { get; set; }

        public Admin(string id)
        {
            this.ID = id;
            this.PassWord = id.ReadIniFile("PassWord", "123", path);
            this.Level = (byte)id.ReadIniFile("", (ushort)7, path);
        }

        /// <summary>
        /// 获取权限信息
        /// </summary>
        /// <returns></returns>
        public bool GetLevel(ushort index)
        {
            return this.Level.GetIndexBit(index);
        }

        public static bool Login(string id, string passWord)
        {
            Admin admin = new Admin(id);
            return passWord == admin.PassWord;
        }

        public static List<Admin> GetAdmins()
        {
            return new List<Admin>()
            {
                new Admin("操作员"),
                new Admin("工程师"),
                new Admin("管理员")
            };
        }

        public void Save()
        {
            this.PassWord.WriteIniFile(this.ID, "PassWord", path);
            ((ushort)this.Level).WriteIniFile(this.ID, "Level", path);
        }
    }
}
