
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExcelManager.DataManager
{
    public class DirectoryHelper
    {
        public static List<string> GetAllInstallProgramPath()
        {
            List<string> InstallProgramPaths = new List<string>();

            try
            {

            using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall", false))
            {
                if (key != null)
                {
                    foreach (string keyName in key.GetSubKeyNames())//遍历子项名称的字符串数组
                    {
                        using (RegistryKey key2 = key.OpenSubKey(keyName, false))//遍历子项节点
                        {
                            if (key2 != null)
                            {
                                string softwareName = key2.GetValue("DisplayName", "").ToString();//获取软件名
                                string installLocation = key2.GetValue("InstallLocation", "").ToString();//获取安装路径
                                if (!string.IsNullOrEmpty(installLocation))
                                {
                                    if (softwareName.ToLower().Contains("steam") || softwareName.ToLower().Contains("epic") || softwareName.ToLower().Contains("暴雪战网") || softwareName.ToLower().Contains("origin") || softwareName.ToLower().Contains("ubisoft connect"))
                                    {
                                        InstallProgramPaths.Add(installLocation);
                                    }
                                }
                            }
                        }
                    }
                }
            }

            }
            catch { }

            return InstallProgramPaths;
        }
        public static string GetUserDesktopPath()
        {
            return Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        }

        public static string GetSystemStartupPath()
        {
            return Environment.GetFolderPath(System.Environment.SpecialFolder.Startup);
        }

        public static string GetWinMenuPath()
        {
            return Environment.GetFolderPath(System.Environment.SpecialFolder.StartMenu);
        }

        private static List<string> GetDrives()
        {
            List<string> ReturnDrives = new List<string>();
            System.IO.DriveInfo[] AllDrive = System.IO.DriveInfo.GetDrives();
            foreach (var Get in AllDrive)
            {
                ReturnDrives.Add(Get.Name);
            }
            return ReturnDrives;
        }

        public static List<string> GetAllProgramPath()
        {
            List<string> ProgramPaths = new List<string>();

            string CurrentPath = "";

            foreach (var GetDriveItem in GetDrives())
            {
                CurrentPath = GetDriveItem + "Program Files";
                if (Directory.Exists(CurrentPath))
                {
                    ProgramPaths.Add(CurrentPath);
                }

                CurrentPath = GetDriveItem + "Program Files (x86)";
                if (Directory.Exists(CurrentPath))
                {
                    ProgramPaths.Add(CurrentPath);
                }
            }

            return ProgramPaths;
        }

      

    }
}
