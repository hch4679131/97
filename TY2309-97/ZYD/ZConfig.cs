using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TY2309_97.ZYD
{
    public class ZConfig
    {
        public static string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "UW", "TY2309-97", "Config", "MotorConfig.ini");
        private string tag = string.Empty;
        /// <summary>
        /// 初始化配置
        /// </summary>
        public InitialConfig InitialConfig { get; set; }
        /// <summary>
        /// 运行配置
        /// </summary>
        public RunConfig RunConfig { get; set; }

        public ZConfig(string tag)
        {
            this.tag = tag;
            this.InitialConfig = new InitialConfig(this.tag);
            this.RunConfig = new RunConfig(this.tag);
        }

        public void Save()
        {
            this.InitialConfig.Save(this.tag);
            this.RunConfig.Save(this.tag);
        }
    }
}
