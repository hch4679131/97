using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TY2309_97.Model
{
    public class DeviceRecipe
    {
        /// <summary>
        /// 快速点
        /// </summary>
        public float QuickPos { get; set; } = 0.0f;
        /// <summary>
        /// 起始点
        /// </summary>
        public float BeginPos { get; set; } = 0.0f;
        /// <summary>
        /// 结束点
        /// </summary>
        public float EndPos { get; set; } = 0.0f;
        /// <summary>
        /// 起始点延时
        /// </summary>
        public int BeginDelay { get; set; } = 0;
        /// <summary>
        /// 快速速度
        /// </summary>
        public float QuickSpeed { get; set; } = 0.0f;
        /// <summary>
        /// 测试速度
        /// </summary>
        public float TestSpeed { get; set; } = 0.0f;
    }
}
