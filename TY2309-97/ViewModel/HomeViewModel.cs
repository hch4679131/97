using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TK_Library.TK_Task;
using TY2309_97.Model;
using TY2309_97.View;
using TY2309_97.ZYD;
using TK_DeviceNet;
using TK_DeviceNet.Base.Net;
using System.IO;
using TK_Library.TK_DataConvert;

namespace TY2309_97.ViewModel
{
    public class HomeViewModel : ObservableObject
    {
        #region 字段
        /// <summary>
        /// 轴配置
        /// </summary>
        private List<ZConfig> zconfigs = new List<ZConfig>() { new ZConfig("工位1"), new ZConfig("工位2") };
        /// <summary>
        /// 运动控制对象
        /// </summary>
        public static ZMotor motor = new ZMotor();
        /// <summary>
        /// 循环线程
        /// </summary>
        private CyclicTask runTask = CyclicTaskManager.CreateCyclicTask(); 
        /// <summary>
        /// MC
        /// </summary>
        public static IDeviceNet mc;
        /// <summary>
        /// MC线程
        /// </summary>
        private CyclicTask mcTask = CyclicTaskManager.CreateCyclicTask();
        #endregion

        #region 属性
        private ObservableCollection<TestDevice> devices;

        public ObservableCollection<TestDevice> Devices
        {
            get { return devices; }
            set { base.SetProperty(ref devices, value); }
        }
        /// <summary>
        /// 当前配方
        /// </summary>
        private Model.Recipe recipe;

        public Model.Recipe Recipe
        {
            get { return recipe; }
            set { base.SetProperty(ref recipe, value); }
        }
        private bool canWork = true;

        public bool CanWork
        {
            get 
            { 
                //canWork =  devices[0].CanWork && devices[1].CanWork; 
                return canWork;
            }//{ return canWork; }   devices != null &&
            set { base.SetProperty(ref canWork, value); }
        }
        /// <summary>
        /// 运动控制卡状态
        /// </summary>
        private bool cardState;

        public bool CardState
        {
            get { return cardState; }
            set { base.SetProperty(ref cardState, value); }
        }
        /// <summary>
        /// PLC状态
        /// </summary>
        private bool plcState;

        public bool PLCState
        {
            get { return plcState; }
            set { base.SetProperty(ref plcState, value); }
        }

        #endregion

        public async Task test()
        {
            //
            //



            await Task.Delay(1000);
        }

