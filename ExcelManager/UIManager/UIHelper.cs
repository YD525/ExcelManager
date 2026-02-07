
using ExcelManager.ADOManager;
using ExcelManager.ConvertManager;
using ExcelManager.DataManager;
using ExcelManager.ExcelCore;
using NPOI.OpenXmlFormats.Dml;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Channels;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Web.SessionState;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;


namespace ExcelManager.UIManager
{
    public class SleepHelper
    {
        public int LoopCount = 0;

        public void SleepByLoop(int Count)
        {
            if (LoopCount > 0)
            {
                LoopCount--;
            }
            else
            {
                LoopCount = Count;
                Thread.Sleep(1);
            }
        }
    }


    public class UIHelper
    {
        public static Grid GetLineStyle(string FilePath)
        {
            Grid OneGrid = new Grid();
            OneGrid.Background = new SolidColorBrush(Color.FromRgb(242, 242, 242));
            OneGrid.Tag = FilePath;

            RowDefinition OneRow = new RowDefinition();
            OneRow.Height = new GridLength(1, GridUnitType.Star);

            RowDefinition RowFooter = new RowDefinition();
            RowFooter.Height = new GridLength(3, GridUnitType.Pixel);

            OneGrid.RowDefinitions.Add(OneRow);
            OneGrid.RowDefinitions.Add(RowFooter);

            Grid EmpGrid = new Grid();
            EmpGrid.Background = new SolidColorBrush(Color.FromRgb(255, 255, 255));

            Grid.SetColumn(EmpGrid, 0);
            Grid.SetColumnSpan(EmpGrid, 999);
            Grid.SetRow(EmpGrid, 1);

            OneGrid.Children.Add(EmpGrid);

            return OneGrid;
        }

        public static Grid GetLineStyle(int Rowid)
        {
            Grid OneGrid = new Grid();
            OneGrid.Background = new SolidColorBrush(Color.FromRgb(242, 242, 242));
            OneGrid.Tag = Rowid;

            RowDefinition OneRow = new RowDefinition();
            OneRow.Height = new GridLength(1, GridUnitType.Star);

            RowDefinition RowFooter = new RowDefinition();
            RowFooter.Height = new GridLength(3, GridUnitType.Pixel);

            OneGrid.RowDefinitions.Add(OneRow);
            OneGrid.RowDefinitions.Add(RowFooter);

            Grid EmpGrid = new Grid();
            EmpGrid.Background = new SolidColorBrush(Color.FromRgb(255, 255, 255));

            Grid.SetColumn(EmpGrid, 0);
            Grid.SetColumnSpan(EmpGrid, 999);
            Grid.SetRow(EmpGrid, 1);

            OneGrid.Children.Add(EmpGrid);

            return OneGrid;
        }

        public static Grid SelectDataInFoLine = null;

        public static void AnyDataInFoLineClick(object sender, MouseButtonEventArgs e)
        {
            SelectDataInFoLine = sender as Grid;
        }

       

        public static void ShowDataInFoItem(object sender, MouseButtonEventArgs e)
        {
            if (DeFine.WorkingWin != null)
            {
                for (int i = 0; i < ExcelViews.Count; i++)
                {
                    if (ExcelViews[i].OneSign == "DataInFo")
                    {
                        ExcelViews[i].QuickClose();
                        break;
                    }
                }

                DeFine.WorkingWin.DataInFoList.Visibility = Visibility.Hidden;
                DeFine.WorkingWin.DataInFoContent.Visibility = Visibility.Visible;
                
                int GetRowid = ConvertHelper.ObjToInt(SelectDataInFoLine.Tag);
                var GetInFo = ADOHelper.GetExcelItemFullInFo(GetRowid);

                string FilePath = ExcelTemplate.GetExcelRealPath(GetInFo);
                DeFine.WorkingWin.DataInFoCurrentReportTime.Text = new FileInfo(FilePath).CreationTime.ToString("yyyy年MM月dd日");
              
                UIHelper.ShowExcelLayer(false,"DataInFo", FilePath, DeFine.WorkingWin.DataInFoEx, DeFine.WorkingWin.Head.ActualHeight + 100 + 25, DeFine.WorkingWin.NavPanel.ActualWidth + 20);
            }

        }

