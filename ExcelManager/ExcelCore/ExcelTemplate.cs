using ExcelManager.ADOManager;
using ExcelManager.DataManager;
using NPOI.SS.Formula.Atp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExcelManager.ExcelCore
{
    public class ExcelTemplate
    {
        public static void PostExcel(ExcelItem Template)
        {
            DateTime GetTime = DateTime.Now;

            string GetFormat = GetTime.ToString("yyyymm");

            string GetFilePath = DeFine.GetFullPath(DeFine.ExcelCreatPath) + string.Format(@"\{0}\", Template.FileType) + GetFormat + Template.ExcelName;
           
            if (File.Exists(GetFilePath + "0"))
            {
                File.Delete(GetFilePath + "0");
            }

            if (!File.Exists(GetFilePath + "1"))
            {
                DataHelper.WriteFileAppend(GetFilePath + "1", "", Encoding.UTF8);
            }
        }

        public static string GetExcelRealPath(ExcelItem Template)
        {
            DateTime GetTime = DateTime.Now;

            string GetFormat = GetTime.ToString("yyyyMM");

            string GetFilePath = DeFine.GetFullPath(DeFine.ExcelCreatPath) + string.Format(@"\{0}\", Template.FileType) + GetFormat + Template.ExcelName;

            return GetFilePath;
        }

        public static bool CheckExcelState(ExcelItem Template)
        {
            DateTime GetTime = DateTime.Now;

            string GetFormat = GetTime.ToString("yyyyMM");

            string GetFilePath = DeFine.GetFullPath(DeFine.ExcelCreatPath) + string.Format(@"\{0}\", Template.FileType) + GetFormat + Template.ExcelName;

            if (!File.Exists(GetFilePath))
            {
                Template.ReportTime = DateTime.Now;
                ADOHelper.CreatExcelItem(Template);

                File.Copy(DeFine.GetFullPath(DeFine.ExcelTemplatePath) + string.Format(@"\{0}\", Template.FileType) + Template.ExcelName, GetFilePath);
            }

            if (!File.Exists(GetFilePath + "0"))
            {
                if (!File.Exists(GetFilePath + "1"))
                {
                    DataHelper.WriteFileAppend(GetFilePath + "0", "", Encoding.UTF8);
                }
                else
                {
                    Template.AddTime = DateTime.Now;
                    ADOHelper.CreatExcelItem(Template);
                }
            }
            else
            {
                return false;
            }

            if (File.Exists(GetFilePath + "1"))
            {
                return true;
            }

            return false;
        }


    }
}
