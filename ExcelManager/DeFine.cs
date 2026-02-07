using ExcelManager.SQLManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExcelManager
{
    public class DeFine
    {
        public static string CurrentUser = "Test";

        public static ExcelView CurrentExcelView = null;

        public static int DefPageSize = 50;
        public static SqlCore<SQLiteHelper> MainDB = null;
        public const string ResourcesPath = @"\ResourcesData\";
        public const string DBPath = @"\ResourcesData\DB\";
        public const string ExcelTemplatePath = @"\ResourcesData\ExcelTemplate\";

        public const string ExcelCreatPath = @"\ResourcesData\CreatPath\";

        public static MainWindow WorkingWin = null;

        public static void Init(MainWindow WorkingWin)
        {
            if (DeFine.WorkingWin == null)
            {
                DeFine.WorkingWin = WorkingWin;
            }

            if (MainDB == null)
            {
                MainDB = new SqlCore<SQLiteHelper>(DeFine.GetFullPath(DBPath+ "MainSystem.db"));
            }
        }

        public static string GetFullPath(string Path)
        {
            string GetShellPath = System.Windows.Forms.Application.StartupPath;
            return GetShellPath + Path;
        }
    }
}
