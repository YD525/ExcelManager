using ExcelManager.ConvertManager;
using Org.BouncyCastle.Asn1.X9;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls.WebParts;
using unvell.ReoGrid;

namespace ExcelManager.ExcelCore
{
    public class ExcelProcessEngine
    {
        public static bool SetCodeSignValue(ref List<CodeSign> Signs,int Row, int Column, string NewValue)
        {
            for (int i=0;i< Signs.Count;i++)
            {
                if (Signs[i].RowID == Row)
                {
                    if (Signs[i].ColumnID == Column)
                    {
                        Signs[i].SetValue = NewValue;
                        return true;
                    }
                }
            }
            return false;
        }

        public static bool SetCodeSignDefValue(ref List<CodeSign> Signs, int Row, int Column, string NewValue)
        {
            for (int i = 0; i < Signs.Count; i++)
            {
                if (Signs[i].RowID == Row)
                {
                    if (Signs[i].ColumnID == Column)
                    {
                        Signs[i].Value = NewValue;
                        return true;
                    }
                }
            }
            return false;
        }

        public static double CalcPrice(string CalcStr)
        {
            MSScriptControl.ScriptControl JS = new MSScriptControl.ScriptControl();
            JS.Language = "JavaScript";
            string Text = CalcStr;//得到公式

            var GetValue = JS.Eval(CalcStr);
            return GetValue;
        }

        public static List<CodeSign> SetExcelDataStyle(ExcelView OneExcel,WorksheetCollection Collection)
        {
            List<CodeSign> ExcelRows = new List<CodeSign>();

            Worksheet GetMainSheet = Collection[0];

            for (int i = 0; i < GetMainSheet.RowCount; i++)
            {
                for (int ir = 0; ir < GetMainSheet.ColumnCount; ir++)
                {
                    var GetValue = ConvertHelper.ObjToStr(GetMainSheet[i, ir]);

                    if (GetValue.Trim().Length > 0)
                    {
                        if (GetValue.StartsWith("{") && GetValue.EndsWith("}"))
                        {
                            string GetCode = ConvertHelper.StringDivision(GetValue, "{", "}");

                            if (GetCode.StartsWith("Result"))
                            {
                                Collection[0][i, ir] = string.Empty;
                                ExcelRows.Add(new CodeSign(i, ir, GetValue));
                            }
                            if (GetCode.StartsWith("CheckBox"))
                            {
                                string GetControlName = "";

                                if (GetCode.StartsWith("CheckBox$"))
                                {
                                    GetControlName = GetCode.Split('$')[1].Split('[')[0];
                                }

                                string GetCurrent = ConvertHelper.StringDivision(GetCode, "@", "@");

                                string GetResult = ConvertHelper.StringDivision(GetCode, "[", "]");

                                bool AutoSelect = false;

                                if(GetResult.Contains(","))
                                if (GetCurrent.Equals(GetResult.Split(',')[0]))
                                {
                                    AutoSelect = true;
                                }

                                if (AutoSelect)
                                {
                                    GetCurrent = GetResult.Split(',')[0];
                                    SetCodeSignValue(ref DeFine.CurrentExcelView.CodeSigns, i, ir, GetResult.Split(',')[0]);
                                }
                                else
                                {
                                    GetCurrent = GetResult.Split(',')[1];
                                    SetCodeSignValue(ref DeFine.CurrentExcelView.CodeSigns, i, ir, GetResult.Split(',')[1]);
                                }

                                OneExcel.SetControl(ControlType.CheckBox, new Action<bool,int,int>((State,Row, Column) =>
                                {
                                    string CurrentValue = GetCode;

                                    if (CurrentValue.Contains("@"))
                                    {
                                        CurrentValue = CurrentValue.Substring(0, CurrentValue.IndexOf("@"));
                                    }

                                    string Param = GetResult;

                                    if (State)
                                    {
                                        SetCodeSignDefValue(ref DeFine.CurrentExcelView.CodeSigns, Row, Column, "{" + CurrentValue + "@" + Param.Split(',')[0] + "@" + "}");
                                        SetCodeSignValue(ref DeFine.CurrentExcelView.CodeSigns, Row, Column, Param.Split(',')[0]);
                                    }
                                    else
                                    {
                                        SetCodeSignDefValue(ref DeFine.CurrentExcelView.CodeSigns, Row, Column, "{" + CurrentValue + "@" + Param.Split(',')[1] + "@" + "}");
                                        SetCodeSignValue(ref DeFine.CurrentExcelView.CodeSigns, Row, Column, Param.Split(',')[1]);
                                    }

                                }), GetControlName, i, ir,AutoSelect);

                                Collection[0][i, ir] = string.Empty;

                                if (GetCode.Contains("@"))
                                {
                                    GetCode = GetCode.Substring(0, GetCode.IndexOf("@"));
                                }

                                ExcelRows.Add(new CodeSign(i, ir,"{" + GetCode + "@" + GetCurrent + "@" + "}"));
                            }
                        }
                    }
                }
            }

            return ExcelRows;
        }

