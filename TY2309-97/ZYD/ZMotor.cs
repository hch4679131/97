using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TK_Library.TK_Task;
using TY2309_97.ViewModel;

namespace TY2309_97.ZYD
{
    public class ZMotor
    {
        #region 字段
        /// <summary>
        /// 句柄
        /// </summary>
        private IntPtr handle = new IntPtr();
        public delegate void Disconnect();
        public event Disconnect OnDisconnect;
        private CyclicTask runTask = CyclicTaskManager.CreateCyclicTask();
        /// <summary>
        /// 停止运动标志位
        /// </summary>
        private CancellationTokenSource[] deviceCancellation = new CancellationTokenSource[8];
        #endregion

        #region 属性
        /// <summary>
        /// 连接状态
        /// </summary>
        public bool ConnectState
        {
            get
            {
                if (handle != (IntPtr)0)
                {
                    uint state = 0;
                    return Zmcaux.ZAux_GetState(handle, ref state) == 0 && state != 1;
                }
                return false;
            }
        }
        /// <summary>
        /// 总线状态
        /// </summary>
        public bool BusState
        {
            get
            {
                if (handle != (IntPtr)0)
                {
                    int state = 0;
                    return Zmcaux.ZAux_UW_GetBusStatus(handle, ref state) == 0 && state != 1;
                }
                return false;
            }
        }
        #endregion

