using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TK_Library.TK_Communication;
using TK_Library.TK_FileConfig.Ini;

namespace TY2309_97.ZYD
{
    public class RunConfig
    {
        /// <summary>
        /// 空走速度
        /// </summary>
        public float WalkingSpeed { get; set; } = 0.0f;
        /// <summary>
        /// 运行速度
        /// </summary>
        public float RunSpeed { get; set; } = 0.0f;
        /// <summary>
        /// 加速度
        /// </summary>
        public float AddSpeed { get; set; } = 0.0f;
        /// <summary>
        /// 减速度
        /// </summary>
        public float SubtractSpeed { get; set; } = 0.0f;
        /// <summary>
        /// 最大速度
        /// </summary>
        public float MaxSpeed { get; set; } = 0.0f;
        /// <summary>
        /// 最大扭矩
        /// </summary>
        public float MaxTorque { get; set; } = 0.0f;
        /// <summary>
        /// 回原速度
        /// </summary>
        public float ReturnSpeed { get; set; } = 0.0f;
        /// <summary>
        /// 反找速度
        /// </summary>
        public float ReversalSpeed { get; set; } = 0.0f;


        public RunConfig(string tag)
        {
            if (!string.IsNullOrEmpty(tag))
            {
                this.WalkingSpeed = tag.ReadIniFile("WalkingSpeed", 0.0f, ZConfig.path);
                this.RunSpeed = tag.ReadIniFile("RunSpeed", 0.0f, ZConfig.path);
                this.AddSpeed = tag.ReadIniFile("AddSpeed", 0.0f, ZConfig.path);
                this.SubtractSpeed = tag.ReadIniFile("SubtractSpeed", 0.0f, ZConfig.path);
                this.MaxSpeed = tag.ReadIniFile("MaxSpeed", 0.0f, ZConfig.path);
                this.MaxTorque = tag.ReadIniFile("MaxTorque", 0.0f, ZConfig.path);
                this.ReturnSpeed = tag.ReadIniFile("ReturnSpeed", 0.0f, ZConfig.path);
                this.ReversalSpeed = tag.ReadIniFile("ReversalSpeed", 0.0f, ZConfig.path);
            }
        }

        public void Save(string tag)
        {
            if (!string.IsNullOrEmpty(tag))
            {
                this.WalkingSpeed.WriteIniFile(tag, "WalkingSpeed", ZConfig.path);
                this.RunSpeed.WriteIniFile(tag, "RunSpeed", ZConfig.path);
                this.AddSpeed.WriteIniFile(tag, "AddSpeed", ZConfig.path);
                this.SubtractSpeed.WriteIniFile(tag, "SubtractSpeed", ZConfig.path);
                this.MaxSpeed.WriteIniFile(tag, "MaxSpeed", ZConfig.path);
                this.MaxTorque.WriteIniFile(tag, "MaxTorque", ZConfig.path);
                this.ReturnSpeed.WriteIniFile(tag, "ReturnSpeed", ZConfig.path);
                this.ReversalSpeed.WriteIniFile(tag, "ReversalSpeed", ZConfig.path);
            }
        }
    }
}
