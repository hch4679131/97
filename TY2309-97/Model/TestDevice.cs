using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OxyPlot.Axes;
using OxyPlot.Series;
using OxyPlot;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TK_Library.TK_Communication;
using TK_Library.TK_Task;
using TY2309_97.ViewModel;
using TY2309_97.ZYD;
using TY2309_97.Helper;
using System.Collections.ObjectModel;

namespace TY2309_97.Model
{
    public class TestDevice : ObservableObject
    {
        #region 字段
        /// <summary>
        /// 轴参数
        /// </summary>
        private ZConfig config;
        /// <summary>
        /// 配方
        /// </summary>
        private Recipe recipe;
        /// <summary>
        /// 轴号
        /// </summary>
        private int index;
        /// <summary>
        /// 压力串口
        /// </summary>
        private SerialPort pressurePort = new SerialPort();
        /// <summary>
        /// 压力读取循环线程
        /// </summary>
        private CyclicTask pressurRead = CyclicTaskManager.CreateCyclicTask();
        /// <summary>
        /// 压力采集数据
        /// </summary>
        private TestData pressurData = new TestData();
        /// <summary>
        /// 位移采集数据
        /// </summary>
        private TestData distanceData = new TestData();
        /// <summary>
        /// 数据文件
        /// </summary>
        private DataFile dataFile = new DataFile();
        /// <summary>
        /// 循环线程
        /// </summary>
        private CyclicTask runTask = CyclicTaskManager.CreateCyclicTask();
        #endregion

        #region 属性
        private bool level = false;

        public bool Level
        {
            get { return level; }
            set { base.SetProperty(ref level, value); }
        }

        /// <summary>
        /// 压力传感器连接状态
        /// </summary>
        private bool state;

        public bool State
        {
            get { return state; }
            set { base.SetProperty(ref state, value); }
        }

        /// <summary>
        /// 结果显示
        /// </summary>
        private ObservableCollection<Result> results = new ObservableCollection<Result>();

        public ObservableCollection<Result> Results
        {
            get { return results; }
            set { base.SetProperty(ref results, value); }
        }
        /// <summary>
        /// 设备状态
        /// </summary>
        private DeviceState deviceState = DeviceState.Wait;

        public DeviceState DeviceState
        {
            get { return deviceState; }
            set { base.SetProperty(ref deviceState, value); }
        }


        private OxyPlot.PlotModel model = new PlotModel();

        public OxyPlot.PlotModel Model
        {
            get { return model; }
            set { base.SetProperty(ref model, value); }
        }

        /// <summary>
        /// 标志
        /// </summary>
        private string tag;

        public string Tag
        {
            get { return tag; }
            set { base.SetProperty(ref tag, value); }
        }
        /// <summary>
        /// 产品名称
        /// </summary>
        private string productName;

        public string ProductName
        {
            get { return productName; }
            set { base.SetProperty(ref productName, value); }
        }
        /// <summary>
        /// 产品型号
        /// </summary>
        private string productModel;

        public string ProductModel
        {
            get { return productModel; }
            set { base.SetProperty(ref productModel, value); }
        }
        /// <summary>
        /// 产品序号
        /// </summary>
        private string productSerial;

        public string ProductSerial
        {
            get { return productSerial; }
            set { base.SetProperty(ref productSerial, value); }
        }
        /// <summary>
        /// 当前压力
        /// </summary>
        //private float pressure;

        //public float Pressure
        //{
        //    get { return pressure; }
        //    set { base.SetProperty(ref pressure, value); }
        //}

        /// <summary>
        /// 正限位状态
        /// </summary>
        private bool forwardLimitState = false;

        public bool ForwardLimitState
        {
            get { return forwardLimitState; }
            set { base.SetProperty(ref forwardLimitState, value); }
        }

        /// <summary>
        /// 负限位状态
        /// </summary>
        private bool negativeLimitState = false;

        public bool NegativeLimitState
        {
            get { return negativeLimitState; }
            set { base.SetProperty(ref negativeLimitState, value); }
        }

        /// 使能状态
        /// </summary>
        private bool enableState = false;

        public bool EnableState
        {
            get { return enableState; }
            set { base.SetProperty(ref enableState, value); }
        }

        /// <summary>
        /// 报警状态
        /// </summary>
        private bool alarmState = false;

        public bool AlarmState
        {
            get { return alarmState; }
            set { base.SetProperty(ref alarmState, value); }
        }

        /// <summary>
        /// 运行状态
        /// </summary>
        private bool runState = false;

        public bool RunState
        {
            get { return runState; }
            set { base.SetProperty(ref runState, value); }
        }

