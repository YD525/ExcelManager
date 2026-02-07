using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExcelManager.ExcelCore
{
    public class RamPageInFo<T> where T:new()
    {
        public int CurrentPage = 0;
        public int MaxPage = 0;
        public List<T> Data = new List<T>();

        public RamPageInFo(int CurrentPage,int MaxPage,List<T>Data)
        {
            this.CurrentPage = CurrentPage;
            this.MaxPage = MaxPage;
            this.Data = Data;
        }
    }
    public class RamPageHelper
    {
        public static RamPageInFo<T> GetPageFromRam<T>(List<T> Datas,int Page) where T:new()
        {
            int CalcPage = Datas.Count / DeFine.DefPageSize;

            if ((Datas.Count % DeFine.DefPageSize) > 0)
            {
                CalcPage++;
            }

            return new RamPageInFo<T>(Page, CalcPage, Datas.Skip((Page - 1) * DeFine.DefPageSize).Take(DeFine.DefPageSize).ToList());   
        }
    }
}
