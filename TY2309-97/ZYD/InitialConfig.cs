using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TK_Library.TK_Communication;
using TK_Library.TK_FileConfig.Ini;

namespace TY2309_97.ZYD
{
    public class InitialConfig
    {
        public float RelayPos { get; set; } = 0.0f;
        /// <summary>
        /// 减速比
        /// </summary>
        public float ReductionRatio { get; set; } = 0.0f;
        /// <summary>
        /// 导程
        /// </summary>
        public float ScrewPitch { get; set; } = 0.0f;
        /// <summary>
        /// 每转脉冲数
        /// </summary>
        public float ReductionRatioPulses { get; set; } = 0.0f;
        /// <summary>
        /// 正向软件位
        /// </summary>
        public float ForwardSoftLimit { get; set; } = 0.0f;
        /// <summary>
        /// 负向软限位
        /// </summary>
        public float NegativeSoftLimit { get; set; } = 0.0f;
        /// <summary>
        /// 正限位
        /// </summary>
        public int ForwardLimit { get; set; } = 0;
        /// <summary>
        /// 负限位
        /// </summary>
        public int NegativeLimit { get; set; } = 0;
        /// <summary>
        /// 原限位
        /// </summary>
        public int OriginalLimit { get; set; } = 0;
        /// <summary>
        /// 报警
        /// </summary>
        public int Alarm { get; set; } = 0;
        /// <summary>
        /// 正限位取反
        /// </summary>
        public bool NegationForwardLimit { get; set; } = false;
        /// <summary>
        /// 负限位取反
        /// </summary>
        public bool NegationNegativeLimit { get; set; } = false;
        /// <summary>
        /// 原限位取反
        /// </summary>
        public bool NegationOriginalLimit { get; set; } = false;
        /// <summary>
        /// 报警取反
        /// </summary>
        public bool NegationAlarm { get; set; } = false;


        public InitialConfig(string tag)
        {
            if (!string.IsNullOrEmpty(tag))
            {
                this.RelayPos = tag.ReadIniFile("RelayPos", 0.0f, ZConfig.path);
                this.ReductionRatio = tag.ReadIniFile("ReductionRatio", 0.0f, ZConfig.path);
                this.ScrewPitch = tag.ReadIniFile("ScrewPitch", 0.0f, ZConfig.path);
                this.ReductionRatioPulses = tag.ReadIniFile("ReductionRatioPulses", 0.0f, ZConfig.path);
                this.ForwardSoftLimit = tag.ReadIniFile("ForwardSoftLimit", 0.0f, ZConfig.path);
                this.NegativeSoftLimit = tag.ReadIniFile("NegativeSoftLimit", 0.0f, ZConfig.path);
                this.ForwardLimit = tag.ReadIniFile("ForwardLimit", 0, ZConfig.path);
                this.NegativeLimit = tag.ReadIniFile("NegativeLimit", 0, ZConfig.path);
                this.OriginalLimit = tag.ReadIniFile("OriginalLimit", 0, ZConfig.path);
                this.Alarm = tag.ReadIniFile("Alarm", 0, ZConfig.path);
                this.NegationForwardLimit = tag.ReadIniFile("NegationForwardLimit", false, ZConfig.path);
                this.NegationNegativeLimit = tag.ReadIniFile("NegationNegativeLimit", false, ZConfig.path);
                this.NegationOriginalLimit = tag.ReadIniFile("NegationOriginalLimit", false, ZConfig.path);
                this.NegationAlarm = tag.ReadIniFile("NegationAlarm", false, ZConfig.path);
            }
        }

        public void Save(string tag)
        {
            if (!string.IsNullOrEmpty(tag))
            {
                this.RelayPos.WriteIniFile(tag, "RelayPos", ZConfig.path);
                this.ReductionRatio.WriteIniFile(tag, "ReductionRatio", ZConfig.path);
                this.ScrewPitch.WriteIniFile(tag, "ScrewPitch", ZConfig.path);
                this.ReductionRatioPulses.WriteIniFile(tag, "ReductionRatioPulses", ZConfig.path);
                this.ForwardSoftLimit.WriteIniFile(tag, "ForwardSoftLimit", ZConfig.path);
                this.NegativeSoftLimit.WriteIniFile(tag, "NegativeSoftLimit", ZConfig.path);
                this.ForwardLimit.WriteIniFile(tag, "ForwardLimit", ZConfig.path);
                this.NegativeLimit.WriteIniFile(tag, "NegativeLimit", ZConfig.path);
                this.OriginalLimit.WriteIniFile(tag, "OriginalLimit", ZConfig.path);
                this.Alarm.WriteIniFile(tag, "Alarm", ZConfig.path);
                this.NegationForwardLimit.WriteIniFile(tag, "NegationForwardLimit", ZConfig.path);
                this.NegationNegativeLimit.WriteIniFile(tag, "NegationNegativeLimit", ZConfig.path);
                this.NegationOriginalLimit.WriteIniFile(tag, "NegationOriginalLimit", ZConfig.path);
                this.NegationAlarm.WriteIniFile(tag, "NegationAlarm", ZConfig.path);
            }
        }
    }
}