        /// <summary>
        /// 当前位置
        /// </summary>
        private float dPos = 0.0f;

        public float DPos
        {
            get { return dPos; }
            set { base.SetProperty(ref dPos, value); }
        }

        /// <summary>
        /// 当前速度
        /// </summary>
        private float speed = 0.0f;

        public float Speed
        {
            get { return speed; }
            set { base.SetProperty(ref speed, value); }
        }

        /// <summary>
        /// 当前扭矩
        /// </summary>
        private float torque = 0.0f;

        public float Torque
        {
            get { return torque; }
            set { base.SetProperty(ref torque, value); }
        }
        /// <summary>
        /// 原点状态
        /// </summary>
        private bool homeState = false;

        public bool HomeState
        {
            get { return homeState; }
            set { base.SetProperty(ref homeState, value); }
        }
        /// <summary>
        /// 点动速度
        /// </summary>
        private float jogSpeed = 1;

        public float JOGSpeed
        {
            get { return jogSpeed; }
            set { base.SetProperty(ref jogSpeed, value); }
        }
        /// <summary>
        /// 测试结果
        /// </summary>
        private TestResult testResult = new TestResult();

        public TestResult TestResult
        {
            get { return testResult; }
            set { base.SetProperty(ref testResult, value); }
        }
        /// <summary>
        /// 允许操作
        /// </summary>
        private bool canWork = true;

        public bool CanWork
        {
            get { return canWork; }
            set { base.SetProperty(ref canWork, value); }
        }
        #endregion

