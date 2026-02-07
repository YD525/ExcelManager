
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.IO;

using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.HSSF.UserModel;
using Microsoft.Win32;
using System.Windows.Forms;

namespace ExcelManager.DataManager
{

    public class PrintHelper
    {
        
        private static void PrintFile(string FileName)
        {
            System.Diagnostics.Process PrintPr = new System.Diagnostics.Process();
            PrintPr.StartInfo.CreateNoWindow = true;
            PrintPr.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;
            PrintPr.StartInfo.UseShellExecute = true;
            PrintPr.StartInfo.FileName = FileName;
            PrintPr.StartInfo.Verb = "print";
            PrintPr.Start();
        }

        public static void CallPrint()
        { 
        
        }



        public static void ExportDataToExcel(DataTable TableName, string FileName,bool IsCache = false)
        {
            if (!IsCache)
            {
                System.Windows.Forms.SaveFileDialog saveFileDialog = new System.Windows.Forms.SaveFileDialog();
                //设置文件标题
                saveFileDialog.Title = "导出Excel文件";
                //设置文件类型
                saveFileDialog.Filter = "Excel 工作簿(*.xlsx)|*.xlsx|Excel 97-2003 工作簿(*.xls)|*.xls";
                //设置默认文件类型显示顺序  
                saveFileDialog.FilterIndex = 1;
                //是否自动在文件名中添加扩展名
                saveFileDialog.AddExtension = true;
                //是否记忆上次打开的目录
                saveFileDialog.RestoreDirectory = true;
                //设置默认文件名
                saveFileDialog.FileName = FileName;
                //按下确定选择的按钮  
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    DataTableToExcel(TableName, saveFileDialog.FileName, FileName, IsCache);
                }
            }
            else
            {
                if (File.Exists(DeFine.GetFullPath(@"\Cache\Print.xls")))
                {
                    File.Delete(DeFine.GetFullPath(@"\Cache\Print.xls"));
                }
                   
                DataTableToExcel(TableName, DeFine.GetFullPath(@"\Cache\Print.xls"), "Print.xls", IsCache);
            }
        }

        public static void DataTableToExcel(DataTable TableName, string FilePath,string FileName,bool IsCache =false)
        {
            //获得文件路径 
            string localFilePath = FilePath;

            //数据初始化
            int TotalCount;     //总行数
            int RowRead = 0;    //已读行数
            int Percent = 0;    //百分比

            TotalCount = TableName.Rows.Count;


            //NPOI
            IWorkbook workbook;
            string FileExt = Path.GetExtension(localFilePath).ToLower();
            if (FileExt == ".xlsx")
            {
                workbook = new XSSFWorkbook();
            }
            else if (FileExt == ".xls")
            {
                workbook = new HSSFWorkbook();
            }
            else
            {
                workbook = null;
            }
            if (workbook == null)
            {
                return;
            }
            ISheet sheet = string.IsNullOrEmpty(FileName) ? workbook.CreateSheet("Sheet1") : workbook.CreateSheet(FileName);

            try
            { 
                //读取标题  
                IRow rowHeader = sheet.CreateRow(0);
                for (int i = 0; i < TableName.Columns.Count; i++)
                {
                    ICell cell = rowHeader.CreateCell(i);
                    cell.SetCellValue(TableName.Columns[i].ColumnName);
                    sheet.SetColumnWidth(i,Encoding.UTF8.GetBytes(TableName.Columns[i].ColumnName).Length * 500);
                }

                //读取数据  
                for (int i = 0; i < TableName.Rows.Count; i++)
                {
                    IRow rowData = sheet.CreateRow(i + 1);
                    for (int j = 0; j < TableName.Columns.Count; j++)
                    {
                        ICell cell = rowData.CreateCell(j);
                        cell.SetCellValue(TableName.Rows[i][j].ToString());
                    }
                    //状态栏显示
                    RowRead++;
                    Percent = (int)(100 * RowRead / TotalCount);

                    Application.DoEvents();
                }

                //状态栏更改

                Application.DoEvents();

                //转为字节数组  
                MemoryStream stream = new MemoryStream();
                workbook.Write(stream);
                var buf = stream.ToArray();

                //保存为Excel文件  
                using (FileStream fs = new FileStream(localFilePath, FileMode.Create, FileAccess.Write))
                {
                    fs.Write(buf, 0, buf.Length);
                    fs.Flush();
                    fs.Close();
                }

                //状态栏更改

                Application.DoEvents();

                //关闭秒钟

                //成功提示
                if (!IsCache)
                {
                    if (MessageBox.Show("导出成功，是否立即打开？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(localFilePath);
                    }
                }
                else
                {
                    PrintFile(localFilePath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {

            }
        }
    }
}
