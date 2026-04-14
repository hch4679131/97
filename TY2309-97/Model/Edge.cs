using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TY2309_97.Model
{
    public class Edge
    {
        /// <summary>
        /// 旧值
        /// </summary>
        public bool OldValue { get; private set; }

        /// <summary>
        /// 新值
        /// </summary>
        private bool newValue;
        public bool NewValue
        {
            get { return newValue; }
            set
            {
                if (!OldValue && value)
                {
                    var result = Task.Run(() => this.RisingEdgeBegion?.Invoke());
                }
                if (OldValue && !newValue)
                {
                    var result = Task.Run(() => this.FallingEdgeBegion?.Invoke());
                }
                this.OldValue = value;
                newValue = value;
            }
        }
        /// <summary>
        /// 上升沿触发
        /// </summary>
        public Action RisingEdgeBegion { get; set; }
        /// <summary>
        /// 下降沿触发
        /// </summary>
        public Action FallingEdgeBegion { get; set; }
    }
}