        #region 方法
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="tag"></param>
        public TestDevice(string tag, int index)
        {
            this.Tag = tag;
            this.config = new ZConfig(tag);
            this.index = index;
            MCPLC.deviceStart[index].RisingEdgeBegion += this.PLCStartTest;
            //MCPLC.deviceRes[index].RisingEdgeBegion += this.PLCRes;
            MCPLC.deviceAxicRes[index].RisingEdgeBegion += this.PLCAxicRes;
            runTask.Start(async (a) =>
            {
                try
                {
                    await MCPLC.TestRelay(this.index, (this.HomeState && this.DPos == this.config.InitialConfig.RelayPos && this.State));
                    ZState state = await HomeViewModel.motor.GetState(this.index);
                    this.Torque = state.Torque;
                    this.AlarmState = state.AlarmState;
                    this.DPos = state.DPos;
                    this.Speed = state.Speed;
                    this.EnableState = state.EnableState;
                    this.RunState = state.RunState;
                    this.ForwardLimitState = state.ForwardLimitState;
                    this.NegativeLimitState = state.NegativeLimitState;
                    if (!this.pressurePort.IsOpen)
                    {
                        this.State = false;
                        Parameter parameter = new Parameter(this.Tag);
                        this.pressurePort.PortName = parameter.PortName;
                        this.pressurePort.BaudRate = parameter.Baud;
                        this.pressurePort.DataBits = 8;
                        this.pressurePort.StopBits = StopBits.One;
                        this.pressurePort.Parity = Parity.None;
                        this.pressurePort.WriteBufferSize = 1024 * 1024 * 3;
                        this.pressurePort.ReadBufferSize = 1024 * 1024 * 3;
                        try
                        {
                            this.pressurePort.Open();
                            this.State = true;
                        }
                        catch (Exception ex)
                        {
                            App.Logger.Error($"工位{index + 1}连接压力传感器失败\r\n{ex}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    App.Logger.Error($"刷新线程出错\r\n{ex}");
                }
            }, 100);
            this.ShowPolts(this.dataFile);
        }

        public async void PLCAxicRes()
        {
            if (!this.Level)
            {
                App.Logger.Info($"PLC触发工位{this.index + 1}轴复位");
                await Task.Delay(1000);
                await HomeViewModel.motor.ResAxic(this.index);
                this.GoHomeCommand();
                await MCPLC.AxicResFinally(this.index, this.HomeState);
            }
            else
            {
                App.Logger.Info($"工位{this.index + 1}轴停止中!");
            }
        }

        private async void PLCRes()
        {
            if (!this.Level)
            {
                App.Logger.Info($"PLC触发工位{this.index + 1}测试复位");
                this.PLCAxicRes();
                await MCPLC.ResFinally(this.index, true);
                App.Logger.Info($"工位{this.index + 1}测试复位完成");
            }
            else
            {
                App.Logger.Info($"工位{this.index + 1}轴停止中!");
            }
        }

        private void PLCStartTest()
        {
            if (!this.Level)
            {
                App.Logger.Info($"PLC触发工位{this.index + 1}开始测试");
                this.StartTestCommand();
            }
            else
            {
                App.Logger.Info($"工位{this.index + 1}轴停止中!");
            }
        }

        /// <summary>
        /// 更新配方
        /// </summary>
        /// <param name="recipe"></param>
        public void Update(Recipe recipe)
        {
            this.recipe = recipe;
            this.ProductModel = this.recipe.ProductModel;
            this.ProductName = this.recipe.ProductName;
        }
        /// <summary>
        /// 更新轴配置
        /// </summary>
        /// <param name="config"></param>
        public void Update(ZConfig config)
        {
            this.config = config;
        }
        /// <summary>
        /// 点动
        /// </summary>
        private IRelayCommand<string> run;

        public IRelayCommand<string> Run
        {
            get
            {
                if (run == null)
                {
                    run = new RelayCommand<string>(this.RunCommand);
                }
                return run;
            }
        }
        private async void RunCommand(string value)
        {
            if (this.CanWork)
            {
                bool enable = value == "True" ? true : false;
                await HomeViewModel.motor.StartRun(this.config.RunConfig.AddSpeed, this.config.RunConfig.SubtractSpeed, this.JOGSpeed, this.index, 0, enable);
            }
        }
        /// <summary>
        /// 停止
        /// </summary>
        private IRelayCommand<string> stop;

        public IRelayCommand<string> Stop
        {
            get
            {
                if (stop == null)
                {
                    stop = new RelayCommand<string>(this.StopCommand);
                }
                return stop;
            }
        }
        private async void StopCommand(string value)
        {
            await HomeViewModel.motor.StopRun(this.index);
        }
        /// <summary>
        /// 回原点
        /// </summary>
        private IRelayCommand goHome;

        public IRelayCommand GoHome
        {
            get
            {
                if (goHome == null)
                {
                    goHome = new RelayCommand(this.GoHomeCommand);
                }
                return goHome;
            }
        }
        private async void GoHomeCommand()
        {
            if (this.CanWork)
            {
                this.CanWork = false;
                this.HomeState = await HomeViewModel.motor.GoHomePoint(this.config.RunConfig.AddSpeed, this.config.RunConfig.SubtractSpeed, this.config.RunConfig.ReturnSpeed, this.config.RunConfig.ReturnSpeed, this.config.RunConfig.ReversalSpeed, this.index);
                await HomeViewModel.motor.StartRun(this.config.RunConfig.AddSpeed, this.config.RunConfig.SubtractSpeed, this.config.RunConfig.RunSpeed, index, this.config.InitialConfig.RelayPos, false, 3);


                App.Logger.Info($"工位{this.index + 1}轴复位" + (this.HomeState ? "成功" : "失败"));
                await MCPLC.TestWarn(this.index, false);
                this.CanWork = true;
            }
        }
        /// <summary>
        /// 开始测试
        /// </summary>
        private IRelayCommand startTest;

        public IRelayCommand StartTest
        {
            get
            {
                if (startTest == null)
                {
                    startTest = new RelayCommand(this.StartTestCommand);
                }
                return startTest;
            }
        }
        private async void StartTestCommand()
        {
            if (this.recipe == null)
            {
                await App.Current.Dispatcher.BeginInvoke(new Action(() =>
                 {
                     TK_WPF.TK_Message.Error($"工位{this.index + 1}未选择配方！");
                 }));
               await MCPLC.TestWarn(this.index, true);
                return;
            }
            if (!this.HomeState)
            {
                await App.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    TK_WPF.TK_Message.Error($"工位{this.index + 1}未回原点！");
                }));
             await   MCPLC.TestWarn(this.index, true);
                return;
            }
            if (this.CanWork)
            {
                this.CanWork = false;
                if (this.recipe != null && this.HomeState )
                {
                    //复测
                    bool reStart = false;
                    for (int i = 0; i < recipe.TestCount; i++)
                    {
                        App.Logger.Info($"工位{this.index + 1}，第{i+1}次测试");//复测

                        this.DeviceState = DeviceState.Wait;
                        await HomeViewModel.motor.StartRun(this.config.RunConfig.AddSpeed, this.config.RunConfig.SubtractSpeed, this.recipe.DeviceRecipes[this.index].QuickSpeed, this.index, this.recipe.DeviceRecipes[this.index].QuickPos, false, 3);

                        await HomeViewModel.motor.StartRun(this.config.RunConfig.AddSpeed, this.config.RunConfig.SubtractSpeed, this.recipe.DeviceRecipes[this.index].TestSpeed, this.index, this.recipe.DeviceRecipes[this.index].BeginPos, false, 3);


                        //开始采集数据
                        this.DeviceState = DeviceState.Test;
                        await BeginRead();
                        await HomeViewModel.motor.StartRun(this.config.RunConfig.AddSpeed, this.config.RunConfig.SubtractSpeed, this.recipe.DeviceRecipes[this.index].TestSpeed, this.index, this.recipe.DeviceRecipes[this.index].EndPos, false, 3);


                        //回原位
                        await HomeViewModel.motor.StartRun(this.config.RunConfig.AddSpeed, this.config.RunConfig.SubtractSpeed, this.recipe.DeviceRecipes[this.index].QuickSpeed, this.index, this.config.InitialConfig.RelayPos, false, 3);
                        await Task.Delay(300);
                        await EndRead();
                        if (this.DeviceState == DeviceState.OK)
                        {
                            ShowPolts(this.dataFile);
                            await MCPLC.TestFinally(this.index, true, this.DeviceState == DeviceState.OK ? 1 : 2);
                            App.Logger.Info($"工位{this.index + 1}测试完成,结果OK");
                            // return ;
                            break;
                        }
                        else if (this.DeviceState == DeviceState.NG && !reStart)
                        {
                            App.Logger.Info($"工位{this.index + 1}测试完成,结果NG，开启复测");
                            reStart = true;
                            continue;
                        }
                        else if (this.DeviceState == DeviceState.NG && reStart)
                        {
                            ShowPolts(this.dataFile);
                            await MCPLC.TestFinally(this.index, true, this.DeviceState == DeviceState.OK ? 1 : 2);
                            App.Logger.Info($"工位{this.index + 1}复测完成,结果NG");
                        }
                    }
                }
                this.CanWork = true;
            }
            else
            {
                App.Logger.Info($"工位{this.index + 1}测试失败，工作运行中!");
            }
        }
        /// <summary>
        /// 展示图表
        /// </summary>
        /// <param name="showAllPlot"></param>
        private void ShowPolts(DataFile dataFile, bool all = false)
        {
            var tem = new PlotModel
            {
                Title = "压力距离曲线",
                Subtitle = all ? "全部数据" : "拐点"
            };
            var series = new LineSeries
            {
                Title = "压力",
                MarkerType = MarkerType.Square,
                Color = OxyColor.Parse("#32C5FF"),
                StrokeThickness = 4,
                CanTrackerInterpolatePoints = false
            };
            var leftAxis = new LinearAxis()
            {
                Title = "压力  g",
                AxislineStyle = LineStyle.Solid,
                AxislineColor = OxyColor.Parse("#9C9C9C"),
                AxislineThickness = 1,
                Position = AxisPosition.Left,
                AbsoluteMaximum = 1000,
                AbsoluteMinimum = 0,
                IsZoomEnabled = false,
                IsPanEnabled = false,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColors.Black,
                MinorGridlineStyle = LineStyle.Automatic,
                MinorGridlineColor = OxyColor.Parse("#E9E9E9")
            };
            var bottomAxis = new LinearAxis()
            {
                Title = "位移  mm",
                AxislineStyle = LineStyle.Solid,
                AxislineColor = OxyColor.Parse("#9C9C9C"),
                AxislineThickness = 1,
                Position = AxisPosition.Bottom,
                AbsoluteMinimum = 0,
                AbsoluteMaximum = 5,
                IsZoomEnabled = false,
                IsPanEnabled = false,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColors.Black,
                MinorGridlineStyle = LineStyle.Automatic,
                MinorGridlineColor = OxyColor.Parse("#E9E9E9")
            };
            tem.Axes.Add(leftAxis);
            tem.Axes.Add(bottomAxis);
            var begin = new OxyPlot.Annotations.PointAnnotation()
            {
                //X = TestResult.BeginPos,
                //Y = TestResult.BeginN,
                X = 0.02,
                Y = TestResult.BeginN,
                Text = "起始点",
                Shape = MarkerType.Circle,
                TextHorizontalAlignment = HorizontalAlignment.Left,
                TextVerticalAlignment = VerticalAlignment.Middle,
                Size = 4,
                Fill = OxyColors.Red,
                FontSize = 25,

            };
            var g = new OxyPlot.Annotations.PointAnnotation()
            {
                //X = TestResult.GPos,
                //Y = TestResult.GN,
                X = TestResult.GPos - TestResult.BeginPos,
                Y = TestResult.GN,
                Text = "G点",
                Shape = MarkerType.Circle,
                TextHorizontalAlignment = HorizontalAlignment.Left,
                TextVerticalAlignment = VerticalAlignment.Middle,
                Size = 4,
                Fill = OxyColors.Red,
                FontSize = 25,
            };
            var f = new OxyPlot.Annotations.PointAnnotation()
            {
                //X = TestResult.FPos,
                //Y = TestResult.FN,
                X = TestResult.FPos - TestResult.BeginPos,
                Y = TestResult.FN,
                Text = "F点",
                Shape = MarkerType.Circle,
                TextHorizontalAlignment = HorizontalAlignment.Left,
                TextVerticalAlignment = VerticalAlignment.Middle,
                Size = 4,
                Fill = OxyColors.Red,
                FontSize = 25,
            };
            tem.Annotations.Add(begin);
            tem.Annotations.Add(g);
            tem.Annotations.Add(f);
            if (all)
            {

                for (int i = 0; i < dataFile.PressurData.Data.Count; i++)
                {
                    series.Points.Add(new DataPoint(dataFile.DistanceData.Data[i], dataFile.PressurData.Data[i]));
                }
                tem.Series.Add(series);
                Model = tem;
            }
            else
            {
                //series.Points.Add(new DataPoint(TestResult.BeginPos - 0.02, -2));
                //series.Points.Add(new DataPoint(TestResult.BeginPos, TestResult.BeginN));
                //series.Points.Add(new DataPoint(TestResult.GPos, TestResult.GN));
                //series.Points.Add(new DataPoint(TestResult.FPos, TestResult.FN));
                //series.Points.Add(new DataPoint(TestResult.FPos + 0.02, 500));
                series.Points.Add(new DataPoint(0, 0));
                series.Points.Add(new DataPoint(0.02, TestResult.BeginN));
                series.Points.Add(new DataPoint(TestResult.GPos - TestResult.BeginPos, TestResult.GN));
                series.Points.Add(new DataPoint(TestResult.FPos - TestResult.BeginPos, TestResult.FN));
                series.Points.Add(new DataPoint(TestResult.FPos - TestResult.BeginPos + 0.03, 1000));
                tem.Series.Add(series);
                Model = tem;
            }
        }
        private bool beginRead = false;
        /// <summary>
        /// 开始采集数据
        /// </summary>
        /// <returns></returns>
        private async Task BeginRead()
        {
            await Task.Delay(this.recipe.DeviceRecipes[this.index].BeginDelay);
            //清零
            pressurePort.Write(new byte[] { 0x01, 0x10, 0x00, 0x5D, 0x00, 0x01, 0x02, 0x00, 0x00, 0x2A, 0xC8 }, 0, 11);
            await Task.Delay(100);
            pressurePort.Write(new byte[] { 0x01, 0x10, 0x00, 0x5D, 0x00, 0x01, 0x02, 0x00, 0x32, 0x2A, 0xC8 }, 0, 11);
            await Task.Delay(100);
            pressurePort.Write(new byte[] { 0x01, 0x10, 0x00, 0x5e, 0x00, 0x01, 0x02, 0x00, 0x01, 0x6a, 0xee }, 0, 11);
            await Task.Delay(this.recipe.DeviceRecipes[this.index].BeginDelay);
            pressurData.Clear();
            distanceData.Clear();

            pressurePort.DiscardInBuffer();

            pressurRead.Start((e) =>
            {
                pressurePort.Write(new byte[] { 0x01, 0x03, 0x00, 0x50, 0x00, 0x02, 0xc4, 0x1a }, 0, 8);
                distanceData.Data.Add(HomeViewModel.motor.GetMpos(this.index));
                pressurData.SendCount++;
            }, 1);
        }
        /// <summary>
        /// 结束采集数据
        /// </summary>
        /// <returns></returns>
        private async Task EndRead()
        {
            await pressurRead.Stop(() =>
            {
                while (pressurePort.BytesToRead > 0)
                {
                    byte[] buffer = new byte[pressurePort.BytesToRead];
                    pressurePort.Read(buffer, 0, buffer.Length);
                    pressurData.ReceiveByte.AddRange(buffer);
                }
            });
            pressurData.Deal(new byte[] { 0x01, 0x03, 0x04 }, (a) =>
            {
                return ((float)BitConverter.ToInt32(new byte[] { a[3], a[2], a[1], a[0] }, 0)) / 10;
            });
            dataFile.DistanceData = distanceData;
            dataFile.PressurData = pressurData;
            dataFile.Save(recipe,index);
            TestResult = dataFile.TestResult;
            this.Results = new ObservableCollection<Result>(dataFile.TestResult.GetResult(recipe, out DeviceState state));
            this.DeviceState = state;
        }
        #endregion
    }
}
