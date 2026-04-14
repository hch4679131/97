using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using TK_Library.TK_Log;
using TK_Library.TK_Task;
using TK_WPF;
using TY2309_97.Model;
using TY2309_97.View;
namespace TY2309_97
{
    /// <summary>
    /// App.xaml 的交互逻辑
    /// </summary>
    public partial class App : Application
    {
        public void TestFileStream()
        {
            // FileStream fs3 = new FileStream("readtest1.txt", FileMode.Create, FileAccess.Write);
            // FileStream fs1 = new FileStream("readtest1.txt", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            // 指定文件路径
            string yourPath = @"D:\hch\新建文件夹\WXWork\1688856016594481\Cache\File\2024-06\TY2309-97\";//C:\Your\Desired\Path\
            string fileName = "readtest1.txt";
            string fullPath = Path.Combine(yourPath, fileName);
            // 使用指定路径创建文件进行写入
            FileStream fs3 = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
            fs3.WriteByte(24);
            fs3.Flush();

            // 使用指定路径打开文件进行读取
            FileStream fs1 = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            int i1 = fs1.ReadByte();

            // 使用相同的路径打开文件进行读取
            FileStream fs2 = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);

            // 将读取的字节转换为字符串并赋值给textBox1.Text
            // textBox1.Text = i1.ToString() + "\r\n";

           
            // 读取下一个字节
            int i2 = fs2.ReadByte();
            // 追加到textBox1.Text
            // textBox1.Text += i2.ToString();

            // 关闭所有FileStream对象
            fs3.Close();
            fs2.Close();
            fs1.Close();
        }
        public static Admin Admin { get; set; }

        public static ILogger Logger { get; set; } = TK_Library.TK_Log.LogManger.Instance.AddLogger("System", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "UW", "TY2309-97", "Log"));

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            string processName = Process.GetCurrentProcess().ProcessName;
            Process[] processes = Process.GetProcessesByName(processName);
            //如果该数组长度大于1，说明多次运行
            if (processes.Length > 1)
            {
                MessageBox.Show("程序已运行，不能再次打开！");
                Environment.Exit(1);
            }
            //TestFileStream();

            //UI线程未捕获异常处理事件
            this.DispatcherUnhandledException += new DispatcherUnhandledExceptionEventHandler(App_DispatcherUnhandledException);
            //Task线程内未捕获异常处理事件
            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;

            //非UI线程未捕获异常处理事件
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);
            new MainWindow().ShowDialog();
            CyclicTaskManager.ClearCyclicTask();
            App.Current.Shutdown();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e);

        }

        void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            try
            {
                e.Handled = true; //把 Handled 属性设为true，表示此异常已处理，程序可以继续运行，不会强制退出      
                Logger.Info("捕获未处理异常:"+ e.Exception.ToString());
            }
            catch (Exception ex)
            {
                //此时程序出现严重异常，将强制结束退出
                Logger.Info("程序发生致命错误！"+ex.ToString());
            }

        }

        void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            StringBuilder sbEx = new StringBuilder();
            if (e.IsTerminating)
            {
                sbEx.Append("程序发生致命错误！\n");
            }
            sbEx.Append("捕获未处理异常：");
            if (e.ExceptionObject is Exception)
            {
                sbEx.Append(((Exception)e.ExceptionObject).ToString());
            }
            else
            {
                sbEx.Append(e.ExceptionObject);
            }
            Logger.Info(sbEx.ToString());
        }

        void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            //task线程内未处理捕获
            Logger.Info("捕获线程内未处理异常："+e.Exception.ToString());
            e.SetObserved();//设置该异常已察觉（这样处理后就不会引起程序崩溃）
        }
    }
}
