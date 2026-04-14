using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TY2309_97.ZYD
{
    public class ZState
    {
        /// <summary>
        /// 正限位状态
        /// </summary>
        public bool ForwardLimitState { get; set; } = false;
        /// <summary>
        /// 负限位状态
        /// </summary>
        public bool NegativeLimitState { get; set; } = false;
        /// <summary>
        /// 使能状态
        /// </summary>
        public bool EnableState { get; set; } = false;
        /// <summary>
        /// 报警状态
        /// </summary>
        public bool AlarmState { get; set; } = false;
        /// <summary>
        /// 运行状态
        /// </summary>
        public bool RunState { get; set; } = false;
        /// <summary>
        /// 当前位置
        /// </summary>
        public float DPos { get; set; } = 0.0f;
        /// <summary>
        /// 当前速度
        /// </summary>
        public float Speed { get; set; } = 0.0f;
        /// <summary>
        /// 当前扭矩
        /// </summary>
        public float Torque { get; set; } = 0.0f;
    }
}