        #region 方法
        /// <summary>
        /// 构造函数
        /// </summary>
        public HomeViewModel()
        {
            this.Initial();
            
        }
        /// <summary>
        /// 初始化
        /// </summary>
        public async Task Initial()
        {
            this.runTask.Start(async (e) =>
            {
                try
                {
                    if (!this.CardState)
                    {
                        App.Logger.Info("连接运动控制卡");
                        Parameter parameter = new Parameter("运动控制卡");
                        if (await motor.Connect(parameter.IPAddress))
                        {
                            this.CardState = true;
                            App.Logger.Info("连接运动控制卡成功");
                            this.Devices = new ObservableCollection<TestDevice>() { new TestDevice("工位1", 0), new TestDevice("工位2", 1) };
                            for (int i = 0; i < this.zconfigs.Count; i++)
                            {
                                App.Logger.Info($"初始化轴{i}");
                                await motor.InitialAxic(this.zconfigs[i].InitialConfig, i);
                                this.Devices[i].Update(this.zconfigs[i]);
                            }
                            if (this.Recipe != null)
                            {
                                for (int i = 0; i < this.Devices.Count; i++)
                                {
                                    this.Devices[i].Update(this.Recipe);
                                }
                            }
                        }
                        else
                        {
                            this.CardState = false;
                            App.Logger.Info("连接运动控制卡失败");
                        }
                    }
                }
                catch (Exception ex)
                {
                    App.Logger.Error($"运动控制卡线程出错\r\n{ex}");
                }

            }, 300);
            Parameter mcparam = new Parameter("PLC");
            mc = TK_DeviceNet.Base.Net.DeviceNet.GetKeyenceMC(mcparam.IPAddress, mcparam.Port, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "UW", "TY2309-97", "Log"));
            this.mcTask.Start(async (e) =>
            {
                try
                {
                    if (!this.PLCState)
                    {
                        App.Logger.Info("连接PLC");
                        var res = await mc.Connect();
                        this.PLCState = res.IsSuccess;
                        App.Logger.Info("连接PLC" + (this.PLCState ? "成功" : "失败"));
                    }
                    else
                    {
                        var device1Comm = await mc.ReadShort("MR30600");
                        if (device1Comm.IsSuccess)
                        {
                            bool[] value1 = device1Comm.Content.ToByteArray().ToBoolArray().Reverse().ToArray();
                            MCPLC.deviceStart[0].NewValue = value1[6];
                            MCPLC.deviceRes[0].NewValue = value1[9];
                            MCPLC.deviceAxicRes[0].NewValue = value1[10];
                            if (value1[7])// && motor != null)
                            {
                                //停止
                                App.Logger.Info($"PLC触发工位1停止");
                                await motor.StopAxic(0);//工位1判断不是空，才执行 //估计不是软件问题，不改
                                this.Devices[0].Level = true;
                            }
                            else
                            {
                                if (this.Devices[0].Level)
                                {
                                    this.Devices[0].Level = false;
                                    await motor.ResAxic(0);
                                }
                            }
                            //if (value1[8])
                            //{
                            //    App.Logger.Info($"PLC触发总线急停");
                            //    await motor.StopAxic(0);
                            //    await motor.StopAxic(1);
                            //    this.Devices[0].Level = true;
                            //    this.Devices[1].Level = true;
                            //}
                        }
                        var device2Comm = await mc.ReadShort("MR30700");
                        if (device2Comm.IsSuccess)
                        {
                            bool[] value2 = device2Comm.Content.ToByteArray().ToBoolArray().Reverse().ToArray();
                            MCPLC.deviceStart[1].NewValue = value2[6];
                            MCPLC.deviceRes[1].NewValue = value2[9];
                            MCPLC.deviceAxicRes[1].NewValue = value2[10];
                            if (value2[7])// && motor != null)
                            {
                                App.Logger.Info($"PLC触发工位2停止");
                                await motor.StopAxic(1);//工位2判断不是空，才执行//估计不是软件问题，不改
                                this.Devices[1].Level = true;
                            }
                            else
                            {
                                if (this.Devices[1].Level)
                                {
                                    this.Devices[1].Level = false;
                                    await motor.ResAxic(1);
                                }
                            }
                        }
                        //心跳
                        var device1Heart = await mc.ReadBool("MR30601");
                        if (device1Heart.IsSuccess)
                        {
                            //App.Logger.Info($"工位1心跳");
                            await mc.Write("MR30601", !device1Heart.Content);
                        }
                        var device2Heart = await mc.ReadBool("MR30701");
                        if (device1Heart.IsSuccess)
                        {
                            //App.Logger.Info($"工位2心跳");
                            await mc.Write("MR30701", !device1Heart.Content);
                        }
                        var changeRecipe = await mc.ReadBool("MR30711");
                        if (changeRecipe.IsSuccess)
                        {
                            MCPLC.changeRecipe.NewValue = changeRecipe.Content;
                        }
                    }
                }
                catch (Exception ex)
                {
                    App.Logger.Error($"PLC线程出错\r\n{ex}");
                }
            }, 20);
            MCPLC.changeRecipe.RisingEdgeBegion += this.ChangeRecipe;

            await test();
        }
        /// <summary>
        /// 切换配方
        /// </summary>
        private async void ChangeRecipe()
        {
            var recipe = await mc.ReadShort("DM30804");
            if (recipe.IsSuccess)
            {
                App.Logger.Info($"PLC触发切换配方-{recipe.Content}");
                this.Recipe = new Model.Recipe(recipe.Content);
                for (int i = 0; i < this.Devices.Count; i++)
                {
                    this.Devices[i].Update(this.Recipe);
                }
                await MCPLC.ChangeRecipeFinally(recipe.Content);
            }
        }

        /// <summary>
        /// 配方编辑命令
        /// </summary>
        private IRelayCommand recipeConfig;

        public IRelayCommand RecipeConfig
        {
            get
            {
                if (recipeConfig == null)
                {
                    recipeConfig = new RelayCommand(this.RecipeConfigCommand);
                }
                return recipeConfig;
            }
        }
        private async void RecipeConfigCommand()
        {
            var result = await TK_WPF.TK_Dialog.Show("MainWindow", new RecipeConfig(), title: "配方配置", showCloseButton: false);
            if (result != null && result is TY2309_97.Model.Recipe recipe)
            {
                this.Recipe = recipe;
                for (int i = 0; i < this.Devices.Count; i++)
                {
                    this.Devices[i].Update(this.Recipe);
                }
            }
        }
        /// <summary>
        /// 轴配置命令
        /// </summary>
        private IRelayCommand axisConfig;

        public IRelayCommand AxisConfig
        {
            get
            {
                if (axisConfig == null)
                {
                    axisConfig = new RelayCommand(this.AxisConfigCommand);
                }
                return axisConfig;
            }
        }
        private async void AxisConfigCommand()
        {
            if (App.Admin.ID != "管理员")
            {
                TK_WPF.TK_Message.Warning("需要管理员权限！");
                return;
            }
            var result = await TK_WPF.TK_Dialog.Show("MainWindow", new DeviceConfig(), showCloseButton: true, title: "配置轴参数");
            if (result is List<ZConfig> config)
            {
                this.zconfigs = config;
                for (int i = 0; i < this.zconfigs.Count; i++)
                {
                    await motor.InitialAxic(this.zconfigs[i].InitialConfig, i);
                    this.Devices[i].Update(this.zconfigs[i]);
                }
            }
        }
        #endregion
    }
}
