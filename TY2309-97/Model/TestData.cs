using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TY2309_97.Model
{
    public class TestData
    {
        public delegate float DealData(byte[] buffer);
        public int SendCount { get; set; }
        public List<byte> ReceiveByte { get; set; } = new List<byte>();
        public List<float> Data { get; set; } = new List<float>();
        public void Deal(byte[] heard, DealData deal)
        {
            List<float> data = new List<float>();
            for (int i = 0; i < ReceiveByte.Count; i++)
            {
                bool findHeard = true;
                if (i + heard.Length < ReceiveByte.Count)
                {
                    for (int j = 0; j < heard.Length; j++)
                    {
                        findHeard &= ReceiveByte[i + j] == heard[j];
                    }
                }

                if (findHeard && i + 6 < ReceiveByte.Count)
                {
                    float value = deal(new byte[] { ReceiveByte[i + heard.Length], ReceiveByte[i + heard.Length + 1], ReceiveByte[i + heard.Length + 2], ReceiveByte[i + heard.Length + 3] });
                    data.Add(value);
                }
            }
            Data = data;
        }

        public void Clear()
        {
            ReceiveByte.Clear();
            Data.Clear();
            SendCount = 0;
        }
    }
}