        #region 方法
        /// <summary>
        /// 连接板卡
        /// </summary>
        /// <param name="ip"></param>
        /// <returns></returns>
        public Task<bool> Connect(string ip = "192.168.0.11")
        {
            return Task.Run(async () =>
            {
                try
                {
                    if (Zmcaux.ZAux_OpenEth(ip, out handle) == 0)
                    {
                        string path = Path.Combine(Environment.CurrentDirectory, "BasFile", "Welding_Ecat.bas");
                        if (Zmcaux.ZAux_BasDown(handle, path, 0) == 0)
                        {
                            if (Zmcaux.ZAux_SetTimeOut(handle, 300) == 0)
                            {
                                await Task.Delay(5000);
                                //检查总线状态
                                int state = 0;

                                for (int i = 0; i < 5; i++)
                                {
                                    await Task.Delay(500);
                                    if (Zmcaux.ZAux_UW_GetBusStatus(handle, ref state) == 0 && state == 1)
                                    {
                                        //开启循环线程
                                        this.runTask.Start((e) =>
                                        {
                                            //心跳
                                            uint state1 = 0;
                                            if (Zmcaux.ZAux_GetState(handle, ref state1) == 0 && state1 != 1)
                                            {

                                            }
                                            else
                                            {
                                                this.OnDisconnect?.Invoke();
                                            }
                                            e.IsContinue = true;
                                        }, 100);
                                        return true;
                                    }
                                }
                                Zmcaux.ZAux_Close(handle);
                                return false;
                            }
                            else
                            {
                                return true;
                            }
                        }
                        else
                        {
                            Zmcaux.ZAux_Close(handle);
                            return false;
                        }
                    }
                    else
                    {
                        return false;
                    }
                }
                catch
                {
                    return false;
                }
            });
        }
        /// <summary>
        /// 断开板卡连接
        /// </summary>
        /// <returns></returns>
        public bool DisConnect()
        {
            try
            {
                Zmcaux.ZAux_Close(handle);
                handle = (IntPtr)0;
                return true;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// 初始化轴
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public Task<bool> InitialAxic(InitialConfig config, int index)
        {
            return Task.Run(() =>
            {
                try
                {
                    bool result = true;
                    if (handle != (IntPtr)0)
                    {
                        Zmcaux.ZAux_BusCmd_DriveClear(handle, index, 0);
                        Zmcaux.ZAux_BusCmd_DriveClear(handle, index, 1);
                        Zmcaux.ZAux_BusCmd_DriveClear(handle, index, 2);
                        ///轴参数
                        result &= Zmcaux.ZAux_Direct_SetParam(handle, "AXIS_MODE", index, 2) == 0;
                        result &= Zmcaux.ZAux_Direct_SetUnits(handle, index, config.ReductionRatioPulses / config.ScrewPitch * config.ReductionRatio) == 0;
                        result &= Zmcaux.ZAux_Direct_SetFsLimit(handle, index, config.ForwardSoftLimit) == 0;
                        result &= Zmcaux.ZAux_Direct_SetRsLimit(handle, index, config.NegativeSoftLimit) == 0;
                        result &= Zmcaux.ZAux_BusCmd_SDOWriteAxis(handle, index, 0x6091f, 2, 7, 5000) == 0;
                        ///轴限位
                        result &= Zmcaux.ZAux_Direct_SetFwdIn(handle, index, config.ForwardLimit) == 0;
                        result &= Zmcaux.ZAux_Direct_SetRevIn(handle, index, config.NegativeLimit) == 0;
                        result &= Zmcaux.ZAux_Direct_SetDatumIn(handle, index, config.OriginalLimit) == 0;
                        result &= Zmcaux.ZAux_Direct_SetAlmIn(handle, index, config.Alarm) == 0;
                        if (config.ForwardLimit >= 0)
                        {
                            result &= Zmcaux.ZAux_Direct_SetInvertIn(handle, config.ForwardLimit, config.NegationForwardLimit ? 0 : 1) == 0;
                        }
                        if (config.NegativeLimit >= 0)
                        {
                            result &= Zmcaux.ZAux_Direct_SetInvertIn(handle, config.NegativeLimit, config.NegationNegativeLimit ? 0 : 1) == 0;
                        }
                        if (config.OriginalLimit >= 0)
                        {
                            result &= Zmcaux.ZAux_Direct_SetInvertIn(handle, config.OriginalLimit, config.NegationOriginalLimit ? 0 : 1) == 0;
                        }
                        if (config.Alarm >= 0)
                        {
                            result &= Zmcaux.ZAux_Direct_SetInvertIn(handle, config.Alarm, config.NegationAlarm ? 0 : 1) == 0;
                        }
                        if (deviceCancellation[index] == null || deviceCancellation[index].Token.IsCancellationRequested)
                        {
                            deviceCancellation[index] = new CancellationTokenSource();
                        }
                        return result;
                    }
                    return false;
                }
                catch
                {
                    return false;
                }
            });
        }
        /// <summary>
        /// 回原点
        /// </summary>
        /// <param name="speed1">加速度</param>
        /// <param name="speed2">减速度</param>
        /// <param name="speed3">起始速度</param>
        /// <param name="speed4">轴速度</param>
        /// <param name="speed5">爬行速度</param>
        /// <param name="index"></param>
        /// <param name="timeOut"></param>
        /// <returns></returns>
        public Task<bool> GoHomePoint(float speed1, float speed2, float speed3, float speed4, float speed5, int index, int timeOut = 10000)
        {
            return Task.Run(() =>
            {
                try
                {
                    if (deviceCancellation[index] == null || deviceCancellation[index].Token.IsCancellationRequested)
                    {
                        return false;
                    }
                    Zmcaux.ZAux_Direct_SetLspeed(handle, index, speed3);
                    Zmcaux.ZAux_Direct_SetSpeed(handle, index, speed4);
                    Zmcaux.ZAux_Direct_SetAccel(handle, index, speed1);
                    Zmcaux.ZAux_Direct_SetDecel(handle, index, speed2);
                    Zmcaux.ZAux_Direct_SetCreep(handle, index, speed5);
                    int start = Environment.TickCount;
                    if (Zmcaux.ZAux_Direct_SetAtype(handle, index, 65) == 0 && Zmcaux.ZAux_Direct_Single_Datum(handle, index, 14) == 0)
                    {
                        int runState = 0;
                        uint homeState = 0;
                        do
                        {
                            if (deviceCancellation[index] != null && deviceCancellation[index].Token.IsCancellationRequested)
                            {
                                Zmcaux.ZAux_Direct_Single_Cancel(handle, index, 2);
                                return false;
                            }
                            else if (Environment.TickCount - start > timeOut)
                            {
                                Zmcaux.ZAux_Direct_Single_Cancel(handle, index, 2);
                                return false;
                            }
                            else if (Zmcaux.ZAux_Direct_GetIfIdle(handle, index, ref runState) != 0 || Zmcaux.ZAux_BusCmd_GetHomeStatus(handle, index, ref homeState) != 0)
                            {
                                break;
                            }
                        }
                        while (runState == 0 && homeState != 1);
                        return true;
                    }
                    return false;
                }
                catch
                {
                    return false;
                }
            });
        }
        /// <summary>
        /// 开启运动
        /// </summary>
        /// <param name="speed1"></param>
        /// <param name="speed2"></param>
        /// <param name="speed3"></param>
        /// <param name="index"></param>
        /// <param name="direction"></param>
        public Task StartRun(float speed1, float speed2, float speed3, int index, float pos, bool direction, int mode = 1)
        {
            return Task.Run(() =>
            {
                try
                {
                    if (deviceCancellation[index] == null || deviceCancellation[index].Token.IsCancellationRequested)
                    {
                        return;
                    }
                    if (handle != (IntPtr)0 && Zmcaux.ZAux_Direct_SetAtype(handle, index, 65) == 0)
                    {
                        Zmcaux.ZAux_Direct_SetSpeed(handle, index, speed3);
                        Zmcaux.ZAux_Direct_SetAccel(handle, index, speed1);
                        Zmcaux.ZAux_Direct_SetDecel(handle, index, speed2);
                        switch (mode)
                        {
                            case 1:
                                Zmcaux.ZAux_Direct_Single_Vmove(handle, index, direction ? 0 : 1);
                                break;
                            case 2:
                                Zmcaux.ZAux_Direct_Single_Move(handle, index, pos);
                                break;
                            case 3:
                                Zmcaux.ZAux_Direct_Single_MoveAbs(handle, index, pos);
                                break;
                        }
                        int state = 0;
                        do
                        {
                            if (deviceCancellation[index] != null && deviceCancellation[index].Token.IsCancellationRequested)
                            {
                                Zmcaux.ZAux_Direct_Single_Cancel(handle, index, 2);
                                break;
                            }
                            else if (Zmcaux.ZAux_Direct_GetIfIdle(handle, index, ref state) != 0)
                            {
                                break;
                            }
                        }
                        while (state == 0);
                    }
                }
                finally
                {

                }
            });
        }
        /// <summary>
        /// 启动力矩模式
        /// </summary>
        /// <param name="value"></param>
        /// <param name="speed1"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public Task StartMomentMode(int maxValue, int maxSpeed, int value, int index)
        {
            return Task.Run(() =>
            {
                try
                {
                    if (handle != (IntPtr)0 && Zmcaux.ZAux_Direct_SetAtype(handle, index, 67) == 0)
                    {
                        if (Zmcaux.ZAux_BusCmd_SetMaxDriveTorque(handle, index, maxValue) == 0 && Zmcaux.ZAux_BusCmd_SDOWriteAxis(handle, index, 0x607f, 0, 7, maxSpeed) == 0)
                        {
                            Zmcaux.ZAux_Direct_SetDAC(handle, index, value);
                        }
                    }
                }
                finally
                {
                }
            });
        }
        /// <summary>
        /// 停止力矩模式
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public Task StoptMomentMode(int index)
        {
            return Task.Run(() =>
            {
                try
                {
                    if (handle != (IntPtr)0)
                    {
                        Zmcaux.ZAux_Direct_SetDAC(handle, index, 0);
                    }
                }
                finally
                {
                }
            });
        }
        /// <summary>
        /// 停止运动
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public Task StopRun(int index)
        {
            return Task.Run(() =>
            {
                try
                {
                    Zmcaux.ZAux_Direct_Single_Cancel(handle, index, 2);
                }
                finally
                {

                }
            });
        }
        /// <summary>
        /// 停止轴运动
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public Task StopAxic(int index)
        {
            return Task.Run(() =>
            {
                try
                {
                    if (deviceCancellation[index] != null && !deviceCancellation[index].Token.IsCancellationRequested && deviceCancellation[index].Token.CanBeCanceled)
                    {
                        deviceCancellation[index].Cancel();
                        Zmcaux.ZAux_Direct_Single_Cancel(handle, index, 2);
                    }
                }
                finally
                {

                }
            });
        }
        /// <summary>
        /// 复位轴
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public Task ResAxic(int index)
        {
            return Task.Run(() =>
            {
                try
                {
                    if (deviceCancellation[index] != null && deviceCancellation[index].Token.IsCancellationRequested)
                    {
                        deviceCancellation[index].Dispose();
                        deviceCancellation[index] = null;
                    }
                    Zmcaux.ZAux_Direct_Single_Cancel(handle, index, 2);
                    deviceCancellation[index] = new CancellationTokenSource();
                }
                finally
                {

                }
            });

        }
        /// <summary>
        /// 获取轴信息
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public Task<ZState> GetState(int index)
        {
            return Task.Run(() =>
            {
                try
                {
                    ZState state = new ZState();
                    if (handle != (IntPtr)0)
                    {
                        float data = 0.0f;
                        int value = 0;
                        if (Zmcaux.ZAux_Direct_GetDpos(handle, index, ref data) == 0)
                        {
                            state.DPos = data;
                        }
                        if (Zmcaux.ZAux_Direct_GetAxisStatus(handle, index, ref value) == 0)
                        {
                            state.ForwardLimitState = ((value >> 9) & 1) == 1 || ((value >> 4) & 1) == 1;
                            state.NegativeLimitState = ((value >> 10) & 1) == 1 || ((value >> 5) & 1) == 1;
                            state.AlarmState = ((value >> 2) & 1) == 1 || ((value >> 3) & 1) == 1;
                         //   App.Logger.Info($"正运动GetAxisStatus报警状态返回值：{value}，（仅供调试用）");
                        }
                        if (Zmcaux.ZAux_Direct_GetIfIdle(handle, index, ref value) == 0)
                        {
                            state.RunState = value != -1;
                        }
                        if (Zmcaux.ZAux_Direct_GetAxisEnable(handle, index, ref value) == 0)
                        {
                            state.EnableState = value == 1;
                        }
                        if (Zmcaux.ZAux_Direct_GetMspeed(handle, index, ref data) == 0)
                        {
                            state.Speed = data;
                        }
                        if (Zmcaux.ZAux_BusCmd_GetDriveTorque(handle, index, ref value) == 0)
                        {
                            state.Torque = value;
                        }
                    }
                    return state;
                }
                finally
                {
                }
            });
        }
        /// <summary>
        /// 获取轴位置
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public float GetMpos(int index)
        {
            float value = 0.0f;
            if (handle != (IntPtr)0 && Zmcaux.ZAux_Direct_GetDpos(handle, index, ref value) == 0)
            {
                return value;
            }
            return value;
        }
        #endregion
    }
}