        public static List<ExcelRowItem> ConvertExcelData(List<CodeSign> CodeSigns,WorksheetCollection Collection)
        {
            List<ExcelRowItem> ExcelRows = new List<ExcelRowItem>();

            Worksheet GetMainSheet = Collection[0];

            for (int i = 0; i < GetMainSheet.RowCount; i++)
            {
                for (int ir = 0; ir < GetMainSheet.ColumnCount; ir++)
                {
                    var GetValue = ConvertHelper.ObjToStr(GetMainSheet[i, ir]);

                    if (GetValue.Trim().Length > 0)
                    {
                        ExcelRows.Add(new ExcelRowItem(i, ir, GetValue));
                    }
                    else
                    {
                        foreach (var Get in CodeSigns)
                        {
                            if (Get.RowID.Equals(i) && Get.ColumnID.Equals(ir))
                            {
                                ExcelRows.Add(new ExcelRowItem(i, ir, Get.Value));
                            }
                        }
                    }
                }
            }

            return ExcelRows;
        }

        //{CheckBox$A[true,false]}
        //{Result[(0)+(1)+(2)]}

        public static void ProcessExcel(List<CodeSign> CodeSigns, WorksheetCollection Collection)
        {
            var GetData = ConvertExcelData(CodeSigns,Collection);

            for (int i = 0; i < GetData.Count; i++)
            {
                string GetValue = GetData[i].Value;

                if (GetValue.StartsWith("{") && GetValue.EndsWith("}"))
                {
                    string GetCode = ConvertHelper.StringDivision(GetValue,"{","}");

                    if (GetCode.StartsWith("Result"))
                    {
                        string GetCalc = ConvertHelper.StringDivision(GetValue, "[", "]");

                        foreach (var GetColumnID in GetCalc.Split('('))
                        {
                            if (GetColumnID.Contains(")"))
                            {
                                int ColumnID = ConvertHelper.ObjToInt(GetColumnID.Split(')')[0]);
                                string GetNumber = GetData.FindExcelData(GetData[i].RowID, ColumnID);
                                GetCalc = GetCalc.Replace("(" + ColumnID.ToString() + ")", GetNumber);
                            }
                        }
                        string GetResult = CalcPrice(GetCalc).ToString();
                        SetCodeSignValue(ref DeFine.CurrentExcelView.CodeSigns, GetData[i].RowID, GetData[i].ColumnID, GetResult);
                        Collection[0][GetData[i].RowID, GetData[i].ColumnID] = GetResult;
                    }
                }
            }
        }

    }

    public static class ExcelRowItemExtend
    {
        public static string FindExcelData(this List<ExcelRowItem> Source, int Row, int Column)
        {
            foreach (var Get in Source)
            {
                if (Get.RowID == Row)
                {
                    if (Get.ColumnID == Column)
                    {
                        return Get.Value;
                    }
                }
            }
            return string.Empty;
        }
    }
   

    public class ExcelRowItem
    {
        public int RowID = 0;
        public int ColumnID = 0;

        public string Value = "";

        public ExcelRowItem(int RowID, int ColumnID, string Value)
        {
            this.RowID = RowID;
            this.ColumnID = ColumnID;
            if (Value != null)
            {
                this.Value = Value;
            }
        }
    }


    public class CodeSign
    {
        public int RowID = 0;
        public int ColumnID = 0;
        public string Value = "";
        public string SetValue = "";

        public CodeSign(int RowID, int ColumnID, string Value)
        {
            this.RowID = RowID;
            this.ColumnID = ColumnID;

            if (Value != null)
            {
                this.Value = Value;
            }
        }
    }


    
}
