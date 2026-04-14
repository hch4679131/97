using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TK_Library.TK_FileConfig.Ini;

namespace TY2309_97.Model
{
    public class Parameter
    {
        string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "UW", "TY2309-97", "Config","Parameter.ini");
        /// <summary>
        /// IP地址
        /// </summary>
        public string IPAddress { get; set; } = "192.168.0.1";
        /// <summary>
        /// 端口号
        /// </summary>
        public int Port { get; set; } = 5000;
        /// <summary>
        /// 串口号
        /// </summary>
        public string PortName { get; set; } = "COM1";
        /// <summary>
        /// 波特率
        /// </summary>
        public int Baud { get; set; } = 9600;

        public Parameter(string tag) 
        {
            this.IPAddress = tag.ReadIniFile("IPAddress", "192.168.0.1", path);
            this.Port = tag.ReadIniFile("Port", 5000, path);
            this.PortName = tag.ReadIniFile("PortName", "COM1", path);
            this.Baud = tag.ReadIniFile("Baud", 9600, path);
        }
        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="tag"></param>
        public void Save(string tag)
        {
            this.IPAddress.WriteIniFile(tag, "IPAddress", path);
            this.Port.WriteIniFile(tag, "Port", path);
            this.PortName.WriteIniFile(tag, "PortName", path);
            this.Baud.WriteIniFile(tag, "Baud", path);
        }
    }
}
