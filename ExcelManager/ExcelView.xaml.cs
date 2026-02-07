using ExcelManager.ExcelCore;
using ExcelManager.UIManager;
using NPOI.SS.Formula.Functions;
using NPOI.SS.Formula.PTG;
using System;
using System.Collections.Generic;

using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using unvell.ReoGrid;
using unvell.ReoGrid.IO;
using unvell.ReoGrid.IO.OpenXML.Schema;

namespace ExcelManager
{
    /// <summary>
    /// Interaction logic for ExcelView.xaml
    /// </summary>
    public partial class ExcelView : Window
    {
        public ExcelView()
        {
            InitializeComponent();
        }

        public bool IsTemplate = false;
        public double TopOffset = 0;
        public double LeftOffset = 0;
        public string OneSign = "";
        public Grid ParentGrid = null;

        public string CurrentExcelPath = "";

        public void SetLocation()
        {
            double GetTop = 0;
            double GetLeft = 0;
            DeFine.WorkingWin.Dispatcher.Invoke(new Action(() =>
            {
                GetTop = DeFine.WorkingWin.Top;
                GetLeft = DeFine.WorkingWin.Left;
            }));

            double Width = 0;
            double Height = 0;

            if (ParentGrid != null)
            {
                ParentGrid.Dispatcher.Invoke(new Action(() =>
                {
                    Width = ParentGrid.ActualWidth;
                    Height = ParentGrid.ActualHeight;
                }));
            }

            if (DeFine.WorkingWin != null)
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    this.Top = GetTop + TopOffset;
                    this.Left = GetLeft + LeftOffset;

                    this.Width = Width;
                    this.Height = Height;
                }));
            }
        }



        public void ReadExcel(string GetExcel)
        {
            CurrentExcelPath = GetExcel;

            UIHelper.ExcelViews.Add(this);
            DeFine.CurrentExcelView = this;

            IntPtr GetHandle = IntPtr.Zero;
            DeFine.WorkingWin.Dispatcher.Invoke(new Action(() =>
            {
                GetHandle = new WindowInteropHelper(DeFine.WorkingWin).Handle;
            }));

            this.Dispatcher.Invoke(new Action(() =>
            {
                var Helper = new WindowInteropHelper(this);
                Helper.Owner = GetHandle;
            }));

            this.Show();
        }

        public void QuickClose()
        {
            NextCall:

            for (int i = 0; i < UIHelper.ExcelViews.Count; i++)
            {
                if (UIHelper.ExcelViews[i].OneSign == this.OneSign)
                {
                    UIHelper.ExcelViews.RemoveAt(i);
                    goto NextCall;
                }
            }

            if (ProcessTrd != null)
            {
                ProcessTrd.Abort();
            }

            try {
           
            this.Dispatcher.Invoke(new Action(() =>
            {
                if (this.IsLoaded)
                {
                    DeFine.CurrentExcelView = null;
                    this.Close();
                } 
            }));
            }
            catch { }
        }

        //Set Data CurrentExcel.Worksheets[0][1, 1] = "测试了";


        public List<CodeSign> CodeSigns = new List<CodeSign>();
        public object ReaderLocker = new object();

        public Thread ProcessTrd = null;

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            MainControl.Background = null;
            CurrentExcel.CurrentWorksheet.SetSettings(unvell.ReoGrid.WorksheetSettings.View_ShowHeaders, false);
            CurrentExcel.CurrentWorksheet.SetSettings(unvell.ReoGrid.WorksheetSettings.View_ShowRowHeader, false);

            ProcessTrd = new Thread(() =>
            {
                Thread.Sleep(500);
                if (File.Exists(CurrentExcelPath))
                {
                    var Workbook = CurrentExcel;
                    try
                    {
                        using (FileStream Stream = new FileStream(CurrentExcelPath, FileMode.OpenOrCreate))
                        {
                            Workbook.Dispatcher.Invoke(new Action(() =>
                            {

                                lock (ReaderLocker)
                                {
                                    Workbook.Load(Stream, FileFormat.Excel2007);

                                    if (!IsTemplate)
                                    {
                                        CreatControlLayers();
                                        CodeSigns = ExcelProcessEngine.SetExcelDataStyle(this, Workbook.Worksheets);
                                    }
                                    else
                                    {
                                        MainControl.Visibility = Visibility.Hidden;
                                    }
                                }

                                CurrentExcel.CurrentWorksheet.SetSettings(unvell.ReoGrid.WorksheetSettings.View_ShowHeaders, true);
                                CurrentExcel.CurrentWorksheet.SetSettings(unvell.ReoGrid.WorksheetSettings.View_ShowRowHeader, true);
                                CurrentExcel.CurrentWorksheet.SetSettings(unvell.ReoGrid.WorksheetSettings.Behavior_MouseWheelToScroll, false);
                            }));
                        }
                    }
                    catch (Exception ex)
                    {
                        //MessageBox.Show(ex.Message);
                    }
                }
            });
            ProcessTrd.Start();
        }

        public void SetControl(ControlType Control, Action<bool, int, int> OneAct, string Tittle, int Row, int Column, bool IsCheck)
        {
            this.Dispatcher.Invoke(new Action(() =>
            {

                if (Control == ControlType.CheckBox)
                {
                    CheckBox OneCheck = new CheckBox();
                    OneCheck.HorizontalAlignment = HorizontalAlignment.Center;
                    OneCheck.VerticalAlignment = VerticalAlignment.Center;
                    OneCheck.Content = Tittle;

                    Action<object, RoutedEventArgs> Click = new Action<object, RoutedEventArgs>((Sender, E) =>
                    {
                        CheckBox LockerCheckBox = Sender as CheckBox;

                        if (LockerCheckBox.IsChecked == true)
                        {
                            OneAct.Invoke(true, Row, Column);
                        }
                        else
                        if (LockerCheckBox.IsChecked == false)
                        {
                            OneAct.Invoke(false, Row, Column);
                        }
                    });


                    OneCheck.Click += new RoutedEventHandler(Click);
                    OneCheck.IsChecked = IsCheck;

                    Grid.SetRow(OneCheck, Row + 1);
                    Grid.SetColumn(OneCheck, Column + 1);

                    ControlLayers.Children.Add(OneCheck);
                }

            }));
        }

        public void CreatControlLayers()
        {
            ControlLayers.Children.Clear();

            ControlLayers.ColumnDefinitions.Clear();

            ColumnDefinition NColumnHeaderDefinition = new ColumnDefinition();
            NColumnHeaderDefinition.Width = new GridLength(40, GridUnitType.Pixel);
            ControlLayers.ColumnDefinitions.Add(NColumnHeaderDefinition);

            for (int i = 0; i < CurrentExcel.Worksheets[0].Columns; i++)
            {
                var Get = CurrentExcel.CurrentWorksheet.GetColumnWidth(i);

                ColumnDefinition NColumnDefinition = new ColumnDefinition();
                NColumnDefinition.Width = new GridLength(Get, GridUnitType.Pixel);
                ControlLayers.ColumnDefinitions.Add(NColumnDefinition);
            }

            ControlLayers.RowDefinitions.Clear();

            for (int i = 0; i < CurrentExcel.Worksheets[0].Rows; i++)
            {
                var Get = CurrentExcel.CurrentWorksheet.GetRowHeight(i);

                RowDefinition NRowDefinition = new RowDefinition();
                NRowDefinition.Height = new GridLength(Get, GridUnitType.Pixel);

                ControlLayers.RowDefinitions.Add(NRowDefinition);
            }
        }

        private void ScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            ScrollViewer GetScroll = sender as ScrollViewer;
            CurrentExcel.ScrollCurrentWorksheet(GetScroll.HorizontalOffset, GetScroll.VerticalOffset);
        }


        public void SaveExcel(bool IsPost)
        {
            this.Dispatcher.Invoke(new Action(() =>
            {
                if (!IsTemplate)
                {
                    foreach (var Get in CodeSigns)
                    {
                        if (!Get.Value.Contains("CheckBox"))
                        {
                            if (Get.SetValue.Trim().Length == 0)
                            {
                                CurrentExcel.Worksheets[0][Get.RowID, Get.ColumnID] = Get.Value;
                            }
                            else
                            {
                                CurrentExcel.Worksheets[0][Get.RowID, Get.ColumnID] = Get.SetValue;
                            }
                        }
                        else
                        {
                            if (IsPost)
                            {
                                CurrentExcel.Worksheets[0][Get.RowID, Get.ColumnID] = Get.SetValue;
                            }
                            else
                            {
                                CurrentExcel.Worksheets[0][Get.RowID, Get.ColumnID] = Get.Value;
                            }
                        }
                    }
                }

                CurrentExcel.Save(CurrentExcelPath);
            }));
        }


        public void TransformToPixels(double unitX,
                              double unitY,
                              out int pixelX,
                              out int pixelY)
        {
            using (System.Drawing.Graphics g = System.Drawing.Graphics.FromHwnd(IntPtr.Zero))
            {
                pixelX = (int)((g.DpiX / 96) * unitX);
                pixelY = (int)((g.DpiY / 96) * unitY);
            }

            // alternative:
            // using (Graphics g = Graphics.FromHdc(IntPtr.Zero)) { }
        }

        public double CurrentX = 0;
        public double CurrentY = 0;

        private void WindowPreview_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var GetHandle = new WindowInteropHelper(this).Handle;

            Point MousePostion = new Point();

            this.Dispatcher.Invoke(new Action(() =>
            {
                MousePostion = e.GetPosition(this);
            }));

            if (MousePostion.X != CurrentX || MousePostion.Y != CurrentY)
            {
                CurrentX = MousePostion.X;
                CurrentY = MousePostion.Y;

                int RealX = 0;
                int RealY = 0;

                TransformToPixels(MousePostion.X, MousePostion.Y, out RealX, out RealY);

                new Thread(() =>
                {
                    Thread.Sleep(100);
                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        MainControl.IsHitTestVisible = false;
                        CurrentExcel.Focus();
                    }));

                    for (int i = 0; i < 5; i++)
                    {
                        WinApi.DoubleClickTargetMy(GetHandle, RealX, RealY);
                        WinApi.ClickTargetMy(GetHandle, RealX, RealY);
                        Thread.Sleep(10);
                    }
                    
                    MainControl.Dispatcher.Invoke(new Action(() =>
                    {
                        MainControl.IsHitTestVisible = true;
                    }));
                }).Start();
            }
        }
    }

    public enum ControlType
    {
        Null = 0, CheckBox = 1
    }
}
