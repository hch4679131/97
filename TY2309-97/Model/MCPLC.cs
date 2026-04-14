using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Animation;
using TY2309_97.ViewModel;

namespace TY2309_97.Model
{
    public class MCPLC
    {
        /// <summary>
        /// 设备开始测试
        /// </summary>
        public static Edge[] deviceStart = new Edge[2] { new Edge(), new Edge() };
        /// <summary>
        /// 设备1复位
        /// </summary>
        public static Edge[] deviceRes = new Edge[2] { new Edge(), new Edge() };
        /// <summary>
        /// 设备轴复位
        /// </summary>
        public static Edge[] deviceAxicRes = new Edge[2] { new Edge(), new Edge() };
        /// <summary>
        /// 切换配方
        /// </summary>
        public static Edge changeRecipe = new Edge();
        /// <summary>
        /// 测试报警
        /// </summary>
        /// <param name="index"></param>
        /// <param name="value"></param>
        public static async Task TestWarn(int index, bool value)
        {
            string address = index == 0 ? "MR30603" : "MR30703";
            await HomeViewModel.mc.Write(address, value);
        }
        /// <summary>
        /// 测试准备好
        /// </summary>
        /// <param name="index"></param>
        /// <param name="value"></param>
        public static async Task TestRelay(int index, bool value)
        {
            string address = index == 0 ? "MR30602" : "MR30702";
            await HomeViewModel.mc.Write(address, value);
        }
        /// <summary>
        /// 测试完成
        /// </summary>
        /// <param name="index"></param>
        /// <param name="value"></param>
        /// <param name="result"></param>
        public static async Task TestFinally(int index, bool value, int result)
        {
            string address = index == 0 ? "MR30600" : "MR30700";
            await HomeViewModel.mc.Write(address, value);
            address = index == 0 ? "DM30802" : "DM30803";
            await HomeViewModel.mc.Write(address, result);
        }
        /// <summary>
        /// 复位完成
        /// </summary>
        /// <param name="index"></param>
        /// <param name="value"></param>
        public static async Task ResFinally(int index, bool value)
        {
            string address = index == 0 ? "MR30604" : "MR30705";
            await HomeViewModel.mc.Write(address, value);
        }
        /// <summary>
        /// 轴复位完成
        /// </summary>
        /// <param name="index"></param>
        /// <param name="value"></param>
        public static async Task AxicResFinally(int index, bool value)
        {
            string address = index == 0 ? "MR30605" : "MR30704";
            await HomeViewModel.mc.Write(address, value);
        }
        /// <summary>
        /// 切换配方完成
        /// </summary>
        /// <param name="value"></param>
        public static async Task ChangeRecipeFinally(short value)
        {
            await HomeViewModel.mc.Write("DM30805", (short)0);
            await HomeViewModel.mc.Write("DM30805", value);
        }
    }
}
