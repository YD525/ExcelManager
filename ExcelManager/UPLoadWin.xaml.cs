using ExcelManager.ADOManager;
using ExcelManager.ConvertManager;
using ExcelManager.ExcelCore;
using ExcelManager.UIManager;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ExcelManager
{
    /// <summary>
    /// Interaction logic for UPLoadWin.xaml
    /// </summary>
    public partial class UPLoadWin : Window
    {
        public UPLoadWin()
        {
            InitializeComponent();
        }

        public int CurrentType = 0;

        public void ShowUPLoader(int Type)
        {
            CurrentType = Type;
            if (DeFine.WorkingWin != null)
            {
                this.Owner = DeFine.WorkingWin;
            }
            this.Show();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            UPLoadIco.Source = SVGHelper.ShowSvg(ICOResources.UPLoadIco);
        }

        bool IsLeftMouseDown = false;

        private void Head_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                IsLeftMouseDown = true;
            }

            if (IsLeftMouseDown)
            {
                try
                {
                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        this.DragMove();
                    }));

                    IsLeftMouseDown = false;
                }
                catch { }
            }
        }

        private void Label_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }

        public string SelectExcelPath = "";

        private void AnyBtnClick(object sender, MouseButtonEventArgs e)
        {
            string GetBtnName = "";

            if (sender is Label)
            {
                GetBtnName = ConvertHelper.ObjToStr((sender as Label).Content);
            }
            if (sender is Border)
            {
                GetBtnName = ConvertHelper.ObjToStr(((sender as Border).Child as Label).Content);
            }

            switch (GetBtnName)
            {
                case "确认上传":
                    {
                        if (TemplateName.Text.Trim().Length > 0 && SelectExcelPath.Trim().Length > 0)
                        {
                            if (File.Exists(SelectExcelPath))
                            {
                                string TargetPath = DeFine.GetFullPath(DeFine.ExcelTemplatePath) + string.Format(@"\{0}\", CurrentType) + TemplateName.Text;

                                if (File.Exists(TargetPath))
                                {
                                    if (System.Windows.MessageBox.Show("发现上传路径存在相同文件是否替换?", "提示：", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
                                    {
                                        File.Delete(TargetPath);
                                    }
                                    else
                                    {
                                        return;
                                    }
                                }

                                ExcelItem NewExcelItem = new ExcelItem();
                                NewExcelItem.ExcelName = TemplateName.Text;
                                NewExcelItem.AddTime = DateTime.Now;
                                NewExcelItem.ReportTime = new FileInfo(SelectExcelPath).CreationTime;
                                NewExcelItem.FileType = CurrentType;
                                NewExcelItem.Creater = DeFine.CurrentUser;

                                if (ADOHelper.CreatExcelItem(NewExcelItem))
                                {
                                    try
                                    {
                                        File.Copy(SelectExcelPath, TargetPath);

                                        ExcelHelper.AddUpLoaderItem(DeFine.CurrentUser, NewExcelItem.ExcelName, CurrentType);

                                        MessageBox.Show("上传成功!");
                                        this.Close();
                                    }
                                    catch { MessageBox.Show("上传失败!"); }
                                }
                                else
                                {
                                    MessageBox.Show("上传失败!");
                                }
                            }
                            else
                            {
                                MessageBox.Show("未找到文件!");
                            }
                        }
                        else
                        {
                            MessageBox.Show("请先上传文件!");
                        }
                    }
                    break;
                case "取消":
                    {
                        this.Close();
                    }
                    break;
            }
        }

        private void SelectFile(object sender, MouseButtonEventArgs e)
        {
            System.Windows.Forms.OpenFileDialog Dialog = new System.Windows.Forms.OpenFileDialog()
            {
                Title = "请选择Excel模板文件",
                Filter = "Excel文件(*.xls,*.xlsx)|*.xls;*.xlsx;",
                RestoreDirectory = true
            };

            if (Dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string GetImage = Dialog.FileName;
                if (GetImage != null)
                {
                    if (File.Exists(GetImage))
                    {
                        SelectExcelPath = GetImage;
                        TemplateName.Text = GetImage.Substring(GetImage.LastIndexOf(@"\") + @"\".Length);
                    }
                }
            }
        }
    }
}
