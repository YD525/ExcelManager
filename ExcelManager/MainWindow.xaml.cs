using ExcelManager.ADOManager;
using ExcelManager.ConvertManager;
using ExcelManager.DataManager;
using ExcelManager.ExcelCore;
using ExcelManager.UIManager;
using NPOI.SS.Formula.Functions;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using unvell.ReoGrid;
using unvell.ReoGrid.Actions;
using unvell.ReoGrid.IO;


namespace ExcelManager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            DeFine.Init(this);
            UIHelper.Init(this);
            ShowUI("HomePage");
            //new TestLayer().Show();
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


        public double DefTop = 0;
        public double DefLeft = 0;

        public double DefWidth = 0;
        public double DefHeight = 0;
        public int SizeChangeState = 0;
        private void MaxThis(object sender, MouseButtonEventArgs e)
        {
            if (SizeChangeState == 0)
            {
                DefWidth = this.Width;
                DefHeight = this.Height;

                DefTop = this.Top;
                DefLeft = this.Left;

                this.Width = SystemParameters.WorkArea.Width;
                this.Height = SystemParameters.WorkArea.Height;

                this.Top = 0;
                this.Left = 0;

                SizeChangeState = 1;

            }
            else
            {
                this.Width = DefWidth;
                this.Height = DefHeight;

                this.Top = DefTop;
                this.Left = DefLeft;

                SizeChangeState = 0;
            }
        }


        private void Password_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (Password.Text.Length != 0)
            {
                PasswordShowStyle.Visibility = Visibility.Visible;
                Password.Visibility = Visibility.Hidden;
                PasswordShowStyle.Focus();
                PasswordShowStyle.Password = Password.Text;
                PasswordShowStyle.GetType()
                 .GetMethod("Select", BindingFlags.Instance | BindingFlags.NonPublic)
                 .Invoke(PasswordShowStyle, new object[] { Password.Text.Length, 0 });
                Password.Text = string.Empty;
            }
        }


        private void PasswordShowStyle_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (PasswordShowStyle.Password.Length == 0)
            {
                PasswordShowStyle.Visibility = Visibility.Hidden;
                Password.Visibility = Visibility.Visible;
                Password.Focus();
            }
        }

        private void SetClickEffect(Border OneBorder)
        {
            foreach (var GetChild in Navs.Children)
            {
                if (GetChild is Grid)
                {
                    if ((GetChild as Grid).Children.Count > 1)
                    {
                        Border GetBorder = (GetChild as Grid).Children[1] as Border;
                        GetBorder.Opacity = 0;
                    }
                }
            }

            OneBorder.Opacity = 1;
        }

        #region EptPage

        public void InitEptInFo()
        {
            string GetExcel = DeFine.GetFullPath(DeFine.ExcelTemplatePath + "EPTInFoA.xlsx");
            UIHelper.ShowExcelLayer(true,"ETPINFO", GetExcel, ETPExcel, Head.ActualHeight + 50 + 15, NavPanel.ActualWidth + 15);
            //EPTInFoView.ItemsSource = ExcelHelper.ExcelToDataTable().DefaultView;
        }

        #endregion

        public bool SaveExcelChange(bool IsPost,string Type,ref string FindPath)
        {
            for (int i = 0; i < UIHelper.ExcelViews.Count; i++)
            {
                if (UIHelper.ExcelViews[i].OneSign == Type)
                {
                    FindPath = UIHelper.ExcelViews[i].CurrentExcelPath;

                    UIHelper.ExcelViews[i].SaveExcel(IsPost);

                    UIHelper.ExcelViews[i].Dispatcher.Invoke(new Action(() => {
                        UIHelper.ExcelViews[i].QuickClose();
                    }));

                    return true;
                }
            }

            return false;
        }

        public string GetV(ComboBox OneComboBox)
        {
            string GetValue = ConvertHelper.ObjToStr(OneComboBox.SelectedValue);
            if (GetValue == "--")
            {
                return string.Empty;
            }
            return GetValue.Replace("年","-").Replace("月","-");
        }

        #region DataInFoTemplate

        public int DataInFoTemplateUIType = 0;

        private void GoBackDataInFoTemplateView(object sender, MouseButtonEventArgs e)
        {
            if (DeFine.CurrentExcelView != null)
            {
                DeFine.CurrentExcelView.QuickClose();
            }

            DeFine.WorkingWin.ExcelTemplateViewEdit.Visibility = Visibility.Hidden;
            DeFine.WorkingWin.ExcelTemplateView.Visibility = Visibility.Visible;
        }

        private void SaveDataInFoTemplate(object sender, MouseButtonEventArgs e)
        {
            if (DeFine.CurrentExcelView != null)
            {
                DeFine.CurrentExcelView.SaveExcel(false);
            }

            if (DeFine.CurrentExcelView != null)
            {
                DeFine.CurrentExcelView.QuickClose();
            }

            DeFine.WorkingWin.ExcelTemplateViewEdit.Visibility = Visibility.Hidden;
            DeFine.WorkingWin.ExcelTemplateView.Visibility = Visibility.Visible;

        }

        private void SearchDataInFoTemplates(object sender, MouseButtonEventArgs e)
        {
            FindDataInFoTemplates();
        }

        private void UPLoadDataInFoTemplate(object sender, MouseButtonEventArgs e)
        {
            new UPLoadWin().ShowUPLoader(DataInFoTemplateUIType);
        }

        private void DataInFoTemplateCap_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (DataInFoTemplateMsgs != null)
            {
                try
                {

                    Grid GetGrid = (sender as Grid);

                    for (int ir = 0; ir < DataInFoTemplateMsgs.GetMainGrid().Children.Count; ir++)
                    {
                        Grid GetChild = DataInFoTemplateMsgs.GetMainGrid().Children[ir] as Grid;

                        if (GetChild.ColumnDefinitions.Count == GetGrid.ColumnDefinitions.Count)
                        {
                            for (int i = 0; i < GetGrid.ColumnDefinitions.Count; i++)
                            {
                                var GetWidth = GetGrid.ColumnDefinitions[i].Width;
                                GetChild.ColumnDefinitions[i].Width = GetWidth;
                            }
                        }
                    }

                }
                catch { }
            }
        }

        public YDListView DataInFoTemplateMsgs = null;

        public bool IsInitDataInFoTemplate = false;

        public void InitDataInFoTemplate()
        {
            if (!IsInitDataInFoTemplate)
            {
                IsInitDataInFoTemplate = true;

                if (DataInFoTemplateMsgs == null)
                {
                    DataInFoTemplateMsgs = new YDListView(DataInFoTemplateView);
                }

                DataInFoTemplateMsgs.ExColStyles.Add(new ExColStyle(1, GridUnitType.Star));

            }

            FindDataInFoTemplates();
        }

        public void FindDataInFoTemplates()
        {
            DataInFoTemplateMsgs.Clear();

            RamPageInFo<ExcelTemplateItem>  GetDataInFoTemplateMsgs = RamPageHelper.GetPageFromRam<ExcelTemplateItem>(ExcelHelper.GetTemplates(DataInFoTemplateUIType, SearchDataInFoTemplate.Text),CurrentPageNo);

            CurrentPageNo = GetDataInFoTemplateMsgs.CurrentPage;
            CurrentMaxPage = GetDataInFoTemplateMsgs.MaxPage;

            if (CurrentMaxPage != 0)
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    DataInFoTemplateCap.Content = string.Format("{0}/{1}", CurrentPageNo, CurrentMaxPage);
                }));
            }
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    DataInFoTemplateCap.Content = "Null";
                }));
            }

            foreach (var Get in GetDataInFoTemplateMsgs.Data)
            {
                DataInFoTemplateMsgs.AddRow(UIHelper.CreatExcelTemplateLine(Get));
                DataInFoTemplateMsgs.MoveToEnd();
            }

            if (CurrentMaxPage + CurrentPageNo != 1)
            {
                if (CurrentMaxPage < CurrentPageNo)
                {
                    Previous(null, null);
                }
            }
        }

        #endregion

        #region DataInFoPage

        public int UIType = 0;

        private void SaveDataInFo(object sender, MouseButtonEventArgs e)
        {
            string GetPath = "";
            if (SaveExcelChange(false,"DataInFo",ref GetPath))
            {
                DeFine.WorkingWin.DataInFoList.Visibility = Visibility.Visible;
                DeFine.WorkingWin.DataInFoContent.Visibility = Visibility.Hidden;
            }
        }

        private void PostDataInFo(object sender, MouseButtonEventArgs e)
        {
            string GetPath = "";
            if (SaveExcelChange(true,"DataInFo",ref GetPath))
            {
                DeFine.WorkingWin.DataInFoList.Visibility = Visibility.Visible;
                DeFine.WorkingWin.DataInFoContent.Visibility = Visibility.Hidden;
            }
        }

        private void CalcExcel(object sender, MouseButtonEventArgs e)
        {
            if (DeFine.CurrentExcelView != null)
            {
                DeFine.CurrentExcelView.Dispatcher.Invoke(new Action(() => {
                    ExcelProcessEngine.ProcessExcel(DeFine.CurrentExcelView.CodeSigns, DeFine.CurrentExcelView.CurrentExcel.Worksheets);
                }));
            }
        }

        private void DataInFoCap_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (DataInFoMsgs != null)
            {
                try
                {

                    Grid GetGrid = (sender as Grid);

                    for (int ir = 0; ir < DataInFoMsgs.GetMainGrid().Children.Count; ir++)
                    {
                        Grid GetChild = DataInFoMsgs.GetMainGrid().Children[ir] as Grid;

                        if (GetChild.ColumnDefinitions.Count == GetGrid.ColumnDefinitions.Count)
                        {
                            for (int i = 0; i < GetGrid.ColumnDefinitions.Count; i++)
                            {
                                var GetWidth = GetGrid.ColumnDefinitions[i].Width;
                                GetChild.ColumnDefinitions[i].Width = GetWidth;
                            }
                        }
                    }

                }
                catch { }
            }
        }

        private void GoBackDataInFoView(object sender, MouseButtonEventArgs e)
        {
            for (int i = 0; i < UIHelper.ExcelViews.Count; i++)
            {
                if (UIHelper.ExcelViews[i].OneSign == "DataInFo")
                {
                    UIHelper.ExcelViews[i].QuickClose();
                    break;
                }
            }
            DeFine.WorkingWin.DataInFoList.Visibility = Visibility.Visible;
            DeFine.WorkingWin.DataInFoContent.Visibility = Visibility.Hidden;
        }

        public YDListView DataInFoMsgs = null;

        private void SearchDataInFo(object sender, MouseButtonEventArgs e)
        {
            FindDataInFo();
        }


        private void AnyDataInFoTabClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is Label)
            {
                Label LockerLab = sender as Label;
                switch (ConvertHelper.ObjToStr(LockerLab.Content))
                {
                    case "本期填报":
                        {
                            UIHelper.SetMoveEffect(DataInFoTab, PanelBlockA, LockerLab, 1);
                            DataInFoType = 0;
                            FindDataInFo();
                        }
                        break;
                    case "历史填报":
                        {
                            UIHelper.SetMoveEffect(DataInFoTab, PanelBlockA, LockerLab, 2);
                            DataInFoType = 1;
                            FindDataInFo();
                        }
                        break;
                }

            }
        }


      
        public int DataInFoType = 0;

        public void FindDataInFo()
        {
            DataInFoMsgs.Clear();

            //FristCheck
            var GetPageData = ADOHelper.GetExcelItemsFromDB(CurrentPageNo, UIType, GetV(DataInFoReportRange), "", GetV(DataInFoCreaters));

            foreach (var GetPageItem in GetPageData.CurrentPage)
            {
                ExcelTemplate.CheckExcelState(GetPageItem);
            }

            var GetDataInFos = ADOHelper.GetExcelItemsFromDB(CurrentPageNo, UIType, GetV(DataInFoReportRange), DataInFoAddTime.Text, GetV(DataInFoCreaters));

            CurrentPageNo = GetDataInFos.PageNo;
            CurrentMaxPage = GetDataInFos.MaxPage;


            if (CurrentMaxPage != 0)
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    DataInFoCap.Content = string.Format("{0}/{1}", CurrentPageNo, CurrentMaxPage);
                }));
            }
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    DataInFoCap.Content = "Null";
                }));
            }

            foreach (var Get in GetDataInFos.CurrentPage)
            {
                bool OneState = ExcelTemplate.CheckExcelState(Get);
                if (DataInFoType == 0)
                {
                    DataInFoMsgs.AddRow(UIHelper.CreatExcelLine(Get, OneState));
                    DataInFoMsgs.MoveToEnd();
                }
                else
                {
                    if (OneState)
                    {
                        DataInFoMsgs.AddRow(UIHelper.CreatExcelLine(Get, OneState));
                        DataInFoMsgs.MoveToEnd();
                    }
                }
            }

            if (CurrentMaxPage + CurrentPageNo != 1)
            {
                if (CurrentMaxPage < CurrentPageNo)
                {
                    Previous(null, null);
                }
            }
        }

        public bool IsInitDataInFo = false;

        public void InitDataInFo()
        {
            DataInFoCreaters.Items.Clear();

            foreach (var GetItem in ADOHelper.GetCreatersRangeInDB(UIType))
            {
                DataInFoCreaters.Items.Add(GetItem);
            }

            DataInFoCreaters.SelectedValue = DeFine.CurrentUser;


            DataInFoReportRange.Items.Clear();
            foreach (var GetItem in ADOHelper.GetReportRangeInDB(UIType))
            {
                DataInFoReportRange.Items.Add(GetItem);
            }

            DataInFoReportRange.SelectedValue = DateTime.Now.ToString("yyyy年MM月");

            if (!IsInitDataInFo)
            {
                IsInitDataInFo = true;

                if (DataInFoMsgs == null)
                {
                    DataInFoMsgs = new YDListView(DataInFoView);
                }

                DataInFoMsgs.ExColStyles.Add(new ExColStyle(1, GridUnitType.Star));
            }

            FindDataInFo();
        }

        private void QueryDataInFo(object sender, MouseButtonEventArgs e)
        {

            UIHelper.PlayEffectInButton(sender);
        }
        #endregion

        private void NavClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is Grid)
            {
                StackPanel GetChidPanel = (sender as Grid).Children[0] as StackPanel;
                Border GetBorder = (sender as Grid).Children[1] as Border;

                if (GetChidPanel.Children.Count > 1)
                {
                    Label GetLab = GetChidPanel.Children[1] as Label;

                    switch (ConvertHelper.ObjToStr(GetLab.Content))
                    {
                        case "首页":
                            {
                                if (DeFine.CurrentExcelView != null)
                                {
                                    DeFine.CurrentExcelView.QuickClose();
                                }
                                SetClickEffect(GetBorder);
                                ShowUI("HomePage");
                                CurrentNavName = "首页";
                            }
                            break;
                        case "企业信息":
                            {
                                if (DeFine.CurrentExcelView != null)
                                {
                                    DeFine.CurrentExcelView.QuickClose();
                                }
                                SetClickEffect(GetBorder);
                                ShowUI("EtpInFo");
                                InitEptInFo();
                                CurrentNavName = "企业信息";
                            }
                            break;
                        case "明细数据":
                            {
                                if (DeFine.CurrentExcelView != null)
                                {
                                    DeFine.CurrentExcelView.QuickClose();
                                }
                                GoBackDataInFoView(null,null);
                                SetClickEffect(GetBorder);
                                ShowUI("DataInFo");
                                UIType = 0;
                                InitDataInFo();
                                CurrentNavName = "明细数据";
                                DataInFoTittle.Content = "明细数据";
                            }
                            break;
                        case "台账数据":
                            {
                                if (DeFine.CurrentExcelView != null)
                                {
                                    DeFine.CurrentExcelView.QuickClose();
                                }
                                GoBackDataInFoView(null, null);
                                SetClickEffect(GetBorder);
                                ShowUI("DataInFo");
                                UIType = 1;
                                InitDataInFo();
                                CurrentNavName = "台账数据";
                                DataInFoTittle.Content = "台账数据";
                            }
                            break;
                        case "统计数据":
                            {
                                if (DeFine.CurrentExcelView != null)
                                {
                                    DeFine.CurrentExcelView.QuickClose();
                                }
                                SetClickEffect(GetBorder);
                                ShowUI("DataInFo");
                                UIType = 2;
                                InitDataInFo();
                                CurrentNavName = "统计数据";
                                DataInFoTittle.Content = "统计数据";
                            }
                            break;
                        case "企业管理":
                            {
                                if (DeFine.CurrentExcelView != null)
                                {
                                    DeFine.CurrentExcelView.QuickClose();
                                }
                                DataInFoTemplateUIType = 3;
                                GoBackDataInFoTemplateView(null, null);
                                SetClickEffect(GetBorder);
                                ShowUI("InFoManage");
                                CurrentNavName = "企业管理";
                                CurrentManagerCap.Content = "企业管理";
                                InitDataInFoTemplate();
                            }
                            break;
                        case "明细管理":
                            {
                                if (DeFine.CurrentExcelView != null)
                                {
                                    DeFine.CurrentExcelView.QuickClose();
                                }
                                DataInFoTemplateUIType = 0;
                                GoBackDataInFoTemplateView(null, null);
                                SetClickEffect(GetBorder);
                                ShowUI("InFoManage");
                                CurrentNavName = "明细管理";
                                CurrentManagerCap.Content = "明细管理";
                                InitDataInFoTemplate();
                            }
                            break;
                        case "台账管理":
                            {
                                if (DeFine.CurrentExcelView != null)
                                {
                                    DeFine.CurrentExcelView.QuickClose();
                                }
                                DataInFoTemplateUIType = 1;
                                GoBackDataInFoTemplateView(null, null);
                                SetClickEffect(GetBorder);
                                ShowUI("InFoManage");
                                CurrentNavName = "台账管理";
                                CurrentManagerCap.Content = "台账管理";
                                InitDataInFoTemplate();
                            }
                            break;
                        case "统计管理":
                            {
                                if (DeFine.CurrentExcelView != null)
                                {
                                    DeFine.CurrentExcelView.QuickClose();
                                }
                                DataInFoTemplateUIType = 2;
                                GoBackDataInFoTemplateView(null, null);
                                SetClickEffect(GetBorder);
                                ShowUI("InFoManage");
                                CurrentNavName = "统计管理";
                                CurrentManagerCap.Content = "统计管理";
                                InitDataInFoTemplate();
                            }
                            break;
                        case "用户管理":
                            {
                                if (DeFine.CurrentExcelView != null)
                                {
                                    DeFine.CurrentExcelView.QuickClose();
                                }
                                SetClickEffect(GetBorder);
                                ShowUI("UserManage");
                                CurrentNavName = "用户管理";
                            }
                            break;
                    }
                }

            }
        }

        public string CurrentNavName = "";

        public void AutoReload()
        {
            switch (CurrentNavName)
            {
                case "明细数据":
                    {
                        InitDataInFo();
                    }
                break;
                case "明细管理":
                    {
                        InitDataInFoTemplate();
                    }
                    break;
            }
        }

        public void ShowUI(string UIName)
        {
            foreach (var Get in Panels.Children)
            {
                if (Get is Grid)
                {
                    Grid LockerGrid = Get as Grid;

                    if (ConvertHelper.ObjToStr(LockerGrid.Name).Equals(UIName))
                    {
                        LockerGrid.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        LockerGrid.Visibility = Visibility.Hidden;
                    }
                }
            }
        }

        private void ExitThis(object sender, MouseButtonEventArgs e)
        {
            Environment.Exit(-1);
        }

        private void ExitUser(object sender, MouseButtonEventArgs e)
        {

        }

        private void CloseThis(object sender, MouseButtonEventArgs e)
        {

        }

        private void CheckAccount(object sender, MouseButtonEventArgs e)
        {
            WarnMsg.Visibility = Visibility.Hidden;
            LoginView.Visibility = Visibility.Hidden;

            SoftGui.Visibility = Visibility.Visible;
        }

        private void MinThis(object sender, MouseButtonEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void Window_LocationChanged(object sender, EventArgs e)
        {
            UIHelper.SynchronousAllForm();
        }
        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            UIHelper.SynchronousAllForm();
        }

        private void SaveEtpInFo(object sender, MouseButtonEventArgs e)
        {
            var GetForm = UIHelper.GetSignLayer("ETPINFO");
            if (GetForm != null)
            {
                GetForm.SaveExcel(false);
            }
        }

      

        public int CurrentPageNo = 0;
        public int CurrentMaxPage = 0;


        private void GotoIndex(object sender, MouseButtonEventArgs e)
        {
            CurrentPageNo = 0;

            AutoReload();
        }

        public void Previous(object sender, MouseButtonEventArgs e)
        {
            if (CurrentPageNo > 0)
            {
                CurrentPageNo--;

                AutoReload();
            }
        }

        private void Next(object sender, MouseButtonEventArgs e)
        {
            if (CurrentMaxPage > CurrentPageNo)
            {
                CurrentPageNo++;

                AutoReload();
            }
        }

        private void GotoEnd(object sender, MouseButtonEventArgs e)
        {
            CurrentPageNo = CurrentMaxPage;

            AutoReload();
        }

        #region UserInFo
        private void UserInFoCap_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {

        }
        #endregion


    }
}
