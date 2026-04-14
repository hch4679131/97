using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TY2309_97.Helper;

namespace TY2309_97.Model
{
    public class TestResult : ObservableObject
    {
        /// <summary>
        ///起始点
        /// </summary>
        private float beginN = 0.0f;

        public float BeginN
        {
            get { return beginN; }
            set { base.SetProperty(ref beginN, value); }
        }
        /// <summary>
        ///G点
        /// </summary>
        private float gN = 0.0f;

        public float GN
        {
            get { return gN; }
            set { base.SetProperty(ref gN, value); }
        }
        /// <summary>
        ///F点
        /// </summary>
        private float fN = 0.0f;

        public float FN
        {
            get { return fN; }
            set { base.SetProperty(ref fN, value); }
        }
        /// <summary>
        ///起始点
        /// </summary>
        private float beginPos = 0.0f;

        public float BeginPos
        {
            get { return beginPos; }
            set { base.SetProperty(ref beginPos, value); }
        }
        /// <summary>
        ///G点
        /// </summary>
        private float gPos = 0.0f;

        public float GPos
        {
            get { return gPos; }
            set { base.SetProperty(ref gPos, value); }
        }
        /// <summary>
        ///F点
        /// </summary>
        private float fPos = 0.0f;

        public float FPos
        {
            get { return fPos; }
            set { base.SetProperty(ref fPos, value); }
        }
        /// <summary>
        ///第一段距离
        /// </summary>
        private float firstDis = 0.0f;

        public float FirstDis
        {
            get { return firstDis; }
            set { base.SetProperty(ref firstDis, value); }
        }
        /// <summary>
        ///第二段距离
        /// </summary>
        private float secondDis = 0.0f;

        public float SecondDis
        {
            get { return secondDis; }
            set { base.SetProperty(ref secondDis, value); }
        }
        /// <summary>
        ///总距离
        /// </summary>
        private float allDis = 0.0f;

        public float AllDis
        {
            get { return allDis; }
            set { base.SetProperty(ref allDis, value); }
        }

        public List<Result> GetResult(Recipe recipe,out DeviceState state)
        {
            List<Result> result = new List<Result>()
            {
            new Result()
            {
                ItemName = "复位弹簧初始接触力(g)",
                UpLimit = recipe.BeginNUp,
                DownLimit = recipe.BeginNDown,
                ReadValue = this.BeginN
            },
            new Result()
            {
                ItemName = "缓冲弹簧初始接触力(g)",
                UpLimit = recipe.GNUp,
                DownLimit = recipe.GNDown,
                ReadValue = this.GN
            },
            new Result()
            {
                ItemName = "吸合保持力(g)",
                UpLimit = recipe.FNUp,
                DownLimit = recipe.FNDown,
                ReadValue = this.FN
            },
            new Result()
            {
                ItemName = "触点间距(mm)",
                UpLimit = recipe.GPosUp,
                DownLimit = recipe.GPosDown,
                ReadValue = this.FirstDis
            },
            new Result()
            {
                ItemName = "超行程(mm)",
                UpLimit = recipe.FPosUp,
                DownLimit = recipe.FPosDown,
                ReadValue = this.SecondDis
            },
            new Result()
            {
                ItemName = "总行程(mm)",
                UpLimit = recipe.TotalPosUp,
                DownLimit = recipe.TotalPosDown,
                ReadValue = this.AllDis
            }
            };
            bool isOk = true;
            isOk &= this.AllDis >= recipe.TotalPosDown && this.AllDis <= recipe.TotalPosUp;
            isOk &= this.FirstDis >= recipe.GPosDown && this.FirstDis <= recipe.GPosUp;
            isOk &= this.SecondDis >= recipe.FPosDown && this.SecondDis <= recipe.FPosUp;
            state = isOk ? DeviceState.OK : DeviceState.NG;
            return result;
        }
    }
}
