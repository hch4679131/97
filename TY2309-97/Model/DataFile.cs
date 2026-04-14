using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace TY2309_97.Model
{
    public class DataFile
    {
        /// <summary>
        /// 压力数据
        /// </summary>
        public TestData PressurData { get; set; } = new TestData();
        /// <summary>
        /// 位移数据
        /// </summary>
        public TestData DistanceData { get; set; } = new TestData();
        /// <summary>
        /// 测试结果
        /// </summary>
        public TestResult TestResult { get; set; } = new TestResult();



        public void Save(Recipe recipe, int index)
        {
            StringBuilder sb = Deal(recipe);
            string path = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "数据文件",
                DateTime.Now.Year.ToString(), DateTime.Now.Month.ToString(), DateTime.Now.Day.ToString());
            if (!System.IO.Directory.Exists(path))
            {
                System.IO.Directory.CreateDirectory(path);
            }
            string filePath = System.IO.Path.Combine(path, "工位" + (index + 1).ToString() + "_" + DateTime.Now.ToString("HH-mm-ss") + ".CSV");
            if (!System.IO.File.Exists(filePath))
            {
                System.IO.File.Create(filePath).Close();
            }
            System.IO.File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
            string file = System.IO.Path.Combine(path, "AllData" + ".CSV");
            if (!System.IO.File.Exists(file))
            {
                var stresm = System.IO.File.Create(file);
                System.IO.StreamWriter writer = new System.IO.StreamWriter(stresm);
                writer.WriteLine($"起始点,G点,F点,起始力,G力,F力,G-起始,F-G,总行程");
                writer.Close();
                stresm.Close();
            }
            System.IO.File.AppendAllText(file, $"{TestResult.BeginPos},{TestResult.GPos},{TestResult.FPos},{TestResult.BeginN},{TestResult.GN}," +
                $"{TestResult.FN},{TestResult.FirstDis},{TestResult.SecondDis},{TestResult.AllDis}\r\n");
        }
        

    

        private StringBuilder Deal(Recipe recipe)
        {
            StringBuilder sb = new StringBuilder();
            int index = this.DistanceData.Data.LastIndexOf(this.DistanceData.Data.Max());
            this.DistanceData.Data.RemoveRange(index, this.DistanceData.Data.Count - index - 1);
            this.PressurData.Data.RemoveRange(index, this.PressurData.Data.Count - index - 1);
            TestResult = new TestResult();
            int result = 1;
            bool find = false;
            for (int i = 0; i < PressurData.Data.Count; i++)
            {
                if (i + 2 < PressurData.Data.Count)
                {
                    if (result == 1 && PressurData.Data[i] >= recipe.BeginNDown && PressurData.Data[i] <= recipe.BeginNUp)
                    {
                        if (PressurData.Data[i] > recipe.BeginN && DistanceData.Data[i] > 0)
                        {
                            TestResult.BeginN = (float)Math.Round(PressurData.Data[i], 1);
                            TestResult.BeginPos = (float)Math.Round(DistanceData.Data[i], 2);
                            find = true;
                            result++;
                        }
                    }
                    else if (result == 2 && PressurData.Data[i] >= recipe.GNDown && PressurData.Data[i] <= recipe.GNUp)
                    {
                        if (PressurData.Data[i + 1] - PressurData.Data[i] >= recipe.GN)// && PressurData.Data[i + 1] - PressurData.Data[i] >= recipe.GN)
                        {
                            TestResult.GN = (float)Math.Round(PressurData.Data[i], 1);
                            TestResult.GPos = (float)Math.Round(DistanceData.Data[i], 2);
                            find = true;
                            result++;
                        }
                    }
                    else if (result == 3 && PressurData.Data[i] > recipe.FNDown && PressurData.Data[i] <= recipe.FNUp)
                    {
                        if (PressurData.Data[i + 1] - PressurData.Data[i] >= recipe.FN)// && PressurData.Data[i + 2] - PressurData.Data[i + 1] >= recipe.FN)
                        {
                            TestResult.FN = (float)Math.Round(PressurData.Data[i], 1);
                            TestResult.FPos = (float)Math.Round(DistanceData.Data[i], 2);
                            find = true;
                            result++;
                        }
                    }
                    if (find)
                    {
                        sb.AppendLine($"{PressurData.Data[i]},{DistanceData.Data[i]},拐点");
                        find = false;
                    }
                    else
                    {
                        sb.AppendLine($"{PressurData.Data[i]},{DistanceData.Data[i]}");
                    }
                }
            }
            if (result == 4)
            {
                TestResult.FirstDis = (float)Math.Round(TestResult.GPos - TestResult.BeginPos, 2);
                TestResult.SecondDis = (float)Math.Round(TestResult.FPos - TestResult.GPos, 2);
                TestResult.AllDis = (float)Math.Round(TestResult.FirstDis + TestResult.SecondDis, 2);
                sb.AppendLine();
                sb.AppendLine($"起始点：,{TestResult.BeginPos}");
                sb.AppendLine($"压力,{TestResult.BeginN}");
                sb.AppendLine($"G点：,{TestResult.GPos}");
                sb.AppendLine($"压力,{TestResult.GN}");
                sb.AppendLine($"F点：,{TestResult.FPos}");
                sb.AppendLine($"压力,{TestResult.FN}");
                sb.AppendLine($"起始点-G点：,{TestResult.FirstDis}");
                sb.AppendLine($"G点-F点：,{TestResult.SecondDis}");
                sb.AppendLine($"总行程：,{TestResult.AllDis}");
            }
            return sb;
        }

        public void Clear()
        {
            PressurData.Clear();
            DistanceData.Clear();
        }
    }
}