        public static void DeleteDataInFoItem(object sender, MouseButtonEventArgs e)
        {
            if (System.Windows.MessageBox.Show("确认要删除吗?", "提示：", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
            {
               
            }
            else
            {
                return;
            }

            if (SelectDataInFoLine != null)
            {
                int GetRowid = ConvertHelper.ObjToInt(SelectDataInFoLine.Tag);

                var GetInFo = ADOHelper.GetExcelItemFullInFo(GetRowid);

                try
                {
                    string FilePath = ExcelTemplate.GetExcelRealPath(GetInFo);

                    if (File.Exists(FilePath))
                    {
                        File.Delete(FilePath);
                    }

                    DeFine.WorkingWin.FindDataInFo();
                }
                catch { }
            }

        }

        public static Grid CreatExcelLine(ExcelItem OneItem,bool IsFill)
        {
            Grid OneGrid = GetLineStyle(OneItem.Rowid);
            OneGrid.PreviewMouseDown += AnyDataInFoLineClick;


            ColumnDefinition Col1st = new ColumnDefinition();
            Col1st.Width = new GridLength(250, GridUnitType.Pixel);
            OneGrid.ColumnDefinitions.Add(Col1st);

            ColumnDefinition Col2nd = new ColumnDefinition();
            Col2nd.Width = new GridLength(180, GridUnitType.Pixel);
            OneGrid.ColumnDefinitions.Add(Col2nd);

            ColumnDefinition Col3rd = new ColumnDefinition();
            Col3rd.Width = new GridLength(180, GridUnitType.Pixel);
            OneGrid.ColumnDefinitions.Add(Col3rd);

            ColumnDefinition Col4th = new ColumnDefinition();
            Col4th.Width = new GridLength(100, GridUnitType.Pixel);
            OneGrid.ColumnDefinitions.Add(Col4th);

            ColumnDefinition Col5th = new ColumnDefinition();
            Col5th.Width = new GridLength(180, GridUnitType.Pixel);
            OneGrid.ColumnDefinitions.Add(Col5th);

            ColumnDefinition Col6th = new ColumnDefinition();
            Col6th.Width = new GridLength(1, GridUnitType.Star);
            OneGrid.ColumnDefinitions.Add(Col6th);


            Label ExcelName = new Label();
            ExcelName.HorizontalAlignment = HorizontalAlignment.Center;
            ExcelName.VerticalAlignment = VerticalAlignment.Center;
            ExcelName.Content = OneItem.ExcelName;
            ExcelName.FontWeight = FontWeights.Bold;
            ExcelName.FontSize += 1;

            Grid.SetColumn(ExcelName, 0);
            OneGrid.Children.Add(ExcelName);


            Label ReportTime = new Label();
            ReportTime.HorizontalAlignment = HorizontalAlignment.Center;
            ReportTime.VerticalAlignment = VerticalAlignment.Center;

            if (OneItem.ReportTime.Year <= 1)
            {

            }
            else
            {
                ReportTime.Content = OneItem.ReportTime.ToString("yyyy-MM-dd HH:mm:ss");
            }
           
            ReportTime.FontWeight = FontWeights.Bold;

            Grid.SetColumn(ReportTime, 1);
            OneGrid.Children.Add(ReportTime);

            Border OneBorder = new Border();
            OneBorder.HorizontalAlignment = HorizontalAlignment.Center;
            OneBorder.VerticalAlignment = VerticalAlignment.Center;
            OneBorder.BorderBrush = new SolidColorBrush(Color.FromRgb(0, 0, 0));
            OneBorder.BorderThickness = new Thickness(0);
            OneBorder.Padding = new Thickness(3, 2, 3, 2);

            if (IsFill)
            {
                OneBorder.Background = new SolidColorBrush(Color.FromRgb(3, 182, 21));
            }
            else
            {
                OneBorder.Background = new SolidColorBrush(Color.FromRgb(217, 0, 27));
            }

            OneBorder.CornerRadius = new CornerRadius(8, 8, 8, 8);

            Label Value = new Label();
            Value.HorizontalAlignment = HorizontalAlignment.Center;
            Value.VerticalAlignment = VerticalAlignment.Center;
            Value.FontSize += 1;
            Value.FontWeight = FontWeights.Bold;
            Value.Foreground = new SolidColorBrush(Color.FromRgb(255, 255, 255));

            if (IsFill)
            {
                Value.Content = "以填报";
            }
            else
            {
                Value.Content = "未填报";
            }
           
            OneBorder.Child = Value;
            Grid.SetColumn(OneBorder, 2);
            OneGrid.Children.Add(OneBorder);

            Label Creater = new Label();
            Creater.HorizontalAlignment = HorizontalAlignment.Center;
            Creater.VerticalAlignment = VerticalAlignment.Center;
            Creater.Content = OneItem.Creater;

            Grid.SetColumn(Creater, 3);
            OneGrid.Children.Add(Creater);

            Label AddTime = new Label();
            AddTime.HorizontalAlignment = HorizontalAlignment.Center;
            AddTime.VerticalAlignment = VerticalAlignment.Center;

            if (OneItem.AddTime.Year <= 1)
            {

            }
            else
            {
                AddTime.Content = OneItem.AddTime.ToString("yyyy-MM-dd HH:mm:ss");
            }

            Grid.SetColumn(AddTime, 4);
            OneGrid.Children.Add(AddTime);

            StackPanel OneStack = new StackPanel();
            OneStack.Orientation = Orientation.Horizontal;
            OneStack.HorizontalAlignment = HorizontalAlignment.Center;
            OneStack.VerticalAlignment = VerticalAlignment.Center;

            Label Operate = new Label();
            Operate.HorizontalAlignment = HorizontalAlignment.Center;
            Operate.VerticalAlignment = VerticalAlignment.Center;
            Operate.Cursor = Cursors.Hand;
            Operate.Foreground = new SolidColorBrush(Color.FromRgb(22, 155, 213));
            Operate.Content = "操作";
            Operate.MouseDown += ShowDataInFoItem;
            OneStack.Children.Add(Operate);

            Label Delete = new Label();
            Delete.HorizontalAlignment = HorizontalAlignment.Center;
            Delete.VerticalAlignment = VerticalAlignment.Center;
            Delete.Cursor = Cursors.Hand;
            Delete.Foreground = new SolidColorBrush(Color.FromRgb(22, 155, 213));
            Delete.Content = "删除";
            Delete.MouseDown += DeleteDataInFoItem;
            OneStack.Children.Add(Delete);

            Grid.SetColumn(OneStack, 5);
            OneGrid.Children.Add(OneStack);

            return OneGrid;
        }






        public static Grid SelectDataInFoTemplateLine = null;

        public static void AnyDataInFoTemplateLineClick(object sender, MouseButtonEventArgs e)
        {
            SelectDataInFoTemplateLine = sender as Grid;
        }

        public static void DeleteDataInFoTemplateItem(object sender, MouseButtonEventArgs e)
        {
            if (System.Windows.MessageBox.Show("确认要删除吗?", "提示：", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
            {

            }
            else
            {
                return;
            }

            if (SelectDataInFoTemplateLine != null)
            {
                string Param = ConvertHelper.ObjToStr(SelectDataInFoTemplateLine.Tag);
                string GetExcelName = Param.Split('>')[1];
                int GetExcelType = ConvertHelper.ObjToInt(Param.Split('>')[0]);

                if (ADOHelper.DeleteExcelItem(GetExcelName, GetExcelType, DeFine.CurrentUser))
                {
                    if (ADOHelper.DeleteUpLoadInFo(GetExcelName, GetExcelType, DeFine.CurrentUser))
                    {
                        string GetExcel = DeFine.GetFullPath(DeFine.ExcelTemplatePath) + string.Format(@"\{0}\", ConvertHelper.ObjToStr(SelectDataInFoTemplateLine.Tag).Split('>')[0]) + ConvertHelper.ObjToStr(SelectDataInFoTemplateLine.Tag).Split('>')[1];

                        if (File.Exists(GetExcel))
                        {
                            File.Delete(GetExcel);
                        }

                        DeFine.WorkingWin.FindDataInFoTemplates();
                    }
                }
            }

        }

        public static void EditDataInFoTemplateItem(object sender, MouseButtonEventArgs e)
        {
            string GetExcel = DeFine.GetFullPath(DeFine.ExcelTemplatePath) + string.Format(@"\{0}\", ConvertHelper.ObjToStr(SelectDataInFoTemplateLine.Tag).Split('>')[0]) + ConvertHelper.ObjToStr(SelectDataInFoTemplateLine.Tag).Split('>')[1];
            UIHelper.ShowExcelLayer(true,"TemplateInFo", GetExcel, DeFine.WorkingWin.TemplateExcel, DeFine.WorkingWin.Head.ActualHeight + 15, DeFine.WorkingWin.NavPanel.ActualWidth + 15);
            DeFine.WorkingWin.ExcelTemplateViewEdit.Visibility = Visibility.Visible;
            DeFine.WorkingWin.ExcelTemplateView.Visibility = Visibility.Hidden;
        }

        public static Grid CreatExcelTemplateLine(ExcelTemplateItem OneItem)
        {
            Grid OneGrid = GetLineStyle(OneItem.CurrentType +">"+ OneItem.ExcelName);
            OneGrid.PreviewMouseDown += AnyDataInFoTemplateLineClick;


            ColumnDefinition Col1st = new ColumnDefinition();
            Col1st.Width = new GridLength(300, GridUnitType.Pixel);
            OneGrid.ColumnDefinitions.Add(Col1st);

            ColumnDefinition Col2nd = new ColumnDefinition();
            Col2nd.Width = new GridLength(180, GridUnitType.Pixel);
            OneGrid.ColumnDefinitions.Add(Col2nd);

            ColumnDefinition Col3rd = new ColumnDefinition();
            Col3rd.Width = new GridLength(180, GridUnitType.Pixel);
            OneGrid.ColumnDefinitions.Add(Col3rd);

            ColumnDefinition Col4th = new ColumnDefinition();
            Col4th.Width = new GridLength(180, GridUnitType.Pixel);
            OneGrid.ColumnDefinitions.Add(Col4th);

            ColumnDefinition Col5th = new ColumnDefinition();
            Col5th.Width = new GridLength(1, GridUnitType.Star);
            OneGrid.ColumnDefinitions.Add(Col5th);

            Label ExcelName = new Label();
            ExcelName.HorizontalAlignment = HorizontalAlignment.Center;
            ExcelName.VerticalAlignment = VerticalAlignment.Center;
            ExcelName.Content = OneItem.ExcelName;
            ExcelName.FontWeight = FontWeights.Bold;
            ExcelName.FontSize += 1;

            Grid.SetColumn(ExcelName, 0);
            OneGrid.Children.Add(ExcelName);


            Label Creater = new Label();
            Creater.HorizontalAlignment = HorizontalAlignment.Center;
            Creater.VerticalAlignment = VerticalAlignment.Center;
            Creater.Content = "Test";
            Creater.FontWeight = FontWeights.Bold;
            Creater.FontSize += 1;

            Grid.SetColumn(Creater, 1);
            OneGrid.Children.Add(Creater);


            Label CreatTime = new Label();
            CreatTime.HorizontalAlignment = HorizontalAlignment.Center;
            CreatTime.VerticalAlignment = VerticalAlignment.Center;
            CreatTime.Content = OneItem.UPLoaderTime.ToString("yyyy-MM-dd HH:mm:ss");
            CreatTime.FontWeight = FontWeights.Bold;
            CreatTime.FontSize += 1;

            Grid.SetColumn(CreatTime, 2);
            OneGrid.Children.Add(CreatTime);


            Label LastWriteTime = new Label();
            LastWriteTime.HorizontalAlignment = HorizontalAlignment.Center;
            LastWriteTime.VerticalAlignment = VerticalAlignment.Center;
            LastWriteTime.Content = OneItem.LastUPDateTime.ToString("yyyy-MM-dd HH:mm:ss");
            LastWriteTime.FontWeight = FontWeights.Bold;
            LastWriteTime.FontSize += 1;

            Grid.SetColumn(LastWriteTime, 3);
            OneGrid.Children.Add(LastWriteTime);


            StackPanel OneStack = new StackPanel();
            OneStack.Orientation = Orientation.Horizontal;
            OneStack.HorizontalAlignment = HorizontalAlignment.Center;
            OneStack.VerticalAlignment = VerticalAlignment.Center;

            Label Operate = new Label();
            Operate.HorizontalAlignment = HorizontalAlignment.Center;
            Operate.VerticalAlignment = VerticalAlignment.Center;
            Operate.Cursor = Cursors.Hand;
            Operate.Foreground = new SolidColorBrush(Color.FromRgb(22, 155, 213));
            Operate.Content = "编辑";
            Operate.MouseDown += EditDataInFoTemplateItem;
            OneStack.Children.Add(Operate);

            Label Delete = new Label();
            Delete.HorizontalAlignment = HorizontalAlignment.Center;
            Delete.VerticalAlignment = VerticalAlignment.Center;
            Delete.Cursor = Cursors.Hand;
            Delete.Foreground = new SolidColorBrush(Color.FromRgb(22, 155, 213));
            Delete.Content = "删除";
            Delete.MouseDown += DeleteDataInFoTemplateItem;
            OneStack.Children.Add(Delete);

            Grid.SetColumn(OneStack, 4);
            OneGrid.Children.Add(OneStack);

            return OneGrid;
        }

        public static MainWindow WorkingWin = null;

        public static List<ExcelView> ExcelViews = new List<ExcelView>();

        public static object LockerChangeTrd = new object();

        public static void SynchronousAllForm()
        {
            new Thread(() =>
            {
                lock (LockerChangeTrd)
                {
                    for (int i = 0; i < ExcelViews.Count; i++)
                    {
                        ExcelViews[i].Dispatcher.Invoke(new Action(() =>
                        {
                            ExcelViews[i].SetLocation();
                        }));
                    }
                }
            }).Start();
        }

        public static object LockerPlayBtnEffect = new object();

        public static void PlayEffectInButton(object SelectBtn)
        {
            new Thread(() =>
            {
                lock (SelectBtn)
                {
                    Border LockerBorder = SelectBtn as Border;

                    Brush GetDefBackGround = null;
                    LockerBorder.Dispatcher.Invoke(new Action(() =>
                    {
                        GetDefBackGround = LockerBorder.Background;
                    }));

                    Thread.Sleep(100);

                    LockerBorder.Dispatcher.Invoke(new Action(() =>
                    {
                        LockerBorder.Background = new SolidColorBrush(Color.FromRgb(0, 0, 0));
                    }));

                    Thread.Sleep(100);

                    LockerBorder.Dispatcher.Invoke(new Action(() =>
                    {
                        LockerBorder.Background = GetDefBackGround;
                    }));
                }
            }).Start();
        }




        public static object PlayEffectLocker = new object();
        public static void SetMoveEffect(StackPanel Navs, Canvas Parent, Label Control, int Step, double Margin = 20)
        {
            foreach (var GetLab in Navs.Children)
                if (GetLab is Label) (GetLab as Label).Foreground = new SolidColorBrush(Color.FromRgb(0, 0, 0));

            SleepHelper SysSleep = new SleepHelper();

            Grid GetGrid = null;
            if (Parent.Children.Count > 0)
            {
                GetGrid = Parent.Children[0] as Grid;
            }

            double ControlWidth = Control.ActualWidth;
            GetGrid.Width = ControlWidth;

            double TargetOffset = ((Margin + ControlWidth) * Step) - (ControlWidth + Margin);

            if (GetGrid != null)
            {
                new Thread(() =>
                {

                    lock (PlayEffectLocker)
                    {
                        double GetThisOffset = 0;

                        GetGrid.Dispatcher.Invoke(new Action(() =>
                        {
                            GetThisOffset = Canvas.GetLeft(GetGrid);
                        }));
                        if (GetThisOffset > TargetOffset)
                        {
                            while (GetThisOffset > TargetOffset)
                            {
                                GetThisOffset--;

                                GetGrid.Dispatcher.Invoke(new Action(() =>
                                {
                                    Canvas.SetLeft(GetGrid, GetThisOffset);
                                }));


                                SysSleep.SleepByLoop(2);
                            }
                        }
                        else
                        if (GetThisOffset < TargetOffset)
                        {
                            while (GetThisOffset < TargetOffset)
                            {
                                GetThisOffset++;
                                GetGrid.Dispatcher.Invoke(new Action(() =>
                                {
                                    Canvas.SetLeft(GetGrid, GetThisOffset);
                                }));

                                SysSleep.SleepByLoop(2);
                            }
                        }

                        Control.Dispatcher.Invoke(new Action(() =>
                        {
                            Control.Foreground = new SolidColorBrush(Color.FromRgb(22, 155, 213));
                        }));
                    }
                }).Start();

            }



        }

        public static ExcelView GetSignLayer(string Sign)
        {
            for (int i = 0; i < ExcelViews.Count; i++)
            {
                if (ExcelViews[i].OneSign.Equals(Sign))
                {
                    return ExcelViews[i];
                }
            }

            return null;
        }

        public static void ShowExcelLayer(bool IsTemplate,string OneSign, string ExcelPath, Grid ParentGrid = null, double TopOffset = 0, double LeftOffset = 0)
        {
            bool IsFind = false;
            for (int i = 0; i < ExcelViews.Count; i++)
            {
                if (ExcelViews[i].OneSign.Equals(OneSign))
                {
                    ExcelViews[i].Dispatcher.Invoke(new Action(() =>
                    {
                        ExcelViews[i].CurrentExcel.Visibility = Visibility.Visible;
                        ExcelViews[i].Opacity = 1;
                        ExcelViews[i].Visibility = Visibility.Visible;
                        ExcelViews[i].Show();
                        ExcelViews[i].Activate();
                        IsFind = true;
                    }));
                }
                else
                {
                    ExcelViews[i].Dispatcher.Invoke(new Action(() =>
                    {
                        ExcelViews[i].CurrentExcel.Visibility = Visibility.Collapsed;
                        ExcelViews[i].Opacity = 0;
                        ExcelViews[i].Visibility = Visibility.Collapsed;
                        ExcelViews[i].Hide();
                    }));
                }
            }

            if (!IsFind)
            {
                ExcelView NExcelView = new ExcelView();
                NExcelView.TopOffset = TopOffset;
                NExcelView.LeftOffset = LeftOffset;
                NExcelView.OneSign = OneSign;
                NExcelView.IsTemplate = IsTemplate;
                NExcelView.ParentGrid = ParentGrid;
                NExcelView.SetLocation();
                NExcelView.ReadExcel(ExcelPath);
            }
        }

        public static void Init(MainWindow Win)
        {
            if (WorkingWin == null)
            {
                WorkingWin = Win;

                WorkingWin.TMin.Source = UIHelper.ConvertToBitMapByPath(DeFine.GetFullPath(DeFine.ResourcesPath) + @"\PNG\TMin.png");
                WorkingWin.TChangeWin.Source = UIHelper.ConvertToBitMapByPath(DeFine.GetFullPath(DeFine.ResourcesPath) + @"\PNG\TChangeWin.png");
                WorkingWin.TClose.Source = UIHelper.ConvertToBitMapByPath(DeFine.GetFullPath(DeFine.ResourcesPath) + @"\PNG\TClose.png");

                WorkingWin.HomeIco.Source = SVGHelper.ShowSvg(ICOResources.DataL);
                WorkingWin.ETPInfoIco.Source = SVGHelper.ShowSvg(ICOResources.DataL);
                WorkingWin.ETPInfoIcoA.Source = SVGHelper.ShowSvg(ICOResources.DataL);
                WorkingWin.ETPInfoIcoB.Source = SVGHelper.ShowSvg(ICOResources.DataL);
                WorkingWin.ETPInfoIcoC.Source = SVGHelper.ShowSvg(ICOResources.DataL);
                WorkingWin.AccountA.Source = SVGHelper.ShowSvg(ICOResources.AccountL);
                WorkingWin.AccountB.Source = SVGHelper.ShowSvg(ICOResources.AccountL);
                WorkingWin.AccountC.Source = SVGHelper.ShowSvg(ICOResources.AccountL);
                WorkingWin.AccountD.Source = SVGHelper.ShowSvg(ICOResources.AccountL);
                WorkingWin.AccountE.Source = SVGHelper.ShowSvg(ICOResources.AccountL);


                WorkingWin.EditExcel.Source = SVGHelper.ShowSvg(ICOResources.EditExcel);
            }
        }

        public static BitmapImage ConvertToBitMapByPath(string SourcePath)
        {
            if (File.Exists(SourcePath))
            {
                try
                {
                    return ConvertHelper.BytesToBitmapImage(DataHelper.GetBytesByFilePath(SourcePath));
                }
                catch { return null; }
            }
            return null;
        }


        public static void SecurityUIThread(Window OneWin, Action OneAct)
        {
            if (OneWin != null)
            {
                ThreadPool.QueueUserWorkItem(C =>
                {
                    Thread.Sleep(100);

                    try
                    {
                        OneWin.Dispatcher.BeginInvoke(OneAct);
                    }
                    catch (Exception Ex) { MessageBox.Show(Ex.Message); }
                });
            }
        }

        public static void SecurityUIThread(UIElement OneControl, Action OneAct)
        {
            if (OneControl != null)
            {
                ThreadPool.QueueUserWorkItem(C =>
                {
                    Thread.Sleep(100);

                    try
                    {
                        OneControl.Dispatcher.BeginInvoke(OneAct);
                    }

                    catch (Exception Ex) { MessageBox.Show(Ex.Message); }
                });
            }
        }



    }
}
