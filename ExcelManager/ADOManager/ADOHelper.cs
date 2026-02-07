using ExcelManager.ConvertManager;
using ExcelManager.UIManager;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ExcelManager.ADOManager
{
    public class ADOHelper
    {
        public static bool CreatExcelItem(ExcelItem OneItem)
        {
            int GetRowid = 0;

            if (!CheckExcelItem(OneItem.ExcelName, OneItem.Creater, OneItem.FileType, ref GetRowid))
            {
                string SqlOrder = "Insert Into Excels(ExcelName,ReportTime,Creater,AddTime,FileType)Values('{0}','{1}','{2}','{3}',{4})";
                int State = DeFine.MainDB.ExecuteNonQuery(string.Format(SqlOrder, OneItem.ExcelName,string.Empty, OneItem.Creater, string.Empty, OneItem.FileType));
                if (State != 0)
                {
                    return true;
                }
                return false;
            }
            else
            {
                string SqlOrder = "UPDate Excels Set ExcelName = '{1}',ReportTime = '{2}',Creater = '{3}',AddTime = '{4}',FileType = {5} Where Rowid = {0}";
                int State = DeFine.MainDB.ExecuteNonQuery(string.Format(SqlOrder,GetRowid,OneItem.ExcelName,OneItem.ReportTime.ToString("yyyy-MM-dd HH:mm:ss"), OneItem.Creater,OneItem.AddTime.ToString("yyyy-MM-dd HH:mm:ss"), OneItem.FileType));
                if (State != 0)
                {
                    return true;
                }
                return false;
            }
        }

        public static bool CheckExcelItem(string ExcelName, string Creater,int FileType, ref int SelectRowid)
        {
            string SqlOrder = "Select Rowid From Excels Where ExcelName = '{0}' And Creater = '{1}' And FileType = {2}";
            SelectRowid = ConvertHelper.ObjToInt(DeFine.MainDB.ExecuteScalar(string.Format(SqlOrder, ExcelName, Creater,FileType)));
            if (SelectRowid > 0)
            {
                return true;
            }
            return false;
        }

        public static ExcelItem GetExcelItemFullInFo(int Rowid)
        {
            string SqlOrder = "Select Rowid,* From Excels Where Rowid = {0}";
            DataTable NTable = DeFine.MainDB.ExecuteQuery(string.Format(SqlOrder,Rowid));
            if (NTable.Rows.Count > 0)
            {
                ExcelItem NExcelItem = new ExcelItem();
                NExcelItem.Rowid = ConvertHelper.ObjToInt(NTable.Rows[0]["Rowid"]);
                NExcelItem.ExcelName = ConvertHelper.ObjToStr(NTable.Rows[0]["ExcelName"]);
                NExcelItem.ReportTime = ConvertHelper.ObjToDateTime(NTable.Rows[0]["ReportTime"]);
                NExcelItem.Creater = ConvertHelper.ObjToStr(NTable.Rows[0]["Creater"]);
                NExcelItem.AddTime = ConvertHelper.ObjToDateTime(NTable.Rows[0]["AddTime"]);
                NExcelItem.FileType = ConvertHelper.ObjToInt(NTable.Rows[0]["FileType"]);
                return NExcelItem;
            }
            return null;
        }

        public static bool DeleteExcelItem(int Rowid, string Creater)
        {
            string SqlOrder = "Delete From Excels Where Rowid = {0} And Creater = '{1}'";
            int State = DeFine.MainDB.ExecuteNonQuery(string.Format(SqlOrder,Rowid,Creater));
            if (State != 0)
            {
                return true;
            }

            return false;
        }

        public static bool DeleteExcelItem(string ExcelName,int Type,string Creater)
        {
            string SqlOrder = "Delete From Excels Where ExcelName = '{0}' And FileType = {1} And Creater = '{2}'";
            int State = DeFine.MainDB.ExecuteNonQuery(string.Format(SqlOrder,ExcelName,Type,Creater));
            if (State != 0)
            {
                return true;
            }

            return false;
        }

        public static bool DeleteUpLoadInFo(string ExcelName, int Type, string Creater)
        {
            string SqlOrder = "Delete From UPLoadTemplates Where ExcelName = '{0}' And DataType = {1} And Creater = '{2}'";
            int State = DeFine.MainDB.ExecuteNonQuery(string.Format(SqlOrder, ExcelName, Type, Creater));
            if (State != 0)
            {
                return true;
            }

            return false;
        }

        public static PageItem<List<ExcelItem>> GetExcelItemsFromDB(int PageNo,int Type, string ReportTime, string AddTime, string Creater)
        {
            if (PageNo == 0) PageNo = 1;

            int GetPageCount = 0;

            List<ExcelItem> ExcelItems = new List<ExcelItem>();

            string AutoWhere = "Where ";

            if (ReportTime.Trim().Length > 0)
            {
                AutoWhere += string.Format("(ReportTime Like '%{0}%' or ReportTime = '{0}')  And ", ReportTime);
            }
            if (AddTime.Trim().Length > 0)
            {
                AutoWhere += string.Format("(AddTime Like '%{0}%' or AddTime = '{0}')  And ", AddTime);
            }
            if (Creater.Trim().Length > 0)
            {
                AutoWhere += string.Format("Creater = '{0}'  And ", Creater);
            }

            AutoWhere += string.Format("FileType = {0}  And ", Type);

            if (AutoWhere == "Where ")
            {
                AutoWhere = string.Empty;
            }
            else
            {
                if (AutoWhere.EndsWith("And "))
                {
                    AutoWhere = AutoWhere.Substring(0, AutoWhere.Length - "And ".Length);
                }
            }

            GetPageCount = PageHelper.GetPageCount("Excels", AutoWhere);

            DataTable NTable = PageHelper.GetTablePageData("Excels", PageNo, DeFine.DefPageSize, AutoWhere);

            for (int i = 0; i < NTable.Rows.Count; i++)
            {
                ExcelItem NExcelItem = new ExcelItem();
                NExcelItem.Rowid = ConvertHelper.ObjToInt(NTable.Rows[i]["Rowid"]);
                NExcelItem.ExcelName = ConvertHelper.ObjToStr(NTable.Rows[i]["ExcelName"]);
                NExcelItem.ReportTime = ConvertHelper.ObjToDateTime(NTable.Rows[i]["ReportTime"]);
                NExcelItem.Creater = ConvertHelper.ObjToStr(NTable.Rows[i]["Creater"]);
                NExcelItem.AddTime = ConvertHelper.ObjToDateTime(NTable.Rows[i]["AddTime"]);
                NExcelItem.FileType = ConvertHelper.ObjToInt(NTable.Rows[i]["FileType"]);

                ExcelItems.Add(NExcelItem);
            }

            return new PageItem<List<ExcelItem>>(ExcelItems, PageNo, GetPageCount);
        }

        public static List<string> GetCreatersRangeInDB(int FileType)
        {
            return new List<string>() {"--","Test"};
        }
        public static List<string> GetReportTimesByType(int FileType)
        {
            List<string> ReportTimes = new List<string>();
            string SqlOrder = "Select Distinct ReportTime From Excels Where FileType = {0}";
            DataTable NTable = DeFine.MainDB.ExecuteQuery(string.Format(SqlOrder,FileType));
            for (int i = 0; i < NTable.Rows.Count; i++)
            {
                string GetTime = ConvertHelper.ObjToDateTime(ConvertHelper.ObjToStr(NTable.Rows[i]["ReportTime"])).ToString("yyyy年MM月");
                if (!ReportTimes.Contains(GetTime))
                ReportTimes.Add(GetTime);
            }
            return ReportTimes;
        }

        public static List<string> GetReportRangeInDB(int FileType)
        {
            List<string> Reports = new List<string>();
            Reports.Add("--");
            Reports.AddRange(GetReportTimesByType(FileType));

            return Reports;
        }
    }

    public class ExcelItem
    {
        public int Rowid = 0;
        public string ExcelName = "";
        public DateTime ReportTime;
        public string Creater = "";
        public DateTime AddTime;
        public int FileType = 0;
    }
}
