using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TY2309_97.Model
{
    public class Result:ObservableObject
    {
        /// <summary>
        /// 项目名称
        /// </summary>
        private string itemName = string.Empty;

        public string ItemName
        {
            get { return itemName; }
            set { base.SetProperty(ref itemName, value); }
        }
        /// <summary>
        /// 上限值
        /// </summary>
        private float upLimit = 0.0f;

        public float UpLimit
        {
            get { return upLimit; }
            set { base.SetProperty(ref upLimit, value); }
        }
        /// <summary>
        /// 下限值
        /// </summary>
        private float downLimit = 0.0f;

        public float DownLimit
        {
            get { return downLimit; }
            set { base.SetProperty(ref downLimit, value); }
        }
        /// <summary>
        /// 数值
        /// </summary>
        private float  readValue = 0.0f;

        public float ReadValue
        {
            get { return readValue; }
            set { base.SetProperty(ref readValue, value); }
        }
        /// <summary>
        /// 是否OK
        /// </summary>
        private bool isOK;

        public bool IsOK
        {
            get { return isOK; }
            set { base.SetProperty(ref isOK, value); }
        }

    }
}
