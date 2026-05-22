using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace City_Courts
{
    public partial class MainForm : MaterialForm
    {
        private static readonly Color ArenaInk = Color.FromArgb(20, 24, 28);
        private static readonly Color ArenaSlate = Color.FromArgb(73, 83, 92);
        private static readonly Color ArenaSurface = Color.FromArgb(244, 246, 240);
        private static readonly Color ArenaCard = Color.FromArgb(255, 255, 255);
        private static readonly Color TurfGreen = Color.FromArgb(49, 122, 72);
        private static readonly Color TurfGreenDark = Color.FromArgb(27, 78, 51);
        private static readonly Color CourtOrange = Color.FromArgb(242, 118, 33);
        private static readonly Color ChalkWhite = Color.FromArgb(250, 251, 247);
        private static readonly Font SectionFont = new Font("Bahnschrift SemiBold", 11F, FontStyle.Bold);
        private static readonly Font BodyFont = new Font("Microsoft Sans Serif", 11F, FontStyle.Regular);
        private static readonly object[] CourtTypeOptions = { "Basketball", "Football", "Track and Field Court", "Pickleball", "Badminton", "Volleyball", "Tennis", "Pool", "Multi-purpose" };

        private readonly ReservationManager reservationManager = new ReservationManager();
        private readonly CourtManager courtManager = new CourtManager();
        private readonly ReportsManager reportsManager = new ReportsManager();
        private readonly MessageManager messageManager = new MessageManager();
        private readonly EventManager eventManager = new EventManager();
        private readonly CourtPhotoManager courtPhotoManager = new CourtPhotoManager();
        private readonly UserManager userManager = new UserManager();
        private const string SystemOwnerUsername = "Althea";
        private readonly int? currentUserId;
        private readonly string currentUserRole;
        private readonly string currentUsername;
        private DataGridView? lastManageReservationGrid;
        private DateTime currentWeekStart;
        private DateTime dashboardReferenceDate;
        private DataRow? selectedDashboardReservation;
        private Button? selectedDashboardReservationCard;
        private int? selectedManageMyCourtId;
        private int? selectedManageMyCourtPhotoId;
        private int? selectedOwnerEventId;
        private string selectedOwnerEventStatus = string.Empty;
        private Panel? selectedOwnerEventCard;
        private Button? btnCancelOwnerEvent;
        private Button? btnDeleteOwnerEvent;
        private int? selectedRegistrationEventId;
        private Panel? pnlEventRegistrationScroll;
        private Label? lblEventRegistrationTitle;
        private Label? lblEventRegistrationDetails;
        private PictureBox? pbxEventRegistrationPhoto;
        private TextBox? txtEventParticipantName;
        private ComboBox? cbxEventPaymentMode;
        private Label? lblEventRegistrationMessage;
        private Panel? pnlRegistrationHistory;
        private FlowLayoutPanel? flpRegistrationHistory;
        private Label? lblRegistrationHistoryTitle;
        private Panel? pnlManageCourtQrCode;
        private PictureBox? pbxManageCourtQrCode;
        private Button? btnAddOrUpdateQrCode;
        private Button? btnDeleteQrCode;
        private Label? lblManageCourtQrCode;
        private string selectedManageMyCourtQrCodePath = string.Empty;
        private Panel? pnlManageMyCourtReviews;
        private FlowLayoutPanel? flpManageMyCourtReviews;
        private Label? lblManageMyCourtReviewSummary;
        private ComboBox? cbxDashboardReviewCourt;
        private TextBox? txtMessageContactSearch;
        private Button? btnDeleteSelectedMessage;
        private int? selectedMessageContactId;
        private int? selectedReservationCourtOwnerId;
        private Panel? pnlDashboardNotifications;
        private FlowLayoutPanel? flpDashboardNotifications;
        private bool dashboardNotificationsCleared;
        private Panel? pnlDashboardEventsBrowse;
        private Panel? pnlTopRatedCourts;
        private FlowLayoutPanel? flpTopRatedCourts;
        private FlowLayoutPanel? flpTopRatedCourtComments;
        private Button? btnBookTopRatedCourt;
        private Panel? pnlDashboardAnalytics;
        private Panel? pnlPopularCourtsChart;
        private Panel? pnlTrendingSportsChart;
        private Panel? pnlBusyDaysChart;
        private Panel? pnlBusyHoursChart;
        private DataTable? dashboardAnalyticsSource;
        private DateTime dashboardAnalyticsWeekStart;
        private Label? lblDashboardAnalyticsRange;
        private Button? btnDashboardAnalyticsPreviousWeek;
        private Button? btnDashboardAnalyticsNextWeek;
        private Panel? pnlSalesReportContent;
        private DataGridView? dgvSalesReport;
        private Label? lblSalesReportMessage;
        private Button? btnSalesMarkSuccessful;
        private Button? btnSalesMarkPending;
        private Button? btnSalesMarkUnsuccessful;
        private readonly Dictionary<string, DataGridView> salesReportGrids = new Dictionary<string, DataGridView>();
        private readonly Dictionary<string, DataGridView> allSalesReportGrids = new Dictionary<string, DataGridView>();
        private TextBox? txtSalesSearchReservationId;
        private TextBox? txtSalesReservistName;
        private ComboBox? cbxSalesCourt;
        private DateTimePicker? dtpSalesBookingDate;
        private ComboBox? cbxSalesStartTime;
        private ComboBox? cbxSalesEndTime;
        private ComboBox? cbxSalesPaymentMode;
        private ComboBox? cbxSalesPaymentStatus;
        private TextBox? txtSalesAmountDue;
        private ComboBox? cbxSalesEventFilter;
        private DataGridView? dgvSalesEventReport;
        private DataGridView? dgvSalesEventRevenue;
        private Panel? pnlReservationAnalytics;
        private Panel? pnlWeeklyBookingsChart;
        private Panel? pnlTopCourtsChart;
        private Panel? pnlCourtHoursChart;
        private DataTable? reservationAnalyticsSource;
        private int lastSelectedTabIndex;
        private bool suppressTabSelectionChanged;
        private Panel BrowsePanel => panelBrowse;
        private readonly TabPage toBeDeleted = new TabPage();
        private readonly TabPage tabManageReservations = new TabPage();
        private readonly Label lblTotalReservationsValue = new Label();
        private readonly Label lblPendingReservationsValue = new Label();
        private readonly Label lblApprovedReservationsValue = new Label();
        private readonly Label lblRejectedReservationsValue = new Label();
        private readonly Label lblMyReservationsMessage = new Label();
        private readonly Label lblPendingManageMessage = new Label();
        private readonly Label lblApprovedManageMessage = new Label();
        private readonly Label lblRejectedManageMessage = new Label();
        private readonly GroupBox grpPendingReservations = new GroupBox();
        private readonly GroupBox grpApprovedReservations = new GroupBox();
        private readonly GroupBox grpRejectedReservations = new GroupBox();
        private readonly Panel panel1 = new Panel();
        private readonly DataGridView dgvMyReservations = new DataGridView();
        private readonly DataGridView dgvPendingReservations = new DataGridView();
        private readonly DataGridView dgvApprovedReservations = new DataGridView();
        private readonly DataGridView dgvRejectedReservations = new DataGridView();
        private readonly Button btnApproveReservation = new Button();
        private readonly Button btnRejectReservation = new Button();
        private readonly Button btnDeleteManageReservation = new Button();
        private readonly Button btnDeleteMyReservation = new Button();
        private readonly Guna.UI2.WinForms.Guna2ShadowPanel guna2ShadowPanel2 = new Guna.UI2.WinForms.Guna2ShadowPanel();

        public MainForm(int? userId = null, string? role = null, string? username = null)
        {
            InitializeComponent();

            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(Primary.DeepOrange800, Primary.DeepOrange900, Primary.DeepOrange500, Accent.DeepOrange200, TextShade.WHITE);

            currentUserId = userId;
            currentUserRole = role ?? "User";
            currentUsername = username ?? string.Empty;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            courtManager.EnsureCourtOwnerColumn();
            reservationManager.EnsureReservationHistoryColumns();
            eventManager.EnsureEventsTable();
            courtPhotoManager.EnsureCourtPhotosTable();
            userManager.EnsurePhoneNumberColumn();
            guna2dtpReservationDate.MinDate = DateTime.Today;
            dashboardReferenceDate = DateTime.Today;
            currentWeekStart = GetStartOfWeek(dashboardReferenceDate);
            dashboardAnalyticsWeekStart = GetStartOfWeek(DateTime.Today);
            lastSelectedTabIndex = tabMain.SelectedIndex;
            ConfigureTabIcons();
            ConfigureRoleAccess();
            ApplySportsTheme();
            ConfigureDashboard();
            ConfigureCreateReservationDesign();
            PopulateHourOptions();
            LoadCourts();
            ResetCreateReservationForm();
            if (IsClient)
            {
                ConfigureBrowseDashboard();
                LoadBrowseFilters();
                LoadBrowseCourts();
            }
            ConfigureEventRegistrationTab();
            cboguna2Court.SelectedIndexChanged -= cboguna2Court_SelectedIndexChanged;
            cboguna2Court.SelectedIndexChanged += cboguna2Court_SelectedIndexChanged;
            cboguna2StartTime.SelectedIndexChanged -= cboguna2StartTime_SelectedIndexChanged;
            cboguna2StartTime.SelectedIndexChanged += cboguna2StartTime_SelectedIndexChanged;
            LoadSelectedReservationCourtDetails();
            ConfigureMyReservationsGrid();
            ConfigureMyReservationsExperience();
            LoadMyReservations();
            ConfigureManageReservationsGrids();
            DisablePendingReservationApproval();
            LoadManageReservations();
            ConfigureManageCourtsGrid();
            ConfigureManageCourtInputs();
            LoadManageCourts();
            ConfigureManageMyCourtsGrid();
            ConfigureManageMyCourtInputs();
            ConfigureManageMyCourtsDesign();
            ConfigureManageMyCourtPhotoControls();
            LoadManageMyCourtPhoneNumber();
            LoadManageMyCourts();
            messageManager.EnsureMessagesTable();
            ConfigureMessagesView();
            LoadMessages();
            LoadDashboardWeek();
            ConfigureCompactPageHeaders();
            LoadOwnerEvents();
            ConfigureSalesReportTab();
            ConfigureAllSalesReportTab();
            LoadReports();
        }

        private void ConfigureRoleAccess()
        {
            tabMainDashboard.Parent = IsClient ? tabMain : null;
            tabMyReservations.Parent = tabMain;
            tabReports.Parent = IsCourtAdmin ? tabMain : null;
            tabAllSalesReport.Parent = IsSystemOwner ? tabMain : null;
            tabMessages.Parent = tabMain;
            tabLogout.Parent = tabMain;

            tabCreate.Parent = IsClient ? tabMain : null;
            toBeDeleted.Parent = IsClient ? tabMain : null;
            tabManageReservations.Parent = null;
            tabCourtEvents.Parent = IsCourtAdmin ? tabMain : null;
            tabManageMyCourts.Parent = IsCourtAdmin ? tabMain : null;
            tabManageCourts.Parent = IsSystemOwner ? tabMain : null;
            tabEventsRegistration.Parent = IsClient ? tabMain : null;

            tabMyReservations.Text = IsAdminRole ? "Dashboard" : "My Reservations";
        }

        private void ConfigureCompactPageHeaders()
        {

            EnsurePageHeader(pnlMyReservationsScroll, "Calendar", "Weekly reservations and booking history", new Point(14, 14));
            LayoutMyReservationsTab();

            EnsurePageHeader(tabCreate, "Book a Reservation", "Choose a court, review details, and complete payment", new Point(32, 16));
            LayoutCreateReservationTab();

            EnsurePageHeader(tabCourtEvents, "Court Events", "Create events and manage participant registrations", new Point(32, 16));
            LayoutCourtEventsTab();

            EnsurePageHeader(tabManageMyCourts, "Manage Courts", "Maintain your courts, photos, payment QR, and contact details", new Point(48, 16));
            ConfigureManageMyCourtsDesign();

            EnsurePageHeader(tabManageCourts, "Manage Courts", "Review and update all court records", new Point(48, 16));
            LayoutManageCourtsTab();

            EnsurePageHeader(tabMessages, "Message", "Conversations with clients and court owners", new Point(48, 16));
            LayoutMessagesTab();
        }

        

        private void EnsurePageHeader(Control parent, string title, string subtitle, Point location)
        {
            string titleName = $"lblPageHeader{parent.Name}";
            string subtitleName = $"lblPageSubtitle{parent.Name}";

            Label titleLabel = parent.Controls[titleName] as Label ?? new Label
            {
                Name = titleName,
                AutoSize = false,
                BackColor = Color.Transparent
            };

            titleLabel.Font = new Font("Bahnschrift SemiBold", 24F, FontStyle.Bold);
            titleLabel.ForeColor = TurfGreenDark;
            titleLabel.Location = location;
            titleLabel.Size = new Size(Math.Max(420, parent.ClientSize.Width - location.X - 40), 40);
            titleLabel.Text = title;

            if (titleLabel.Parent == null)
            {
                parent.Controls.Add(titleLabel);
            }

            Label subtitleLabel = parent.Controls[subtitleName] as Label ?? new Label
            {
                Name = subtitleName,
                AutoSize = false,
                BackColor = Color.Transparent
            };

            subtitleLabel.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            subtitleLabel.ForeColor = ArenaSlate;
            subtitleLabel.Location = new Point(location.X, location.Y + 42);
            subtitleLabel.Size = new Size(Math.Max(420, parent.ClientSize.Width - location.X - 40), 26);
            subtitleLabel.Text = subtitle;

            if (subtitleLabel.Parent == null)
            {
                parent.Controls.Add(subtitleLabel);
            }

            subtitleLabel.BringToFront();
            titleLabel.BringToFront();
        }

        private void LayoutMyReservationsTab()
        {
            lblDashboardWeekRange.Location = new Point(14, 88);
            panelDashboardDays.Location = new Point(378, 88);
            guna2Panel1.Location = new Point(14, 132);
            panelDashboardCalendar.Location = new Point(306, 132);
            panelDashboardDetails.Location = new Point(1610, 132);

            int historyTop = 760;
            pnlBookingHistory.Location = new Point(14, historyTop);
            if (pnlRegistrationHistory != null)
            {
                pnlRegistrationHistory.Location = new Point(938, historyTop);
            }

            if (IsCourtAdmin && pnlManageMyCourtReviews != null)
            {
                pnlManageMyCourtReviews.Location = new Point(938, historyTop);
                pnlManageMyCourtReviews.Size = new Size(900, 640);
                if (flpManageMyCourtReviews != null)
                {
                    flpManageMyCourtReviews.Location = new Point(18, 76);
                    flpManageMyCourtReviews.Size = new Size(864, 544);
                }

                if (cbxDashboardReviewCourt != null)
                {
                    cbxDashboardReviewCourt.Location = new Point(520, 18);
                    cbxDashboardReviewCourt.Size = new Size(340, 28);
                }

                if (lblManageMyCourtReviewSummary != null)
                {
                    lblManageMyCourtReviewSummary.Location = new Point(18, 48);
                    lblManageMyCourtReviewSummary.Size = new Size(840, 24);
                }
            }

            if (pnlReservationAnalytics != null)
            {
                int analyticsTop = historyTop + 680;
                pnlReservationAnalytics.Location = new Point(14, analyticsTop);
                pnlMyReservationsScroll.AutoScrollMinSize = new Size(0, pnlReservationAnalytics.Bottom + 50);
            }
        }

        private void LayoutCreateReservationTab()
        {
            guna2GradientPanel1.Location = new Point(3, 92);
            guna2GradientPanel1.Size = new Size(tabCreate.ClientSize.Width - 6, Math.Max(700, tabCreate.ClientSize.Height - 98));
        }

        private void LayoutCourtEventsTab()
        {
            panelCreateEvent.Location = new Point(32, 96);
            panelCreateEvent.Size = new Size(672, Math.Max(820, tabCourtEvents.ClientSize.Height - 130));
            panelEvents.Location = new Point(744, 96);
            panelEvents.Size = new Size(Math.Max(980, tabCourtEvents.ClientSize.Width - 776), Math.Max(820, tabCourtEvents.ClientSize.Height - 130));
        }

        private void LayoutManageCourtsTab()
        {
            int top = 104;
            lblManageCourtsMessage.Location = new Point(103, 76);
            lblManageCourtsTotalValue.Location = new Point(103, top);
            lblManageCourtsTotal.Location = new Point(103, top + 40);
            dgvManageCourts.Location = new Point(103, top + 106);
            dgvManageCourts.Size = new Size(1264, Math.Max(500, tabManageCourts.ClientSize.Height - dgvManageCourts.Top - 72));

            lblManageCourtSearch.Location = new Point(1402, top + 106);
            txtManageCourtSearch.Location = new Point(1402, top + 129);
            lblManageCourtId.Location = new Point(1402, top + 292);
            txtManageCourtId.Location = new Point(1402, top + 315);
            lblManageCourtName.Location = new Point(1402, top + 360);
            txtManageCourtName.Location = new Point(1402, top + 383);
            lblManageCourtType.Location = new Point(1402, top + 427);
            cboManageCourtType.Location = new Point(1402, top + 450);
            lblManageCourtStatus.Location = new Point(1402, top + 494);
            cboManageCourtStatus.Location = new Point(1402, top + 517);
            lblManageCourtStatus.Visible = !IsSystemOwner;
            cboManageCourtStatus.Visible = !IsSystemOwner;

            btnManageCourtUpdate.Location = new Point(1622, top + 349);
            btnManageCourtDelete.Location = new Point(1622, top + 406);
            btnManageCourtClear.Location = new Point(1622, top + 463);
            btnManageCourtRefresh.Location = new Point(1622, top + 509);
        }

        private void LayoutMessagesTab()
        {
            Panel activePanel = IsAdminRole ? pnlAdminMessages : pnlClientMessages;
            activePanel.Location = new Point(90, 100);
            activePanel.Size = new Size(1728, Math.Max(720, tabMessages.ClientSize.Height - 132));
        }

        private void ConfigureTabIcons()
        {
            DrawerUseColors = true;
            imageList1.Images.Clear();
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(24, 24);

            string iconDirectory = FindTabIconDirectory();
            AddTabIcon(iconDirectory, "bookings.png");
            AddTabIcon(iconDirectory, "dashboard.png");
            AddTabIcon(iconDirectory, "events.png");
            AddTabIcon(iconDirectory, "log out.png");
            AddTabIcon(iconDirectory, "manage.png");
            AddTabIcon(iconDirectory, "messages.png");
            AddTabIcon(iconDirectory, "reports.png");
            AddTabIcon(iconDirectory, "reservations.png");

            tabMainDashboard.ImageKey = "dashboard.png";
            tabMyReservations.ImageKey = "reservations.png";
            tabCreate.ImageKey = "bookings.png";
            tabEventsRegistration.ImageKey = "events.png";
            tabCourtEvents.ImageKey = "events.png";
            tabManageMyCourts.ImageKey = "manage.png";
            tabManageCourts.ImageKey = "manage.png";
            tabReports.ImageKey = "reports.png";
            tabAllSalesReport.ImageKey = "reports.png";
            tabMessages.ImageKey = "messages.png";
            tabLogout.ImageKey = "log out.png";
        }

        private static string FindTabIconDirectory()
        {
            DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null)
            {
                string iconDirectory = Path.Combine(directory.FullName, "images", "events", "icons");
                if (Directory.Exists(iconDirectory))
                {
                    return iconDirectory;
                }

                directory = directory.Parent;
            }

            return Path.Combine(AppContext.BaseDirectory, "images", "events", "icons");
        }

        private void AddTabIcon(string iconDirectory, string fileName)
        {
            string iconPath = Path.Combine(iconDirectory, fileName);
            if (!File.Exists(iconPath))
            {
                return;
            }

            using Bitmap source = new Bitmap(iconPath);
            using Bitmap transparentIcon = CreateTransparentTabIcon(source);
            imageList1.Images.Add(fileName, new Bitmap(transparentIcon, imageList1.ImageSize));
        }

        private static Bitmap CreateTransparentTabIcon(Bitmap source)
        {
            Bitmap transparentIcon = new Bitmap(source.Width, source.Height);
            Color backgroundColor = source.GetPixel(0, 0);

            for (int y = 0; y < source.Height; y++)
            {
                for (int x = 0; x < source.Width; x++)
                {
                    Color pixel = source.GetPixel(x, y);
                    transparentIcon.SetPixel(x, y, IsTabIconBackground(pixel, backgroundColor)
                        ? Color.Transparent
                        : pixel);
                }
            }

            return transparentIcon;
        }

        private static bool IsTabIconBackground(Color pixel, Color backgroundColor)
        {
            const int tolerance = 12;
            return Math.Abs(pixel.R - backgroundColor.R) <= tolerance &&
                   Math.Abs(pixel.G - backgroundColor.G) <= tolerance &&
                   Math.Abs(pixel.B - backgroundColor.B) <= tolerance;
        }

        private bool IsAdminRole => currentUserRole.Equals("Admin", StringComparison.OrdinalIgnoreCase);
        private bool IsSystemOwner => IsAdminRole && currentUsername.Equals(SystemOwnerUsername, StringComparison.OrdinalIgnoreCase);
        private bool IsCourtAdmin => IsAdminRole && !IsSystemOwner;
        private bool IsClient => !IsAdminRole;
        private int? CurrentCourtOwnerFilter => IsCourtAdmin && currentUserId.HasValue ? currentUserId.Value : null;
        private Guna.UI2.WinForms.Guna2ComboBox EventCourtCombo => guna2ComboBox3;
        private Guna.UI2.WinForms.Guna2ComboBox EventStartTimeCombo => guna2ComboBox2;
        private Guna.UI2.WinForms.Guna2ComboBox EventEndTimeCombo => guna2ComboBox1;
        private Guna.UI2.WinForms.Guna2DateTimePicker EventDatePicker => dtpStartDate;
        private Guna.UI2.WinForms.Guna2DateTimePicker EventEndDatePicker => dtpEndDate;
        private Guna.UI2.WinForms.Guna2TextBox EventNameTextBox => guna2TextBox1;
        private const int CalendarStartHour = 0;
        private const int CalendarEndHour = 23;
        private const int CalendarHourHeight = 60;

        private void ConfigureDashboard()
        {
            int calendarHourCount = CalendarEndHour - CalendarStartHour + 1;
            int calendarHeight = calendarHourCount * CalendarHourHeight;
            panelDashboardDays.Controls.Clear();
            panelDashboardTimes.Controls.Clear();
            panelDashboardWeek.Controls.Clear();
            panelDashboardCalendar.BackColor = ArenaCard;
            panelDashboardDetails.BackColor = ArenaCard;
            panelDashboardTimes.BackColor = Color.FromArgb(237, 241, 233);
            panelDashboardWeek.BackColor = ArenaCard;
            panelDashboardTimes.Height = calendarHeight;
            panelDashboardWeek.Height = calendarHeight;
            lblDashboardDetailsBody.Height = 54;
            flpDashboardDayReservations.Top = 124;
            flpDashboardDayReservations.Height = 418;

            for (int hour = CalendarStartHour; hour <= CalendarEndHour; hour++)
            {
                Label timeLabel = new Label
                {
                    Text = DateTime.Today.AddHours(hour).ToString("h tt", CultureInfo.InvariantCulture),
                    Width = 70,
                    Height = CalendarHourHeight,
                    TextAlign = ContentAlignment.TopRight,
                    Location = new Point(0, (hour - CalendarStartHour) * CalendarHourHeight),
                    Font = new Font("Bahnschrift", 9F, FontStyle.Regular),
                    ForeColor = ArenaSlate
                };

                panelDashboardTimes.Controls.Add(timeLabel);
            }

            for (int dayIndex = 0; dayIndex < 7; dayIndex++)
            {
                Panel dayColumn = new Panel
                {
                    Name = $"dayColumn{dayIndex}",
                    BackColor = ArenaCard,
                    BorderStyle = BorderStyle.FixedSingle,
                    Width = 175,
                    Height = calendarHeight,
                    Margin = new Padding(0)
                };

                for (int hour = 1; hour < calendarHourCount; hour++)
                {
                    Panel hourLine = new Panel
                    {
                        BackColor = Color.FromArgb(228, 233, 225),
                        Width = dayColumn.Width - 2,
                        Height = 1,
                        Location = new Point(0, hour * CalendarHourHeight)
                    };

                    dayColumn.Controls.Add(hourLine);
                }

                panelDashboardWeek.Controls.Add(dayColumn);
            }

            ConfigureDashboardTools();
        }

        private void ConfigureDashboardTools()
        {
            EnsureDashboardFilterCheckBoxes();
            guna2Panel1.BackColor = ArenaCard;
            monthCalendar1.BackColor = ChalkWhite;
            monthCalendar1.ForeColor = ArenaInk;
            monthCalendar1.TitleBackColor = TurfGreenDark;
            monthCalendar1.TitleForeColor = Color.White;
            monthCalendar1.TrailingForeColor = ArenaSlate;
            monthCalendar1.MaxSelectionCount = 1;

            monthCalendar1.DateSelected -= monthCalendar1_DateSelected;
            monthCalendar1.DateSelected += monthCalendar1_DateSelected;

            checkBox5.Checked = true;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox1.Checked = false;
            checkBox1.Visible = !IsSystemOwner;
            checkBox1.Enabled = !IsSystemOwner;

            foreach (CheckBox checkBox in GetDashboardFilterCheckBoxes())
            {
                checkBox.CheckedChanged -= DashboardFilter_CheckedChanged;
                checkBox.CheckedChanged += DashboardFilter_CheckedChanged;
                checkBox.AutoSize = true;
                checkBox.BackColor = ArenaCard;
                checkBox.ForeColor = ArenaInk;
                checkBox.FlatStyle = FlatStyle.Flat;
                checkBox.FlatAppearance.BorderSize = 0;
            }

            btnCancelReservation.Text = "Delete Selected";
            btnCancelReservation.Click -= guna2Button1_Click;
            btnCancelReservation.Click += guna2Button1_Click;
            SetProperty(btnCancelReservation, "FillColor", CourtOrange);
            SetProperty(btnCancelReservation, "BorderRadius", 18);
            btnCancelReservation.Font = SectionFont;
            btnCancelReservation.ForeColor = Color.White;
            btnCancelReservation.Visible = !IsSystemOwner;
            btnCancelReservation.BringToFront();

            UpdateDashboardDeleteButtonState();
            SyncDashboardCalendarSelection();
        }

        private void ConfigureCreateReservationDesign()
        {
            tabCreate.BackColor = ArenaSurface;
            SetProperty(guna2GradientPanel1, "FillColor", ArenaSurface);
            SetProperty(guna2GradientPanel1, "FillColor2", ArenaSurface);
            SetProperty(guna2ShadowPanel1, "FillColor", ArenaCard);
            SetProperty(guna2ShadowPanel1, "Radius", 18);
            SetProperty(panelCourtDetails, "FillColor", ArenaCard);
            SetProperty(panelCourtDetails, "Radius", 18);

            label5.Location = new Point(118, 34);
            label5.Font = SectionFont;
            label5.ForeColor = TurfGreenDark;
            label1.Location = new Point(1188, 34);
            label1.Font = SectionFont;
            label1.ForeColor = TurfGreenDark;

            panelCourtDetails.Location = new Point(118, 76);
            panelCourtDetails.Size = new Size(1010, 610);
            guna2ShadowPanel1.Location = new Point(1188, 76);
            guna2ShadowPanel1.Size = new Size(650, 610);

            lblCourtName.Location = new Point(56, 34);
            lblCourtName.Size = new Size(430, 48);
            lblCourtType.AutoSize = false;
            lblCourtType.Location = new Point(56, 82);
            lblCourtType.Size = new Size(430, 30);
            lblCourtType.TextAlign = ContentAlignment.MiddleLeft;

            lblCourtAddress.AutoSize = false;
            lblCourtAccessibility.AutoSize = false;
            lblCourtRate.AutoSize = false;
            lblCourtHours.AutoSize = false;
            lblPhone.AutoSize = false;
            lblCourtAddress.Location = new Point(56, 130);
            lblCourtAccessibility.Location = new Point(56, 160);
            lblCourtRate.Location = new Point(56, 190);
            lblCourtHours.Location = new Point(56, 220);
            lblPhone.Location = new Point(56, 268);
            foreach (Label detailLabel in new[] { lblCourtAddress, lblCourtAccessibility, lblCourtRate, lblCourtHours, lblPhone })
            {
                detailLabel.Size = new Size(380, 28);
            }

            panelCourtInclusions.Location = new Point(56, 338);
            panelCourtInclusions.Size = new Size(360, 222);
            panelImages.Location = new Point(470, 112);
            panelImages.Size = new Size(480, 448);

            int inputX = 92;
            int inputWidth = 466;
            PositionReservationInput(lblReservistName, txtReservistName, inputX, 42, inputWidth);
            PositionReservationInput(new Label { Parent = guna2ShadowPanel1, Text = "Court", Font = SectionFont, ForeColor = ArenaInk, BackColor = Color.Transparent }, cboguna2Court, inputX, 122, inputWidth);
            PositionReservationInput(lblReservationDate, guna2dtpReservationDate, inputX, 202, inputWidth);
            PositionReservationInput(lblStartTime, cboguna2StartTime, inputX, 282, inputWidth);
            PositionReservationInput(lblEndTime, cboguna2EndTime, inputX, 362, inputWidth);
            PositionReservationInput(label25, cbxPaymentMode, inputX, 442, inputWidth);

            lblCreateMessage.AutoSize = false;
            lblCreateMessage.Font = new Font("Segoe UI", 9.5F);
            lblCreateMessage.Location = new Point(inputX, 506);
            lblCreateMessage.Size = new Size(inputWidth, 24);
            lblCreateMessage.TextAlign = ContentAlignment.MiddleCenter;

            btnCreateReservation.Location = new Point(inputX, 538);
            btnCreateReservation.Size = new Size(inputWidth, 46);
            SetProperty(btnCreateReservation, "BorderRadius", 18);
            SetProperty(btnCreateReservation, "FillColor", TurfGreen);
            SetProperty(btnCreateReservation, "FillColor2", CourtOrange);
            btnCreateReservation.Font = SectionFont;
            btnCreateReservation.Text = "Book Reservation";

            foreach (Control label in new Control[] { lblReservistName, lblReservationDate, lblStartTime, lblEndTime, label25 })
            {
                label.Font = SectionFont;
                label.ForeColor = ArenaInk;
                label.BackColor = Color.Transparent;
            }

            foreach (Control input in new Control[] { txtReservistName, cboguna2Court, guna2dtpReservationDate, cboguna2StartTime, cboguna2EndTime, cbxPaymentMode })
            {
                StyleGunaInput(input);
            }

            lblCourtName.Font = new Font("Bahnschrift SemiBold", 20F, FontStyle.Bold);
            lblCourtName.ForeColor = TurfGreenDark;
            lblCourtType.Font = new Font("Bahnschrift SemiBold", 15F, FontStyle.Bold);
            lblCourtType.ForeColor = CourtOrange;
            foreach (Label detailLabel in new[] { lblCourtAddress, lblCourtAccessibility, lblCourtRate, lblCourtHours, lblPhone })
            {
                detailLabel.Font = BodyFont;
                detailLabel.ForeColor = ArenaInk;
            }
        }

        private static void PositionReservationInput(Control label, Control input, int x, int y, int width)
        {
            label.AutoSize = false;
            label.Location = new Point(x, y);
            label.Size = new Size(width, 22);
            input.Parent = label.Parent ?? input.Parent;
            input.Location = new Point(x, y + 26);
            input.Size = new Size(width, input.Height);
            input.BringToFront();
        }

        private void EnsureDashboardFilterCheckBoxes()
        {
            checkBox5 ??= new CheckBox { Text = "All", Visible = false };
            checkBox2 ??= new CheckBox { Text = "Approved", Visible = false };
            checkBox3 ??= new CheckBox { Text = "Pending", Visible = false };
            checkBox4 ??= new CheckBox { Text = "Rejected", Visible = false };
            checkBox1 ??= new CheckBox { Text = "Mine", Visible = false };
        }

        private IEnumerable<CheckBox> GetDashboardFilterCheckBoxes()
        {
            yield return checkBox5;
            yield return checkBox2;
            yield return checkBox3;
            yield return checkBox4;
            if (checkBox1.Visible)
            {
                yield return checkBox1;
            }
        }

        private void DashboardFilter_CheckedChanged(object? sender, EventArgs e)
        {
            LoadDashboardWeek();
        }

        private void monthCalendar1_DateSelected(object? sender, DateRangeEventArgs e)
        {
            dashboardReferenceDate = e.Start.Date;
            currentWeekStart = GetStartOfWeek(dashboardReferenceDate);
            LoadDashboardWeek();
        }

        private void SyncDashboardCalendarSelection()
        {
            if (monthCalendar1.SelectionStart.Date != dashboardReferenceDate.Date ||
                monthCalendar1.SelectionEnd.Date != dashboardReferenceDate.Date)
            {
                monthCalendar1.SetDate(dashboardReferenceDate.Date);
            }
        }

        private void LoadDashboardWeek()
        {
            DateTime weekEnd = currentWeekStart.AddDays(6);
            lblDashboardWeekRange.Text = $"{currentWeekStart:MMM d, yyyy} - {weekEnd:MMM d, yyyy}";
            ClearDashboardReservationSelection();
            SyncDashboardCalendarSelection();

            panelDashboardDays.Controls.Clear();

            for (int dayIndex = 0; dayIndex < 7; dayIndex++)
            {
                DateTime day = currentWeekStart.AddDays(dayIndex);
                bool isToday = day.Date == DateTime.Today;
                Label dayHeader = new Label
                {
                    Width = 175,
                    Height = 44,
                    Margin = new Padding(0),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Text = $"{day:ddd}\n{day:MMM d}",
                    Font = new Font("Bahnschrift SemiBold", 10.5F, FontStyle.Bold),
                    ForeColor = ArenaInk,
                    BackColor = isToday ? Color.FromArgb(242, 242, 238) : Color.FromArgb(233, 239, 229)
                };

                panelDashboardDays.Controls.Add(dayHeader);
            }

            for (int dayIndex = 0; dayIndex < panelDashboardWeek.Controls.Count; dayIndex++)
            {
                Panel dayPanel = (Panel)panelDashboardWeek.Controls[dayIndex];
                DateTime day = currentWeekStart.AddDays(dayIndex);
                dayPanel.BackColor = day.Date == DateTime.Today ? Color.FromArgb(246, 246, 242) : ArenaCard;

                for (int index = dayPanel.Controls.Count - 1; index >= 0; index--)
                {
                    if (dayPanel.Controls[index] is Button)
                    {
                        dayPanel.Controls.RemoveAt(index);
                    }
                }
            }

            List<DataRow> reservations = GetFilteredDashboardReservations();

            foreach (DataRow row in reservations.OrderByDescending(IsDashboardEvent))
            {
                AddDashboardReservationCard(row);
            }

            LoadDashboardWeekReservations(reservations);
        }

        private void AddDashboardReservationCard(DataRow row)
        {
            DateTime reservationDate = Convert.ToDateTime(row["ReservationDate"]).Date;
            int dayIndex = (int)(reservationDate - currentWeekStart).TotalDays;
            if (dayIndex < 0 || dayIndex > 6)
            {
                return;
            }

            if (panelDashboardWeek.Controls[dayIndex] is not Panel dayPanel)
            {
                return;
            }

            DateTime startTime = Convert.ToDateTime(row["StartTime"]);
            DateTime endTime = Convert.ToDateTime(row["EndTime"]);
            string status = row["Status"]?.ToString() ?? string.Empty;
            string displayName = row["DisplayName"]?.ToString() ?? string.Empty;
            TimeSpan startOffset = startTime.TimeOfDay - TimeSpan.FromHours(CalendarStartHour);
            TimeSpan duration = endTime.TimeOfDay - startTime.TimeOfDay;

            int top = Math.Max(0, (int)startOffset.TotalMinutes);
            int height = Math.Max(36, (int)duration.TotalMinutes);
            bool isOverdue = reservationDate.Add(endTime.TimeOfDay) < DateTime.Now;

            Color cardColor = GetDashboardCalendarCardColor(status, isOverdue);

            Button reservationCard = new Button
            {
                Width = dayPanel.Width - 12,
                Height = Math.Min(height, dayPanel.Height - top - 2),
                Location = new Point(4, top),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.TopLeft,
                BackColor = cardColor,
                ForeColor = Color.Black,
                Font = new Font("Bahnschrift SemiBold", 9F, FontStyle.Bold),
                Text = $"{row["CourtName"]}\r\n{displayName}\r\n{startTime:h tt} - {endTime:h tt}",
                Tag = row
            };

            reservationCard.FlatAppearance.BorderSize = 0;
            reservationCard.Click += DashboardReservationCard_Click;
            dayPanel.Controls.Add(reservationCard);
            reservationCard.BringToFront();
        }

        private void DashboardReservationCard_Click(object? sender, EventArgs e)
        {
            if (sender is not Button reservationCard || reservationCard.Tag is not DataRow row)
            {
                return;
            }

            if (selectedDashboardReservationCard == reservationCard &&
                selectedDashboardReservation != null &&
                Convert.ToString(selectedDashboardReservation["ItemType"]) == Convert.ToString(row["ItemType"]) &&
                Convert.ToInt32(selectedDashboardReservation["ItemID"]) == Convert.ToInt32(row["ItemID"]))
            {
                ClearDashboardReservationSelection();
                LoadDashboardWeekReservations(GetFilteredDashboardReservations());
                return;
            }

            SetDashboardReservationSelection(reservationCard, row);
        }

        private static DateTime GetStartOfWeek(DateTime date)
        {
            int diff = (7 + (date.DayOfWeek - DayOfWeek.Sunday)) % 7;
            return date.Date.AddDays(-diff);
        }

        private void btnguna2DashboardPreviousWeek_Click(object sender, EventArgs e)
        {
            dashboardReferenceDate = dashboardReferenceDate.AddDays(-7);
            currentWeekStart = GetStartOfWeek(dashboardReferenceDate);
            LoadDashboardWeek();
        }

        private void btnguna2DashboardNextWeek_Click(object sender, EventArgs e)
        {
            dashboardReferenceDate = dashboardReferenceDate.AddDays(7);
            currentWeekStart = GetStartOfWeek(dashboardReferenceDate);
            LoadDashboardWeek();
        }
        private void btnguna2DashboardToday_Click(object sender, EventArgs e)
        {
            dashboardReferenceDate = DateTime.Today;
            currentWeekStart = GetStartOfWeek(dashboardReferenceDate);
            LoadDashboardWeek();
        }

        private List<DataRow> GetFilteredDashboardReservations()
        {
            DateTime weekEnd = currentWeekStart.AddDays(6);
            if (IsClient)
            {
                DataTable clientSchedule = BuildDashboardScheduleTable(
                    reservationManager.GetSuccessfulReservationsForUserRange(currentUserId, currentUsername, currentWeekStart, weekEnd),
                    eventManager.GetRegisteredEventsForUserRange(currentUserId, currentUsername, currentWeekStart, weekEnd));

                return clientSchedule.AsEnumerable()
                    .Where(row => IsDashboardEvent(row) || IsDashboardReservationOwnedByCurrentUser(row))
                    .ToList();
            }

            DataTable schedule = BuildDashboardScheduleTable(
                reservationManager.GetReservationsForRange(currentWeekStart, weekEnd, CurrentCourtOwnerFilter),
                eventManager.GetEventsForRange(currentWeekStart, weekEnd, IsCourtAdmin && currentUserId.HasValue ? currentUserId.Value : null));

            return schedule.AsEnumerable()
                .Where(ShouldDisplayDashboardReservation)
                .Where(row => !(IsCourtAdmin || IsSystemOwner) ||
                              IsDashboardEvent(row) ||
                              (row["Status"]?.ToString() ?? string.Empty).Equals("Approved", StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        private DataTable BuildDashboardScheduleTable(DataTable reservations, DataTable events)
        {
            DataTable schedule = new DataTable();
            schedule.Columns.Add("ItemType", typeof(string));
            schedule.Columns.Add("ItemID", typeof(int));
            schedule.Columns.Add("CourtID", typeof(int));
            schedule.Columns.Add("CourtName", typeof(string));
            schedule.Columns.Add("DisplayName", typeof(string));
            schedule.Columns.Add("ReservationDate", typeof(DateTime));
            schedule.Columns.Add("StartTime", typeof(DateTime));
            schedule.Columns.Add("EndTime", typeof(DateTime));
            schedule.Columns.Add("Status", typeof(string));
            schedule.Columns.Add("UserID", typeof(int));
            schedule.Columns.Add("OwnerUserID", typeof(int));
            schedule.Columns.Add("Description", typeof(string));
            schedule.Columns.Add("PaymentMode", typeof(string));
            schedule.Columns.Add("AmountPaid", typeof(decimal));

            foreach (DataRow row in reservations.Rows)
            {
                schedule.Rows.Add(
                    "Reservation",
                    Convert.ToInt32(row["ReservationID"]),
                    Convert.ToInt32(row["CourtID"]),
                    row["CourtName"]?.ToString() ?? string.Empty,
                    row["ReservistName"]?.ToString() ?? string.Empty,
                    Convert.ToDateTime(row["ReservationDate"]).Date,
                    Convert.ToDateTime(row["StartTime"]),
                    Convert.ToDateTime(row["EndTime"]),
                    row["Status"]?.ToString() ?? string.Empty,
                    row["UserID"] == DBNull.Value ? DBNull.Value : row["UserID"],
                    row.Table.Columns.Contains("OwnerUserID") && row["OwnerUserID"] != DBNull.Value ? row["OwnerUserID"] : DBNull.Value,
                    string.Empty,
                    row.Table.Columns.Contains("PaymentMode") ? row["PaymentMode"]?.ToString() ?? string.Empty : string.Empty,
                    row.Table.Columns.Contains("AmountDue") && row["AmountDue"] != DBNull.Value ? Convert.ToDecimal(row["AmountDue"], CultureInfo.CurrentCulture) : 0m);
            }

            foreach (DataRow row in events.Rows)
            {
                DateTime eventStartDate = Convert.ToDateTime(row["EventDate"]).Date;
                DateTime eventEndDate = row.Table.Columns.Contains("EndDate") && row["EndDate"] != DBNull.Value
                    ? Convert.ToDateTime(row["EndDate"]).Date
                    : eventStartDate;
                DateTime visibleStartDate = eventStartDate < currentWeekStart ? currentWeekStart : eventStartDate;
                DateTime weekEnd = currentWeekStart.AddDays(6);
                DateTime visibleEndDate = eventEndDate > weekEnd ? weekEnd : eventEndDate;

                for (DateTime eventDate = visibleStartDate; eventDate <= visibleEndDate; eventDate = eventDate.AddDays(1))
                {
                    schedule.Rows.Add(
                        "Event",
                        row.Table.Columns.Contains("ParticipantID") && row["ParticipantID"] != DBNull.Value
                            ? Convert.ToInt32(row["ParticipantID"])
                            : Convert.ToInt32(row["EventID"]),
                        Convert.ToInt32(row["CourtID"]),
                        row["CourtName"]?.ToString() ?? string.Empty,
                        row["EventName"]?.ToString() ?? string.Empty,
                        eventDate,
                        Convert.ToDateTime(row["StartTime"]),
                        Convert.ToDateTime(row["EndTime"]),
                        GetDashboardEventStatus(eventDate, Convert.ToDateTime(row["EndTime"])),
                        row.Table.Columns.Contains("UserID") && row["UserID"] != DBNull.Value ? row["UserID"] : DBNull.Value,
                        row["OwnerUserID"] == DBNull.Value ? DBNull.Value : row["OwnerUserID"],
                        row["Description"]?.ToString() ?? string.Empty,
                        row.Table.Columns.Contains("PaymentMode") ? row["PaymentMode"]?.ToString() ?? string.Empty : string.Empty,
                        row.Table.Columns.Contains("AmountPaid") && row["AmountPaid"] != DBNull.Value ? Convert.ToDecimal(row["AmountPaid"], CultureInfo.CurrentCulture) : 0m);
                }
            }

            return schedule;
        }

        private static string GetDashboardEventStatus(DateTime eventDate, DateTime endTime)
        {
            return eventDate.Date.Add(endTime.TimeOfDay) < DateTime.Now ? "Done Event" : "Event";
        }

        private bool ShouldDisplayDashboardReservation(DataRow row)
        {
            return CanViewDashboardDayReservation(row) && MatchesDashboardFilter(row);
        }

        private bool MatchesDashboardFilter(DataRow row)
        {
            if (IsDashboardEvent(row))
            {
                return true;
            }

            if (checkBox5.Checked)
            {
                return true;
            }

            string status = row["Status"]?.ToString() ?? string.Empty;
            bool isMine = IsDashboardReservationOwnedByCurrentUser(row);

            return (checkBox2.Checked && status.Equals("Approved", StringComparison.OrdinalIgnoreCase)) ||
                   (checkBox3.Checked && status.Equals("Pending", StringComparison.OrdinalIgnoreCase)) ||
                   (checkBox4.Checked && status.Equals("Rejected", StringComparison.OrdinalIgnoreCase)) ||
                   (checkBox1.Checked && isMine);
        }

        private void LoadDashboardWeekReservations(IEnumerable<DataRow> reservations)
        {
            DateTime weekEnd = currentWeekStart.AddDays(6);
            IEnumerable<DataRow> visibleReservations = reservations
                .OrderBy(row => Convert.ToDateTime(row["ReservationDate"]).Date)
                .ThenBy(row => Convert.ToDateTime(row["StartTime"]).TimeOfDay)
                .ThenBy(row => Convert.ToInt32(row["ItemID"]));

            flpDashboardDayReservations.Controls.Clear();
            lblDashboardDetailsTitle.Text = "Week Reservations";
            lblDashboardDetailsBody.Text = $"{currentWeekStart:MMM d} - {weekEnd:MMM d, yyyy}";

            int reservationCount = 0;
            foreach (IGrouping<DateTime, DataRow> dayGroup in visibleReservations.GroupBy(row => Convert.ToDateTime(row["ReservationDate"]).Date))
            {
                flpDashboardDayReservations.Controls.Add(CreateDashboardDaySectionHeader(dayGroup.Key));

                foreach (DataRow row in dayGroup)
                {
                    reservationCount++;
                    flpDashboardDayReservations.Controls.Add(CreateDashboardDayReservationCard(row));
                }
            }

            if (reservationCount == 0)
            {
                Label emptyState = new Label
                {
                    AutoSize = false,
                    Width = flpDashboardDayReservations.ClientSize.Width - 6,
                    Height = 64,
                    Margin = new Padding(0, 0, 0, 10),
                    Text = "No reservations or events match the selected filters for this week.",
                    Font = BodyFont,
                    ForeColor = ArenaSlate
                };

                flpDashboardDayReservations.Controls.Add(emptyState);
            }
        }

        private bool CanViewDashboardDayReservation(DataRow row)
        {
            if (IsDashboardEvent(row))
            {
                return IsSystemOwner || IsCourtAdmin || IsClient;
            }

            if (checkBox5.Checked)
            {
                return IsSystemOwner || IsCourtAdmin || IsDashboardReservationOwnedByCurrentUser(row);
            }

            if (IsSystemOwner || IsCourtAdmin)
            {
                return true;
            }

            string status = row["Status"]?.ToString() ?? string.Empty;
            if (status.Equals("Approved", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return IsDashboardReservationOwnedByCurrentUser(row);
        }

        private bool IsDashboardReservationOwnedByCurrentUser(DataRow row)
        {
            if (currentUserId.HasValue && row["UserID"] != DBNull.Value && Convert.ToInt32(row["UserID"]) == currentUserId.Value)
            {
                return true;
            }

            string reservistName = row.Table.Columns.Contains("ReservistName")
                ? row["ReservistName"]?.ToString() ?? string.Empty
                : row["DisplayName"]?.ToString() ?? string.Empty;
            return !string.IsNullOrWhiteSpace(currentUsername) &&
                   reservistName.Equals(currentUsername, StringComparison.OrdinalIgnoreCase);
        }

        private bool IsDashboardEvent(DataRow row)
        {
            return (row["ItemType"]?.ToString() ?? string.Empty).Equals("Event", StringComparison.OrdinalIgnoreCase);
        }

        private static Color GetDashboardCalendarCardColor(string status, bool isOverdue)
        {
            if (status.Equals("Event", StringComparison.OrdinalIgnoreCase) ||
                status.Equals("Done Event", StringComparison.OrdinalIgnoreCase))
            {
                return isOverdue ? Color.FromArgb(255, 219, 179) : Color.FromArgb(242, 118, 33);
            }

            if (status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
            {
                return isOverdue ? Color.FromArgb(191, 191, 191) : Color.FromArgb(255, 192, 0);
            }

            if (status.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
            {
                return Color.FromArgb(232, 190, 190);
            }

            return isOverdue ? Color.FromArgb(198, 239, 206) : Color.FromArgb(34, 177, 76);
        }

        private void SetDashboardReservationSelection(Button reservationCard, DataRow row)
        {
            if (selectedDashboardReservationCard != null)
            {
                selectedDashboardReservationCard.FlatAppearance.BorderSize = 0;
            }

            selectedDashboardReservationCard = reservationCard;
            selectedDashboardReservation = row;
            selectedDashboardReservationCard.FlatAppearance.BorderColor = TurfGreenDark;
            selectedDashboardReservationCard.FlatAppearance.BorderSize = 3;

            LoadDashboardSelectedReservationDetails(row);
            UpdateDashboardDeleteButtonState();
        }

        private void ClearDashboardReservationSelection()
        {
            if (selectedDashboardReservationCard != null)
            {
                selectedDashboardReservationCard.FlatAppearance.BorderSize = 0;
            }

            selectedDashboardReservationCard = null;
            selectedDashboardReservation = null;
            UpdateDashboardDeleteButtonState();
        }

        private void LoadDashboardSelectedReservationDetails(DataRow row)
        {
            DateTime reservationDate = Convert.ToDateTime(row["ReservationDate"]).Date;
            DateTime startTime = Convert.ToDateTime(row["StartTime"]);
            DateTime endTime = Convert.ToDateTime(row["EndTime"]);
            bool isEvent = IsDashboardEvent(row);
            TimeSpan duration = endTime.TimeOfDay - startTime.TimeOfDay;

            lblDashboardDetailsTitle.Text = row["CourtName"]?.ToString() ?? (isEvent ? "Event Info" : "Reservation Info");
            lblDashboardDetailsBody.Text = $"{reservationDate:dddd, MMM d, yyyy}\r\n{startTime:h tt} - {endTime:h tt}";

            flpDashboardDayReservations.Controls.Clear();
            flpDashboardDayReservations.Controls.Add(CreateDashboardDetailRow(isEvent ? "Event" : "Reservist", row["DisplayName"]?.ToString() ?? "Unknown"));
            flpDashboardDayReservations.Controls.Add(CreateDashboardDetailRow("Duration", FormatReservationDuration(duration)));

            if (isEvent)
            {
                flpDashboardDayReservations.Controls.Add(CreateDashboardDetailRow("Description", row["Description"]?.ToString() ?? "No description provided."));
            }
        }

        private static string FormatReservationDuration(TimeSpan duration)
        {
            if (duration.TotalMinutes < 60)
            {
                return $"{duration.TotalMinutes:0} min";
            }

            decimal hours = Convert.ToDecimal(duration.TotalHours);
            return $"{hours:0.#} hr";
        }

        private Control CreateDashboardDetailRow(string label, string value)
        {
            Panel container = new Panel
            {
                Width = Math.Max(170, flpDashboardDayReservations.ClientSize.Width - 8),
                Height = 72,
                Margin = new Padding(0, 0, 0, 10),
                Padding = new Padding(10),
                BackColor = Color.FromArgb(241, 244, 237)
            };

            Label captionLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 20,
                Font = new Font("Bahnschrift SemiBold", 9.5F, FontStyle.Bold),
                ForeColor = TurfGreenDark,
                Text = label
            };

            Label valueLabel = new Label
            {
                Dock = DockStyle.Fill,
                Font = BodyFont,
                ForeColor = ArenaInk,
                Text = value
            };

            container.Controls.Add(valueLabel);
            container.Controls.Add(captionLabel);
            return container;
        }

        private bool CanDeleteDashboardReservation(DataRow row)
        {
            if (IsSystemOwner)
            {
                return false;
            }

            if (IsDashboardEvent(row))
            {
                return IsCourtAdmin &&
                       currentUserId.HasValue &&
                       row["OwnerUserID"] != DBNull.Value &&
                       Convert.ToInt32(row["OwnerUserID"]) == currentUserId.Value;
            }

            if (IsCourtAdmin)
            {
                return currentUserId.HasValue &&
                       row["OwnerUserID"] != DBNull.Value &&
                       Convert.ToInt32(row["OwnerUserID"]) == currentUserId.Value &&
                       (row["Status"]?.ToString() ?? string.Empty).Equals("Approved", StringComparison.OrdinalIgnoreCase) &&
                       IsDashboardReservationStillActive(row);
            }

            return IsDashboardReservationOwnedByCurrentUser(row) &&
                   (row["Status"]?.ToString() ?? string.Empty).Equals("Approved", StringComparison.OrdinalIgnoreCase) &&
                   IsDashboardReservationStillActive(row);
        }

        private static bool IsDashboardReservationStillActive(DataRow row)
        {
            DateTime reservationDate = Convert.ToDateTime(row["ReservationDate"]).Date;
            DateTime endTime = Convert.ToDateTime(row["EndTime"]);
            return reservationDate.Add(endTime.TimeOfDay) >= DateTime.Now;
        }

        private void UpdateDashboardDeleteButtonState()
        {
            bool isEnabled = selectedDashboardReservation != null && CanDeleteDashboardReservation(selectedDashboardReservation);
            btnCancelReservation.Enabled = isEnabled;
        }

        private void guna2Button1_Click(object? sender, EventArgs e)
        {
            if (selectedDashboardReservation == null)
            {
                lblDashboardDetailsTitle.Text = "Schedule Info";
                lblDashboardDetailsBody.Text = "Select a reservation or event block before deleting.";
                return;
            }

            if (!CanDeleteDashboardReservation(selectedDashboardReservation))
            {
                lblDashboardDetailsTitle.Text = "Schedule Info";
                lblDashboardDetailsBody.Text = "You can only delete items that belong to your account.";
                UpdateDashboardDeleteButtonState();
                return;
            }

            int reservationId = Convert.ToInt32(selectedDashboardReservation["ItemID"]);
            bool isEvent = IsDashboardEvent(selectedDashboardReservation);
            string subject = BuildReservationDeleteSubject(selectedDashboardReservation);
            bool confirmed = (IsClient || IsCourtAdmin) && !isEvent
                ? ModernConfirmDialog.ShowCancelReservationConfirmation(this, subject)
                : ModernConfirmDialog.ShowDeleteConfirmation(this, subject);

            if (!confirmed)
            {
                return;
            }

            bool deleted = isEvent
                ? currentUserId.HasValue && eventManager.CancelEvent(reservationId, currentUserId.Value)
                : IsClient || IsCourtAdmin
                    ? reservationManager.CancelReservation(reservationId, IsCourtAdmin ? "Court Owner" : "Client")
                    : reservationManager.DeleteReservation(reservationId);

            if (!deleted)
            {
                lblDashboardDetailsTitle.Text = "Schedule Info";
                lblDashboardDetailsBody.Text = (IsClient || IsCourtAdmin) && !isEvent
                    ? "The selected reservation could not be cancelled."
                    : "The selected item could not be deleted.";
                return;
            }

            LoadMyReservations();
            LoadManageReservations();
            LoadMessages();
            LoadDashboardWeek();
            LoadBrowseCourts();
            LoadOwnerEvents();
            LoadReports();
            lblDashboardDetailsTitle.Text = isEvent ? "Event Cancelled" : (IsClient || IsCourtAdmin) ? "Reservation Cancelled" : "Reservation Deleted";
            lblDashboardDetailsBody.Text = (IsClient || IsCourtAdmin) && !isEvent
                ? $"Reservation #{reservationId} was cancelled and kept in booking history."
                : $"{(isEvent ? "Event" : "Reservation")} #{reservationId} was removed from the calendar.";
        }

        private Control CreateDashboardDayReservationCard(DataRow row)
        {
            string status = row["Status"]?.ToString() ?? string.Empty;
            DateTime startTime = Convert.ToDateTime(row["StartTime"]);
            DateTime endTime = Convert.ToDateTime(row["EndTime"]);
            bool isEvent = IsDashboardEvent(row);

            Panel card = new Panel
            {
                Width = Math.Max(170, flpDashboardDayReservations.ClientSize.Width - 8),
                Height = 112,
                Margin = new Padding(0, 0, 0, 10),
                Padding = new Padding(10),
                BackColor = GetDashboardSidePanelCardColor(status, endTime, isEvent)
            };

            Label title = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Bahnschrift SemiBold", 10F, FontStyle.Bold),
                ForeColor = ArenaInk,
                Text = row["CourtName"]?.ToString() ?? "Reservation"
            };

            Label details = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8.75F, FontStyle.Regular),
                ForeColor = ArenaInk,
                Text = $"{startTime:h tt} - {endTime:h tt}\r\n{row["DisplayName"]}"
            };

            card.Controls.Add(details);
            card.Controls.Add(title);
            return card;
        }

        private Control CreateDashboardDaySectionHeader(DateTime reservationDate)
        {
            Label header = new Label
            {
                AutoSize = false,
                Width = Math.Max(170, flpDashboardDayReservations.ClientSize.Width - 8),
                Height = 28,
                Margin = new Padding(0, 4, 0, 8),
                Font = new Font("Bahnschrift SemiBold", 10.5F, FontStyle.Bold),
                ForeColor = TurfGreenDark,
                Text = reservationDate.ToString("dddd, MMM d", CultureInfo.InvariantCulture)
            };

            return header;
        }

        private static Color GetDashboardSidePanelCardColor(string status, DateTime endTime, bool isEvent)
        {
            if (isEvent)
            {
                return status.Equals("Done Event", StringComparison.OrdinalIgnoreCase)
                    ? Color.FromArgb(255, 231, 204)
                    : Color.FromArgb(255, 203, 148);
            }

            if (status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
            {
                return endTime < DateTime.Now ? Color.FromArgb(217, 217, 217) : Color.FromArgb(255, 223, 163);
            }

            if (status.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
            {
                return Color.FromArgb(245, 226, 226);
            }

            return endTime < DateTime.Now ? Color.FromArgb(220, 238, 224) : Color.FromArgb(190, 226, 198);
        }
        private void SetRoundedRegion(Control control, int radius)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(control.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(control.Width - radius, control.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, control.Height - radius, radius, radius, 90, 90);

            path.CloseAllFigures();
            control.Region = new Region(path);
        }
        private void ApplySportsTheme()
        {
            BackColor = ArenaSurface;
            ForeColor = ArenaInk;
            tabMain.Font = new Font("Bahnschrift SemiBold", 11F, FontStyle.Bold);
            tabMain.BackColor = TurfGreenDark;
            tabMain.ForeColor = Color.Black;

            foreach (TabPage tabPage in tabMain.TabPages)
            {
                if (tabPage != tabCreate)
                {
                    tabPage.BackColor = ArenaSurface;
                    tabPage.ForeColor = ArenaInk;
                }
            }

            SetRoundedRegion(lstAdminConversations, 15);
            SetRoundedRegion(lstAdminMessages, 15);
            SetRoundedRegion(lstClientMessages, 15);



            StyleTitleLabel(lblDashboardWeekRange, 18F, ArenaInk);
            StyleTitleLabel(lblDashboardDetailsTitle, 15F, TurfGreenDark);
            StyleSummaryLabel(lblTotalReservationsValue);
            StyleSummaryLabel(lblPendingReservationsValue);
            StyleSummaryLabel(lblApprovedReservationsValue);
            StyleSummaryLabel(lblRejectedReservationsValue);
            StyleSummaryLabel(lblManageCourtsTotalValue);

            foreach (GroupBox groupBox in new[] { grpPendingReservations, grpApprovedReservations, grpRejectedReservations })
            {
                groupBox.Font = SectionFont;
                groupBox.ForeColor = TurfGreenDark;
                groupBox.BackColor = ArenaSurface;
            }

            foreach (Panel panel in new[] { panelDashboardDetails, panelDashboardCalendar, guna2ShadowPanel1, panel1, pnlAdminMessages, pnlClientMessages })
            {
                panel.BackColor = ArenaSurface;
            }

            StyleDataGrid(dgvMyReservations);
            StyleDataGrid(dgvPendingReservations);
            StyleDataGrid(dgvApprovedReservations);
            StyleDataGrid(dgvRejectedReservations);
            StyleDataGrid(dgvManageCourts);

            StyleButton(btnApproveReservation, TurfGreen);
            StyleButton(btnRejectReservation, ArenaSlate);
            StyleButton(btnDeleteManageReservation, CourtOrange);
            StyleButton(btnDeleteMyReservation, CourtOrange);
            btnDeleteMyReservation.Text = "Cancel Booking";
            StyleButton(btnManageCourtUpdate, CourtOrange);
            StyleButton(btnManageCourtDelete, ArenaSlate);
            StyleButton(btnManageCourtClear, Color.FromArgb(123, 136, 148));
            StyleButton(btnManageCourtRefresh, TurfGreenDark);
            StyleButton(button5, TurfGreen);
            StyleButton(button4, CourtOrange);
            StyleButton(button3, ArenaSlate);
            StyleButton(btnAdminSendMessage, TurfGreen);
            StyleButton(btnClientSendMessage, CourtOrange);
            StyleButton(btnDeleteClientConversation, ArenaSlate);

            StyleDashboardNavButton(btnguna2DashboardPreviousWeek, ArenaCard, ArenaInk);
            StyleDashboardNavButton(btnguna2DashboardNextWeek, ArenaCard, ArenaInk);
            StyleDashboardNavButton(btnCreateReservation, ArenaCard, ArenaInk);
            SetProperty(btnguna2DashboardToday, "FillColor", TurfGreen);
            SetProperty(btnguna2DashboardToday, "FillColor2", CourtOrange);
            SetProperty(btnguna2DashboardToday, "BorderRadius", 10);
            btnguna2DashboardToday.ForeColor = Color.White;
            btnguna2DashboardToday.Font = SectionFont;
            SetProperty(guna2GradientButton1, "BorderRadius", 18);
            guna2GradientButton1.Font = SectionFont;
            guna2GradientButton1.ForeColor = Color.White;

            SetProperty(guna2ShadowPanel2, "FillColor", ArenaCard);
            SetProperty(guna2ShadowPanel2, "Radius", 22);
            SetProperty(panelCreateEvent, "FillColor", ArenaCard);
            SetProperty(panelCreateEvent, "Radius", 22);
            SetProperty(panelEvents, "FillColor", ArenaCard);
            SetProperty(panelEvents, "BorderRadius", 22);
            panelEvents.BackColor = ArenaCard;
            panelEvents.AutoScroll = true;
            StyleInteractiveInputs(this);
            StyleMessageLists();
            StyleReportPanels();
        }

        private static void StyleTitleLabel(Label label, float size, Color color)
        {
            label.Font = new Font("Bahnschrift SemiBold", size, FontStyle.Bold);
            label.ForeColor = color;
        }

        private static void StyleSummaryLabel(Label label)
        {
            label.Font = new Font("Bahnschrift SemiBold", 20F, FontStyle.Bold);
            label.ForeColor = TurfGreenDark;
        }

        private static void StyleButton(Button button, Color fillColor)
        {
            button.BackColor = fillColor;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = SectionFont;
        }

        private void StyleDashboardNavButton(Control button, Color fillColor, Color textColor)
        {
            SetProperty(button, "FillColor", fillColor);
            SetProperty(button, "BorderRadius", 16);
            button.ForeColor = textColor;
            button.Font = SectionFont;
        }

        private static void StyleGunaInput(Control control)
        {
            control.Font = BodyFont;
            control.ForeColor = ArenaInk;
            SetProperty(control, "BorderRadius", 16);
            SetProperty(control, "FillColor", ChalkWhite);
            SetProperty(control, "BorderColor", Color.FromArgb(211, 220, 206));
        }

        private void StyleInteractiveInputs(Control root)
        {
            foreach (Control control in GetDescendants(root))
            {
                if (IsWithinCreateTab(control))
                {
                    continue;
                }

                if (control is TextBox textBox)
                {
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                    textBox.BackColor = ChalkWhite;
                    textBox.ForeColor = ArenaInk;
                    textBox.Font = BodyFont;
                }
                else if (control is ComboBox comboBox)
                {
                    comboBox.BackColor = ChalkWhite;
                    comboBox.ForeColor = ArenaInk;
                    comboBox.Font = BodyFont;
                }
                else if (control is DateTimePicker picker)
                {
                    picker.CalendarForeColor = ArenaInk;
                    picker.CalendarMonthBackground = ChalkWhite;
                    picker.Font = BodyFont;
                }
                else if (control is Label label && label != lblDashboardWeekRange && label != label1)
                {
                    label.ForeColor = string.IsNullOrWhiteSpace(label.Text) ? ArenaSlate : ArenaInk;
                    if (label.Font.Size < 16F)
                    {
                        label.Font = BodyFont;
                    }
                }
            }
        }

        private bool IsWithinCreateTab(Control control)
        {
            Control? current = control;
            while (current != null)
            {
                if (current == tabCreate)
                {
                    return true;
                }

                current = current.Parent;
            }

            return false;
        }

        private static IEnumerable<Control> GetDescendants(Control root)
        {
            foreach (Control child in root.Controls)
            {
                yield return child;

                foreach (Control nested in GetDescendants(child))
                {
                    yield return nested;
                }
            }
        }

        private static void StyleDataGrid(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.BackgroundColor = ArenaCard;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Color.FromArgb(224, 230, 220);
            grid.RowTemplate.Height = 34;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 244);
            grid.DefaultCellStyle.BackColor = ArenaCard;
            grid.DefaultCellStyle.ForeColor = ArenaInk;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 234, 219);
            grid.DefaultCellStyle.SelectionForeColor = ArenaInk;
            grid.DefaultCellStyle.Font = BodyFont;
            grid.ColumnHeadersDefaultCellStyle.BackColor = TurfGreenDark;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = SectionFont;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.RowHeadersVisible = false;
        }

        private void StyleMessageLists()
        {
            foreach (ListBox listBox in new[] { lstAdminMessages, lstAdminConversations, lstClientMessages })
            {
                listBox.BackColor = ArenaCard;
                listBox.ForeColor = ArenaInk;
                listBox.Font = BodyFont;
                listBox.BorderStyle = BorderStyle.None;
            }
        }

        private void StyleReportPanels()
        {
        }

        private static void SetProperty(object target, string propertyName, object value)
        {
            target.GetType().GetProperty(propertyName)?.SetValue(target, value);
        }


        private void PopulateHourOptions()
        {
            List<string> hourOptions = Enumerable.Range(6, 16)
                .Select(hour => DateTime.Today.AddHours(hour).ToString("h tt", CultureInfo.InvariantCulture))
                .ToList();

            cboguna2StartTime.Items.Clear();
            cboguna2EndTime.Items.Clear();

            EventStartTimeCombo.Items.Clear();
            EventEndTimeCombo.Items.Clear();
            EventStartTimeCombo.Items.AddRange(hourOptions.ToArray());
            EventStartTimeCombo.SelectedIndexChanged -= EventStartTimeCombo_SelectedIndexChanged;
            EventStartTimeCombo.SelectedIndexChanged += EventStartTimeCombo_SelectedIndexChanged;
        }

        private void EventStartTimeCombo_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadEventEndTimeOptions();
        }

        private void LoadEventEndTimeOptions()
        {
            EventEndTimeCombo.Items.Clear();
            EventEndTimeCombo.SelectedIndex = -1;

            if (EventStartTimeCombo.SelectedItem == null)
            {
                return;
            }

            DateTime selectedStart = DateTime.ParseExact(EventStartTimeCombo.SelectedItem.ToString() ?? string.Empty, "h tt", CultureInfo.InvariantCulture);
            DateTime firstEnd = selectedStart.AddHours(1);
            DateTime lastEnd = DateTime.Today.AddHours(22);

            while (firstEnd <= lastEnd)
            {
                EventEndTimeCombo.Items.Add(firstEnd.ToString("h tt", CultureInfo.InvariantCulture));
                firstEnd = firstEnd.AddHours(1);
            }
        }

        private void LoadCourts()
        {
            List<CourtOption> courts = reservationManager.GetAvailableCourts();
            cboguna2Court.DataSource = null;
            cboguna2Court.DataSource = courts;
            cboguna2Court.DisplayMember = nameof(CourtOption.CourtName);
            cboguna2Court.ValueMember = nameof(CourtOption.CourtID);

            if (courts.Count == 0)
            {
                lblCreateMessage.ForeColor = Color.Firebrick;
                lblCreateMessage.Text = "No available courts found.";
            }

            LoadEventCourts();
            ConfigureEventDatePickers();
        }

        private void ConfigureBrowseDashboard()
        {
            if (!IsClient)
            {
                return;
            }

            panel3.AutoScroll = true;
            panel3.BackColor = ArenaSurface;
            BrowsePanel.AutoScroll = true;
            BrowsePanel.BackColor = Color.White;
            BrowsePanel.BorderStyle = BorderStyle.None;
            SetProperty(btnSearch, "FillColor", TurfGreen);
            SetProperty(btnSearch, "BorderRadius", 18);
            btnSearch.Font = SectionFont;
            btnSearch.ForeColor = Color.White;
            StyleGunaInput(guna2cbxCityFilter);
            StyleGunaInput(guna2cbxBarangayFilter);
            StyleGunaInput(guna2cbxCourtTypeFilter);
            EnsureDashboardNotificationsPanel();
            EnsureTopRatedCourtsPanel();
            EnsureDashboardAnalyticsPanel();
            RefreshClientDashboardPanels();
            btnSearch.Click -= btnSearch_Click;
            btnSearch.Click += btnSearch_Click;
        }

        private void RefreshClientDashboardPanels()
        {
            if (!IsClient)
            {
                return;
            }

            LoadDashboardNotifications();
            LoadTopRatedCourts();
            PopulateDashboardAnalytics(reportsManager.GetReservationAnalyticsData());
        }

        private void EnsureDashboardNotificationsPanel()
        {
            BrowsePanel.Location = new Point(33, 584);
            BrowsePanel.Size = new Size(1814, 560);
            EnsureDashboardEventsBrowsePanel();
            if (pnlDashboardAnalytics != null)
            {
                pnlDashboardAnalytics.Location = new Point(33, (pnlTopRatedCourts?.Bottom ?? pnlDashboardEventsBrowse!.Bottom) + 28);
            }

            int notificationHeight = 214;

            if (pnlDashboardNotifications == null)
            {
                pnlDashboardNotifications = new Panel
                {
                    BackColor = ArenaCard,
                    BorderStyle = BorderStyle.FixedSingle,
                    Location = new Point(33, 374),
                    Size = new Size(1814, notificationHeight)
                };

                Label title = new Label
                {
                    AutoSize = false,
                    Font = new Font("Bahnschrift SemiBold", 15F, FontStyle.Bold),
                    ForeColor = TurfGreenDark,
                    Location = new Point(18, 14),
                    Size = new Size(420, 30),
                    Text = "Notifications"
                };

                Button clearButton = new Button
                {
                    BackColor = ArenaSlate,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Location = new Point(pnlDashboardNotifications.Width - 132, 13),
                    Size = new Size(112, 30),
                    Text = "Clear"
                };
                clearButton.FlatAppearance.BorderSize = 0;
                clearButton.Click += ClearDashboardNotifications_Click;

                flpDashboardNotifications = new FlowLayoutPanel
                {
                    AutoScroll = true,
                    FlowDirection = FlowDirection.TopDown,
                    Location = new Point(18, 52),
                    Size = new Size(1778, notificationHeight - 72),
                    WrapContents = false
                };

                pnlDashboardNotifications.Controls.Add(flpDashboardNotifications);
                pnlDashboardNotifications.Controls.Add(clearButton);
                pnlDashboardNotifications.Controls.Add(title);
                panel3.Controls.Add(pnlDashboardNotifications);
            }

            pnlDashboardNotifications.Size = new Size(1814, notificationHeight);
            if (flpDashboardNotifications != null)
            {
                flpDashboardNotifications.Size = new Size(1778, notificationHeight - 72);
            }

            BrowsePanel.Location = new Point(33, pnlDashboardNotifications.Bottom + 26);
            BrowsePanel.Size = new Size(1814, 560);
            EnsureDashboardEventsBrowsePanel();
            pnlDashboardNotifications.Show();
            pnlDashboardNotifications.BringToFront();
        }

        private void EnsureDashboardEventsBrowsePanel()
        {
            if (pnlDashboardEventsBrowse == null)
            {
                pnlDashboardEventsBrowse = new Panel
                {
                    BackColor = ArenaCard,
                    BorderStyle = BorderStyle.None
                };
                panel3.Controls.Add(pnlDashboardEventsBrowse);
            }

            pnlDashboardEventsBrowse.Location = new Point(33, BrowsePanel.Bottom + 24);
            pnlDashboardEventsBrowse.Size = new Size(1814, 430);
            pnlDashboardEventsBrowse.Show();
        }

        private void EnsureTopRatedCourtsPanel()
        {
            if (pnlTopRatedCourts == null)
            {
                pnlTopRatedCourts = new Panel
                {
                    BackColor = ArenaCard,
                    BorderStyle = BorderStyle.FixedSingle,
                    Size = new Size(1814, 410)
                };

                Label title = new Label
                {
                    AutoSize = false,
                    Font = new Font("Bahnschrift SemiBold", 15F, FontStyle.Bold),
                    ForeColor = TurfGreenDark,
                    Location = new Point(18, 14),
                    Size = new Size(520, 32),
                    Text = "Top Rated Courts"
                };

                flpTopRatedCourts = new FlowLayoutPanel
                {
                    AutoScroll = true,
                    BackColor = ArenaCard,
                    FlowDirection = FlowDirection.TopDown,
                    Location = new Point(18, 58),
                    Size = new Size(560, 328),
                    WrapContents = false
                };

                flpTopRatedCourtComments = new FlowLayoutPanel
                {
                    AutoScroll = true,
                    BackColor = Color.FromArgb(250, 251, 247),
                    FlowDirection = FlowDirection.TopDown,
                    Location = new Point(612, 58),
                    Size = new Size(950, 328),
                    WrapContents = false
                };

                btnBookTopRatedCourt = new Button
                {
                    BackColor = TurfGreen,
                    Enabled = false,
                    FlatStyle = FlatStyle.Flat,
                    Font = SectionFont,
                    ForeColor = Color.White,
                    Location = new Point(1600, 58),
                    Size = new Size(176, 42),
                    Text = "Book Court"
                };
                btnBookTopRatedCourt.FlatAppearance.BorderSize = 0;
                btnBookTopRatedCourt.Click += BookTopRatedCourt_Click;

                pnlTopRatedCourts.Controls.Add(btnBookTopRatedCourt);
                pnlTopRatedCourts.Controls.Add(flpTopRatedCourtComments);
                pnlTopRatedCourts.Controls.Add(flpTopRatedCourts);
                pnlTopRatedCourts.Controls.Add(title);
                panel3.Controls.Add(pnlTopRatedCourts);
            }

            pnlTopRatedCourts.Location = new Point(33, (pnlDashboardEventsBrowse?.Bottom ?? BrowsePanel.Bottom) + 24);
            pnlTopRatedCourts.Show();
        }

        private void LoadTopRatedCourts()
        {
            if (!IsClient || flpTopRatedCourts == null || flpTopRatedCourtComments == null)
            {
                return;
            }

            flpTopRatedCourts.Controls.Clear();
            flpTopRatedCourtComments.Controls.Clear();
            btnBookTopRatedCourt!.Enabled = false;
            btnBookTopRatedCourt.Tag = null;

            DataTable topRatedCourts = reservationManager.GetTopRatedCourts();
            if (topRatedCourts.Rows.Count == 0)
            {
                flpTopRatedCourts.Controls.Add(CreateTopRatedEmptyLabel("No court ratings yet."));
                flpTopRatedCourtComments.Controls.Add(CreateTopRatedEmptyLabel("Select a top-rated court to view client comments."));
                return;
            }

            foreach (DataRow row in topRatedCourts.Rows)
            {
                flpTopRatedCourts.Controls.Add(CreateTopRatedCourtCard(row));
            }

            ShowTopRatedCourtDetails(topRatedCourts.Rows[0]);
        }

        private Control CreateTopRatedCourtCard(DataRow row)
        {
            decimal averageRating = Convert.ToDecimal(row["AverageRating"], CultureInfo.CurrentCulture);
            int ratingCount = Convert.ToInt32(row["RatingCount"]);
            Panel card = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 0, 10),
                Size = new Size(520, 86),
                Tag = row
            };

            Label name = new Label
            {
                AutoSize = false,
                Cursor = Cursors.Hand,
                Font = new Font("Bahnschrift SemiBold", 12F, FontStyle.Bold),
                ForeColor = ArenaInk,
                Location = new Point(14, 10),
                Size = new Size(360, 28),
                Text = row["CourtName"]?.ToString() ?? "Court",
                Tag = row
            };

            Label detail = new Label
            {
                AutoSize = false,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = ArenaSlate,
                Location = new Point(14, 42),
                Size = new Size(480, 26),
                Text = $"{row["CourtType"]} | Overall Rating: {averageRating:0.0}/5 ({ratingCount} review{(ratingCount == 1 ? string.Empty : "s")})",
                Tag = row
            };

            card.Controls.Add(detail);
            card.Controls.Add(name);
            AttachTopRatedCourtClick(card, row);
            return card;
        }

        private Label CreateTopRatedEmptyLabel(string text)
        {
            return new Label
            {
                AutoSize = false,
                Font = BodyFont,
                ForeColor = ArenaSlate,
                Size = new Size(500, 80),
                Text = text,
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        private void AttachTopRatedCourtClick(Control control, DataRow row)
        {
            control.Tag = row;
            control.Click -= TopRatedCourt_Click;
            control.Click += TopRatedCourt_Click;
            foreach (Control child in control.Controls)
            {
                AttachTopRatedCourtClick(child, row);
            }
        }

        private void TopRatedCourt_Click(object? sender, EventArgs e)
        {
            if (sender is Control control && control.Tag is DataRow row)
            {
                ShowTopRatedCourtDetails(row);
            }
        }

        private void ShowTopRatedCourtDetails(DataRow courtRow)
        {
            if (flpTopRatedCourtComments == null || btnBookTopRatedCourt == null)
            {
                return;
            }

            int courtId = Convert.ToInt32(courtRow["CourtID"]);
            flpTopRatedCourtComments.Controls.Clear();
            btnBookTopRatedCourt.Enabled = true;
            btnBookTopRatedCourt.Tag = courtId;

            DataTable reviews = reservationManager.GetCourtReviews(courtId);
            decimal averageRating = reviews.Rows.Count == 0
                ? 0m
                : reviews.AsEnumerable().Average(row => Convert.ToDecimal(row["Rating"], CultureInfo.CurrentCulture));

            flpTopRatedCourtComments.Controls.Add(CreateTopRatedReviewHeader(
                courtRow["CourtName"]?.ToString() ?? "Court",
                averageRating,
                reviews.Rows.Count));

            foreach (DataRow review in reviews.Rows)
            {
                flpTopRatedCourtComments.Controls.Add(CreateCourtReviewCard(review, 900));
            }
        }

        private Control CreateTopRatedReviewHeader(string courtName, decimal averageRating, int reviewCount)
        {
            return new Label
            {
                AutoSize = false,
                Font = new Font("Bahnschrift SemiBold", 12F, FontStyle.Bold),
                ForeColor = TurfGreenDark,
                Margin = new Padding(0, 0, 0, 10),
                Size = new Size(900, 42),
                Text = $"{courtName} | Overall Rating: {averageRating:0.0}/5 from {reviewCount} review{(reviewCount == 1 ? string.Empty : "s")}"
            };
        }

        private Control CreateCourtReviewCard(DataRow review, int width)
        {
            int rating = Convert.ToInt32(review["Rating"]);
            string comment = review.Table.Columns.Contains("FeedbackComment")
                ? review["FeedbackComment"]?.ToString() ?? string.Empty
                : string.Empty;
            string reservistName = review.Table.Columns.Contains("ReservistName")
                ? review["ReservistName"]?.ToString() ?? "Client"
                : "Client";
            DateTime reservationDate = review.Table.Columns.Contains("ReservationDate") && review["ReservationDate"] != DBNull.Value
                ? Convert.ToDateTime(review["ReservationDate"]).Date
                : DateTime.MinValue;

            Panel card = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 10),
                Size = new Size(Math.Max(420, width), 104)
            };

            Label title = new Label
            {
                AutoSize = false,
                Font = SectionFont,
                ForeColor = TurfGreenDark,
                Location = new Point(14, 10),
                Size = new Size(card.Width - 28, 24),
                Text = $"{rating}/5 by {reservistName}" + (reservationDate == DateTime.MinValue ? string.Empty : $" | {reservationDate:MMM d, yyyy}")
            };

            Label commentLabel = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = ArenaInk,
                Location = new Point(14, 38),
                Size = new Size(card.Width - 28, 54),
                Text = string.IsNullOrWhiteSpace(comment) ? "No written comment." : comment
            };

            card.Controls.Add(commentLabel);
            card.Controls.Add(title);
            return card;
        }

        private void BookTopRatedCourt_Click(object? sender, EventArgs e)
        {
            if (btnBookTopRatedCourt?.Tag is not int courtId)
            {
                return;
            }

            SelectReservationCourt(courtId);
            if (tabCreate.Parent != null)
            {
                tabMain.SelectedTab = tabCreate;
            }
        }

        private void LoadDashboardNotifications()
        {
            if (!IsClient || flpDashboardNotifications == null)
            {
                return;
            }

            flpDashboardNotifications.Controls.Clear();
            if (dashboardNotificationsCleared)
            {
                flpDashboardNotifications.Controls.Add(CreateDashboardNotificationCard(
                    "Notifications cleared",
                    "Booking and event updates are hidden for this session.",
                    Color.FromArgb(250, 251, 247),
                    ArenaSlate));
                return;
            }

            List<Control> notifications = new List<Control>();

            DataTable registrations = eventManager.GetRegistrationsForUser(currentUserId, currentUsername);
            foreach (DataRow row in registrations.AsEnumerable()
                         .Where(row => GetRegistrationEventStatus(row).Equals("Canceled", StringComparison.OrdinalIgnoreCase))
                         .OrderByDescending(GetRegistrationCreatedAt)
                         .Take(3))
            {
                string refundHint = IsCashlessPayment(row) ? " Open Registration History to ask for a refund." : string.Empty;
                notifications.Add(CreateDashboardNotificationCard(
                    "Event canceled",
                    $"{row["EventName"]} at {row["CourtName"]} was canceled by the owner.{refundHint}",
                    Color.FromArgb(255, 229, 229),
                    Color.FromArgb(128, 23, 23)));
            }

            DateTime tomorrow = DateTime.Today.AddDays(1);
            foreach (DataRow row in registrations.AsEnumerable()
                         .Where(row => !GetRegistrationStatus(row).Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
                         .Where(row => !GetRegistrationEventStatus(row).Equals("Canceled", StringComparison.OrdinalIgnoreCase))
                         .Where(row => row.Table.Columns.Contains("EventDate") && row["EventDate"] != DBNull.Value)
                         .Where(row => Convert.ToDateTime(row["EventDate"]).Date == tomorrow)
                         .Take(3))
            {
                DateTime startTime = Convert.ToDateTime(row["StartTime"]);
                notifications.Add(CreateDashboardNotificationCard(
                    "Event reminder",
                    $"{row["EventName"]} starts tomorrow at {startTime:h tt} on {row["CourtName"]}.",
                    Color.FromArgb(255, 248, 225),
                    Color.FromArgb(121, 85, 18)));
            }

            DataTable reservations = reservationManager.GetReservationsForUser(currentUserId, currentUsername);
            foreach (DataRow row in reservations.AsEnumerable()
                         .Where(row => row["Status"]?.ToString()?.Equals("Approved", StringComparison.OrdinalIgnoreCase) == true)
                         .Where(row => row.Table.Columns.Contains("ReservationDate") && row["ReservationDate"] != DBNull.Value)
                         .OrderByDescending(row => row.Table.Columns.Contains("CreatedAt") && row["CreatedAt"] != DBNull.Value ? Convert.ToDateTime(row["CreatedAt"]) : DateTime.MinValue)
                         .Take(3))
            {
                DateTime reservationDate = Convert.ToDateTime(row["ReservationDate"]).Date;
                DateTime startTime = Convert.ToDateTime(row["StartTime"]);
                notifications.Add(CreateDashboardNotificationCard(
                    "Successful booking",
                    $"{row["CourtName"]} is booked for {reservationDate:MMM d, yyyy} at {startTime:h tt}.",
                    Color.FromArgb(232, 245, 233),
                    TurfGreenDark));
            }

            DataTable events = eventManager.GetAvailableEvents();
            foreach (DataRow row in events.AsEnumerable()
                         .Where(row => row.Table.Columns.Contains("EventDate") && row["EventDate"] != DBNull.Value)
                         .OrderBy(row => Convert.ToDateTime(row["EventDate"]))
                         .ThenBy(row => Convert.ToDateTime(row["StartTime"]))
                         .Take(3))
            {
                DateTime eventDate = Convert.ToDateTime(row["EventDate"]).Date;
                notifications.Add(CreateDashboardNotificationCard(
                    "Upcoming event",
                    $"{row["EventName"]} is open at {row["CourtName"]} on {eventDate:MMM d, yyyy}.",
                    Color.FromArgb(239, 246, 255),
                    Color.FromArgb(31, 78, 121)));
            }

            if (notifications.Count == 0)
            {
                notifications.Add(CreateDashboardNotificationCard(
                    "Nothing new yet",
                    "Bookings, event reminders, canceled events, and newly posted events will appear here.",
                    Color.FromArgb(250, 251, 247),
                    ArenaSlate));
            }

            foreach (Control notification in notifications)
            {
                flpDashboardNotifications.Controls.Add(notification);
            }
        }

        private void ClearDashboardNotifications_Click(object? sender, EventArgs e)
        {
            dashboardNotificationsCleared = true;
            LoadDashboardNotifications();
        }

        private Control CreateDashboardNotificationCard(string title, string body, Color backColor, Color accentColor)
        {
            int width = Math.Max(360, flpDashboardNotifications?.ClientSize.Width - 24 ?? 360);
            Panel card = new Panel
            {
                BackColor = backColor,
                Margin = new Padding(0, 0, 0, 8),
                Size = new Size(width, 72)
            };

            Panel accent = new Panel
            {
                BackColor = accentColor,
                Dock = DockStyle.Left,
                Width = 6
            };

            Label titleLabel = new Label
            {
                AutoSize = false,
                Font = SectionFont,
                ForeColor = accentColor,
                Location = new Point(18, 9),
                Size = new Size(width - 36, 24),
                Text = title
            };

            Label bodyLabel = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = ArenaInk,
                Location = new Point(18, 34),
                Size = new Size(width - 36, 30),
                Text = body
            };

            card.Controls.Add(bodyLabel);
            card.Controls.Add(titleLabel);
            card.Controls.Add(accent);
            return card;
        }

        private void EnsureDashboardAnalyticsPanel()
        {
            if (pnlDashboardAnalytics == null)
            {
                int analyticsTop = pnlTopRatedCourts?.Bottom + 28 ?? pnlDashboardEventsBrowse?.Bottom + 28 ?? 1626;
                pnlDashboardAnalytics = new Panel
                {
                    BackColor = ArenaCard,
                    BorderStyle = BorderStyle.FixedSingle,
                    Location = new Point(33, analyticsTop),
                    Size = new Size(1814, 704)
                };

                Label title = new Label
                {
                    AutoSize = false,
                    Font = new Font("Bahnschrift SemiBold", 15F, FontStyle.Bold),
                    ForeColor = TurfGreenDark,
                    Location = new Point(20, 18),
                    Size = new Size(260, 32),
                    Text = "Weekly Analytics"
                };

                Label subtitle = new Label
                {
                    AutoSize = false,
                    Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular),
                    ForeColor = ArenaSlate,
                    Location = new Point(280, 22),
                    Size = new Size(320, 24),
                    Text = "Booking activity for selected week"
                };

                btnDashboardAnalyticsPreviousWeek = CreateDashboardAnalyticsNavButton("<", new Point(1372, 16));
                btnDashboardAnalyticsPreviousWeek.Click += DashboardAnalyticsPreviousWeek_Click;

                lblDashboardAnalyticsRange = new Label
                {
                    AutoSize = false,
                    Font = SectionFont,
                    ForeColor = ArenaInk,
                    Location = new Point(1424, 21),
                    Size = new Size(260, 24),
                    TextAlign = ContentAlignment.MiddleCenter
                };

                btnDashboardAnalyticsNextWeek = CreateDashboardAnalyticsNavButton(">", new Point(1700, 16));
                btnDashboardAnalyticsNextWeek.Click += DashboardAnalyticsNextWeek_Click;

                pnlPopularCourtsChart = CreateReservationAnalyticsChartPanel("Popular Courts", new Point(22, 64), new Size(870, 250), PopularCourtsChart_Paint);
                pnlTrendingSportsChart = CreateReservationAnalyticsChartPanel("Trending Sports", new Point(922, 64), new Size(870, 250), TrendingSportsChart_Paint);
                pnlBusyDaysChart = CreateReservationAnalyticsChartPanel("Busiest Days", new Point(22, 338), new Size(870, 330), BusyDaysChart_Paint);
                pnlBusyHoursChart = CreateReservationAnalyticsChartPanel("Popular Times", new Point(922, 338), new Size(870, 330), BusyHoursChart_Paint);

                pnlDashboardAnalytics.Controls.Add(title);
                pnlDashboardAnalytics.Controls.Add(subtitle);
                pnlDashboardAnalytics.Controls.Add(btnDashboardAnalyticsPreviousWeek);
                pnlDashboardAnalytics.Controls.Add(lblDashboardAnalyticsRange);
                pnlDashboardAnalytics.Controls.Add(btnDashboardAnalyticsNextWeek);
                pnlDashboardAnalytics.Controls.Add(pnlPopularCourtsChart);
                pnlDashboardAnalytics.Controls.Add(pnlTrendingSportsChart);
                pnlDashboardAnalytics.Controls.Add(pnlBusyDaysChart);
                pnlDashboardAnalytics.Controls.Add(pnlBusyHoursChart);
                panel3.Controls.Add(pnlDashboardAnalytics);
            }

            int top = pnlTopRatedCourts?.Bottom + 28 ?? pnlDashboardEventsBrowse?.Bottom + 28 ?? pnlDashboardAnalytics.Top;
            pnlDashboardAnalytics.Location = new Point(33, top);
            pnlTopRatedCourts?.BringToFront();
            UpdateDashboardAnalyticsWeekHeader();
            panel3.AutoScrollMinSize = new Size(0, pnlDashboardAnalytics.Bottom + 34);
        }

        private Button CreateDashboardAnalyticsNavButton(string text, Point location)
        {
            Button button = new Button
            {
                BackColor = TurfGreen,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Bahnschrift SemiBold", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = location,
                Size = new Size(42, 34),
                Text = text,
                UseVisualStyleBackColor = false
            };

            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        private void LoadBrowseCourts()
        {
            if (!IsClient)
            {
                return;
            }

            ClearPanelControls(BrowsePanel);
            EnsureDashboardEventsBrowsePanel();
            if (pnlDashboardEventsBrowse != null)
            {
                ClearPanelControls(pnlDashboardEventsBrowse);
            }
            EnsureDashboardNotificationsPanel();

            int? cityId = GetSelectedComboInt(guna2cbxCityFilter);
            int? barangayId = cityId.HasValue ? GetSelectedComboInt(guna2cbxBarangayFilter) : null;
            string? courtType = GetSelectedBrowseCourtType();
            DataTable courts = courtManager.GetAvailableCourtDetails(cityId, barangayId, courtType);

            int sectionWidth = Math.Max(700, BrowsePanel.ClientSize.Width - 28);
            int courtsHeight = Math.Max(520, BrowsePanel.ClientSize.Height - 24);
            int eventsHeight = Math.Max(390, pnlDashboardEventsBrowse?.ClientSize.Height - 24 ?? 390);
            Panel courtsPanel = CreateDashboardBrowseSection("Browse Courts", new Point(14, 12), new Size(sectionWidth, courtsHeight), out FlowLayoutPanel browseList);
            BrowsePanel.Controls.Add(courtsPanel);

            FlowLayoutPanel eventsList;
            if (pnlDashboardEventsBrowse != null)
            {
                Panel eventsPanel = CreateDashboardBrowseSection(
                    "Available Events",
                    new Point(14, 12),
                    new Size(Math.Max(700, pnlDashboardEventsBrowse.ClientSize.Width - 28), eventsHeight),
                    out eventsList);
                pnlDashboardEventsBrowse.Controls.Add(eventsPanel);
            }
            else
            {
                eventsList = new FlowLayoutPanel();
            }

            if (courts.Rows.Count == 0)
            {
                browseList.Controls.Add(CreateEmptyBrowseLabel("No available courts match your search.", browseList.ClientSize.Width - 24));
            }
            else
            {
                var browseItems = courts.AsEnumerable()
                    .Select(row =>
                    {
                        CourtPhoto? firstPhoto = GetFirstExistingCourtPhoto(Convert.ToInt32(row["CourtID"]));
                        return (Court: row, Photo: firstPhoto, HasPhoto: firstPhoto != null);
                    })
                    .OrderByDescending(item => item.HasPhoto)
                    .ThenBy(item => item.Court["CourtName"]?.ToString() ?? string.Empty)
                    .ToList();

                foreach (var item in browseItems)
                {
                    browseList.Controls.Add(CreateBrowseCourtCard(item.Court, item.Photo, GetBrowseCourtCardWidth(browseList)));
                }
            }

            LoadDashboardAvailableEvents(eventsList);
            BrowsePanel.AutoScrollMinSize = new Size(0, courtsPanel.Bottom + 14);
            if (pnlDashboardEventsBrowse?.Controls.Count > 0)
            {
                pnlDashboardEventsBrowse.AutoScrollMinSize = new Size(0, pnlDashboardEventsBrowse.Controls[0].Bottom + 14);
            }

            EnsureTopRatedCourtsPanel();
            EnsureDashboardAnalyticsPanel();
            RefreshClientDashboardPanels();
            panel3.AutoScrollMinSize = new Size(0, Math.Max(pnlDashboardAnalytics?.Bottom ?? 0, pnlTopRatedCourts?.Bottom ?? 0) + 34);
        }

        private Panel CreateDashboardBrowseSection(string title, Point location, Size size, out FlowLayoutPanel list)
        {
            Panel section = new Panel
            {
                BackColor = ArenaCard,
                BorderStyle = BorderStyle.FixedSingle,
                Location = location,
                Size = size
            };

            Label titleLabel = new Label
            {
                AutoSize = false,
                Font = new Font("Bahnschrift SemiBold", 15F, FontStyle.Bold),
                ForeColor = TurfGreenDark,
                Location = new Point(18, 14),
                Size = new Size(size.Width - 36, 34),
                Text = title
            };

            list = new FlowLayoutPanel
            {
                AutoScroll = true,
                BackColor = ArenaCard,
                FlowDirection = FlowDirection.LeftToRight,
                Location = new Point(18, 58),
                Padding = new Padding(0, 0, 8, 0),
                Size = new Size(size.Width - 36, size.Height - 76),
                WrapContents = true
            };

            if (title.Contains("Events", StringComparison.OrdinalIgnoreCase))
            {
                list.FlowDirection = FlowDirection.TopDown;
                list.WrapContents = false;
            }

            section.Controls.Add(list);
            section.Controls.Add(titleLabel);
            return section;
        }

        private void LoadDashboardAvailableEvents(FlowLayoutPanel eventsList)
        {
            int? cityId = GetSelectedComboInt(guna2cbxCityFilter);
            int? barangayId = cityId.HasValue ? GetSelectedComboInt(guna2cbxBarangayFilter) : null;
            string? courtType = GetSelectedBrowseCourtType();
            DataTable events = eventManager.GetAvailableEvents(cityId, barangayId, courtType);
            if (events.Rows.Count == 0)
            {
                eventsList.Controls.Add(CreateEmptyBrowseLabel("No available events match your search.", eventsList.ClientSize.Width - 24));
                return;
            }

            foreach (DataRow row in events.Rows)
            {
                eventsList.Controls.Add(CreateDashboardEventPost(row, eventsList.ClientSize.Width - 24));
            }
        }

        private void LoadBrowseFilters()
        {
            LoadBrowseCities();
            LoadBrowseCourtTypes();
            LoadBrowseBarangays(GetSelectedComboInt(guna2cbxCityFilter));
        }

        private void LoadBrowseCities()
        {
            DataTable cities = courtManager.GetCities();
            DataRow allCities = cities.NewRow();
            allCities["CityName"] = "All Cities";
            cities.Rows.InsertAt(allCities, 0);

            guna2cbxCityFilter.DataSource = null;
            guna2cbxCityFilter.DisplayMember = "CityName";
            guna2cbxCityFilter.ValueMember = "ID";
            guna2cbxCityFilter.DataSource = cities;
            if (guna2cbxCityFilter.Items.Count > 0)
            {
                guna2cbxCityFilter.SelectedIndex = 0;
            }
        }

        private void LoadBrowseBarangays(int? cityId)
        {
            guna2cbxBarangayFilter.DataSource = null;
            guna2cbxBarangayFilter.Items.Clear();
            guna2cbxBarangayFilter.Enabled = cityId.HasValue;

            if (!cityId.HasValue)
            {
                return;
            }

            DataTable barangays = courtManager.GetBarangaysForCity(cityId.Value);
            DataRow allBarangays = barangays.NewRow();
            allBarangays["BarangayName"] = "All Barangays";
            barangays.Rows.InsertAt(allBarangays, 0);

            guna2cbxBarangayFilter.DisplayMember = "BarangayName";
            guna2cbxBarangayFilter.ValueMember = "ID";
            guna2cbxBarangayFilter.DataSource = barangays;
            if (guna2cbxBarangayFilter.Items.Count > 0)
            {
                guna2cbxBarangayFilter.SelectedIndex = 0;
            }
        }

        private void LoadBrowseCourtTypes()
        {
            guna2cbxCourtTypeFilter.Items.Clear();
            guna2cbxCourtTypeFilter.Items.Add("All Court Types");
            guna2cbxCourtTypeFilter.Items.AddRange(CourtTypeOptions);

            guna2cbxCourtTypeFilter.SelectedIndex = 0;
        }

        private string? GetSelectedBrowseCourtType()
        {
            string selectedCourtType = guna2cbxCourtTypeFilter.SelectedItem?.ToString() ?? string.Empty;
            return string.Equals(selectedCourtType, "All Court Types", StringComparison.OrdinalIgnoreCase)
                ? null
                : selectedCourtType;
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            LoadBrowseCourts();
        }

        private static int GetBrowseCourtCardWidth(FlowLayoutPanel browseList)
        {
            const int cardsPerRow = 3;
            const int cardHorizontalMargin = 24;
            int usableWidth = browseList.ClientSize.Width -
                              browseList.Padding.Horizontal -
                              SystemInformation.VerticalScrollBarWidth -
                              (cardHorizontalMargin * cardsPerRow) -
                              12;
            return Math.Max(420, usableWidth / cardsPerRow);
        }

        private Control CreateBrowseCourtCard(DataRow courtRow, CourtPhoto? photo, int cardWidth)
        {
            bool hasPhoto = photo != null;
            int imageWidth = cardWidth - 32;
            Panel card = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand,
                Margin = new Padding(12),
                Size = hasPhoto ? new Size(cardWidth, 386) : new Size(cardWidth, 110),
                Tag = courtRow
            };

            int contentTop = 12;
            if (photo != null)
            {
                string imagePath = ResolveCourtPhotoPath(photo.PhotoPath);
                PictureBox image = new PictureBox
                {
                    Cursor = Cursors.Hand,
                    Image = LoadImageWithoutLocking(imagePath),
                    Location = new Point(16, 16),
                    Size = new Size(imageWidth, 280),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Tag = courtRow
                };

                card.Controls.Add(image);
                contentTop = 308;
            }

            Label nameLabel = new Label
            {
                AutoSize = false,
                Cursor = Cursors.Hand,
                Font = new Font("Bahnschrift SemiBold", hasPhoto ? 15F : 14F, FontStyle.Bold),
                ForeColor = ArenaInk,
                Location = new Point(16, contentTop),
                Size = new Size(imageWidth, 34),
                Text = courtRow["CourtName"]?.ToString() ?? "Court",
                TextAlign = hasPhoto ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleCenter,
                Tag = courtRow
            };

            Label typeLabel = new Label
            {
                AutoSize = false,
                Cursor = Cursors.Hand,
                Font = new Font("Microsoft Sans Serif", 11F),
                ForeColor = ArenaSlate,
                Location = new Point(16, contentTop + 38),
                Size = new Size(imageWidth, 28),
                Text = courtRow["CourtType"]?.ToString() ?? string.Empty,
                TextAlign = hasPhoto ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleCenter,
                Tag = courtRow
            };

            card.Controls.Add(nameLabel);
            card.Controls.Add(typeLabel);
            AttachBrowseCourtClick(card, courtRow);
            return card;
        }

        private Control CreateDashboardEventPost(DataRow eventRow, int cardWidth)
        {
            int eventId = Convert.ToInt32(eventRow["EventID"]);
            DateTime startDate = Convert.ToDateTime(eventRow["EventDate"]).Date;
            DateTime endDate = eventRow.Table.Columns.Contains("EndDate") && eventRow["EndDate"] != DBNull.Value
                ? Convert.ToDateTime(eventRow["EndDate"]).Date
                : startDate;
            DateTime startTime = Convert.ToDateTime(eventRow["StartTime"]);
            DateTime endTime = Convert.ToDateTime(eventRow["EndTime"]);
            decimal registrationFee = eventRow.Table.Columns.Contains("RegistrationFee") && eventRow["RegistrationFee"] != DBNull.Value
                ? Convert.ToDecimal(eventRow["RegistrationFee"], CultureInfo.CurrentCulture)
                : 0m;

            Panel card = new Panel
            {
                BackColor = Color.FromArgb(244, 248, 240),
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 0, 16),
                Size = new Size(Math.Max(480, cardWidth), 190),
                Tag = eventRow
            };

            PictureBox photo = new PictureBox
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand,
                Location = new Point(16, 16),
                Size = new Size(230, 156),
                SizeMode = PictureBoxSizeMode.Zoom,
                Tag = eventRow
            };

            string imagePath = GetEventPhotoPath(eventId);
            if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
            {
                photo.Image = LoadImageWithoutLocking(imagePath);
            }

            Label title = new Label
            {
                AutoSize = false,
                Cursor = Cursors.Hand,
                Font = new Font("Bahnschrift SemiBold", 14F, FontStyle.Bold),
                ForeColor = ArenaInk,
                Location = new Point(266, 18),
                Size = new Size(card.Width - 292, 32),
                Text = eventRow["EventName"]?.ToString() ?? "Event",
                Tag = eventRow
            };

            Label details = new Label
            {
                AutoSize = false,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 10F),
                ForeColor = ArenaSlate,
                Location = new Point(268, 56),
                Size = new Size(card.Width - 300, 116),
                Text = $"Court: {eventRow["CourtName"]}\r\n" +
                       $"Type: {eventRow["CourtType"]}\r\n" +
                       $"Dates: {FormatEventDateRange(startDate, endDate)} | Hours: {startTime:h tt} - {endTime:h tt}\r\n" +
                       $"Registration Fee: {FormatReservationAmount(registrationFee)}\r\n" +
                       $"Description: {GetEventDescription(eventRow)}",
                Tag = eventRow
            };

            card.Controls.Add(photo);
            card.Controls.Add(title);
            card.Controls.Add(details);
            AttachDashboardEventClick(card, eventRow);
            return card;
        }

        private void AttachDashboardEventClick(Control control, DataRow eventRow)
        {
            control.Tag = eventRow;
            control.Click -= DashboardEvent_Click;
            control.Click += DashboardEvent_Click;

            foreach (Control child in control.Controls)
            {
                AttachDashboardEventClick(child, eventRow);
            }
        }

        private void DashboardEvent_Click(object? sender, EventArgs e)
        {
            if (sender is not Control control || control.Tag is not DataRow eventRow)
            {
                return;
            }

            LoadEventRegistrationDetails(Convert.ToInt32(eventRow["EventID"]));
            if (tabEventsRegistration.Parent != null)
            {
                tabMain.SelectedTab = tabEventsRegistration;
            }
        }

        private Label CreateEmptyBrowseLabel(string text, int? width = null)
        {
            return new Label
            {
                AutoSize = false,
                Font = BodyFont,
                ForeColor = ArenaSlate,
                Size = new Size(Math.Max(300, width ?? BrowsePanel.ClientSize.Width - 40), 80),
                Text = text,
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        private void AttachBrowseCourtClick(Control control, DataRow courtRow)
        {
            control.Tag = courtRow;
            control.Click -= BrowseCourt_Click;
            control.Click += BrowseCourt_Click;

            foreach (Control child in control.Controls)
            {
                AttachBrowseCourtClick(child, courtRow);
            }
        }

        private void BrowseCourt_Click(object? sender, EventArgs e)
        {
            if (sender is not Control control || control.Tag is not DataRow courtRow)
            {
                return;
            }

            int courtId = Convert.ToInt32(courtRow["CourtID"]);
            SelectReservationCourt(courtId);
            LoadReservationCourtDetails(courtRow);

            if (tabCreate.Parent != null)
            {
                tabMain.SelectedTab = tabCreate;
            }
        }

        private void SelectReservationCourt(int courtId)
        {
            for (int index = 0; index < cboguna2Court.Items.Count; index++)
            {
                if (cboguna2Court.Items[index] is CourtOption court && court.CourtID == courtId)
                {
                    cboguna2Court.SelectedIndex = index;
                    return;
                }
            }
        }

        private void cboguna2Court_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadSelectedReservationCourtDetails();
        }

        private void cboguna2StartTime_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadSelectedReservationEndTimeOptions();
        }

        private void LoadSelectedReservationCourtDetails()
        {
            if (cboguna2Court.SelectedItem is not CourtOption selectedCourt)
            {
                ResetReservationCourtDetails();
                return;
            }

            DataTable courtDetails = courtManager.GetCourtDetails(selectedCourt.CourtID);
            if (courtDetails.Rows.Count == 0)
            {
                ResetReservationCourtDetails();
                return;
            }

            LoadReservationCourtDetails(courtDetails.Rows[0]);
        }

        private void LoadReservationCourtDetails(DataRow courtRow)
        {
            int courtId = Convert.ToInt32(courtRow["CourtID"]);
            lblCourtName.Text = courtRow["CourtName"]?.ToString() ?? "Court";
            lblCourtType.Text = $"Court Type: {courtRow["CourtType"]?.ToString() ?? "Court Type"}";
            lblCourtAddress.Text = BuildCourtAddressText(courtRow);
            lblCourtHours.Text = $"{GetCourtTimeText(courtRow, "OpeningHour")} - {GetCourtTimeText(courtRow, "ClosingHour")}";
            bool isPublicCourt = IsPublicCourt(courtRow);
            bool requiresPayment = CourtRequiresPayment(courtRow);
            lblCourtRate.Text = requiresPayment
                ? Convert.ToDecimal(courtRow["HourlyRate"]).ToString("C0", CultureInfo.CurrentCulture) + " per hour"
                : isPublicCourt
                ? "Free"
                : courtRow.Table.Columns.Contains("HourlyRate") && courtRow["HourlyRate"] != DBNull.Value
                ? Convert.ToDecimal(courtRow["HourlyRate"]).ToString("C0", CultureInfo.CurrentCulture) + " per hour"
                : "Rate not set";
            lblCourtAccessibility.Text = GetCourtValue(courtRow, "Accessibility", "Accessibility not set");
            lblPhone.Text = $"Owner phone: {GetCourtValue(courtRow, "PhoneNumber", "Not provided")}";
            selectedReservationCourtOwnerId = RowHasValue(courtRow, "OwnerUserID") ? Convert.ToInt32(courtRow["OwnerUserID"]) : null;

            PopulateReservationCourtInclusions(GetCourtValue(courtRow, "Inclusions", string.Empty));
            PopulateReservationCourtImages(courtId);
            LoadReservationStartTimeOptions(courtRow);
            EnsureCourtOwnerMessageButton();
            SetReservationPaymentControls(requiresPayment || !isPublicCourt);
        }

        private void SetReservationPaymentControls(bool requiresPayment)
        {
            label25.Visible = requiresPayment;
            cbxPaymentMode.Visible = requiresPayment;
            cbxPaymentMode.Enabled = requiresPayment;
            if (!requiresPayment)
            {
                cbxPaymentMode.SelectedIndex = -1;
            }
        }

        private void LoadReservationStartTimeOptions(DataRow courtRow)
        {
            TimeSpan openingHour = GetCourtTimeValue(courtRow, "OpeningHour", DateTime.Today.AddHours(6)).TimeOfDay;
            TimeSpan closingHour = GetCourtTimeValue(courtRow, "ClosingHour", DateTime.Today.AddHours(22)).TimeOfDay;

            cboguna2StartTime.SelectedIndexChanged -= cboguna2StartTime_SelectedIndexChanged;
            cboguna2StartTime.Items.Clear();
            cboguna2EndTime.Items.Clear();

            foreach (string hourText in BuildHourOptions(openingHour, closingHour, includeEndHour: false))
            {
                cboguna2StartTime.Items.Add(hourText);
            }

            cboguna2StartTime.SelectedIndex = -1;
            cboguna2EndTime.SelectedIndex = -1;
            cboguna2StartTime.SelectedIndexChanged += cboguna2StartTime_SelectedIndexChanged;
        }

        private void LoadSelectedReservationEndTimeOptions()
        {
            cboguna2EndTime.Items.Clear();
            cboguna2EndTime.SelectedIndex = -1;

            if (cboguna2Court.SelectedItem is not CourtOption selectedCourt || cboguna2StartTime.SelectedItem == null)
            {
                return;
            }

            DataTable courtDetails = courtManager.GetCourtDetails(selectedCourt.CourtID);
            if (courtDetails.Rows.Count == 0)
            {
                return;
            }

            DataRow courtRow = courtDetails.Rows[0];
            TimeSpan closingHour = GetCourtTimeValue(courtRow, "ClosingHour", DateTime.Today.AddHours(22)).TimeOfDay;
            TimeSpan startHour = DateTime.ParseExact(
                cboguna2StartTime.SelectedItem.ToString() ?? string.Empty,
                "h tt",
                CultureInfo.InvariantCulture).TimeOfDay;

            foreach (string hourText in BuildHourOptions(startHour.Add(TimeSpan.FromHours(1)), closingHour, includeEndHour: true))
            {
                cboguna2EndTime.Items.Add(hourText);
            }
        }

        private static IEnumerable<string> BuildHourOptions(TimeSpan firstHour, TimeSpan lastHour, bool includeEndHour)
        {
            DateTime current = DateTime.Today.Add(firstHour);
            DateTime end = DateTime.Today.Add(lastHour);

            while (includeEndHour ? current <= end : current < end)
            {
                yield return current.ToString("h tt", CultureInfo.InvariantCulture);
                current = current.AddHours(1);
            }
        }

        private static string BuildCourtAddressText(DataRow courtRow)
        {
            string street = GetCourtValue(courtRow, "StreetAddress", string.Empty);
            string barangay = GetCourtValue(courtRow, "BarangayName", string.Empty);
            string city = GetCourtValue(courtRow, "CityName", string.Empty);
            string address = string.Join(", ", new[] { street, barangay, city }.Where(part => !string.IsNullOrWhiteSpace(part)));
            return string.IsNullOrWhiteSpace(address) ? "Address not set" : address;
        }


        private static string GetCourtValue(DataRow row, string columnName, string fallback)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                return fallback;
            }

            string value = row[columnName]?.ToString() ?? string.Empty;
            return string.IsNullOrWhiteSpace(value) ? fallback : value;
        }

        private static bool IsPublicCourt(DataRow row)
        {
            return GetCourtValue(row, "Accessibility", string.Empty)
                .Equals("Public", StringComparison.OrdinalIgnoreCase);
        }

        private static bool CourtRequiresPayment(DataRow row)
        {
            return row.Table.Columns.Contains("HourlyRate") &&
                   row["HourlyRate"] != DBNull.Value &&
                   Convert.ToDecimal(row["HourlyRate"], CultureInfo.CurrentCulture) > 0m;
        }

        private static bool RowHasValue(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value;
        }

        private static string GetCourtTimeText(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                return "--";
            }

            return Convert.ToDateTime(row[columnName]).ToString("h:mm tt", CultureInfo.InvariantCulture);
        }

        private static DateTime GetCourtTimeValue(DataRow row, string columnName, DateTime fallback)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                return fallback;
            }

            DateTime value = Convert.ToDateTime(row[columnName]);
            return DateTime.Today.Add(value.TimeOfDay);
        }

        private void PopulateReservationCourtInclusions(string inclusions)
        {
            ClearPanelControls(panelCourtInclusions);
            panelCourtInclusions.AutoScroll = true;

            string[] inclusionItems = inclusions
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (inclusionItems.Length == 0)
            {
                panelCourtInclusions.Controls.Add(CreatePanelMessage("No inclusions listed."));
                return;
            }

            int top = 0;
            foreach (string inclusion in inclusionItems)
            {
                Label inclusionLabel = new Label
                {
                    AutoSize = false,
                    Font = new Font("Microsoft Sans Serif", 10F),
                    ForeColor = ArenaInk,
                    Location = new Point(0, top),
                    Size = new Size(panelCourtInclusions.ClientSize.Width - 20, 28),
                    Text = $"- {inclusion}",
                    TextAlign = ContentAlignment.MiddleLeft
                };

                panelCourtInclusions.Controls.Add(inclusionLabel);
                top += 30;
            }
        }

        private void PopulateReservationCourtImages(int courtId)
        {
            ClearPanelControls(panelImages);
            panelImages.AutoScroll = true;
            List<CourtPhoto> photos = courtPhotoManager.GetPhotosForCourt(courtId)
                .Where(photo => File.Exists(ResolveCourtPhotoPath(photo.PhotoPath)))
                .ToList();

            if (photos.Count == 0)
            {
                panelImages.Controls.Add(CreatePanelMessage("No court photos yet."));
                return;
            }

            int thumbnailIndex = 0;
            foreach (CourtPhoto photo in photos)
            {
                int thumbnailWidth = Math.Max(208, (panelImages.ClientSize.Width - 36) / 2);
                int thumbnailHeight = 190;
                PictureBox pictureBox = new PictureBox
                {
                    BorderStyle = BorderStyle.FixedSingle,
                    Image = LoadImageWithoutLocking(ResolveCourtPhotoPath(photo.PhotoPath)),
                    Location = new Point(12 + (thumbnailIndex % 2 * (thumbnailWidth + 12)), 12 + (thumbnailIndex / 2 * (thumbnailHeight + 12))),
                    Size = new Size(thumbnailWidth, thumbnailHeight),
                    SizeMode = PictureBoxSizeMode.Zoom
                };

                panelImages.Controls.Add(pictureBox);
                thumbnailIndex++;
            }
        }

        private Label CreatePanelMessage(string text)
        {
            return new Label
            {
                AutoSize = false,
                Font = new Font("Microsoft Sans Serif", 10F),
                ForeColor = ArenaSlate,
                Size = new Size(Math.Max(120, panelCourtInclusions.ClientSize.Width - 8), 44),
                Text = text,
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        private void ResetReservationCourtDetails()
        {
            lblCourtName.Text = "Court Name";
            lblCourtType.Text = "Court Type:";
            lblCourtAddress.Text = "Select a court to view details.";
            lblCourtHours.Text = "--";
            lblCourtRate.Text = "Rate not set";
            lblCourtAccessibility.Text = "Accessibility not set";
            lblPhone.Text = "Owner phone";
            cboguna2StartTime.Items.Clear();
            cboguna2EndTime.Items.Clear();
            ClearPanelControls(panelCourtInclusions);
            ClearPanelControls(panelImages);
            selectedReservationCourtOwnerId = null;
            SetReservationPaymentControls(false);
            if (panelCourtDetails.Controls["btnMessageCourtOwner"] is Button messageButton)
            {
                messageButton.Enabled = false;
            }
        }

        private void EnsureCourtOwnerMessageButton()
        {
            if (panelCourtDetails.Controls["btnMessageCourtOwner"] is not Button messageButton)
            {
                messageButton = new Button
                {
                    Name = "btnMessageCourtOwner",
                    Anchor = AnchorStyles.Right | AnchorStyles.Bottom,
                    BackColor = TurfGreen,
                    FlatStyle = FlatStyle.Flat,
                    Font = SectionFont,
                    ForeColor = Color.White,
                    Size = new Size(160, 38),
                    Text = "Message Owner"
                };
                messageButton.FlatAppearance.BorderSize = 0;
                messageButton.Click += MessageCourtOwner_Click;
                panelCourtDetails.Controls.Add(messageButton);
            }

            messageButton.Location = new Point(
                Math.Max(16, panelCourtDetails.ClientSize.Width - messageButton.Width - 18),
                Math.Max(16, panelCourtDetails.ClientSize.Height - messageButton.Height - 18));
            messageButton.Enabled = IsClient && selectedReservationCourtOwnerId.HasValue;
            messageButton.Visible = IsClient;
            messageButton.BringToFront();
        }

        private void MessageCourtOwner_Click(object? sender, EventArgs e)
        {
            if (!selectedReservationCourtOwnerId.HasValue)
            {
                return;
            }

            OpenMessagesWithContact(selectedReservationCourtOwnerId.Value, "Ask about this court or reservation here.");
        }

        private CourtPhoto? GetFirstExistingCourtPhoto(int courtId)
        {
            return courtPhotoManager.GetPhotosForCourt(courtId)
                .FirstOrDefault(photo => File.Exists(ResolveCourtPhotoPath(photo.PhotoPath)));
        }

        private static void ClearPanelControls(Control parent)
        {
            foreach (Control control in parent.Controls.Cast<Control>().ToList())
            {
                if (control is PictureBox pictureBox)
                {
                    pictureBox.Image?.Dispose();
                    pictureBox.Image = null;
                }

                control.Dispose();
            }

            parent.Controls.Clear();
        }

        private void LoadEventCourts()
        {
            if (!IsCourtAdmin || !currentUserId.HasValue)
            {
                return;
            }

            List<CourtOption> courts = courtManager.GetCourtsForOwner(currentUserId.Value);
            EventCourtCombo.DataSource = null;
            EventCourtCombo.DataSource = courts;
            EventCourtCombo.DisplayMember = nameof(CourtOption.CourtName);
            EventCourtCombo.ValueMember = nameof(CourtOption.CourtID);

            if (courts.Count == 0)
            {
                label15.ForeColor = Color.Firebrick;
                label15.Text = "Create a court under your account before scheduling an event.";
            }
        }

        private void btnCreateReservation_Click_1(object sender, EventArgs e)
        {
            if (!IsClient)
            {
                lblCreateMessage.ForeColor = Color.Firebrick;
                lblCreateMessage.Text = "Only clients can create reservations.";
                return;
            }

            lblCreateMessage.ForeColor = Color.Firebrick;
            lblCreateMessage.Text = string.Empty;

            string reservistName = GetReservistNameInputText();
            if (string.IsNullOrWhiteSpace(reservistName))
            {
                lblCreateMessage.Text = "Enter the reservist's name.";
                return;
            }

            if (cboguna2StartTime.SelectedItem == null || cboguna2EndTime.SelectedItem == null)
            {
                lblCreateMessage.Text = "Select both start and end times.";
                return;
            }

            if (cboguna2Court.SelectedItem is not CourtOption selectedCourt)
            {
                lblCreateMessage.Text = "Select a court.";
                return;
            }

            DateTime reservationDate = guna2dtpReservationDate.Value.Date;
            DateTime startTime = BuildReservationTime(reservationDate, cboguna2StartTime.SelectedItem.ToString());
            DateTime endTime = BuildReservationTime(reservationDate, cboguna2EndTime.SelectedItem.ToString());

            if (startTime >= endTime)
            {
                lblCreateMessage.Text = "End time must be later than the start time.";
                return;
            }

            if (startTime <= DateTime.Now.AddHours(24))
            {
                lblCreateMessage.Text = "Reservations must be scheduled more than 24 hours in advance.";
                return;
            }

            DataTable courtDetails = courtManager.GetCourtDetails(selectedCourt.CourtID);
            if (courtDetails.Rows.Count == 0 || !IsWithinCourtHours(courtDetails.Rows[0], startTime, endTime))
            {
                lblCreateMessage.Text = "Select a time within the selected court's operating hours.";
                return;
            }

            if (reservationManager.HasConflict(selectedCourt.CourtID, reservationDate, startTime, endTime))
            {
                lblCreateMessage.Text = "That court already has a reservation in the selected time slot.";
                return;
            }

            DataRow courtRow = courtDetails.Rows[0];
            bool isPublicCourt = IsPublicCourt(courtRow);
            bool requiresPayment = CourtRequiresPayment(courtRow) || !isPublicCourt;
            decimal amountDue = requiresPayment ? CalculateReservationAmount(courtRow, startTime, endTime) : 0m;
            string paymentMode = requiresPayment ? cbxPaymentMode.SelectedItem?.ToString() ?? string.Empty : "Public";

            if (requiresPayment && cbxPaymentMode.SelectedItem == null)
            {
                lblCreateMessage.Text = "Select a payment mode.";
                return;
            }

            if (paymentMode.Equals("Cash", StringComparison.OrdinalIgnoreCase))
            {
                ModernConfirmDialog.ShowMessage(
                    this,
                    "Cash Payment",
                    $"Please prepare {FormatReservationAmount(amountDue)} when you pay at the court.");
            }
            else if (paymentMode.Equals("Cashless", StringComparison.OrdinalIgnoreCase))
            {
                string qrCodePath = GetCourtValue(courtRow, "QrCodePath", string.Empty);
                if (string.IsNullOrWhiteSpace(qrCodePath) || !File.Exists(ResolveCourtPhotoPath(qrCodePath)))
                {
                    lblCreateMessage.Text = "This court does not allow cashless payment because no QR code is available.";
                    return;
                }

                if (!ShowCashlessPaymentDialog(qrCodePath, amountDue))
                {
                    lblCreateMessage.Text = "Cashless payment was not completed.";
                    return;
                }

                ModernConfirmDialog.ShowMessage(
                    this,
                    "Cashless Payment",
                    "Payment successful.");
            }
            else if (requiresPayment)
            {
                lblCreateMessage.Text = "Select cash or cashless payment.";
                return;
            }

            bool created = reservationManager.CreateReservation(
                reservistName,
                reservationDate,
                startTime,
                endTime,
                selectedCourt.CourtID,
                currentUserId,
                paymentMode,
                amountDue);

            if (!created)
            {
                lblCreateMessage.Text = "Reservation could not be created.";
                return;
            }

            lblCreateMessage.ForeColor = Color.ForestGreen;
            lblCreateMessage.Text = requiresPayment
                ? $"Reservation booked. Amount due: {FormatReservationAmount(amountDue)}"
                : "Reservation booked. No payment required.";
            ModernConfirmDialog.ShowMessage(
                this,
                "Reservation",
                requiresPayment
                    ? $"Reservation booked.\r\nAmount due: {FormatReservationAmount(amountDue)}"
                    : "Reservation booked.\r\nNo payment required.");
            ResetCreateReservationForm();
            LoadMyReservations();
            LoadManageReservations();
            LoadMessages();
            LoadDashboardWeek();
            LoadOwnerEvents();
            LoadReports();
            if (tabMyReservations.Parent != null)
            {
                tabMain.SelectedTab = tabMyReservations;
                pnlMyReservationsScroll.VerticalScroll.Value = 0;
            }
        }

        private static decimal CalculateReservationAmount(DataRow courtRow, DateTime startTime, DateTime endTime)
        {
            if (!courtRow.Table.Columns.Contains("HourlyRate") || courtRow["HourlyRate"] == DBNull.Value)
            {
                return 0m;
            }

            decimal hourlyRate = Convert.ToDecimal(courtRow["HourlyRate"], CultureInfo.CurrentCulture);
            decimal hours = Convert.ToDecimal(Math.Max(0d, (endTime - startTime).TotalHours));
            return hourlyRate * hours;
        }

        private static string FormatReservationAmount(decimal amount)
        {
            return $"PHP {amount:N2}";
        }

        private bool ShowCashlessPaymentDialog(string qrCodePath, decimal amountDue)
        {
            using Form paymentForm = new Form
            {
                Text = "Cashless Payment",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ClientSize = new Size(360, 470)
            };

            Label amountLabel = new Label
            {
                AutoSize = false,
                Location = new Point(24, 18),
                Size = new Size(312, 34),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TurfGreenDark,
                Text = $"Amount Due: {FormatReservationAmount(amountDue)}"
            };

            PictureBox qrPicture = new PictureBox
            {
                Size = new Size(260, 260),
                Location = new Point(50, 64),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };

            qrPicture.Image = LoadImageWithoutLocking(ResolveCourtPhotoPath(qrCodePath));

            Button doneButton = new Button
            {
                Text = "Done",
                Size = new Size(120, 42),
                Location = new Point(120, 380),
                DialogResult = DialogResult.OK
            };

            paymentForm.Controls.Add(amountLabel);
            paymentForm.Controls.Add(qrPicture);
            paymentForm.Controls.Add(doneButton);
            paymentForm.AcceptButton = doneButton;

            return paymentForm.ShowDialog(this) == DialogResult.OK;
        }

        private void ConfigureEventRegistrationTab()
        {
            ClearPanelControls(tabEventsRegistration);
            tabEventsRegistration.BackColor = ArenaSurface;

            pnlEventRegistrationScroll = new Panel
            {
                AutoScroll = true,
                BackColor = ArenaSurface,
                Dock = DockStyle.Fill
            };
            tabEventsRegistration.Controls.Add(pnlEventRegistrationScroll);

            Panel formPanel = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(Math.Max(24, (tabEventsRegistration.ClientSize.Width - 1120) / 2), 48),
                Size = new Size(1120, 860)
            };
            pnlEventRegistrationScroll.Controls.Add(formPanel);

            lblEventRegistrationTitle = new Label
            {
                AutoSize = false,
                Font = new Font("Bahnschrift SemiBold", 20F, FontStyle.Bold),
                ForeColor = TurfGreenDark,
                Location = new Point(42, 34),
                Size = new Size(1036, 48),
                Text = "Select an event from the dashboard"
            };

            pbxEventRegistrationPhoto = new PictureBox
            {
                BackColor = Color.FromArgb(250, 251, 247),
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(42, 96),
                Size = new Size(500, 500),
                SizeMode = PictureBoxSizeMode.Zoom
            };

            lblEventRegistrationDetails = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 11F),
                ForeColor = ArenaInk,
                Location = new Point(570, 96),
                Size = new Size(508, 500),
                Text = "Event details will appear here."
            };

            Label participantLabel = new Label
            {
                AutoSize = true,
                Font = SectionFont,
                ForeColor = ArenaInk,
                Location = new Point(42, 626),
                Text = "Participant Name"
            };

            txtEventParticipantName = new TextBox
            {
                Font = new Font("Segoe UI", 12F),
                Location = new Point(42, 658),
                Size = new Size(500, 34)
            };

            Label paymentLabel = new Label
            {
                AutoSize = true,
                Font = SectionFont,
                ForeColor = ArenaInk,
                Location = new Point(570, 626),
                Text = "Mode of Payment"
            };

            cbxEventPaymentMode = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 12F),
                Location = new Point(570, 658),
                Size = new Size(508, 36)
            };
            cbxEventPaymentMode.Items.AddRange(new object[] { "Cash", "Cashless" });

            Button registerButton = new Button
            {
                BackColor = CourtOrange,
                FlatStyle = FlatStyle.Flat,
                Font = SectionFont,
                ForeColor = Color.White,
                Location = new Point(42, 724),
                Size = new Size(1036, 44),
                Text = "Register for Event"
            };
            registerButton.FlatAppearance.BorderSize = 0;
            registerButton.Click += btnRegisterForEvent_Click;

            lblEventRegistrationMessage = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.Firebrick,
                Location = new Point(42, 776),
                Size = new Size(1036, 34),
                TextAlign = ContentAlignment.MiddleCenter
            };

            formPanel.Controls.Add(lblEventRegistrationTitle);
            formPanel.Controls.Add(pbxEventRegistrationPhoto);
            formPanel.Controls.Add(lblEventRegistrationDetails);
            formPanel.Controls.Add(participantLabel);
            formPanel.Controls.Add(txtEventParticipantName);
            formPanel.Controls.Add(paymentLabel);
            formPanel.Controls.Add(cbxEventPaymentMode);
            formPanel.Controls.Add(registerButton);
            formPanel.Controls.Add(lblEventRegistrationMessage);
            pnlEventRegistrationScroll.AutoScrollMinSize = new Size(0, formPanel.Bottom + 50);
        }

        private void LoadEventRegistrationDetails(int eventId)
        {
            DataTable events = eventManager.GetEventDetails(eventId);
            if (events.Rows.Count == 0)
            {
                selectedRegistrationEventId = null;
                if (lblEventRegistrationMessage != null)
                {
                    lblEventRegistrationMessage.ForeColor = Color.Firebrick;
                    lblEventRegistrationMessage.Text = "Event was not found.";
                }

                return;
            }

            selectedRegistrationEventId = eventId;
            DataRow row = events.Rows[0];
            DateTime startDate = Convert.ToDateTime(row["EventDate"]).Date;
            DateTime endDate = row.Table.Columns.Contains("EndDate") && row["EndDate"] != DBNull.Value
                ? Convert.ToDateTime(row["EndDate"]).Date
                : startDate;
            DateTime startTime = Convert.ToDateTime(row["StartTime"]);
            DateTime endTime = Convert.ToDateTime(row["EndTime"]);
            decimal registrationFee = row.Table.Columns.Contains("RegistrationFee") && row["RegistrationFee"] != DBNull.Value
                ? Convert.ToDecimal(row["RegistrationFee"], CultureInfo.CurrentCulture)
                : 0m;

            if (lblEventRegistrationTitle != null)
            {
                lblEventRegistrationTitle.Text = row["EventName"]?.ToString() ?? "Event";
            }

            if (pbxEventRegistrationPhoto != null)
            {
                pbxEventRegistrationPhoto.Image?.Dispose();
                pbxEventRegistrationPhoto.Image = null;
                string imagePath = GetEventPhotoPath(eventId);
                if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
                {
                    pbxEventRegistrationPhoto.Image = LoadImageWithoutLocking(imagePath);
                }
            }

            if (lblEventRegistrationDetails != null)
            {
                lblEventRegistrationDetails.Text = $"Court: {row["CourtName"]}\r\n" +
                                                   $"Type: {row["CourtType"]}\r\n" +
                                                   $"Dates: {FormatEventDateRange(startDate, endDate)}\r\n" +
                                                   $"Hours: {startTime:h tt} - {endTime:h tt}\r\n" +
                                                   $"Registration Fee: {FormatReservationAmount(registrationFee)}\r\n" +
                                                   $"Description: {GetEventDescription(row)}";
            }

            if (txtEventParticipantName != null)
            {
                txtEventParticipantName.Text = currentUsername;
            }

            if (cbxEventPaymentMode != null)
            {
                cbxEventPaymentMode.SelectedIndex = -1;
            }

            if (lblEventRegistrationMessage != null)
            {
                lblEventRegistrationMessage.Text = string.Empty;
            }
        }

        private void btnRegisterForEvent_Click(object? sender, EventArgs e)
        {
            if (!IsClient || !currentUserId.HasValue)
            {
                SetEventRegistrationMessage("Only clients can register for events.", false);
                return;
            }

            if (!selectedRegistrationEventId.HasValue)
            {
                SetEventRegistrationMessage("Select an event from the dashboard first.", false);
                return;
            }

            string participantName = txtEventParticipantName?.Text.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(participantName))
            {
                SetEventRegistrationMessage("Enter the participant's name.", false);
                return;
            }

            if (cbxEventPaymentMode?.SelectedItem == null)
            {
                SetEventRegistrationMessage("Select a payment mode.", false);
                return;
            }

            DataTable events = eventManager.GetEventDetails(selectedRegistrationEventId.Value);
            if (events.Rows.Count == 0)
            {
                SetEventRegistrationMessage("Event was not found.", false);
                return;
            }

            DataRow row = events.Rows[0];
            decimal registrationFee = row.Table.Columns.Contains("RegistrationFee") && row["RegistrationFee"] != DBNull.Value
                ? Convert.ToDecimal(row["RegistrationFee"], CultureInfo.CurrentCulture)
                : 0m;
            string paymentMode = cbxEventPaymentMode.SelectedItem.ToString() ?? string.Empty;

            if (paymentMode.Equals("Cash", StringComparison.OrdinalIgnoreCase))
            {
                ModernConfirmDialog.ShowMessage(
                    this,
                    "Cash Payment",
                    $"Please prepare {FormatReservationAmount(registrationFee)} when you pay at the court.");
            }
            else if (paymentMode.Equals("Cashless", StringComparison.OrdinalIgnoreCase))
            {
                string qrCodePath = GetCourtValue(row, "QrCodePath", string.Empty);
                if (string.IsNullOrWhiteSpace(qrCodePath) || !File.Exists(ResolveCourtPhotoPath(qrCodePath)))
                {
                    SetEventRegistrationMessage("This court does not allow cashless payment because no QR code is available.", false);
                    return;
                }

                if (!ShowCashlessPaymentDialog(qrCodePath, registrationFee))
                {
                    SetEventRegistrationMessage("Cashless payment was not completed.", false);
                    return;
                }

                ModernConfirmDialog.ShowMessage(
                    this,
                    "Cashless Payment",
                    "Payment successful.");
            }
            else
            {
                SetEventRegistrationMessage("Select cash or cashless payment.", false);
                return;
            }

            if (!eventManager.RegisterParticipant(selectedRegistrationEventId.Value, participantName, currentUserId, paymentMode, registrationFee))
            {
                SetEventRegistrationMessage("Event registration could not be completed.", false);
                return;
            }

            SetEventRegistrationMessage("Event registration completed.", true);
            ModernConfirmDialog.ShowMessage(this, "Event Registration", "Event registration completed.");
            LoadMyReservations();
            LoadDashboardWeek();
            LoadOwnerEvents();
            LoadBrowseCourts();
        }

        private void SetEventRegistrationMessage(string message, bool success)
        {
            if (lblEventRegistrationMessage == null)
            {
                return;
            }

            lblEventRegistrationMessage.ForeColor = success ? Color.ForestGreen : Color.Firebrick;
            lblEventRegistrationMessage.Text = message;
        }

        private void btnCreateEvent_Click(object? sender, EventArgs e)
        {
            if (!IsCourtAdmin || !currentUserId.HasValue)
            {
                return;
            }

            label15.ForeColor = Color.Firebrick;
            label15.Text = string.Empty;

            string eventName = EventNameTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(eventName))
            {
                label15.Text = "Enter an event name.";
                return;
            }

            if (EventCourtCombo.SelectedItem is not CourtOption selectedCourt)
            {
                label15.Text = "Select one of your courts.";
                return;
            }

            if (EventStartTimeCombo.SelectedItem == null || EventEndTimeCombo.SelectedItem == null)
            {
                label15.Text = "Select both start and end times.";
                return;
            }

            DateTime startDate = EventDatePicker.Value.Date;
            DateTime endDate = EventEndDatePicker.Value.Date;
            DateTime startTime = BuildReservationTime(startDate, EventStartTimeCombo.SelectedItem.ToString());
            DateTime endTime = BuildReservationTime(startDate, EventEndTimeCombo.SelectedItem.ToString());

            if (startDate <= DateTime.Today.AddDays(1))
            {
                label15.Text = "Start date must be at least 2 days from today.";
                return;
            }

            if (endDate < startDate)
            {
                label15.Text = "End date must be on or after the start date.";
                return;
            }

            if (startTime >= endTime)
            {
                label15.Text = "End time must be later than the start time.";
                return;
            }

            if (!decimal.TryParse(tbxRegistrationFee.Text.Trim(), NumberStyles.Currency, CultureInfo.CurrentCulture, out decimal registrationFee) || registrationFee < 0m)
            {
                label15.Text = "Enter a valid registration fee.";
                return;
            }

            if (eventManager.HasConflict(selectedCourt.CourtID, startDate, endDate, startTime, endTime))
            {
                label15.Text = "That court already has a reservation or event in the selected time slot.";
                return;
            }

            bool created = eventManager.CreateEvent(
                eventName,
                startDate,
                endDate,
                startTime,
                endTime,
                selectedCourt.CourtID,
                currentUserId.Value,
                txtEventDescription.Text,
                registrationFee);

            if (!created)
            {
                label15.Text = "Event could not be created.";
                return;
            }

            label15.ForeColor = Color.ForestGreen;
            label15.Text = "Event created successfully. The time block now appears on the dashboard.";
            ResetCreateEventForm();
            LoadDashboardWeek();
            LoadOwnerEvents();
        }

        private static DateTime BuildReservationTime(DateTime reservationDate, string? selectedHour)
        {
            DateTime parsedHour = DateTime.ParseExact(selectedHour ?? string.Empty, "h tt", CultureInfo.InvariantCulture);
            return reservationDate.Date.Add(parsedHour.TimeOfDay);
        }

        private static bool IsWithinCourtHours(DataRow courtRow, DateTime startTime, DateTime endTime)
        {
            TimeSpan openingHour = GetCourtTimeValue(courtRow, "OpeningHour", DateTime.Today.AddHours(6)).TimeOfDay;
            TimeSpan closingHour = GetCourtTimeValue(courtRow, "ClosingHour", DateTime.Today.AddHours(22)).TimeOfDay;

            return startTime.TimeOfDay >= openingHour
                && startTime.TimeOfDay < closingHour
                && endTime.TimeOfDay > startTime.TimeOfDay
                && endTime.TimeOfDay <= closingHour;
        }

        private void ResetCreateReservationForm()
        {
            SetReservistNameInputText(currentUsername);
            guna2dtpReservationDate.Value = DateTime.Today;
            cboguna2StartTime.SelectedIndex = -1;
            cboguna2EndTime.SelectedIndex = -1;
            cboguna2Court.SelectedIndex = cboguna2Court.Items.Count > 0 ? 0 : -1;
            cbxPaymentMode.SelectedIndex = -1;
            ResetCreateEventForm();
        }

        private void ResetCreateEventForm()
        {
            EventNameTextBox.Clear();
            txtEventDescription.Clear();
            ConfigureEventDatePickers();
            EventDatePicker.Value = EventDatePicker.MinDate;
            EventEndDatePicker.Value = EventDatePicker.Value.Date;
            EventCourtCombo.SelectedIndex = EventCourtCombo.Items.Count > 0 ? 0 : -1;
            EventStartTimeCombo.SelectedIndex = -1;
            EventEndTimeCombo.SelectedIndex = -1;
            EventEndTimeCombo.Items.Clear();
            tbxRegistrationFee.Clear();
            label15.Text = string.Empty;
        }

        private void ConfigureEventDatePickers()
        {
            DateTime minimumStartDate = DateTime.Today.AddDays(2);
            EventDatePicker.MinDate = minimumStartDate;
            EventEndDatePicker.MinDate = EventDatePicker.Value.Date < minimumStartDate ? minimumStartDate : EventDatePicker.Value.Date;

            if (EventDatePicker.Value.Date < minimumStartDate)
            {
                EventDatePicker.Value = minimumStartDate;
            }

            if (EventEndDatePicker.Value.Date < EventDatePicker.Value.Date)
            {
                EventEndDatePicker.Value = EventDatePicker.Value.Date;
            }

            EventDatePicker.ValueChanged -= EventDatePicker_ValueChanged;
            EventDatePicker.ValueChanged += EventDatePicker_ValueChanged;
        }

        private void EventDatePicker_ValueChanged(object? sender, EventArgs e)
        {
            DateTime startDate = EventDatePicker.Value.Date;
            EventEndDatePicker.MinDate = startDate;

            if (EventEndDatePicker.Value.Date < startDate)
            {
                EventEndDatePicker.Value = startDate;
            }
        }

        private void LoadOwnerEvents()
        {
            panelEvents.Controls.Clear();
            panelEvents.AutoScroll = true;
            panelEvents.BackColor = ArenaCard;
            selectedOwnerEventId = null;
            selectedOwnerEventStatus = string.Empty;
            selectedOwnerEventCard = null;

            Label title = new Label
            {
                AutoSize = false,
                Location = new Point(28, 24),
                Size = new Size(Math.Max(600, panelEvents.Width - 56), 34),
                Font = new Font("Bahnschrift SemiBold", 16F, FontStyle.Bold),
                ForeColor = TurfGreenDark,
                Text = "Created Events"
            };
            panelEvents.Controls.Add(title);

            FlowLayoutPanel eventList = new FlowLayoutPanel
            {
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Location = new Point(28, 76),
                Size = new Size(Math.Max(700, panelEvents.Width - 56), Math.Max(640, panelEvents.Height - 178)),
                BackColor = ArenaCard,
                Padding = new Padding(0, 0, 10, 0)
            };
            panelEvents.Controls.Add(eventList);
            AddOwnerEventActionButtons();

            if (!IsCourtAdmin || !currentUserId.HasValue)
            {
                eventList.Controls.Add(CreateEventEmptyState("Created events are available only for court owner accounts."));
                return;
            }

            DataTable events = eventManager.GetEventsForOwner(currentUserId.Value);
            if (events.Rows.Count == 0)
            {
                eventList.Controls.Add(CreateEventEmptyState("No events created yet."));
                return;
            }

            foreach (DataRow row in events.Rows)
            {
                eventList.Controls.Add(CreateOwnerEventCard(row, eventList.Width - 24));
            }
        }

        private void AddOwnerEventActionButtons()
        {
            btnCancelOwnerEvent = new Button
            {
                Text = "Cancel Event",
                Size = new Size(150, 42),
                Location = new Point(Math.Max(28, panelEvents.Width - 330), Math.Max(820, panelEvents.Height - 62)),
                BackColor = CourtOrange,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = SectionFont,
                Enabled = false
            };
            btnCancelOwnerEvent.FlatAppearance.BorderSize = 0;
            btnCancelOwnerEvent.Click += btnCancelOwnerEvent_Click;

            btnDeleteOwnerEvent = new Button
            {
                Text = "Delete Event",
                Size = new Size(150, 42),
                Location = new Point(Math.Max(188, panelEvents.Width - 170), Math.Max(820, panelEvents.Height - 62)),
                BackColor = ArenaSlate,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = SectionFont,
                Enabled = false
            };
            btnDeleteOwnerEvent.FlatAppearance.BorderSize = 0;
            btnDeleteOwnerEvent.Click += btnDeleteOwnerEvent_Click;

            panelEvents.Controls.Add(btnCancelOwnerEvent);
            panelEvents.Controls.Add(btnDeleteOwnerEvent);
            btnCancelOwnerEvent.BringToFront();
            btnDeleteOwnerEvent.BringToFront();
        }

        private Control CreateEventEmptyState(string message)
        {
            return new Label
            {
                AutoSize = false,
                Width = Math.Max(600, panelEvents.Width - 96),
                Height = 70,
                Font = BodyFont,
                ForeColor = ArenaSlate,
                Text = message,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private Control CreateOwnerEventCard(DataRow row, int cardWidth)
        {
            int eventId = Convert.ToInt32(row["EventID"]);
            DateTime startDate = Convert.ToDateTime(row["EventDate"]).Date;
            DateTime endDate = row.Table.Columns.Contains("EndDate") && row["EndDate"] != DBNull.Value
                ? Convert.ToDateTime(row["EndDate"]).Date
                : startDate;
            DateTime startTime = Convert.ToDateTime(row["StartTime"]);
            DateTime endTime = Convert.ToDateTime(row["EndTime"]);
            decimal registrationFee = row.Table.Columns.Contains("RegistrationFee") && row["RegistrationFee"] != DBNull.Value
                ? Convert.ToDecimal(row["RegistrationFee"], CultureInfo.CurrentCulture)
                : 0m;
            string status = row.Table.Columns.Contains("Status") ? row["Status"]?.ToString() ?? "Active" : "Active";
            bool isCanceled = status.Equals("Canceled", StringComparison.OrdinalIgnoreCase);
            bool isFinished = endDate.Date.Add(endTime.TimeOfDay) < DateTime.Now;

            Panel card = new Panel
            {
                Width = Math.Max(680, cardWidth),
                Height = 292,
                Margin = new Padding(0, 0, 0, 14),
                Padding = new Padding(18),
                BackColor = isCanceled
                    ? Color.FromArgb(255, 224, 178)
                    : isFinished
                        ? Color.FromArgb(232, 234, 237)
                        : Color.FromArgb(244, 248, 240),
                Tag = (EventID: eventId, Status: status)
            };
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Click += OwnerEventCard_Click;

            Label eventName = new Label
            {
                AutoSize = false,
                Location = new Point(18, 16),
                Size = new Size(Math.Max(360, card.Width - 420), 30),
                Font = new Font("Bahnschrift SemiBold", 13F, FontStyle.Bold),
                ForeColor = ArenaInk,
                Text = row["EventName"]?.ToString() ?? "Event"
            };

            Label details = new Label
            {
                AutoSize = false,
                Location = new Point(18, 52),
                Size = new Size(Math.Max(360, card.Width - 420), 120),
                Font = new Font("Segoe UI", 10F),
                ForeColor = ArenaInk,
                Text = $"Court: {row["CourtName"]}\r\n" +
                       $"Description: {GetEventDescription(row)}\r\n" +
                       $"Dates: {FormatEventDateRange(startDate, endDate)}\r\n" +
                       $"Hours: {startTime:h tt} - {endTime:h tt}\r\n" +
                       $"Registration Fee: {FormatReservationAmount(registrationFee)}"
            };

            Panel participantsPanel = new Panel
            {
                Location = new Point(card.Width - 360, 18),
                Size = new Size(330, 124),
                BackColor = Color.White
            };

            DataTable participantsTable = eventManager.GetParticipantsForEvent(eventId);

            Label participantsTitle = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 34,
                Padding = new Padding(12, 7, 12, 0),
                Font = new Font("Bahnschrift SemiBold", 10F, FontStyle.Bold),
                ForeColor = TurfGreenDark,
                Text = $"Participants ({participantsTable.Rows.Count} registered)"
            };

            Label participants = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 4, 12, 12),
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = ArenaSlate,
                Text = BuildEventParticipantsText(participantsTable)
            };

            participantsPanel.Controls.Add(participants);
            participantsPanel.Controls.Add(participantsTitle);
            Panel eventPhotoPanel = CreateEventPhotoPanel(eventId, card.Width - 36);
            eventPhotoPanel.Location = new Point(18, 188);

            card.Controls.Add(participantsPanel);
            card.Controls.Add(eventPhotoPanel);
            card.Controls.Add(details);
            card.Controls.Add(eventName);
            foreach (Control child in card.Controls)
            {
                if (child != eventPhotoPanel)
                {
                    child.Click += OwnerEventCard_Click;
                }
            }
            return card;
        }

        private Panel CreateEventPhotoPanel(int eventId, int panelWidth)
        {
            Panel photoPanel = new Panel
            {
                Size = new Size(Math.Max(600, panelWidth), 78),
                BackColor = Color.FromArgb(250, 251, 247)
            };

            DataRow? photo = GetExistingEventPhoto(eventId);
            string photoPath = photo?["PhotoPath"]?.ToString() ?? string.Empty;
            string imagePath = string.IsNullOrWhiteSpace(photoPath) ? string.Empty : ResolveEventPhotoPath(photoPath);
            bool hasPhoto = !string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath);

            PictureBox pictureBox = new PictureBox
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Image = hasPhoto ? LoadImageWithoutLocking(imagePath) : null,
                Location = new Point(10, 9),
                Size = new Size(82, 60),
                SizeMode = PictureBoxSizeMode.Zoom
            };
            photoPanel.Controls.Add(pictureBox);

            Label photoLabel = new Label
            {
                AutoSize = false,
                Location = new Point(104, 10),
                Size = new Size(Math.Max(240, photoPanel.Width - 450), 56),
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = ArenaSlate,
                Text = hasPhoto ? "Event picture added." : "No event picture yet.",
                TextAlign = ContentAlignment.MiddleLeft
            };
            photoPanel.Controls.Add(photoLabel);

            Button addOrUpdateButton = new Button
            {
                Text = hasPhoto ? "Update Photo" : "Add Photo",
                Location = new Point(photoPanel.Width - 250, 19),
                Size = new Size(116, 34),
                BackColor = TurfGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Tag = eventId
            };
            addOrUpdateButton.FlatAppearance.BorderSize = 0;
            addOrUpdateButton.Click += AddOrUpdateEventPhotoButton_Click;
            photoPanel.Controls.Add(addOrUpdateButton);

            Button removeButton = new Button
            {
                Text = "Remove",
                Location = new Point(photoPanel.Width - 126, 19),
                Size = new Size(104, 34),
                BackColor = hasPhoto ? Color.Firebrick : ArenaSlate,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Enabled = hasPhoto,
                Tag = eventId
            };
            removeButton.FlatAppearance.BorderSize = 0;
            removeButton.Click += RemoveEventPhotoButton_Click;
            photoPanel.Controls.Add(removeButton);

            return photoPanel;
        }

        private void AddOrUpdateEventPhotoButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button button || button.Tag is not int eventId)
            {
                return;
            }

            using OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
                Multiselect = false,
                Title = "Choose event photo"
            };

            if (openFileDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            string eventPhotoDirectory = Path.Combine(GetEventPhotoRootDirectory(), eventId.ToString(CultureInfo.InvariantCulture));
            Directory.CreateDirectory(eventPhotoDirectory);

            DataRow? oldPhoto = GetExistingEventPhoto(eventId);
            string oldPhotoPath = oldPhoto?["PhotoPath"]?.ToString() ?? string.Empty;
            string extension = Path.GetExtension(openFileDialog.FileName);
            string fileName = $"{Guid.NewGuid():N}{extension}";
            string destinationPath = Path.Combine(eventPhotoDirectory, fileName);
            File.Copy(openFileDialog.FileName, destinationPath);

            string relativePath = Path.Combine("images", "events", eventId.ToString(CultureInfo.InvariantCulture), fileName);
            if (!eventManager.SetEventPhoto(eventId, relativePath))
            {
                if (File.Exists(destinationPath))
                {
                    File.Delete(destinationPath);
                }

                label15.ForeColor = Color.Firebrick;
                label15.Text = "Event photo could not be saved.";
                return;
            }

            DeleteEventPhotoFile(oldPhotoPath);
            label15.ForeColor = Color.ForestGreen;
            label15.Text = string.IsNullOrWhiteSpace(oldPhotoPath) ? "Event photo added." : "Event photo updated.";
            LoadOwnerEvents();
        }

        private void RemoveEventPhotoButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button button || button.Tag is not int eventId)
            {
                return;
            }

            DataRow? existingPhoto = GetExistingEventPhoto(eventId);
            if (existingPhoto == null)
            {
                label15.ForeColor = Color.Firebrick;
                label15.Text = "No event photo to remove.";
                return;
            }

            string photoPath = existingPhoto["PhotoPath"]?.ToString() ?? string.Empty;
            eventManager.DeleteEventPhotosForEvent(eventId);
            DeleteEventPhotoFile(photoPath);

            label15.ForeColor = Color.ForestGreen;
            label15.Text = "Event photo removed.";
            LoadOwnerEvents();
        }

        private DataRow? GetExistingEventPhoto(int eventId)
        {
            DataTable photos = eventManager.GetPhotoForEvent(eventId);
            foreach (DataRow row in photos.Rows)
            {
                string photoPath = row["PhotoPath"]?.ToString() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(photoPath) || File.Exists(ResolveEventPhotoPath(photoPath)))
                {
                    return row;
                }
            }

            return null;
        }

        private string GetEventPhotoPath(int eventId)
        {
            DataRow? photo = GetExistingEventPhoto(eventId);
            string photoPath = photo?["PhotoPath"]?.ToString() ?? string.Empty;
            return string.IsNullOrWhiteSpace(photoPath) ? string.Empty : ResolveEventPhotoPath(photoPath);
        }

        private void OwnerEventCard_Click(object? sender, EventArgs e)
        {
            Control? control = sender as Control;
            while (control != null && control.Tag is not ValueTuple<int, string>)
            {
                control = control.Parent;
            }

            if (control is not Panel card || card.Tag is not ValueTuple<int, string> eventInfo)
            {
                return;
            }

            if (selectedOwnerEventCard != null)
            {
                selectedOwnerEventCard.Padding = new Padding(18);
            }

            selectedOwnerEventCard = card;
            selectedOwnerEventId = eventInfo.Item1;
            selectedOwnerEventStatus = eventInfo.Item2;
            card.Padding = new Padding(14);
            UpdateOwnerEventButtons();
        }

        private void UpdateOwnerEventButtons()
        {
            bool hasSelection = selectedOwnerEventId.HasValue;
            bool isCanceled = selectedOwnerEventStatus.Equals("Canceled", StringComparison.OrdinalIgnoreCase);

            if (btnCancelOwnerEvent != null)
            {
                btnCancelOwnerEvent.Enabled = hasSelection && !isCanceled;
            }

            if (btnDeleteOwnerEvent != null)
            {
                btnDeleteOwnerEvent.Enabled = hasSelection && isCanceled;
            }
        }

        private void btnCancelOwnerEvent_Click(object? sender, EventArgs e)
        {
            if (!selectedOwnerEventId.HasValue || !currentUserId.HasValue)
            {
                return;
            }

            if (!ModernConfirmDialog.ShowConfirmation(this, "Cancel Event", "Cancel the selected event?", "Cancel", "Keep"))
            {
                return;
            }

            if (!eventManager.CancelEvent(selectedOwnerEventId.Value, currentUserId.Value))
            {
                label15.ForeColor = Color.Firebrick;
                label15.Text = "Selected event could not be canceled.";
                return;
            }

            label15.ForeColor = Color.ForestGreen;
            label15.Text = "Event canceled.";
            LoadOwnerEvents();
            LoadDashboardWeek();
        }

        private void btnDeleteOwnerEvent_Click(object? sender, EventArgs e)
        {
            if (!selectedOwnerEventId.HasValue || !currentUserId.HasValue)
            {
                return;
            }

            if (!selectedOwnerEventStatus.Equals("Canceled", StringComparison.OrdinalIgnoreCase))
            {
                label15.ForeColor = Color.Firebrick;
                label15.Text = "Only canceled events can be deleted.";
                return;
            }

            if (!ModernConfirmDialog.ShowDeleteConfirmation(this, $"event #{selectedOwnerEventId.Value}"))
            {
                return;
            }

            DataTable eventPhotos = eventManager.GetPhotosForEvent(selectedOwnerEventId.Value);
            if (!eventManager.DeleteEvent(selectedOwnerEventId.Value, currentUserId.Value))
            {
                label15.ForeColor = Color.Firebrick;
                label15.Text = "Selected event could not be deleted.";
                return;
            }

            foreach (DataRow row in eventPhotos.Rows)
            {
                DeleteEventPhotoFile(row["PhotoPath"]?.ToString() ?? string.Empty);
            }

            eventManager.DeleteEventPhotosForEvent(selectedOwnerEventId.Value);

            label15.ForeColor = Color.ForestGreen;
            label15.Text = "Event deleted.";
            LoadOwnerEvents();
            LoadDashboardWeek();
        }

        private static string GetEventDescription(DataRow row)
        {
            string description = row["Description"]?.ToString() ?? string.Empty;
            return string.IsNullOrWhiteSpace(description) ? "No description provided." : description;
        }

        private static string FormatEventDateRange(DateTime startDate, DateTime endDate)
        {
            return startDate == endDate
                ? startDate.ToString("MMM d, yyyy", CultureInfo.InvariantCulture)
                : $"{startDate:MMM d, yyyy} - {endDate:MMM d, yyyy}";
        }

        private static string BuildEventParticipantsText(DataTable participants)
        {
            if (participants.Rows.Count == 0)
            {
                return "No participants yet.";
            }

            return string.Join("\r\n", participants.AsEnumerable()
                .Select(row => row["ParticipantName"]?.ToString() ?? string.Empty)
                .Where(name => !string.IsNullOrWhiteSpace(name)));
        }

        private string GetReservistNameInputText()
        {
            Control? inputControl = FindReservistNameInputControl();
            return inputControl?.Text.Trim() ?? string.Empty;
        }

        private void SetReservistNameInputText(string value)
        {
            Control? inputControl = FindReservistNameInputControl();
            if (inputControl != null)
            {
                inputControl.Text = value;
            }
        }

        private Control? FindReservistNameInputControl()
        {
            if (txtReservistName != null && txtReservistName.Parent != null && txtReservistName.Visible)
            {
                return txtReservistName;
            }

            IEnumerable<Control> candidateControls = guna2ShadowPanel1.Controls
                .Cast<Control>()
                .Where(control =>
                    control != lblReservistName &&
                    control != btnCreateReservation &&
                    control != cboguna2Court &&
                    control != cboguna2StartTime &&
                    control != cboguna2EndTime &&
                    control != guna2dtpReservationDate &&
                    control.Visible &&
                    control.CanFocus &&
                    control.GetType().GetProperty("Text") != null);

            Control? namedMatch = candidateControls.FirstOrDefault(control =>
                control.Name.Contains("reserv", StringComparison.OrdinalIgnoreCase));

            if (namedMatch != null)
            {
                return namedMatch;
            }

            return candidateControls
                .Where(control => Math.Abs(control.Left - lblReservistName.Left) <= 40)
                .Where(control => control.Top >= lblReservistName.Bottom - 5 && control.Top <= lblReservistName.Bottom + 70)
                .OrderBy(control => Math.Abs(control.Top - (lblReservistName.Bottom + 5)))
                .FirstOrDefault();
        }

        private void ConfigureMyReservationsGrid()
        {
            dgvMyReservations.AutoGenerateColumns = false;
            dgvMyReservations.Columns.Clear();

            dgvMyReservations.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ReservationID",
                HeaderText = "ID",
                Width = 70
            });

            dgvMyReservations.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ReservistName",
                HeaderText = "Reservist",
                Width = 180
            });

            dgvMyReservations.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ReservationDate",
                HeaderText = "Date",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "MM/dd/yyyy" }
            });

            dgvMyReservations.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "StartTime",
                HeaderText = "Start",
                Width = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "h tt" }
            });

            dgvMyReservations.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "EndTime",
                HeaderText = "End",
                Width = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "h tt" }
            });

            dgvMyReservations.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CourtName",
                HeaderText = "Court",
                Width = 170
            });

            dgvMyReservations.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Status",
                HeaderText = "Status",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        private void ConfigureMyReservationsExperience()
        {
            pnlMyReservationsScroll.BackColor = ArenaSurface;
            pnlBookingHistory.BackColor = ArenaCard;
            pnlBookingHistory.Location = IsClient || IsCourtAdmin ? new Point(14, 1000) : pnlBookingHistory.Location;
            pnlBookingHistory.Size = IsClient || IsCourtAdmin ? new Size(900, 640) : new Size(1824, 640);
            lblBookingHistoryTitle.Font = new Font("Bahnschrift SemiBold", 15F, FontStyle.Bold);
            lblBookingHistoryTitle.ForeColor = TurfGreenDark;
            flpBookingHistory.BackColor = ArenaCard;
            flpBookingHistory.Padding = new Padding(0, 0, 8, 0);
            flpBookingHistory.FlowDirection = FlowDirection.TopDown;
            flpBookingHistory.WrapContents = false;
            flpBookingHistory.Size = IsClient || IsCourtAdmin ? new Size(852, 554) : new Size(1778, 554);

            EnsureRegistrationHistoryPanel();
            EnsureReservationAnalyticsPanel();

            btnCancelReservation.Text = IsClient || IsCourtAdmin ? "Cancel Reservation" : "Delete Selected";
        }

        private void EnsureReservationAnalyticsPanel()
        {
            if (pnlReservationAnalytics == null)
            {
                pnlReservationAnalytics = new Panel
                {
                    BackColor = ArenaCard,
                    BorderStyle = BorderStyle.FixedSingle,
                    Location = new Point(14, 1680),
                    Size = new Size(1824, 430)
                };

                Label title = new Label
                {
                    AutoSize = false,
                    Font = new Font("Bahnschrift SemiBold", 15F, FontStyle.Bold),
                    ForeColor = TurfGreenDark,
                    Location = new Point(20, 18),
                    Size = new Size(460, 32),
                    Text = "Reservation Analytics"
                };

                pnlWeeklyBookingsChart = CreateReservationAnalyticsChartPanel("Bookings per Week", new Point(22, 64), new Size(570, 330), WeeklyBookingsChart_Paint);
                pnlTopCourtsChart = CreateReservationAnalyticsChartPanel("Most Booked Courts", new Point(626, 64), new Size(570, 330), TopCourtsChart_Paint);
                pnlCourtHoursChart = CreateReservationAnalyticsChartPanel("Reserved Court Hours", new Point(1230, 64), new Size(570, 330), CourtHoursChart_Paint);

                pnlReservationAnalytics.Controls.Add(title);
                pnlReservationAnalytics.Controls.Add(pnlWeeklyBookingsChart);
                pnlReservationAnalytics.Controls.Add(pnlTopCourtsChart);
                pnlReservationAnalytics.Controls.Add(pnlCourtHoursChart);
                pnlMyReservationsScroll.Controls.Add(pnlReservationAnalytics);
            }

            LayoutReservationAnalyticsCharts();
            pnlReservationAnalytics.BringToFront();
            pnlMyReservationsScroll.AutoScrollMinSize = new Size(0, pnlReservationAnalytics.Bottom + 50);
        }

        private void LayoutReservationAnalyticsCharts()
        {
            if (pnlReservationAnalytics == null || pnlWeeklyBookingsChart == null || pnlTopCourtsChart == null || pnlCourtHoursChart == null)
            {
                return;
            }

            bool showMostBookedCourts = !IsCourtAdmin || GetOwnerCourtCount() > 1;
            pnlTopCourtsChart.Visible = showMostBookedCourts;

            if (showMostBookedCourts)
            {
                pnlWeeklyBookingsChart.Location = new Point(22, 64);
                pnlWeeklyBookingsChart.Size = new Size(570, 330);
                pnlTopCourtsChart.Location = new Point(626, 64);
                pnlTopCourtsChart.Size = new Size(570, 330);
                pnlCourtHoursChart.Location = new Point(1230, 64);
                pnlCourtHoursChart.Size = new Size(570, 330);
            }
            else
            {
                pnlWeeklyBookingsChart.Location = new Point(22, 64);
                pnlWeeklyBookingsChart.Size = new Size(870, 330);
                pnlCourtHoursChart.Location = new Point(922, 64);
                pnlCourtHoursChart.Size = new Size(878, 330);
            }
        }

        private Panel CreateReservationAnalyticsChartPanel(string title, Point location, Size size, PaintEventHandler paintHandler)
        {
            Panel panel = new Panel
            {
                BackColor = Color.FromArgb(250, 251, 247),
                BorderStyle = BorderStyle.FixedSingle,
                Location = location,
                Size = size
            };

            Label label = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Top,
                Font = new Font("Bahnschrift SemiBold", 11F, FontStyle.Bold),
                ForeColor = ArenaInk,
                Height = 38,
                Padding = new Padding(14, 10, 14, 0),
                Text = title
            };

            panel.Controls.Add(label);
            panel.Paint += paintHandler;
            return panel;
        }

        private void EnsureRegistrationHistoryPanel()
        {
            if (!IsClient)
            {
                pnlRegistrationHistory?.Hide();
                return;
            }

            if (pnlRegistrationHistory == null)
            {
                pnlRegistrationHistory = new Panel
                {
                    BackColor = ArenaCard,
                    BorderStyle = BorderStyle.FixedSingle,
                    Location = new Point(938, 1000),
                    Size = new Size(900, 640)
                };

                lblRegistrationHistoryTitle = new Label
                {
                    AutoSize = true,
                    Font = new Font("Bahnschrift SemiBold", 15F, FontStyle.Bold),
                    ForeColor = TurfGreenDark,
                    Location = new Point(20, 19),
                    Text = "Registration History"
                };

                flpRegistrationHistory = new FlowLayoutPanel
                {
                    AutoScroll = true,
                    BackColor = ArenaCard,
                    FlowDirection = FlowDirection.TopDown,
                    Location = new Point(22, 62),
                    Padding = new Padding(0, 0, 8, 0),
                    Size = new Size(852, 554),
                    WrapContents = false
                };

                pnlRegistrationHistory.Controls.Add(flpRegistrationHistory);
                pnlRegistrationHistory.Controls.Add(lblRegistrationHistoryTitle);
                pnlMyReservationsScroll.Controls.Add(pnlRegistrationHistory);
            }

            pnlRegistrationHistory.Show();
            pnlRegistrationHistory.BringToFront();
            pnlBookingHistory.BringToFront();
        }

        private void LoadMyReservations()
        {
            if (IsSystemOwner)
            {
                DataTable allReservations = reservationManager.GetAllReservations();
                dgvMyReservations.DataSource = allReservations;
                ApplyMyReservationRowStyles();
                PopulateBookingHistory(allReservations);
                PopulateRegistrationHistory(new DataTable());
                PopulateReservationAnalytics(allReservations);

                lblBookingHistoryTitle.Text = "All Booking Details";
                lblTotalReservationsValue.Text = allReservations.Rows.Count.ToString();
                lblPendingReservationsValue.Text = reservationManager.CountByStatus(allReservations, "Cancelled").ToString();
                lblApprovedReservationsValue.Text = reservationManager.CountByStatus(allReservations, "Approved").ToString();
                lblRejectedReservationsValue.Text = "0";
                lblMyReservationsMessage.Text = allReservations.Rows.Count == 0 ? "No reservations found yet." : string.Empty;
                return;
            }

            if (IsCourtAdmin && currentUserId.HasValue)
            {
                DataTable ownerReservations = reservationManager.GetReservationsForOwner(currentUserId.Value);
                dgvMyReservations.DataSource = ownerReservations;
                ApplyMyReservationRowStyles();
                PopulateBookingHistory(ownerReservations);
                PopulateRegistrationHistory(new DataTable());
                EnsureOwnerDashboardReviewsPanel();
                LoadOwnerDashboardReviews();
                PopulateReservationAnalytics(ownerReservations);

                lblBookingHistoryTitle.Text = "Court Booking Details";
                lblTotalReservationsValue.Text = ownerReservations.Rows.Count.ToString();
                lblPendingReservationsValue.Text = reservationManager.CountByStatus(ownerReservations, "Cancelled").ToString();
                lblApprovedReservationsValue.Text = reservationManager.CountByStatus(ownerReservations, "Approved").ToString();
                lblRejectedReservationsValue.Text = "0";
                lblMyReservationsMessage.Text = ownerReservations.Rows.Count == 0 ? "No bookings for your courts yet." : string.Empty;
                return;
            }

            if (!IsClient)
            {
                dgvMyReservations.DataSource = null;
                flpBookingHistory.Controls.Clear();
                PopulateRegistrationHistory(new DataTable());
                PopulateReservationAnalytics(new DataTable());
                lblTotalReservationsValue.Text = "0";
                lblPendingReservationsValue.Text = "0";
                lblApprovedReservationsValue.Text = "0";
                lblRejectedReservationsValue.Text = "0";
                lblMyReservationsMessage.Text = "Reservations are available only for client accounts.";
                return;
            }

            DataTable reservations = reservationManager.GetReservationsForUser(currentUserId, currentUsername);

            dgvMyReservations.DataSource = reservations;
            ApplyMyReservationRowStyles();
            PopulateBookingHistory(reservations);
            PopulateRegistrationHistory(eventManager.GetRegistrationsForUser(currentUserId, currentUsername));
            PopulateReservationAnalytics(reservations);
            lblBookingHistoryTitle.Text = "Booking History";

            int total = reservations.Rows.Count;
            int pending = reservationManager.CountByStatus(reservations, "Pending");
            int approved = reservationManager.CountByStatus(reservations, "Approved");
            int rejected = reservationManager.CountByStatus(reservations, "Rejected");

            lblTotalReservationsValue.Text = total.ToString();
            lblPendingReservationsValue.Text = pending.ToString();
            lblApprovedReservationsValue.Text = approved.ToString();
            lblRejectedReservationsValue.Text = rejected.ToString();
            lblMyReservationsMessage.Text = total == 0 ? "No reservations found yet." : string.Empty;
        }

        private void ApplyMyReservationRowStyles()
        {
            foreach (DataGridViewRow row in dgvMyReservations.Rows)
            {
                string status = row.DataBoundItem is DataRowView rowView ? rowView["Status"]?.ToString() ?? string.Empty : string.Empty;
                if (status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 226, 226);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(120, 24, 24);
                    row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(226, 95, 95);
                    row.DefaultCellStyle.SelectionForeColor = Color.White;
                }
            }
        }

        private void PopulateBookingHistory(DataTable reservations)
        {
            flpBookingHistory.Controls.Clear();

            if (reservations.Rows.Count == 0)
            {
                flpBookingHistory.Controls.Add(new Label
                {
                    AutoSize = false,
                    Width = Math.Max(720, flpBookingHistory.ClientSize.Width - 24),
                    Height = 54,
                    Font = BodyFont,
                    ForeColor = ArenaSlate,
                    Text = "Your booking history will appear here after your first reservation."
                });
                return;
            }

            foreach (DataRow row in reservations.AsEnumerable()
                         .OrderByDescending(row => GetBookingCreatedAt(row))
                         .ThenByDescending(row => Convert.ToInt32(row["ReservationID"])))
            {
                flpBookingHistory.Controls.Add(CreateBookingHistoryCard(row));
            }
        }

        private void PopulateReservationAnalytics(DataTable reservations)
        {
            EnsureReservationAnalyticsPanel();
            reservationAnalyticsSource = reservations.Copy();
            LayoutReservationAnalyticsCharts();
            pnlWeeklyBookingsChart?.Invalidate();
            pnlTopCourtsChart?.Invalidate();
            pnlCourtHoursChart?.Invalidate();
        }

        private void PopulateDashboardAnalytics(DataTable reservations)
        {
            EnsureDashboardAnalyticsPanel();
            dashboardAnalyticsSource = reservations.Copy();
            UpdateDashboardAnalyticsWeekHeader();
            pnlPopularCourtsChart?.Invalidate();
            pnlTrendingSportsChart?.Invalidate();
            pnlBusyDaysChart?.Invalidate();
            pnlBusyHoursChart?.Invalidate();
        }

        private void DashboardAnalyticsPreviousWeek_Click(object? sender, EventArgs e)
        {
            dashboardAnalyticsWeekStart = GetDashboardAnalyticsWeekStart().AddDays(-7);
            RefreshDashboardAnalyticsCharts();
        }

        private void DashboardAnalyticsNextWeek_Click(object? sender, EventArgs e)
        {
            DateTime currentWeek = GetStartOfWeek(DateTime.Today);
            DateTime nextWeek = GetDashboardAnalyticsWeekStart().AddDays(7);
            if (nextWeek > currentWeek)
            {
                nextWeek = currentWeek;
            }

            dashboardAnalyticsWeekStart = nextWeek;
            RefreshDashboardAnalyticsCharts();
        }

        private DateTime GetDashboardAnalyticsWeekStart()
        {
            return dashboardAnalyticsWeekStart == default
                ? GetStartOfWeek(DateTime.Today)
                : dashboardAnalyticsWeekStart;
        }

        private void RefreshDashboardAnalyticsCharts()
        {
            UpdateDashboardAnalyticsWeekHeader();
            pnlPopularCourtsChart?.Invalidate();
            pnlTrendingSportsChart?.Invalidate();
            pnlBusyDaysChart?.Invalidate();
            pnlBusyHoursChart?.Invalidate();
        }

        private void UpdateDashboardAnalyticsWeekHeader()
        {
            DateTime weekStart = GetDashboardAnalyticsWeekStart();
            DateTime weekEnd = weekStart.AddDays(6);
            if (lblDashboardAnalyticsRange != null)
            {
                lblDashboardAnalyticsRange.Text = $"{weekStart:MMM d} - {weekEnd:MMM d, yyyy}";
            }

            if (btnDashboardAnalyticsNextWeek != null)
            {
                bool canMoveNext = weekStart < GetStartOfWeek(DateTime.Today);
                btnDashboardAnalyticsNextWeek.Enabled = canMoveNext;
                btnDashboardAnalyticsNextWeek.BackColor = canMoveNext ? TurfGreen : Color.FromArgb(185, 193, 184);
            }
        }

        private void PopularCourtsChart_Paint(object? sender, PaintEventArgs e)
        {
            Panel panel = (Panel)sender!;
            Graphics graphics = e.Graphics;
            graphics.Clear(panel.BackColor);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            var items = GetDashboardAnalyticsRows()
                .GroupBy(row => row["CourtName"]?.ToString() ?? "Unknown")
                .OrderByDescending(group => group.Count())
                .ThenBy(group => group.Key)
                .Take(5)
                .Select(group => (Label: group.Key, Value: group.Count()))
                .ToList();

            DrawRankingList(graphics, panel.ClientRectangle, items, "No popular courts yet.");
        }

        private void TrendingSportsChart_Paint(object? sender, PaintEventArgs e)
        {
            Panel panel = (Panel)sender!;
            Graphics graphics = e.Graphics;
            graphics.Clear(panel.BackColor);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            var items = GetDashboardAnalyticsRows()
                .GroupBy(row => row.Table.Columns.Contains("CourtType") ? row["CourtType"]?.ToString() ?? "Unknown" : "Unknown")
                .OrderByDescending(group => group.Count())
                .ThenBy(group => group.Key)
                .Take(5)
                .Select(group => (Label: group.Key, Value: group.Count()))
                .ToList();

            DrawRankingList(graphics, panel.ClientRectangle, items, "No trending sports yet.");
        }

        private void BusyDaysChart_Paint(object? sender, PaintEventArgs e)
        {
            Panel panel = (Panel)sender!;
            Graphics graphics = e.Graphics;
            graphics.Clear(panel.BackColor);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            var rows = GetDashboardAnalyticsRows();
            if (rows.Count == 0)
            {
                DrawChartEmptyState(graphics, panel.ClientRectangle, "No busy day data yet.");
                return;
            }

            DayOfWeek[] dayOrder =
            {
                DayOfWeek.Sunday, DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday
            };

            var counts = dayOrder
                .Select(day => (Day: day, Count: rows.Count(row => Convert.ToDateTime(row["ReservationDate"]).DayOfWeek == day)))
                .ToList();
            int totalBookings = Math.Max(1, counts.Sum(item => item.Count));

            Rectangle chart = new Rectangle(58, 76, panel.Width - 98, panel.Height - 132);
            int max = Math.Max(1, counts.Max(item => item.Count));
            int gap = 18;
            int barWidth = Math.Max(36, (chart.Width - gap * (counts.Count - 1)) / counts.Count);

            using Pen axisPen = new Pen(Color.FromArgb(214, 222, 208));
            using Brush barBrush = new SolidBrush(TurfGreen);
            using Brush accentBrush = new SolidBrush(CourtOrange);
            using Brush textBrush = new SolidBrush(ArenaInk);
            using Font axisFont = new Font("Segoe UI", 8.5F);
            using Font valueFont = new Font("Bahnschrift SemiBold", 9F, FontStyle.Bold);

            graphics.DrawLine(axisPen, chart.Left, chart.Bottom, chart.Right, chart.Bottom);
            graphics.DrawLine(axisPen, chart.Left, chart.Top, chart.Left, chart.Bottom);

            for (int index = 0; index < counts.Count; index++)
            {
                var item = counts[index];
                int height = item.Count == 0 ? 0 : Math.Max(8, (int)(chart.Height * (item.Count / (float)max)));
                int x = chart.Left + index * (barWidth + gap);
                int y = chart.Bottom - height;
                Brush fill = item.Count == max && item.Count > 0 ? accentBrush : barBrush;

                if (height > 0)
                {
                    graphics.FillRectangle(fill, x, y, barWidth, height);
                }

                int percentage = (int)Math.Round(item.Count * 100D / totalBookings, MidpointRounding.AwayFromZero);
                string value = $"{percentage}%";
                SizeF valueSize = graphics.MeasureString(value, valueFont);
                graphics.DrawString(value, valueFont, textBrush, x + (barWidth - valueSize.Width) / 2F, Math.Max(chart.Top, y - 22));
                graphics.DrawString(item.Day.ToString()[..3], axisFont, textBrush, x + 4, chart.Bottom + 10);
            }
        }

        private void BusyHoursChart_Paint(object? sender, PaintEventArgs e)
        {
            Panel panel = (Panel)sender!;
            Graphics graphics = e.Graphics;
            graphics.Clear(panel.BackColor);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            var rows = GetDashboardAnalyticsRows();
            if (rows.Count == 0)
            {
                DrawChartEmptyState(graphics, panel.ClientRectangle, "No busy hour data yet.");
                return;
            }

            var hourCounts = rows
                .SelectMany(row => GetReservedHourSlots(Convert.ToDateTime(row["StartTime"]), Convert.ToDateTime(row["EndTime"])))
                .GroupBy(hour => hour)
                .OrderByDescending(group => group.Count())
                .ThenBy(group => group.Key)
                .Take(7)
                .Select(group => (Hour: group.Key, Count: group.Count()))
                .ToList();

            if (hourCounts.Count == 0)
            {
                DrawChartEmptyState(graphics, panel.ClientRectangle, "No busy hour data yet.");
                return;
            }

            int max = Math.Max(1, hourCounts.Max(item => item.Count));
            int left = 104;
            int top = 76;
            int rowHeight = 32;
            int maxBarWidth = panel.Width - left - 116;

            using Brush labelBrush = new SolidBrush(ArenaInk);
            using Brush valueBrush = new SolidBrush(ArenaSlate);
            using Brush fillBrush = new SolidBrush(Color.FromArgb(67, 132, 181));
            using Brush accentBrush = new SolidBrush(CourtOrange);
            using Font labelFont = new Font("Segoe UI", 9F);
            using Font valueFont = new Font("Bahnschrift SemiBold", 9F, FontStyle.Bold);

            for (int index = 0; index < hourCounts.Count; index++)
            {
                var item = hourCounts[index];
                int y = top + index * rowHeight;
                int width = Math.Max(8, (int)(maxBarWidth * (item.Count / (float)max)));
                Brush fill = index == 0 ? accentBrush : fillBrush;
                string hourLabel = DateTime.Today.AddHours(item.Hour).ToString("h tt", CultureInfo.InvariantCulture);

                graphics.DrawString(hourLabel, labelFont, labelBrush, 20, y + 3);
                graphics.FillRectangle(fill, left, y + 5, width, 18);
                graphics.DrawString($"{item.Count} bookings", valueFont, valueBrush, left + width + 10, y + 2);
            }
        }

        private List<DataRow> GetDashboardAnalyticsRows()
        {
            if (dashboardAnalyticsSource == null)
            {
                return new List<DataRow>();
            }

            DateTime startDate = GetDashboardAnalyticsWeekStart();
            DateTime endDate = startDate.AddDays(6);

            return dashboardAnalyticsSource.AsEnumerable()
                .Where(row => row.Table.Columns.Contains("ReservationDate") && row["ReservationDate"] != DBNull.Value)
                .Where(row => row.Table.Columns.Contains("StartTime") && row["StartTime"] != DBNull.Value)
                .Where(row => row.Table.Columns.Contains("EndTime") && row["EndTime"] != DBNull.Value)
                .Where(row => !string.Equals(row["Status"]?.ToString(), "Cancelled", StringComparison.OrdinalIgnoreCase))
                .Where(row =>
                {
                    DateTime activityDate = row.Table.Columns.Contains("CreatedAt") && row["CreatedAt"] != DBNull.Value
                        ? Convert.ToDateTime(row["CreatedAt"]).Date
                        : Convert.ToDateTime(row["ReservationDate"]).Date;
                    return activityDate >= startDate && activityDate <= endDate;
                })
                .ToList();
        }

        private static IEnumerable<int> GetReservedHourSlots(DateTime startTime, DateTime endTime)
        {
            int startHour = Math.Max(0, startTime.Hour);
            int endHour = Math.Min(23, endTime.Minute > 0 ? endTime.Hour : endTime.Hour - 1);

            if (endTime <= startTime)
            {
                yield break;
            }

            if (endHour < startHour)
            {
                endHour = startHour;
            }

            for (int hour = startHour; hour <= endHour; hour++)
            {
                yield return hour;
            }
        }

        private static void DrawRankingList(Graphics graphics, Rectangle bounds, List<(string Label, int Value)> items, string emptyText)
        {
            if (items.Count == 0)
            {
                DrawChartEmptyState(graphics, bounds, emptyText);
                return;
            }

            int maxValue = Math.Max(1, items.Max(item => item.Value));
            int startY = 70;
            int rowHeight = 34;
            int labelX = 74;
            int barX = 360;
            int maxBarWidth = bounds.Width - barX - 120;

            using Brush rankBrush = new SolidBrush(CourtOrange);
            using Brush labelBrush = new SolidBrush(ArenaInk);
            using Brush mutedBrush = new SolidBrush(ArenaSlate);
            using Brush fillBrush = new SolidBrush(TurfGreen);
            using Brush altFillBrush = new SolidBrush(Color.FromArgb(67, 132, 181));
            using Font rankFont = new Font("Bahnschrift SemiBold", 12F, FontStyle.Bold);
            using Font labelFont = new Font("Segoe UI", 9.5F);
            using Font valueFont = new Font("Bahnschrift SemiBold", 9.5F, FontStyle.Bold);

            for (int index = 0; index < items.Count; index++)
            {
                var item = items[index];
                int y = startY + index * rowHeight;
                int barWidth = Math.Max(8, (int)(maxBarWidth * (item.Value / (float)maxValue)));
                Brush fill = index == 0 ? rankBrush : (index % 2 == 0 ? altFillBrush : fillBrush);

                graphics.DrawString($"#{index + 1}", rankFont, rankBrush, 20, y);
                graphics.DrawString(TruncateChartLabel(item.Label, 34), labelFont, labelBrush, labelX, y + 2);
                graphics.FillRectangle(fill, barX, y + 5, barWidth, 18);
                graphics.DrawString($"{item.Value} bookings", valueFont, mutedBrush, barX + barWidth + 10, y + 1);
            }
        }

        private void WeeklyBookingsChart_Paint(object? sender, PaintEventArgs e)
        {
            Panel panel = (Panel)sender!;
            Graphics graphics = e.Graphics;
            graphics.Clear(panel.BackColor);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            List<DataRow> rows = GetReservationAnalyticsRows();
            if (rows.Count == 0)
            {
                DrawChartEmptyState(graphics, panel.ClientRectangle, "No booking data yet.");
                return;
            }

            var weeklyCounts = rows
                .GroupBy(row => GetStartOfWeek(Convert.ToDateTime(row["ReservationDate"]).Date))
                .OrderBy(group => group.Key)
                .TakeLast(8)
                .Select(group => (Week: group.Key, Count: group.Count()))
                .ToList();

            Rectangle chart = new Rectangle(54, 72, panel.Width - 84, panel.Height - 128);
            int max = Math.Max(1, weeklyCounts.Max(item => item.Count));
            int gap = 12;
            int barWidth = Math.Max(24, (chart.Width - gap * (weeklyCounts.Count - 1)) / Math.Max(1, weeklyCounts.Count));

            using Pen axisPen = new Pen(Color.FromArgb(214, 222, 208));
            using Brush barBrush = new SolidBrush(TurfGreen);
            using Brush accentBrush = new SolidBrush(CourtOrange);
            using Brush textBrush = new SolidBrush(ArenaInk);
            using Font axisFont = new Font("Segoe UI", 8F);
            using Font valueFont = new Font("Bahnschrift SemiBold", 9F, FontStyle.Bold);

            graphics.DrawLine(axisPen, chart.Left, chart.Bottom, chart.Right, chart.Bottom);
            graphics.DrawLine(axisPen, chart.Left, chart.Top, chart.Left, chart.Bottom);

            for (int index = 0; index < weeklyCounts.Count; index++)
            {
                var item = weeklyCounts[index];
                int height = Math.Max(6, (int)(chart.Height * (item.Count / (float)max)));
                int x = chart.Left + index * (barWidth + gap);
                int y = chart.Bottom - height;
                Brush fill = index == weeklyCounts.Count - 1 ? accentBrush : barBrush;

                graphics.FillRectangle(fill, x, y, barWidth, height);
                graphics.DrawString(item.Count.ToString(CultureInfo.InvariantCulture), valueFont, textBrush, x + barWidth / 2F - 6, y - 20);
                graphics.DrawString(item.Week.ToString("MMM d", CultureInfo.InvariantCulture), axisFont, textBrush, x - 2, chart.Bottom + 8);
            }
        }

        private void TopCourtsChart_Paint(object? sender, PaintEventArgs e)
        {
            Panel panel = (Panel)sender!;
            Graphics graphics = e.Graphics;
            graphics.Clear(panel.BackColor);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            List<DataRow> rows = GetReservationAnalyticsRows();
            if (rows.Count == 0)
            {
                DrawChartEmptyState(graphics, panel.ClientRectangle, "No court data yet.");
                return;
            }

            var courtCounts = rows
                .GroupBy(row => row["CourtName"]?.ToString() ?? "Court")
                .OrderByDescending(group => group.Count())
                .Take(5)
                .Select(group => (Court: group.Key, Count: group.Count()))
                .ToList();

            int total = courtCounts.Sum(item => item.Count);
            Rectangle pieRect = new Rectangle(48, 82, 190, 190);
            float startAngle = -90F;
            Color[] palette =
            {
                CourtOrange,
                TurfGreen,
                Color.FromArgb(67, 132, 181),
                Color.FromArgb(139, 116, 173),
                Color.FromArgb(219, 178, 79)
            };

            using Brush textBrush = new SolidBrush(ArenaInk);
            using Font legendFont = new Font("Segoe UI", 9F);
            using Font valueFont = new Font("Bahnschrift SemiBold", 10F, FontStyle.Bold);

            for (int index = 0; index < courtCounts.Count; index++)
            {
                float sweep = 360F * courtCounts[index].Count / total;
                using Brush sliceBrush = new SolidBrush(palette[index % palette.Length]);
                graphics.FillPie(sliceBrush, pieRect, startAngle, sweep);
                startAngle += sweep;

                int legendY = 84 + index * 38;
                graphics.FillRectangle(sliceBrush, 282, legendY + 3, 16, 16);
                string label = TruncateChartLabel(courtCounts[index].Court, 24);
                string percent = $"{courtCounts[index].Count * 100 / total}%";
                graphics.DrawString(label, legendFont, textBrush, 308, legendY);
                graphics.DrawString($"{courtCounts[index].Count} bookings | {percent}", valueFont, textBrush, 308, legendY + 17);
            }
        }

        private void CourtHoursChart_Paint(object? sender, PaintEventArgs e)
        {
            Panel panel = (Panel)sender!;
            Graphics graphics = e.Graphics;
            graphics.Clear(panel.BackColor);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            List<DataRow> rows = GetReservationAnalyticsRows();
            if (rows.Count == 0)
            {
                DrawChartEmptyState(graphics, panel.ClientRectangle, "No reserved hours yet.");
                return;
            }

            var courtHours = rows
                .GroupBy(row => row["CourtName"]?.ToString() ?? "Court")
                .Select(group => (
                    Court: group.Key,
                    Hours: group.Sum(row => Math.Max(0, (Convert.ToDateTime(row["EndTime"]) - Convert.ToDateTime(row["StartTime"])).TotalHours))))
                .Where(item => item.Hours > 0)
                .OrderByDescending(item => item.Hours)
                .Take(6)
                .ToList();

            if (courtHours.Count == 0)
            {
                DrawChartEmptyState(graphics, panel.ClientRectangle, "No reserved hours yet.");
                return;
            }

            double maxHours = Math.Max(1, courtHours.Max(item => item.Hours));
            int left = 170;
            int top = 78;
            int rowHeight = 38;
            int maxBarWidth = panel.Width - left - 92;

            using Brush labelBrush = new SolidBrush(ArenaInk);
            using Brush mutedBrush = new SolidBrush(ArenaSlate);
            using Brush fillBrush = new SolidBrush(Color.FromArgb(67, 132, 181));
            using Brush accentBrush = new SolidBrush(CourtOrange);
            using Font labelFont = new Font("Segoe UI", 9F);
            using Font valueFont = new Font("Bahnschrift SemiBold", 9F, FontStyle.Bold);

            for (int index = 0; index < courtHours.Count; index++)
            {
                var item = courtHours[index];
                int y = top + index * rowHeight;
                int width = Math.Max(8, (int)(maxBarWidth * (item.Hours / maxHours)));
                Brush fill = index == 0 ? accentBrush : fillBrush;

                graphics.DrawString(TruncateChartLabel(item.Court, 18), labelFont, labelBrush, 18, y + 4);
                graphics.FillRectangle(fill, left, y + 5, width, 18);
                graphics.DrawString($"{item.Hours:0.#} hr", valueFont, mutedBrush, left + width + 10, y + 2);
            }
        }

        private List<DataRow> GetReservationAnalyticsRows()
        {
            if (reservationAnalyticsSource == null)
            {
                return new List<DataRow>();
            }

            return reservationAnalyticsSource.AsEnumerable()
                .Where(row => !string.Equals(row["Status"]?.ToString(), "Cancelled", StringComparison.OrdinalIgnoreCase))
                .Where(row => row.Table.Columns.Contains("ReservationDate") && row["ReservationDate"] != DBNull.Value)
                .Where(row => row.Table.Columns.Contains("StartTime") && row["StartTime"] != DBNull.Value)
                .Where(row => row.Table.Columns.Contains("EndTime") && row["EndTime"] != DBNull.Value)
                .ToList();
        }

        private static void DrawChartEmptyState(Graphics graphics, Rectangle bounds, string text)
        {
            using Brush textBrush = new SolidBrush(ArenaSlate);
            using Font font = BodyFont;
            Rectangle textRect = new Rectangle(bounds.Left + 20, bounds.Top + 74, bounds.Width - 40, bounds.Height - 110);
            using StringFormat format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            graphics.DrawString(text, font, textBrush, textRect, format);
        }

        private static string TruncateChartLabel(string text, int maxLength)
        {
            if (text.Length <= maxLength)
            {
                return text;
            }

            return text[..Math.Max(0, maxLength - 3)] + "...";
        }

        private void PopulateRegistrationHistory(DataTable registrations)
        {
            if (flpRegistrationHistory == null)
            {
                return;
            }

            flpRegistrationHistory.Controls.Clear();

            if (!IsClient)
            {
                return;
            }

            if (registrations.Rows.Count == 0)
            {
                flpRegistrationHistory.Controls.Add(new Label
                {
                    AutoSize = false,
                    Width = Math.Max(360, flpRegistrationHistory.ClientSize.Width - 24),
                    Height = 54,
                    Font = BodyFont,
                    ForeColor = ArenaSlate,
                    Text = "Your event registration history will appear here."
                });
                return;
            }

            foreach (DataRow row in registrations.AsEnumerable()
                         .OrderByDescending(GetRegistrationCreatedAt)
                         .ThenByDescending(row => Convert.ToInt32(row["ParticipantID"])))
            {
                flpRegistrationHistory.Controls.Add(CreateRegistrationHistoryCard(row));
            }
        }

        private Control CreateRegistrationHistoryCard(DataRow row)
        {
            string status = GetRegistrationStatus(row);
            bool isCancelled = status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase);
            bool isEventCanceled = GetRegistrationEventStatus(row).Equals("Canceled", StringComparison.OrdinalIgnoreCase);
            bool canRequestRefund = isEventCanceled && IsCashlessPayment(row);
            DateTime startDate = Convert.ToDateTime(row["EventDate"]).Date;
            DateTime endDate = row.Table.Columns.Contains("EndDate") && row["EndDate"] != DBNull.Value
                ? Convert.ToDateTime(row["EndDate"]).Date
                : startDate;
            DateTime startTime = Convert.ToDateTime(row["StartTime"]);
            DateTime endTime = Convert.ToDateTime(row["EndTime"]);
            DateTime finalOccurrenceEnd = endDate.Add(endTime.TimeOfDay);
            bool canCancel = !isCancelled &&
                             finalOccurrenceEnd >= DateTime.Now &&
                             !isEventCanceled;

            Panel card = new Panel
            {
                Width = Math.Max(400, flpRegistrationHistory?.ClientSize.Width - 28 ?? 400),
                Height = canRequestRefund ? 208 : 166,
                Margin = new Padding(0, 0, 0, 12),
                Padding = new Padding(16),
                BackColor = isCancelled || isEventCanceled ? Color.FromArgb(255, 229, 229) : Color.FromArgb(255, 241, 226)
            };

            Label details = new Label
            {
                AutoSize = false,
                Location = new Point(16, 14),
                Size = new Size(Math.Max(260, card.Width - 190), canRequestRefund ? 178 : 136),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = isCancelled || isEventCanceled ? Color.FromArgb(128, 23, 23) : ArenaInk,
                Text = BuildRegistrationHistoryText(row, startDate, endDate, startTime, endTime, status)
            };

            Button cancelButton = new Button
            {
                BackColor = CourtOrange,
                Enabled = canCancel,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(card.Width - 150, 58),
                Size = new Size(112, 38),
                Tag = row,
                Text = canCancel ? "Cancel" : isEventCanceled ? "Canceled" : status
            };
            cancelButton.FlatAppearance.BorderSize = 0;
            cancelButton.Click += RegistrationCancel_Click;

            if (canRequestRefund)
            {
                Button refundButton = new Button
                {
                    BackColor = TurfGreen,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Location = new Point(card.Width - 166, 108),
                    Size = new Size(128, 38),
                    Tag = row,
                    Text = "Ask Refund"
                };
                refundButton.FlatAppearance.BorderSize = 0;
                refundButton.Click += EventRefundRequest_Click;
                card.Controls.Add(refundButton);
            }

            card.Controls.Add(cancelButton);
            card.Controls.Add(details);
            return card;
        }

        private string BuildRegistrationHistoryText(DataRow row, DateTime startDate, DateTime endDate, DateTime startTime, DateTime endTime, string status)
        {
            decimal amount = row.Table.Columns.Contains("AmountPaid") && row["AmountPaid"] != DBNull.Value
                ? Convert.ToDecimal(row["AmountPaid"], CultureInfo.CurrentCulture)
                : 0m;

            List<string> lines = new List<string>
            {
                $"Event: {row["EventName"]}",
                $"Registered: {GetRegistrationCreatedAt(row):MMM d, yyyy h:mm tt}",
                $"Schedule: {FormatEventDateRange(startDate, endDate)} | {startTime:h tt} - {endTime:h tt}",
                $"Court: {row["CourtName"]}",
                $"Amount: {FormatReservationAmount(amount)} | Status: {status}"
            };

            if (status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase) &&
                row.Table.Columns.Contains("CancelledAt") &&
                row["CancelledAt"] != DBNull.Value)
            {
                lines.Add($"Cancelled: {Convert.ToDateTime(row["CancelledAt"]):MMM d, yyyy h:mm tt}");
            }

            if (GetRegistrationEventStatus(row).Equals("Canceled", StringComparison.OrdinalIgnoreCase))
            {
                lines.Add("Event Status: Canceled by owner");
            }

            return string.Join("\r\n", lines);
        }

        private static DateTime GetRegistrationCreatedAt(DataRow row)
        {
            return row.Table.Columns.Contains("CreatedAt") && row["CreatedAt"] != DBNull.Value
                ? Convert.ToDateTime(row["CreatedAt"])
                : Convert.ToDateTime(row["EventDate"]).Date;
        }

        private static string GetRegistrationStatus(DataRow row)
        {
            string status = row.Table.Columns.Contains("Status") ? row["Status"]?.ToString() ?? string.Empty : string.Empty;
            return string.IsNullOrWhiteSpace(status) ? "Registered" : status;
        }

        private static string GetRegistrationEventStatus(DataRow row)
        {
            return row.Table.Columns.Contains("EventStatus") ? row["EventStatus"]?.ToString() ?? string.Empty : string.Empty;
        }

        private void RegistrationCancel_Click(object? sender, EventArgs e)
        {
            if (sender is not Button button || button.Tag is not DataRow registrationRow)
            {
                return;
            }

            int participantId = Convert.ToInt32(registrationRow["ParticipantID"]);

            bool confirmed = ModernConfirmDialog.ShowConfirmation(
                this,
                "Cancel Registration",
                "Cancel this event registration?",
                "Cancel",
                "Keep");

            if (!confirmed)
            {
                return;
            }

            if (!eventManager.CancelRegistration(participantId, currentUserId, currentUsername))
            {
                lblMyReservationsMessage.Text = "Event registration could not be cancelled.";
                return;
            }

            lblMyReservationsMessage.Text = "Event registration cancelled.";
            HandleCashlessRefundAfterClientCancellation("event registration", registrationRow);
            LoadMyReservations();
            LoadDashboardWeek();
            LoadBrowseCourts();
        }

        private void EventRefundRequest_Click(object? sender, EventArgs e)
        {
            if (sender is not Button button || button.Tag is not DataRow registrationRow)
            {
                return;
            }

            HandleCashlessRefundAfterClientCancellation("event registration", registrationRow);
        }

        private void HandleCashlessRefundAfterClientCancellation(string itemKind, DataRow row)
        {
            if (!IsClient || !currentUserId.HasValue || !IsCashlessPayment(row))
            {
                return;
            }

            ModernConfirmDialog.ShowMessage(
                this,
                "Refund",
                "To get a refund, please contact the event or court owner.");

            string refundMessage = BuildRefundRequestMessage(itemKind, row);
            int? ownerUserId = GetRefundOwnerUserId(row);
            if (!ownerUserId.HasValue)
            {
                lblClientMessagesInfo.Text = "Refund request could not be sent because the court owner was not recorded.";
                return;
            }

            bool sent = messageManager.SendMessage(currentUserId.Value, ownerUserId.Value, "User", refundMessage);
            OpenMessagesWithContact(ownerUserId.Value);

            lblClientMessagesInfo.Text = sent
                ? "A refund request was sent to the court owner."
                : "Refund request message could not be sent. Please contact the court owner here.";
        }

        private static bool IsCashlessPayment(DataRow row)
        {
            string paymentMode = row.Table.Columns.Contains("PaymentMode")
                ? row["PaymentMode"]?.ToString() ?? string.Empty
                : string.Empty;

            return paymentMode.Equals("Cashless", StringComparison.OrdinalIgnoreCase);
        }

        private string BuildRefundRequestMessage(string itemKind, DataRow row)
        {
            int? ownerUserId = GetRefundOwnerUserId(row);
            string ownerText = ownerUserId.HasValue
                ? $"Court Owner User ID: {ownerUserId.Value}"
                : "Court owner: not recorded";

            string title = GetRefundItemTitle(itemKind, row);
            string schedule = GetRefundScheduleText(row);
            string amount = GetRefundAmountText(row);

            return $"Refund request: I cancelled my cashless {itemKind} and would like to request a refund.\r\n" +
                   $"{title}\r\n" +
                   $"{schedule}\r\n" +
                   $"{amount}\r\n" +
                   $"{ownerText}";
        }

        private static int? GetRefundOwnerUserId(DataRow row)
        {
            if (row.Table.Columns.Contains("CourtOwnerUserID") && row["CourtOwnerUserID"] != DBNull.Value)
            {
                return Convert.ToInt32(row["CourtOwnerUserID"]);
            }

            return row.Table.Columns.Contains("OwnerUserID") && row["OwnerUserID"] != DBNull.Value
                ? Convert.ToInt32(row["OwnerUserID"])
                : null;
        }

        private static string GetRefundItemTitle(string itemKind, DataRow row)
        {
            if (itemKind.Equals("event registration", StringComparison.OrdinalIgnoreCase))
            {
                return $"Event: {row["EventName"]}";
            }

            return $"Reservation: {row["CourtName"]}";
        }

        private static string GetRefundScheduleText(DataRow row)
        {
            DateTime startTime = Convert.ToDateTime(row["StartTime"]);
            DateTime endTime = Convert.ToDateTime(row["EndTime"]);

            if (row.Table.Columns.Contains("EventDate"))
            {
                DateTime startDate = Convert.ToDateTime(row["EventDate"]).Date;
                DateTime endDate = row.Table.Columns.Contains("EndDate") && row["EndDate"] != DBNull.Value
                    ? Convert.ToDateTime(row["EndDate"]).Date
                    : startDate;
                return $"Schedule: {FormatEventDateRange(startDate, endDate)} | {startTime:h tt} - {endTime:h tt}";
            }

            DateTime reservationDate = Convert.ToDateTime(row["ReservationDate"]).Date;
            return $"Schedule: {reservationDate:MMM d, yyyy} | {startTime:h tt} - {endTime:h tt}";
        }

        private static string GetRefundAmountText(DataRow row)
        {
            decimal amount = 0m;
            if (row.Table.Columns.Contains("AmountPaid") && row["AmountPaid"] != DBNull.Value)
            {
                amount = Convert.ToDecimal(row["AmountPaid"], CultureInfo.CurrentCulture);
            }
            else if (row.Table.Columns.Contains("AmountDue") && row["AmountDue"] != DBNull.Value)
            {
                amount = Convert.ToDecimal(row["AmountDue"], CultureInfo.CurrentCulture);
            }
            if (amount <= 0m &&
                row.Table.Columns.Contains("HourlyRate") &&
                row["HourlyRate"] != DBNull.Value &&
                row.Table.Columns.Contains("StartTime") &&
                row.Table.Columns.Contains("EndTime"))
            {
                amount = CalculateReservationAmountFromColumns(
                    row,
                    Convert.ToDateTime(row["StartTime"]),
                    Convert.ToDateTime(row["EndTime"]));
            }

            return amount > 0m ? $"Amount: {FormatReservationAmount(amount)}" : "Amount: not recorded";
        }

        private Control CreateBookingHistoryCard(DataRow row)
        {
            string status = row["Status"]?.ToString() ?? string.Empty;
            bool isCancelled = status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase);
            bool canRequestRefund = CanRequestReservationRefund(row);
            DateTime reservationDate = Convert.ToDateTime(row["ReservationDate"]).Date;
            DateTime startTime = Convert.ToDateTime(row["StartTime"]);
            DateTime endTime = Convert.ToDateTime(row["EndTime"]);
            TimeSpan duration = endTime.TimeOfDay - startTime.TimeOfDay;
            int reservationId = Convert.ToInt32(row["ReservationID"]);

            Panel card = new Panel
            {
                Width = Math.Max(760, flpBookingHistory.ClientSize.Width - 28),
                Height = canRequestRefund ? 224 : 176,
                Margin = new Padding(0, 0, 0, 12),
                Padding = new Padding(16),
                BackColor = isCancelled ? Color.FromArgb(255, 229, 229) : Color.FromArgb(244, 248, 240)
            };

            Label details = new Label
            {
                AutoSize = false,
                Location = new Point(16, 14),
                Size = new Size(Math.Max(480, card.Width - 430), 144),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = isCancelled ? Color.FromArgb(128, 23, 23) : ArenaInk,
                Text = BuildBookingHistoryText(row, reservationDate, startTime, endTime, duration)
            };

            FlowLayoutPanel feedbackPanel = CreateFeedbackPanel(row, reservationId, endTime, status);
            feedbackPanel.Location = new Point(card.Width - 390, 24);
            feedbackPanel.Size = new Size(350, 130);

            if (canRequestRefund)
            {
                Button refundButton = new Button
                {
                    BackColor = TurfGreen,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Location = new Point(card.Width - 166, 168),
                    Size = new Size(128, 38),
                    Tag = row,
                    Text = "Ask Refund"
                };
                refundButton.FlatAppearance.BorderSize = 0;
                refundButton.Click += ReservationRefundRequest_Click;
                card.Controls.Add(refundButton);
            }

            card.Controls.Add(feedbackPanel);
            card.Controls.Add(details);
            return card;
        }

        private static bool CanRequestReservationRefund(DataRow row)
        {
            string status = row["Status"]?.ToString() ?? string.Empty;
            string cancelledBy = row.Table.Columns.Contains("CancelledBy")
                ? row["CancelledBy"]?.ToString() ?? string.Empty
                : string.Empty;

            return status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase) &&
                   cancelledBy.Equals("Client", StringComparison.OrdinalIgnoreCase) &&
                   IsCashlessPayment(row);
        }

        private void ReservationRefundRequest_Click(object? sender, EventArgs e)
        {
            if (sender is not Button button || button.Tag is not DataRow reservationRow)
            {
                return;
            }

            HandleCashlessRefundAfterClientCancellation("reservation", reservationRow);
        }

        private string BuildBookingHistoryText(DataRow row, DateTime reservationDate, DateTime startTime, DateTime endTime, TimeSpan duration)
        {
            string amountText = GetBookingAmountText(row, startTime, endTime);
            DateTime createdAt = GetBookingCreatedAt(row);
            List<string> lines = new List<string>
            {
                $"Reservist: {row["ReservistName"]}",
                $"Booked: {createdAt:MMM d, yyyy h:mm tt}",
                $"Reservation: {reservationDate:MMM d, yyyy} | {startTime:h tt} - {endTime:h tt} ({duration.TotalHours:0.#} hr)",
                $"Court: {row["CourtName"]}",
                $"Amount: {amountText}"
            };

            string status = row["Status"]?.ToString() ?? string.Empty;
            if (status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                lines.Add(GetCancellationHistoryText(row));
            }

            string feedbackText = GetFeedbackHistoryText(row);
            if (!string.IsNullOrWhiteSpace(feedbackText))
            {
                lines.Add(feedbackText);
            }

            return string.Join("\r\n", lines);
        }

        private static string GetCancellationHistoryText(DataRow row)
        {
            string cancelledBy = row.Table.Columns.Contains("CancelledBy") ? row["CancelledBy"]?.ToString() ?? string.Empty : string.Empty;
            if (cancelledBy.Equals("Court Owner", StringComparison.OrdinalIgnoreCase))
            {
                return "Reservation canceled by court Owner.";
            }

            return string.IsNullOrWhiteSpace(cancelledBy)
                ? "Canceled reservation."
                : $"Canceled by: {cancelledBy}";
        }

        private static string GetFeedbackHistoryText(DataRow row)
        {
            int rating = row.Table.Columns.Contains("Rating") && row["Rating"] != DBNull.Value ? Convert.ToInt32(row["Rating"]) : 0;
            string comment = row.Table.Columns.Contains("FeedbackComment") ? row["FeedbackComment"]?.ToString() ?? string.Empty : string.Empty;

            if (rating <= 0 && string.IsNullOrWhiteSpace(comment))
            {
                return string.Empty;
            }

            string ratingText = rating > 0 ? $"Rating: {rating}/5" : "Rating: Not yet rated";
            return string.IsNullOrWhiteSpace(comment)
                ? ratingText
                : $"{ratingText} | Comment: {comment}";
        }

        private string GetBookingAmountText(DataRow row, DateTime startTime, DateTime endTime)
        {
            decimal amount = CalculateReservationAmountFromColumns(row, startTime, endTime);

            string paymentMode = row.Table.Columns.Contains("PaymentMode") ? row["PaymentMode"]?.ToString() ?? string.Empty : string.Empty;
            string prefix = paymentMode.Equals("Cashless", StringComparison.OrdinalIgnoreCase) ? "Paid" : "To pay";
            return amount > 0m ? $"{prefix} {FormatReservationAmount(amount)}" : "Amount not recorded";
        }

        private static decimal CalculateReservationAmountFromColumns(DataRow row, DateTime startTime, DateTime endTime)
        {
            decimal storedAmount = row.Table.Columns.Contains("AmountDue") && row["AmountDue"] != DBNull.Value
                ? Convert.ToDecimal(row["AmountDue"], CultureInfo.CurrentCulture)
                : 0m;
            if (storedAmount > 0m)
            {
                return storedAmount;
            }

            if (!row.Table.Columns.Contains("HourlyRate") || row["HourlyRate"] == DBNull.Value)
            {
                return storedAmount;
            }

            decimal hourlyRate = Convert.ToDecimal(row["HourlyRate"], CultureInfo.CurrentCulture);
            decimal hours = Convert.ToDecimal(Math.Max(0d, (endTime - startTime).TotalHours));
            return hourlyRate * hours;
        }

        private static DateTime GetBookingCreatedAt(DataRow row)
        {
            if (row.Table.Columns.Contains("CreatedAt") && row["CreatedAt"] != DBNull.Value)
            {
                return Convert.ToDateTime(row["CreatedAt"]);
            }

            return Convert.ToDateTime(row["ReservationDate"]).Date;
        }

        private FlowLayoutPanel CreateFeedbackPanel(DataRow row, int reservationId, DateTime endTime, string status)
        {
            DateTime completedAt = Convert.ToDateTime(row["ReservationDate"]).Date.Add(endTime.TimeOfDay);
            bool canRate = IsClient && status.Equals("Approved", StringComparison.OrdinalIgnoreCase) && completedAt <= DateTime.Now;
            int savedRating = row.Table.Columns.Contains("Rating") && row["Rating"] != DBNull.Value ? Convert.ToInt32(row["Rating"]) : 0;
            string savedComment = row.Table.Columns.Contains("FeedbackComment") ? row["FeedbackComment"]?.ToString() ?? string.Empty : string.Empty;

            FlowLayoutPanel panel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent,
                Tag = savedRating
            };

            Label ratingLabel = new Label
            {
                AutoSize = false,
                Width = 330,
                Height = 20,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = ArenaSlate,
                Text = canRate ? "Rate this court" : (savedRating > 0 ? $"Rating: {savedRating}/5" : IsCourtAdmin ? "No client rating yet" : "Rating opens after use")
            };
            panel.Controls.Add(ratingLabel);

            if (IsAdminRole)
            {
                return panel;
            }

            for (int rating = 1; rating <= 5; rating++)
            {
                Button starButton = new Button
                {
                    Width = 32,
                    Height = 28,
                    Margin = new Padding(0, 0, 4, 4),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI Symbol", 11F, FontStyle.Bold),
                    Text = rating <= savedRating ? "★" : "☆",
                    BackColor = Color.White,
                    ForeColor = CourtOrange,
                    Enabled = canRate,
                    Tag = (ReservationID: reservationId, Rating: rating)
                };
                starButton.FlatAppearance.BorderColor = Color.FromArgb(218, 224, 213);
                starButton.Click += BookingRatingStar_Click;
                panel.Controls.Add(starButton);
            }

            TextBox commentBox = new TextBox
            {
                Width = 182,
                Height = 28,
                Margin = new Padding(4, 0, 4, 4),
                Font = new Font("Segoe UI", 9F),
                Text = savedComment,
                Enabled = canRate,
                Tag = reservationId
            };
            panel.Controls.Add(commentBox);

            Button saveButton = new Button
            {
                Width = 56,
                Height = 28,
                Margin = new Padding(0, 0, 0, 4),
                Text = "Save",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                BackColor = TurfGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = canRate,
                Tag = (ReservationID: reservationId, CommentBox: commentBox)
            };
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.Click += BookingFeedbackSave_Click;
            panel.Controls.Add(saveButton);

            return panel;
        }

        private void BookingRatingStar_Click(object? sender, EventArgs e)
        {
            if (sender is not Button button || button.Tag is not ValueTuple<int, int> ratingInfo)
            {
                return;
            }

            button.Parent!.Tag = ratingInfo.Item2;
            foreach (Button starButton in button.Parent.Controls.OfType<Button>().Where(control => control.Tag is ValueTuple<int, int>))
            {
                if (starButton.Tag is ValueTuple<int, int> starInfo)
                {
                    starButton.Text = starInfo.Item2 <= ratingInfo.Item2 ? "★" : "☆";
                }
            }
        }

        private void BookingFeedbackSave_Click(object? sender, EventArgs e)
        {
            if (sender is not Button button || button.Tag is not ValueTuple<int, TextBox> feedbackInfo)
            {
                return;
            }

            int rating = button.Parent?.Tag is int selectedRating ? selectedRating : 0;
            if (rating < 1 || rating > 5)
            {
                lblMyReservationsMessage.Text = "Choose a 1-5 star rating before saving feedback.";
                return;
            }

            if (!reservationManager.SaveReservationFeedback(feedbackInfo.Item1, rating, feedbackInfo.Item2.Text))
            {
                lblMyReservationsMessage.Text = "Feedback could not be saved.";
                return;
            }

            lblMyReservationsMessage.Text = "Feedback saved.";
            LoadMyReservations();
            LoadTopRatedCourts();
        }

        private void ConfigureManageReservationsGrids()
        {
            ConfigureReservationGrid(dgvPendingReservations);
            ConfigureReservationGrid(dgvApprovedReservations);
            ConfigureReservationGrid(dgvRejectedReservations);
            dgvPendingReservations.Enter += ManageReservationGrid_Enter;
            dgvApprovedReservations.Enter += ManageReservationGrid_Enter;
            dgvRejectedReservations.Enter += ManageReservationGrid_Enter;
            dgvPendingReservations.CellClick += ManageReservationGrid_CellClick;
            dgvApprovedReservations.CellClick += ManageReservationGrid_CellClick;
            dgvRejectedReservations.CellClick += ManageReservationGrid_CellClick;
        }

        private void DisablePendingReservationApproval()
        {
            btnApproveReservation.Visible = false;
            btnRejectReservation.Visible = false;
            dgvPendingReservations.Visible = false;
            grpPendingReservations.Visible = false;
            tabPendingReservations.Parent = null;
        }

        private static void ConfigureReservationGrid(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.Columns.Clear();

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ReservationID",
                HeaderText = "ID",
                Width = 70
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ReservistName",
                HeaderText = "Reservist",
                Width = 180
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ReservationDate",
                HeaderText = "Date",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "MM/dd/yyyy" }
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "StartTime",
                HeaderText = "Start",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "h tt" }
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "EndTime",
                HeaderText = "End",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "h tt" }
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CourtName",
                HeaderText = "Court",
                Width = 180
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Status",
                HeaderText = "Status",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        private void LoadManageReservations()
        {
            if (!IsCourtAdmin || !currentUserId.HasValue)
            {
                return;
            }

            try
            {
                DataTable pendingReservations = BuildManageReservationsDisplayTable(reservationManager.GetReservationsByStatus("Pending", currentUserId.Value), true);
                DataTable approvedReservations = BuildManageReservationsDisplayTable(reservationManager.GetReservationsByStatus("Approved", currentUserId.Value));
                DataTable rejectedReservations = BuildManageReservationsDisplayTable(reservationManager.GetReservationsByStatus("Rejected", currentUserId.Value));

                dgvPendingReservations.DataSource = pendingReservations;
                dgvApprovedReservations.DataSource = approvedReservations;
                dgvRejectedReservations.DataSource = rejectedReservations;
                ApplyPendingReservationRowStyles();

                lblPendingManageMessage.Text = pendingReservations.Rows.Count == 0 ? "No pending reservations." : string.Empty;
                lblApprovedManageMessage.Text = approvedReservations.Rows.Count == 0 ? "No approved reservations." : string.Empty;
                lblRejectedManageMessage.Text = rejectedReservations.Rows.Count == 0 ? "No rejected reservations." : string.Empty;
            }
            catch (Exception ex)
            {
                dgvPendingReservations.DataSource = null;
                dgvApprovedReservations.DataSource = null;
                dgvRejectedReservations.DataSource = null;

                string errorMessage = $"Reservations could not be loaded: {ex.Message}";
                lblPendingManageMessage.Text = errorMessage;
                lblApprovedManageMessage.Text = errorMessage;
                lblRejectedManageMessage.Text = errorMessage;
            }
        }

        private static DataTable BuildManageReservationsDisplayTable(DataTable source, bool sortOverdueToBottom = false)
        {
            DataTable displayTable = new DataTable();
            displayTable.Columns.Add("ReservationID", typeof(int));
            displayTable.Columns.Add("ReservistName", typeof(string));
            displayTable.Columns.Add("ReservationDate", typeof(string));
            displayTable.Columns.Add("StartTime", typeof(string));
            displayTable.Columns.Add("EndTime", typeof(string));
            displayTable.Columns.Add("CourtName", typeof(string));
            displayTable.Columns.Add("Status", typeof(string));
            displayTable.Columns.Add("IsOverdue", typeof(bool));

            IEnumerable<DataRow> rows = source.AsEnumerable();
            if (sortOverdueToBottom)
            {
                rows = rows
                    .OrderBy(row => IsPendingReservationOverdue(row))
                    .ThenBy(row => Convert.ToInt32(row["ReservationID"]));
            }

            foreach (DataRow row in rows)
            {
                bool isOverdue = IsPendingReservationOverdue(row);
                displayTable.Rows.Add(
                    Convert.ToInt32(row["ReservationID"]),
                    row["ReservistName"]?.ToString() ?? string.Empty,
                    FormatReservationDateValue(row["ReservationDate"]),
                    FormatReservationTimeValue(row["StartTime"]),
                    FormatReservationTimeValue(row["EndTime"]),
                    row["CourtName"]?.ToString() ?? string.Empty,
                    row["Status"]?.ToString() ?? string.Empty,
                    isOverdue);
            }

            return displayTable;
        }

        private void ApplyPendingReservationRowStyles()
        {
            foreach (DataGridViewRow row in dgvPendingReservations.Rows)
            {
                bool isOverdue = false;

                if (row.DataBoundItem is DataRowView dataRowView && dataRowView.Row.Table.Columns.Contains("IsOverdue"))
                {
                    isOverdue = dataRowView.Row.Field<bool>("IsOverdue");
                }

                if (isOverdue)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(217, 217, 217);
                    row.DefaultCellStyle.ForeColor = Color.Black;
                    row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(191, 191, 191);
                    row.DefaultCellStyle.SelectionForeColor = Color.Black;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                    row.DefaultCellStyle.SelectionBackColor = dgvPendingReservations.DefaultCellStyle.SelectionBackColor;
                    row.DefaultCellStyle.SelectionForeColor = dgvPendingReservations.DefaultCellStyle.SelectionForeColor;
                }
            }
        }

        private static bool IsPendingReservationOverdue(DataRow row)
        {
            if (row["ReservationDate"] == DBNull.Value || row["EndTime"] == DBNull.Value)
            {
                return false;
            }

            DateTime reservationDate = Convert.ToDateTime(row["ReservationDate"]).Date;
            DateTime endTime = Convert.ToDateTime(row["EndTime"]);
            DateTime scheduleEnd = reservationDate.Add(endTime.TimeOfDay);
            return scheduleEnd < DateTime.Now;
        }

        private static string FormatReservationDateValue(object value)
        {
            if (value == DBNull.Value)
            {
                return string.Empty;
            }

            return Convert.ToDateTime(value).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);
        }

        private static string FormatReservationTimeValue(object value)
        {
            if (value == DBNull.Value)
            {
                return string.Empty;
            }

            return Convert.ToDateTime(value).ToString("h tt", CultureInfo.InvariantCulture);
        }

        private void btnApproveReservation_Click(object sender, EventArgs e)
        {
            UpdateSelectedPendingReservation("Approved");
        }

        private void btnDeleteMyReservation_Click(object sender, EventArgs e)
        {
            if (dgvMyReservations.CurrentRow?.DataBoundItem is not DataRowView selectedRow)
            {
                lblMyReservationsMessage.Text = "Select a reservation first.";
                return;
            }

            DataRowView selectedReservation = selectedRow!;
            int reservationId = Convert.ToInt32(selectedReservation["ReservationID"]);
            string subject = BuildReservationDeleteSubject(selectedReservation.Row);
            if (!ModernConfirmDialog.ShowCancelBookingConfirmation(this, subject))
            {
                return;
            }

            if (!reservationManager.CancelReservation(reservationId))
            {
                lblMyReservationsMessage.Text = "Reservation could not be cancelled.";
                return;
            }

            lblMyReservationsMessage.Text = $"Reservation #{reservationId} cancelled.";
            LoadMyReservations();
            LoadManageReservations();
            LoadMessages();
            LoadDashboardWeek();
            LoadReports();
        }

        private void btnRejectReservation_Click(object sender, EventArgs e)
        {
            UpdateSelectedPendingReservation("Rejected");
        }

        private void btnDeleteManageReservation_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedManageReservation(out DataRowView? selectedRow, out Label? messageLabel))
            {
                lblPendingManageMessage.Text = "Select a reservation from any list first.";
                return;
            }

            DataRowView selectedReservation = selectedRow!;
            int reservationId = Convert.ToInt32(selectedReservation["ReservationID"]);
            string subject = BuildReservationDeleteSubject(selectedReservation.Row);
            if (!ModernConfirmDialog.ShowDeleteConfirmation(this, subject))
            {
                return;
            }

            if (!reservationManager.DeleteReservation(reservationId))
            {
                if (messageLabel != null)
                {
                    messageLabel.Text = "Reservation could not be deleted.";
                }
                return;
            }

            if (messageLabel != null)
            {
                messageLabel.Text = $"Reservation #{reservationId} deleted.";
            }

            LoadManageReservations();
            LoadMyReservations();
            LoadMessages();
            LoadDashboardWeek();
            LoadReports();
        }

        private void UpdateSelectedPendingReservation(string newStatus)
        {
            if (dgvPendingReservations.CurrentRow?.DataBoundItem is not DataRowView selectedRow)
            {
                lblPendingManageMessage.Text = "Select a pending reservation first.";
                return;
            }

            int reservationId = Convert.ToInt32(selectedRow["ReservationID"]);
            bool updated = reservationManager.UpdateReservationStatus(reservationId, newStatus);

            if (!updated)
            {
                lblPendingManageMessage.Text = $"Reservation could not be marked as {newStatus.ToLowerInvariant()}.";
                return;
            }

            lblPendingManageMessage.Text = $"Reservation #{reservationId} marked as {newStatus.ToLowerInvariant()}.";
            LoadManageReservations();
            LoadMyReservations();
            LoadMessages();
            LoadDashboardWeek();
            LoadReports();
        }

        private bool TryGetSelectedManageReservation(out DataRowView? selectedRow, out Label? messageLabel)
        {
            if (lastManageReservationGrid != null &&
                lastManageReservationGrid.CurrentRow?.DataBoundItem is DataRowView activeRow)
            {
                selectedRow = activeRow;
                messageLabel = GetManageReservationLabel(lastManageReservationGrid);
                return true;
            }

            foreach ((DataGridView grid, Label label) option in GetManageReservationGridOptions())
            {
                if (gridContainsSelection(option.grid) && option.grid.CurrentRow?.DataBoundItem is DataRowView dataRowView)
                {
                    selectedRow = dataRowView;
                    messageLabel = option.label;
                    return true;
                }
            }

            foreach ((DataGridView grid, Label label) option in GetManageReservationGridOptions())
            {
                if (option.grid.CurrentRow?.DataBoundItem is DataRowView dataRowView)
                {
                    selectedRow = dataRowView;
                    messageLabel = option.label;
                    return true;
                }
            }

            selectedRow = null;
            messageLabel = null;
            return false;
        }

        private IEnumerable<(DataGridView grid, Label label)> GetManageReservationGridOptions()
        {
            yield return (dgvPendingReservations, lblPendingManageMessage);
            yield return (dgvApprovedReservations, lblApprovedManageMessage);
            yield return (dgvRejectedReservations, lblRejectedManageMessage);
        }

        private static bool gridContainsSelection(DataGridView grid)
        {
            return grid.SelectedRows.Count > 0 || grid.SelectedCells.Count > 0;
        }

        private static string BuildReservationDeleteSubject(DataRow row)
        {
            string courtName = row["CourtName"]?.ToString() ?? "the selected schedule item";
            string reservationDate = row["ReservationDate"]?.ToString() ?? string.Empty;
            string startTime = row["StartTime"]?.ToString() ?? string.Empty;
            string itemType = row.Table.Columns.Contains("ItemType") ? row["ItemType"]?.ToString() ?? "Reservation" : "Reservation";
            string displayName = row.Table.Columns.Contains("DisplayName")
                ? row["DisplayName"]?.ToString() ?? itemType
                : row["ReservistName"]?.ToString() ?? itemType;

            return $"{displayName} at {courtName} on {reservationDate} at {startTime}";
        }

        private void ManageReservationGrid_Enter(object? sender, EventArgs e)
        {
            if (sender is DataGridView grid)
            {
                lastManageReservationGrid = grid;
            }
        }

        private void ManageReservationGrid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (sender is DataGridView grid)
            {
                lastManageReservationGrid = grid;
            }
        }

        private Label GetManageReservationLabel(DataGridView grid)
        {
            if (grid == dgvApprovedReservations)
            {
                return lblApprovedManageMessage;
            }

            if (grid == dgvRejectedReservations)
            {
                return lblRejectedManageMessage;
            }

            return lblPendingManageMessage;
        }

        private void ConfigureManageCourtsGrid()
        {
            dgvManageCourts.AutoGenerateColumns = false;
            dgvManageCourts.Columns.Clear();

            dgvManageCourts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CourtID",
                HeaderText = "ID",
                Width = 70
            });

            dgvManageCourts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CourtName",
                HeaderText = "Court Name",
                Width = 220
            });

            dgvManageCourts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CourtType",
                HeaderText = "Court Type",
                Width = 220
            });

            dgvManageCourts.Columns[dgvManageCourts.Columns.Count - 1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void ConfigureManageMyCourtsGrid()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CourtName",
                HeaderText = "Court Name",
                Width = 220
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CourtType",
                HeaderText = "Court Type",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dataGridView1.SelectionChanged -= dataGridView1_SelectionChanged;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
        }

        private void ConfigureManageCourtInputs()
        {
            cboManageCourtStatus.Items.Clear();
            cboManageCourtStatus.Items.AddRange(new object[] { "Available", "Under Maintenance", "Unavailable" });
            cboManageCourtStatus.SelectedIndex = 0;

            cboManageCourtType.Items.Clear();
            cboManageCourtType.Items.AddRange(CourtTypeOptions);
            cboManageCourtType.SelectedIndex = 0;
        }

        private void ConfigureManageMyCourtInputs()
        {
            if (!IsCourtAdmin)
            {
                return;
            }

            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new object[] { "Available", "Under Maintenance", "Unavailable" });
            comboBox1.SelectedIndex = 0;

            comboBox2.Items.Clear();
            comboBox2.Items.AddRange(CourtTypeOptions);
            comboBox2.SelectedIndex = 0;

            cbxAccessibility.Items.Clear();
            cbxAccessibility.Items.AddRange(new object[] { "Private", "Public" });
            cbxAccessibility.SelectedIndex = 0;
            cbxAccessibility.SelectedIndexChanged -= cbxAccessibility_SelectedIndexChanged;
            cbxAccessibility.SelectedIndexChanged += cbxAccessibility_SelectedIndexChanged;

            LoadCourtCities();
            cbxCourtCity.SelectedIndexChanged -= cbxCourtCity_SelectedIndexChanged;
            cbxCourtCity.SelectedIndexChanged += cbxCourtCity_SelectedIndexChanged;

            dtpOpeningHour.Format = DateTimePickerFormat.Time;
            dtpOpeningHour.ShowUpDown = true;
            dtpOpeningHour.Value = DateTime.Today.AddHours(8);
            dtpClosingHour.Format = DateTimePickerFormat.Time;
            dtpClosingHour.ShowUpDown = true;
            dtpClosingHour.Value = DateTime.Today.AddHours(17);

            textBox3.TextChanged -= textBox3_TextChanged;
            textBox3.TextChanged += textBox3_TextChanged;
            button5.Click -= button5_Click;
            button5.Click += button5_Click;
            button4.Click -= button4_Click;
            button4.Click += button4_Click;
            button3.Click -= button3_Click;
            button3.Click += button3_Click;
            btnUpdatePhoneNum.Click -= btnUpdatePhoneNum_Click;
            btnUpdatePhoneNum.Click += btnUpdatePhoneNum_Click;
        }

        private void ConfigureManageMyCourtsDesign()
        {
            if (!IsCourtAdmin)
            {
                return;
            }

            tabManageMyCourts.BackColor = ArenaSurface;
            tabManageMyCourts.AutoScroll = true;
            tabManageMyCourts.SizeChanged -= tabManageMyCourts_SizeChanged;
            tabManageMyCourts.SizeChanged += tabManageMyCourts_SizeChanged;

            const int contentWidth = 1386;
            int contentLeft = Math.Max(48, (tabManageMyCourts.ClientSize.Width - contentWidth) / 2);

            EnsureManageMyCourtsSummaryLabels();

            label13.Font = SectionFont;
            label13.ForeColor = ArenaSlate;
            label12.Font = new Font("Bahnschrift SemiBold", 20F, FontStyle.Bold);
            label12.ForeColor = TurfGreenDark;

            label13.Location = new Point(contentLeft, 146);
            label12.Location = new Point(contentLeft, 104);

            label7.Font = SectionFont;
            label7.ForeColor = ArenaInk;
            label7.Location = new Point(contentLeft + 1060, 102);
            textBox3.Location = new Point(contentLeft + 1060, 128);
            textBox3.Size = new Size(326, 30);
            textBox3.BackColor = ChalkWhite;
            textBox3.ForeColor = ArenaInk;

            dataGridView1.Location = new Point(contentLeft, 200);
            dataGridView1.Size = new Size(contentWidth, 260);
            StyleDataGrid(dataGridView1);

            int leftX = contentLeft;
            int midX = contentLeft + 374;
            int rightX = contentLeft + 748;
            int formTop = 514;

            label2.Text = "Court Name";
            label3.Text = "Court Type";
            label20.Text = "Hourly Rate";
            label21.Text = "Opening Hour";
            label23.Text = "Closing Hour";
            label4.Visible = false;
            comboBox1.Visible = false;

            PositionStandardLabelInput(label2, textBox1, leftX, formTop, 260);
            PositionStandardLabelInput(label3, comboBox2, midX, formTop, 260);
            PositionStandardLabelInput(label20, tbxHourlyRate, rightX, formTop, 260);
            PositionStandardLabelInput(label21, dtpOpeningHour, leftX, formTop + 78, 260);
            PositionStandardLabelInput(label23, dtpClosingHour, midX, formTop + 78, 260);
            PositionStandardLabelInput(label24, cbxAccessibility, rightX, formTop + 78, 260);
            PositionStandardLabelInput(lblCourtCity, cbxCourtCity, leftX, formTop + 156, 260);
            PositionStandardLabelInput(lblBarangay, cbxCourtBarangay, midX, formTop + 156, 260);
            PositionStandardLabelInput(lblStreet, tbxStreet, rightX, formTop + 156, 638);
            PositionStandardLabelInput(lblPhoneNum, tbxPhoneNum, leftX, formTop + 234, 260);
            btnUpdatePhoneNum.Location = new Point(contentLeft + 280, formTop + 258);

            label22.Font = SectionFont;
            label22.ForeColor = TurfGreenDark;
            label22.Location = new Point(contentLeft, formTop + 326);
            label22.Text = "Court Inclusions";
            clbInclusions.Location = new Point(contentLeft, formTop + 356);
            clbInclusions.Size = new Size(420, 150);
            clbInclusions.BackColor = ChalkWhite;

            label14.Location = new Point(contentLeft + 474, formTop + 326);
            label14.Font = SectionFont;
            label14.ForeColor = TurfGreenDark;
            panel5.Location = new Point(contentLeft + 474, formTop + 356);
            panel5.Size = new Size(470, 150);
            btnAddPhoto.Location = new Point(contentLeft + 474, formTop + 526);
            btnDeletePhoto.Location = new Point(contentLeft + 634, formTop + 526);

            EnsureManageCourtQrControls();
            UpdateManageMyCourtPaymentControls();
            if (lblManageCourtQrCode != null && pnlManageCourtQrCode != null && btnAddOrUpdateQrCode != null && btnDeleteQrCode != null)
            {
                lblManageCourtQrCode.Location = new Point(contentLeft + 990, formTop + 326);
                pnlManageCourtQrCode.Location = new Point(contentLeft + 990, formTop + 356);
                pnlManageCourtQrCode.Size = new Size(396, 150);
                btnAddOrUpdateQrCode.Location = new Point(contentLeft + 990, formTop + 526);
                btnDeleteQrCode.Location = new Point(contentLeft + 1150, formTop + 526);
            }

            button5.Location = new Point(contentLeft, formTop + 526);
            button4.Location = new Point(contentLeft + 160, formTop + 526);
            button3.Location = new Point(contentLeft + 320, formTop + 526);

            foreach (Button button in new[] { button5, button4, button3, btnUpdatePhoneNum, btnAddPhoto, btnDeletePhoto })
            {
                button.Size = new Size(140, 38);
                button.Font = SectionFont;
            }

            foreach (Button? button in new[] { btnAddOrUpdateQrCode, btnDeleteQrCode })
            {
                if (button == null)
                {
                    continue;
                }

                button.Size = new Size(140, 38);
                button.Font = SectionFont;
            }

            lblManageMyCourtsMessage.Location = new Point(contentLeft, formTop + 586);
            lblManageMyCourtsMessage.Size = new Size(contentWidth, 32);
            lblManageMyCourtsMessage.Font = BodyFont;

            tabManageMyCourts.AutoScrollMinSize = new Size(0, lblManageMyCourtsMessage.Bottom + 48);
        }

        private void EnsureOwnerDashboardReviewsPanel()
        {
            if (!IsCourtAdmin)
            {
                return;
            }

            if (pnlManageMyCourtReviews != null)
            {
                if (pnlManageMyCourtReviews.Parent != pnlMyReservationsScroll)
                {
                    pnlManageMyCourtReviews.Parent?.Controls.Remove(pnlManageMyCourtReviews);
                    pnlMyReservationsScroll.Controls.Add(pnlManageMyCourtReviews);
                }

                return;
            }

            pnlManageMyCourtReviews = new Panel
            {
                BackColor = ArenaCard,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label title = new Label
            {
                AutoSize = false,
                Font = new Font("Bahnschrift SemiBold", 15F, FontStyle.Bold),
                ForeColor = TurfGreenDark,
                Location = new Point(18, 14),
                Size = new Size(360, 32),
                Text = "Client Ratings and Comments"
            };

            cbxDashboardReviewCourt = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = BodyFont,
                Location = new Point(1180, 18),
                Size = new Size(360, 28)
            };
            cbxDashboardReviewCourt.SelectedIndexChanged += DashboardReviewCourt_SelectedIndexChanged;

            lblManageMyCourtReviewSummary = new Label
            {
                AutoSize = false,
                Font = SectionFont,
                ForeColor = ArenaSlate,
                Location = new Point(390, 18),
                Size = new Size(760, 26),
                Text = "Select a court to view ratings."
            };

            flpManageMyCourtReviews = new FlowLayoutPanel
            {
                AutoScroll = true,
                BackColor = Color.FromArgb(250, 251, 247),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };

            pnlManageMyCourtReviews.Controls.Add(flpManageMyCourtReviews);
            pnlManageMyCourtReviews.Controls.Add(lblManageMyCourtReviewSummary);
            pnlManageMyCourtReviews.Controls.Add(cbxDashboardReviewCourt);
            pnlManageMyCourtReviews.Controls.Add(title);
            pnlMyReservationsScroll.Controls.Add(pnlManageMyCourtReviews);
        }

        private void EnsureManageMyCourtsSummaryLabels()
        {
            label12 = EnsureManageMyCourtsSummaryLabel(label12, "label12", "0");
            label13 = EnsureManageMyCourtsSummaryLabel(label13, "label13", "Total Courts");
        }

        private Label EnsureManageMyCourtsSummaryLabel(Label? label, string name, string text)
        {
            if (label == null || label.IsDisposed)
            {
                label = new Label
                {
                    AutoSize = true,
                    Name = name,
                    Text = text
                };
            }

            if (label.Parent == null)
            {
                tabManageMyCourts.Controls.Add(label);
            }

            return label;
        }

        private void tabManageMyCourts_SizeChanged(object? sender, EventArgs e)
        {
            ConfigureManageMyCourtsDesign();
        }

        private int GetOwnerCourtCount()
        {
            return IsCourtAdmin && currentUserId.HasValue
                ? courtManager.GetCourtsForOwner(currentUserId.Value).Count
                : 0;
        }

        private void LoadOwnerDashboardReviews()
        {
            if (!IsCourtAdmin || !currentUserId.HasValue)
            {
                return;
            }

            EnsureOwnerDashboardReviewsPanel();
            List<CourtOption> courts = courtManager.GetCourtsForOwner(currentUserId.Value);
            if (cbxDashboardReviewCourt != null)
            {
                cbxDashboardReviewCourt.SelectedIndexChanged -= DashboardReviewCourt_SelectedIndexChanged;
                cbxDashboardReviewCourt.DataSource = null;
                cbxDashboardReviewCourt.DataSource = courts;
                cbxDashboardReviewCourt.DisplayMember = nameof(CourtOption.CourtName);
                cbxDashboardReviewCourt.ValueMember = nameof(CourtOption.CourtID);
                cbxDashboardReviewCourt.Visible = courts.Count > 1;
                cbxDashboardReviewCourt.SelectedIndexChanged += DashboardReviewCourt_SelectedIndexChanged;
            }

            if (courts.Count == 0)
            {
                ClearManageMyCourtReviews();
                return;
            }

            int courtId = selectedManageMyCourtId.HasValue && courts.Any(court => court.CourtID == selectedManageMyCourtId.Value)
                ? selectedManageMyCourtId.Value
                : courts[0].CourtID;
            selectedManageMyCourtId = courtId;

            if (cbxDashboardReviewCourt != null && courts.Count > 1)
            {
                cbxDashboardReviewCourt.SelectedValue = courtId;
            }

            LoadManageMyCourtReviews(courtId);
            LayoutMyReservationsTab();
        }

        private void DashboardReviewCourt_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cbxDashboardReviewCourt?.SelectedValue is int courtId)
            {
                selectedManageMyCourtId = courtId;
                LoadManageMyCourtReviews(courtId);
            }
        }

        private void cbxAccessibility_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateManageMyCourtPaymentControls();
        }

        private void UpdateManageMyCourtPaymentControls()
        {
            bool isPublic = IsSelectedManageMyCourtPublic();
            label20.Visible = true;
            tbxHourlyRate.Visible = true;
            label20.Text = isPublic ? "Hourly Rate (Optional)" : "Hourly Rate";

            EnsureManageCourtQrControls();
            if (lblManageCourtQrCode != null)
            {
                lblManageCourtQrCode.Text = isPublic ? "Cashless QR Code (Optional)" : "Cashless QR Code";
            }

            DisplayManageMyCourtQrCode(selectedManageMyCourtQrCodePath);
        }

        private bool IsSelectedManageMyCourtPublic()
        {
            return string.Equals(cbxAccessibility.SelectedItem?.ToString(), "Public", StringComparison.OrdinalIgnoreCase);
        }

        private static void PositionStandardLabelInput(Control label, Control input, int x, int y, int width)
        {
            label.AutoSize = false;
            label.Font = SectionFont;
            label.ForeColor = ArenaInk;
            label.Location = new Point(x, y);
            label.Size = new Size(width, 22);
            input.Location = new Point(x, y + 26);
            input.Size = new Size(width, input.Height);
            input.Font = BodyFont;
        }

        private void LoadCourtCities()
        {
            DataTable cities = courtManager.GetCities();
            cbxCourtCity.DataSource = null;
            cbxCourtCity.Items.Clear();
            cbxCourtCity.DisplayMember = "CityName";
            cbxCourtCity.ValueMember = "ID";
            cbxCourtCity.DataSource = cities;

            if (cities.Rows.Count > 0 && cbxCourtCity.Items.Count > 0)
            {
                cbxCourtCity.SelectedIndex = 0;
                LoadCourtBarangays(GetSelectedComboInt(cbxCourtCity));
            }
            else
            {
                cbxCourtBarangay.DataSource = null;
                cbxCourtBarangay.Items.Clear();
            }
        }

        private void LoadCourtBarangays(int? cityId, int? selectedBarangayId = null)
        {
            cbxCourtBarangay.DataSource = null;
            cbxCourtBarangay.Items.Clear();

            if (!cityId.HasValue)
            {
                return;
            }

            DataTable barangays = courtManager.GetBarangaysForCity(cityId.Value);
            cbxCourtBarangay.DisplayMember = "BarangayName";
            cbxCourtBarangay.ValueMember = "ID";
            cbxCourtBarangay.DataSource = barangays;

            if (selectedBarangayId.HasValue)
            {
                cbxCourtBarangay.SelectedValue = selectedBarangayId.Value;
            }
            else if (barangays.Rows.Count > 0)
            {
                cbxCourtBarangay.SelectedIndex = 0;
            }
        }

        private void cbxCourtCity_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadCourtBarangays(GetSelectedComboInt(cbxCourtCity));
        }

        private static int? GetSelectedComboInt(ComboBox comboBox)
        {
            if (comboBox.SelectedValue is int selectedInt)
            {
                return selectedInt;
            }

            if (comboBox.SelectedValue == null || comboBox.SelectedValue == DBNull.Value)
            {
                return null;
            }

            if (comboBox.SelectedValue != null && int.TryParse(comboBox.SelectedValue.ToString(), out int parsedValue))
            {
                return parsedValue;
            }

            if (comboBox.SelectedItem is DataRowView rowView &&
                rowView.Row.Table.Columns.Contains("ID") &&
                rowView["ID"] != DBNull.Value)
            {
                return Convert.ToInt32(rowView["ID"]);
            }

            return null;
        }

        private void LoadManageMyCourtPhoneNumber()
        {
            if (!IsCourtAdmin || !currentUserId.HasValue)
            {
                tbxPhoneNum.Text = string.Empty;
                return;
            }

            tbxPhoneNum.Text = userManager.GetPhoneNumber(currentUserId.Value);
        }

        private void btnUpdatePhoneNum_Click(object? sender, EventArgs e)
        {
            if (!IsCourtAdmin || !currentUserId.HasValue)
            {
                lblManageMyCourtsMessage.ForeColor = Color.Firebrick;
                lblManageMyCourtsMessage.Text = "Only court owners can update their phone number.";
                return;
            }

            bool updated = userManager.UpdatePhoneNumber(currentUserId.Value, tbxPhoneNum.Text);
            if (!updated)
            {
                lblManageMyCourtsMessage.ForeColor = Color.Firebrick;
                lblManageMyCourtsMessage.Text = "Phone number could not be updated.";
                return;
            }

            lblManageMyCourtsMessage.ForeColor = Color.ForestGreen;
            lblManageMyCourtsMessage.Text = "Phone number updated successfully.";
        }

        private void ConfigureManageMyCourtPhotoControls()
        {
            panel5.AutoScroll = true;
            panel5.BackColor = Color.White;
            panel5.BorderStyle = BorderStyle.FixedSingle;

            btnAddPhoto.Click -= btnAddManageMyCourtPhoto_Click;
            btnAddPhoto.Click += btnAddManageMyCourtPhoto_Click;
            btnDeletePhoto.Click -= btnDeleteManageMyCourtPhoto_Click;
            btnDeletePhoto.Click += btnDeleteManageMyCourtPhoto_Click;
            btnDeletePhoto.Enabled = false;

            EnsureManageCourtQrControls();
            if (btnAddOrUpdateQrCode != null)
            {
                btnAddOrUpdateQrCode.Click -= btnAddOrUpdateQrCode_Click;
                btnAddOrUpdateQrCode.Click += btnAddOrUpdateQrCode_Click;
            }

            if (btnDeleteQrCode != null)
            {
                btnDeleteQrCode.Click -= btnDeleteQrCode_Click;
                btnDeleteQrCode.Click += btnDeleteQrCode_Click;
                btnDeleteQrCode.Enabled = false;
            }
        }

        private void EnsureManageCourtQrControls()
        {
            if (lblManageCourtQrCode == null)
            {
                lblManageCourtQrCode = new Label
                {
                    AutoSize = false,
                    Font = SectionFont,
                    ForeColor = TurfGreenDark,
                    Size = new Size(260, 24),
                    Text = "Cashless QR Code"
                };
                tabManageMyCourts.Controls.Add(lblManageCourtQrCode);
            }

            if (pnlManageCourtQrCode == null)
            {
                pnlManageCourtQrCode = new Panel
                {
                    AutoScroll = true,
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };

                pbxManageCourtQrCode = new PictureBox
                {
                    BorderStyle = BorderStyle.FixedSingle,
                    Location = new Point(122, 12),
                    Size = new Size(126, 126),
                    SizeMode = PictureBoxSizeMode.Zoom
                };

                pnlManageCourtQrCode.Controls.Add(pbxManageCourtQrCode);
                tabManageMyCourts.Controls.Add(pnlManageCourtQrCode);
            }

            if (btnAddOrUpdateQrCode == null)
            {
                btnAddOrUpdateQrCode = new Button
                {
                    BackColor = TurfGreen,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.White,
                    Text = "Add QR"
                };
                btnAddOrUpdateQrCode.FlatAppearance.BorderSize = 0;
                tabManageMyCourts.Controls.Add(btnAddOrUpdateQrCode);
            }

            if (btnDeleteQrCode == null)
            {
                btnDeleteQrCode = new Button
                {
                    BackColor = ArenaSlate,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.White,
                    Text = "Delete QR"
                };
                btnDeleteQrCode.FlatAppearance.BorderSize = 0;
                tabManageMyCourts.Controls.Add(btnDeleteQrCode);
            }
        }

        private void LoadManageCourts()
        {
            if (!IsSystemOwner && !IsCourtAdmin)
            {
                return;
            }

            string searchText = txtManageCourtSearch.Text.Trim();
            string statusFilter = "All";
            DataTable courts = courtManager.SearchCourts(searchText, statusFilter, CurrentCourtOwnerFilter);

            dgvManageCourts.DataSource = courts;

            int total = courts.Rows.Count;
            lblManageCourtsTotalValue.Text = total.ToString();
            lblManageCourtsMessage.Text = total == 0 ? "No courts match the current filter." : string.Empty;
        }

        private void LoadManageMyCourts()
        {
            if (!IsCourtAdmin || !currentUserId.HasValue)
            {
                return;
            }

            string searchText = textBox3.Text.Trim();
            string statusFilter = "All";
            DataTable courts = courtManager.SearchCourts(searchText, statusFilter, currentUserId.Value);

            dataGridView1.DataSource = courts;

            int total = courts.Rows.Count;
            EnsureManageMyCourtsSummaryLabels();
            label12.Text = total.ToString();
            lblManageMyCourtsMessage.Text = total == 0 ? "No courts match the current filter." : string.Empty;

            if (total == 0)
            {
                selectedManageMyCourtId = null;
                textBox1.Text = string.Empty;
                comboBox2.SelectedIndex = comboBox2.Items.Count > 0 ? 0 : -1;
                comboBox1.SelectedIndex = comboBox1.Items.Count > 0 ? 0 : -1;
                ResetManageMyCourtDetails();
                ClearManageMyCourtPhotos();
                ClearManageMyCourtQrCode();
                ClearManageMyCourtReviews();
            }
        }

        private void dgvManageCourts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvManageCourts.CurrentRow?.DataBoundItem is not DataRowView selectedRow)
            {
                return;
            }

            txtManageCourtId.Text = selectedRow["CourtID"].ToString();
            txtManageCourtName.Text = selectedRow["CourtName"].ToString();
            cboManageCourtType.SelectedItem = selectedRow["CourtType"].ToString();
            cboManageCourtStatus.SelectedItem = selectedRow["Status"].ToString();
        }

        private void dataGridView1_SelectionChanged(object? sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is not DataRowView selectedRow)
            {
                return;
            }

            selectedManageMyCourtId = int.TryParse(selectedRow["CourtID"]?.ToString(), out int selectedCourtId)
                ? selectedCourtId
                : null;
            textBox1.Text = selectedRow["CourtName"].ToString();
            comboBox2.SelectedItem = selectedRow["CourtType"].ToString();
            comboBox1.SelectedItem = selectedRow["Status"].ToString();
            SetManageMyCourtDetails(selectedRow);

            if (selectedManageMyCourtId.HasValue)
            {
                LoadManageMyCourtPhotos(selectedManageMyCourtId.Value);
                LoadManageMyCourtQrCode(selectedRow);
            }
        }

        private void LoadManageMyCourtReviews(int courtId)
        {
            EnsureOwnerDashboardReviewsPanel();
            if (flpManageMyCourtReviews == null || lblManageMyCourtReviewSummary == null)
            {
                return;
            }

            flpManageMyCourtReviews.Controls.Clear();
            DataTable reviews = reservationManager.GetCourtReviews(courtId);
            if (reviews.Rows.Count == 0)
            {
                lblManageMyCourtReviewSummary.Text = "Overall Rating: No ratings yet";
                flpManageMyCourtReviews.Controls.Add(CreateTopRatedEmptyLabel("No client ratings or comments for this court yet."));
                return;
            }

            decimal averageRating = reviews.AsEnumerable().Average(row => Convert.ToDecimal(row["Rating"], CultureInfo.CurrentCulture));
            lblManageMyCourtReviewSummary.Text = $"Overall Rating: {averageRating:0.0}/5 from {reviews.Rows.Count} review{(reviews.Rows.Count == 1 ? string.Empty : "s")}";
            foreach (DataRow review in reviews.Rows)
            {
                flpManageMyCourtReviews.Controls.Add(CreateCourtReviewCard(review, flpManageMyCourtReviews.ClientSize.Width - 24));
            }
        }

        private void LoadManageMyCourtQrCode(DataRowView selectedRow)
        {
            selectedManageMyCourtQrCodePath = selectedRow.Row.Table.Columns.Contains("QrCodePath")
                ? selectedRow["QrCodePath"]?.ToString() ?? string.Empty
                : string.Empty;

            DisplayManageMyCourtQrCode(selectedManageMyCourtQrCodePath);
        }

        private void DisplayManageMyCourtQrCode(string qrCodePath)
        {
            EnsureManageCourtQrControls();
            if (pbxManageCourtQrCode == null)
            {
                return;
            }

            pbxManageCourtQrCode.Image?.Dispose();
            pbxManageCourtQrCode.Image = null;
            bool qrAllowed = true;
            pbxManageCourtQrCode.BackColor = Color.White;

            string imagePath = string.IsNullOrWhiteSpace(qrCodePath) ? string.Empty : ResolveCourtPhotoPath(qrCodePath);
            bool hasQrCode = qrAllowed && !string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath);
            if (hasQrCode)
            {
                pbxManageCourtQrCode.Image = LoadImageWithoutLocking(imagePath);
            }

            if (btnAddOrUpdateQrCode != null)
            {
                btnAddOrUpdateQrCode.Text = hasQrCode ? "Update QR" : "Add QR";
                btnAddOrUpdateQrCode.Enabled = qrAllowed;
                btnAddOrUpdateQrCode.BackColor = qrAllowed ? TurfGreen : ArenaSlate;
            }

            if (btnDeleteQrCode != null)
            {
                btnDeleteQrCode.Enabled = qrAllowed && hasQrCode;
                btnDeleteQrCode.BackColor = hasQrCode ? Color.Firebrick : ArenaSlate;
            }
        }

        private void LoadManageMyCourtPhotos(int courtId)
        {
            ClearManageMyCourtPhotos();
            panel5.Tag = courtId;

            List<CourtPhoto> photos = courtPhotoManager.GetPhotosForCourt(courtId)
                .Where(photo => photo.CourtID == courtId)
                .Where(photo => IsCourtPhotoPathForCourt(photo.PhotoPath, courtId))
                .ToList();
            if (photos.Count == 0)
            {
                panel5.Controls.Add(new Label
                {
                    Text = "No photos yet.",
                    AutoSize = false,
                    ForeColor = ArenaSlate,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = panel5.ClientSize
                });
                return;
            }

            int thumbnailIndex = 0;
            foreach (CourtPhoto photo in photos)
            {
                string imagePath = ResolveCourtPhotoPath(photo.PhotoPath);
                if (!File.Exists(imagePath))
                {
                    continue;
                }

                PictureBox pictureBox = new PictureBox
                {
                    BorderStyle = BorderStyle.FixedSingle,
                    Cursor = Cursors.Hand,
                    Image = LoadImageWithoutLocking(imagePath),
                    Location = new Point(12 + (thumbnailIndex * 114), 12),
                    Size = new Size(104, 82),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Tag = photo
                };

                pictureBox.Click += ManageMyCourtPhoto_Click;
                panel5.Controls.Add(pictureBox);
                thumbnailIndex++;
            }

            if (panel5.Controls.Count == 0)
            {
                panel5.Controls.Add(new Label
                {
                    Text = "Photo files were not found.",
                    AutoSize = false,
                    ForeColor = ArenaSlate,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = panel5.ClientSize
                });
            }
        }

        private void ClearManageMyCourtPhotos()
        {
            selectedManageMyCourtPhotoId = null;
            btnDeletePhoto.Enabled = false;
            panel5.Tag = null;

            foreach (Control control in panel5.Controls.Cast<Control>().ToList())
            {
                if (control is PictureBox pictureBox)
                {
                    pictureBox.Image?.Dispose();
                    pictureBox.Image = null;
                }

                control.Dispose();
            }

            panel5.Controls.Clear();
        }

        private void ClearManageMyCourtQrCode()
        {
            selectedManageMyCourtQrCodePath = string.Empty;
            DisplayManageMyCourtQrCode(string.Empty);
        }

        private void ClearManageMyCourtReviews()
        {
            if (!IsCourtAdmin)
            {
                return;
            }

            EnsureOwnerDashboardReviewsPanel();
            if (lblManageMyCourtReviewSummary == null || flpManageMyCourtReviews == null)
            {
                return;
            }

            lblManageMyCourtReviewSummary.Text = "Select a court to view ratings.";
            flpManageMyCourtReviews.Controls.Clear();
            flpManageMyCourtReviews.Controls.Add(CreateTopRatedEmptyLabel("Select a court to view client ratings and comments."));
        }

        private void ManageMyCourtPhoto_Click(object? sender, EventArgs e)
        {
            if (sender is not PictureBox selectedPictureBox || selectedPictureBox.Tag is not CourtPhoto photo)
            {
                return;
            }

            selectedManageMyCourtPhotoId = photo.CourtPhotoID;
            btnDeletePhoto.Enabled = true;

            foreach (Control control in panel5.Controls)
            {
                if (control is PictureBox pictureBox)
                {
                    pictureBox.BackColor = pictureBox == selectedPictureBox ? CourtOrange : Color.Transparent;
                    pictureBox.Padding = pictureBox == selectedPictureBox ? new Padding(3) : Padding.Empty;
                }
            }
        }

        private void btnAddManageMyCourtPhoto_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedManageMyCourtId(out int courtId))
            {
                lblManageMyCourtsMessage.ForeColor = Color.Firebrick;
                lblManageMyCourtsMessage.Text = "Select a court before adding photos.";
                return;
            }

            if (selectedManageMyCourtId != courtId)
            {
                lblManageMyCourtsMessage.ForeColor = Color.Firebrick;
                lblManageMyCourtsMessage.Text = "Select the court again before adding photos.";
                return;
            }

            using OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
                Multiselect = true,
                Title = "Choose court photos"
            };

            if (openFileDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            string courtPhotoDirectory = Path.Combine(GetCourtPhotoRootDirectory(), courtId.ToString(CultureInfo.InvariantCulture));
            Directory.CreateDirectory(courtPhotoDirectory);

            int added = 0;
            foreach (string sourcePath in openFileDialog.FileNames)
            {
                string extension = Path.GetExtension(sourcePath);
                string fileName = $"{Guid.NewGuid():N}{extension}";
                string destinationPath = Path.Combine(courtPhotoDirectory, fileName);
                File.Copy(sourcePath, destinationPath);

                string relativePath = Path.Combine("images", "courts", courtId.ToString(CultureInfo.InvariantCulture), fileName);
                if (courtPhotoManager.AddPhoto(courtId, relativePath))
                {
                    added++;
                }
                else if (File.Exists(destinationPath))
                {
                    File.Delete(destinationPath);
                }
            }

            LoadManageMyCourtPhotos(courtId);
            LoadBrowseCourts();
            LoadSelectedReservationCourtDetails();
            lblManageMyCourtsMessage.ForeColor = added > 0 ? Color.ForestGreen : Color.Firebrick;
            lblManageMyCourtsMessage.Text = added > 0 ? $"{added} photo(s) added." : "No photos were added.";
        }

        private void btnDeleteManageMyCourtPhoto_Click(object? sender, EventArgs e)
        {
            if (!selectedManageMyCourtPhotoId.HasValue)
            {
                lblManageMyCourtsMessage.ForeColor = Color.Firebrick;
                lblManageMyCourtsMessage.Text = "Select a photo to delete.";
                return;
            }

            CourtPhoto? photo = courtPhotoManager.GetPhoto(selectedManageMyCourtPhotoId.Value);
            if (photo == null)
            {
                lblManageMyCourtsMessage.ForeColor = Color.Firebrick;
                lblManageMyCourtsMessage.Text = "Photo record was not found.";
                return;
            }

            if (!TryGetSelectedManageMyCourtId(out int courtId) || selectedManageMyCourtId != courtId || photo.CourtID != courtId)
            {
                lblManageMyCourtsMessage.ForeColor = Color.Firebrick;
                lblManageMyCourtsMessage.Text = "Select the matching court before deleting this photo.";
                return;
            }

            if (!IsCourtPhotoPathForCourt(photo.PhotoPath, courtId))
            {
                lblManageMyCourtsMessage.ForeColor = Color.Firebrick;
                lblManageMyCourtsMessage.Text = "This photo does not belong to the selected court.";
                return;
            }

            bool deleted = courtPhotoManager.DeletePhoto(photo.CourtPhotoID);
            if (!deleted)
            {
                lblManageMyCourtsMessage.ForeColor = Color.Firebrick;
                lblManageMyCourtsMessage.Text = "Photo could not be deleted.";
                return;
            }

            string imagePath = ResolveCourtPhotoPath(photo.PhotoPath);
            if (File.Exists(imagePath))
            {
                File.Delete(imagePath);
            }

            LoadManageMyCourtPhotos(courtId);
            LoadBrowseCourts();
            LoadSelectedReservationCourtDetails();
            lblManageMyCourtsMessage.ForeColor = Color.ForestGreen;
            lblManageMyCourtsMessage.Text = "Photo deleted successfully.";
        }

        private void btnAddOrUpdateQrCode_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedManageMyCourtId(out int courtId))
            {
                lblManageMyCourtsMessage.ForeColor = Color.Firebrick;
                lblManageMyCourtsMessage.Text = "Select a court before adding a QR code.";
                return;
            }

            using OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
                Multiselect = false,
                Title = "Choose cashless payment QR code"
            };

            if (openFileDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            string courtPhotoDirectory = Path.Combine(GetCourtPhotoRootDirectory(), courtId.ToString(CultureInfo.InvariantCulture));
            Directory.CreateDirectory(courtPhotoDirectory);

            string oldQrCodePath = selectedManageMyCourtQrCodePath;
            string extension = Path.GetExtension(openFileDialog.FileName);
            string fileName = $"qr-{Guid.NewGuid():N}{extension}";
            string destinationPath = Path.Combine(courtPhotoDirectory, fileName);
            File.Copy(openFileDialog.FileName, destinationPath);

            string relativePath = Path.Combine("images", "courts", courtId.ToString(CultureInfo.InvariantCulture), fileName);
            if (!courtManager.UpdateCourtQrCode(courtId, relativePath))
            {
                if (File.Exists(destinationPath))
                {
                    File.Delete(destinationPath);
                }

                lblManageMyCourtsMessage.ForeColor = Color.Firebrick;
                lblManageMyCourtsMessage.Text = "QR code could not be saved.";
                return;
            }

            DeleteCourtQrCodeFile(oldQrCodePath);
            selectedManageMyCourtQrCodePath = relativePath;
            DisplayManageMyCourtQrCode(relativePath);
            RefreshCourtViews();
            lblManageMyCourtsMessage.ForeColor = Color.ForestGreen;
            lblManageMyCourtsMessage.Text = string.IsNullOrWhiteSpace(oldQrCodePath) ? "QR code added." : "QR code updated.";
        }

        private void btnDeleteQrCode_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedManageMyCourtId(out int courtId))
            {
                lblManageMyCourtsMessage.ForeColor = Color.Firebrick;
                lblManageMyCourtsMessage.Text = "Select a court before deleting a QR code.";
                return;
            }

            if (string.IsNullOrWhiteSpace(selectedManageMyCourtQrCodePath))
            {
                lblManageMyCourtsMessage.ForeColor = Color.Firebrick;
                lblManageMyCourtsMessage.Text = "This court has no QR code to delete.";
                return;
            }

            string oldQrCodePath = selectedManageMyCourtQrCodePath;
            if (!courtManager.UpdateCourtQrCode(courtId, null))
            {
                lblManageMyCourtsMessage.ForeColor = Color.Firebrick;
                lblManageMyCourtsMessage.Text = "QR code could not be deleted.";
                return;
            }

            DeleteCourtQrCodeFile(oldQrCodePath);
            selectedManageMyCourtQrCodePath = string.Empty;
            DisplayManageMyCourtQrCode(string.Empty);
            RefreshCourtViews();
            lblManageMyCourtsMessage.ForeColor = Color.ForestGreen;
            lblManageMyCourtsMessage.Text = "QR code deleted. Cashless payment is now disabled for this court.";
        }

        private bool TryGetSelectedManageMyCourtId(out int courtId)
        {
            courtId = 0;
            if (dataGridView1.CurrentRow?.DataBoundItem is not DataRowView selectedRow)
            {
                return false;
            }

            return int.TryParse(selectedRow["CourtID"]?.ToString(), out courtId);
        }

        private static Image LoadImageWithoutLocking(string imagePath)
        {
            using FileStream stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using Image image = Image.FromStream(stream);
            return new Bitmap(image);
        }

        private static string GetCourtPhotoRootDirectory()
        {
            string projectImagesDirectory = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\images"));
            string imagesDirectory = Directory.Exists(projectImagesDirectory)
                ? projectImagesDirectory
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");

            return Path.Combine(imagesDirectory, "courts");
        }

        private static string GetEventPhotoRootDirectory()
        {
            string projectImagesDirectory = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\images"));
            string imagesDirectory = Directory.Exists(projectImagesDirectory)
                ? projectImagesDirectory
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");

            return Path.Combine(imagesDirectory, "events");
        }

        private static string ResolveCourtPhotoPath(string photoPath)
        {
            if (Path.IsPathRooted(photoPath))
            {
                return photoPath;
            }

            string projectPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\", photoPath));
            if (File.Exists(projectPath))
            {
                return projectPath;
            }

            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, photoPath);
        }

        private static bool IsCourtPhotoPathForCourt(string photoPath, int courtId)
        {
            if (string.IsNullOrWhiteSpace(photoPath))
            {
                return false;
            }

            string normalizedPath = photoPath.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
            string courtFolder = Path.Combine("images", "courts", courtId.ToString(CultureInfo.InvariantCulture));
            return normalizedPath.Contains(courtFolder, StringComparison.OrdinalIgnoreCase);
        }

        private static string ResolveEventPhotoPath(string photoPath)
        {
            if (Path.IsPathRooted(photoPath))
            {
                return photoPath;
            }

            string projectPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\", photoPath));
            if (File.Exists(projectPath))
            {
                return projectPath;
            }

            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, photoPath);
        }

        private static void DeleteEventPhotoFile(string photoPath)
        {
            if (string.IsNullOrWhiteSpace(photoPath))
            {
                return;
            }

            string imagePath = ResolveEventPhotoPath(photoPath);
            if (File.Exists(imagePath))
            {
                File.Delete(imagePath);
            }
        }

        private static void DeleteCourtQrCodeFile(string qrCodePath)
        {
            if (string.IsNullOrWhiteSpace(qrCodePath))
            {
                return;
            }

            string imagePath = ResolveCourtPhotoPath(qrCodePath);
            if (File.Exists(imagePath))
            {
                File.Delete(imagePath);
            }
        }

        private void btnManageCourtAdd_Click(object sender, EventArgs e)
        {
            if (!IsCourtAdmin || !currentUserId.HasValue)
            {
                lblManageCourtsMessage.Text = "Only court admins can add courts under their own account.";
                return;
            }

            if (!TryGetCourtFormValues(out string courtName, out string courtType, out string status))
            {
                return;
            }

            if (courtManager.CourtNameExists(courtName))
            {
                lblManageCourtsMessage.Text = "A court with that name already exists.";
                return;
            }

            bool created = courtManager.CreateCourt(courtName, courtType, status, currentUserId.Value);
            if (!created)
            {
                lblManageCourtsMessage.Text = "Court could not be created.";
                return;
            }

            lblManageCourtsMessage.Text = "Court created successfully.";
            ResetManageCourtForm();
            RefreshCourtViews();
        }

        private void btnManageCourtUpdate_Click(object sender, EventArgs e)
        {
            if (!IsSystemOwner && !IsCourtAdmin)
            {
                lblManageCourtsMessage.Text = "You do not have permission to update courts.";
                return;
            }

            if (!int.TryParse(txtManageCourtId.Text, out int courtId))
            {
                lblManageCourtsMessage.Text = "Select a court to update.";
                return;
            }

            if (!TryGetCourtFormValues(out string courtName, out string courtType, out string status))
            {
                return;
            }

            if (courtManager.CourtNameExists(courtName, courtId))
            {
                lblManageCourtsMessage.Text = "A different court already uses that name.";
                return;
            }

            bool updated = courtManager.UpdateCourt(courtId, courtName, courtType, status);
            if (!updated)
            {
                lblManageCourtsMessage.Text = "Court could not be updated.";
                return;
            }

            lblManageCourtsMessage.Text = $"Court #{courtId} updated successfully.";
            RefreshCourtViews();
        }

        private void btnManageCourtDelete_Click(object sender, EventArgs e)
        {
            if (!IsSystemOwner && !IsCourtAdmin)
            {
                lblManageCourtsMessage.Text = "You do not have permission to delete courts.";
                return;
            }

            if (!int.TryParse(txtManageCourtId.Text, out int courtId))
            {
                lblManageCourtsMessage.Text = "Select a court to delete.";
                return;
            }

            if (!IsSystemOwner && courtManager.HasReservations(courtId))
            {
                lblManageCourtsMessage.Text = "This court already has reservation records. Update its status instead of deleting it.";
                return;
            }

            string courtName = string.IsNullOrWhiteSpace(txtManageCourtName.Text)
                ? $"court #{courtId}"
                : txtManageCourtName.Text.Trim();
            if (!ModernConfirmDialog.ShowDeleteCourtConfirmation(this, courtName, IsSystemOwner))
            {
                return;
            }

            List<CourtPhoto> courtPhotos = courtPhotoManager.GetPhotosForCourt(courtId);
            string qrCodePath = dgvManageCourts.CurrentRow?.DataBoundItem is DataRowView selectedRow &&
                                selectedRow.Row.Table.Columns.Contains("QrCodePath")
                ? selectedRow["QrCodePath"]?.ToString() ?? string.Empty
                : string.Empty;
            bool deleted = IsSystemOwner
                ? courtManager.DeleteCourtAndRelatedRecords(courtId)
                : courtManager.DeleteCourt(courtId);
            if (!deleted)
            {
                lblManageCourtsMessage.Text = "Court could not be deleted.";
                return;
            }

            DeleteCourtPhotoFiles(courtPhotos);
            DeleteCourtQrCodeFile(qrCodePath);
            courtPhotoManager.DeletePhotosForCourt(courtId);
            lblManageCourtsMessage.Text = $"Court #{courtId} deleted successfully.";
            ResetManageCourtForm();
            RefreshCourtViews();
        }

        private void btnManageCourtClear_Click(object sender, EventArgs e)
        {
            ResetManageCourtForm();
            lblManageCourtsMessage.Text = string.Empty;
        }

        private void btnManageCourtRefresh_Click(object sender, EventArgs e)
        {
            LoadManageCourts();
        }

        private void txtManageCourtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadManageCourts();
        }

        private void cboManageCourtStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadManageCourts();
        }

        private void button5_Click(object? sender, EventArgs e)
        {
            if (!IsCourtAdmin || !currentUserId.HasValue)
            {
                lblManageMyCourtsMessage.Text = "Only court admins can add courts under their own account.";
                return;
            }

            if (!TryGetManageMyCourtFormValues(
                out string courtName,
                out string courtType,
                out string status,
                out DateTime openingHour,
                out DateTime closingHour,
                out decimal hourlyRate,
                out string accessibility,
                out string inclusions,
                out int cityId,
                out int barangayId,
                out string streetAddress))
            {
                return;
            }

            if (courtManager.CourtNameExists(courtName))
            {
                lblManageMyCourtsMessage.Text = "A court with that name already exists.";
                return;
            }

            bool created = courtManager.CreateCourt(
                courtName,
                courtType,
                status,
                currentUserId.Value,
                openingHour,
                closingHour,
                hourlyRate,
                accessibility,
                inclusions,
                cityId,
                barangayId,
                streetAddress);
            if (!created)
            {
                lblManageMyCourtsMessage.Text = "Court could not be created.";
                return;
            }

            lblManageMyCourtsMessage.ForeColor = Color.ForestGreen;
            lblManageMyCourtsMessage.Text = "Court created successfully.";
            ResetManageMyCourtForm();
            RefreshCourtViews();
        }

        private void button4_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedManageMyCourtId(out int courtId))
            {
                lblManageMyCourtsMessage.Text = "Select a court to update.";
                return;
            }

            if (!TryGetManageMyCourtFormValues(
                out string courtName,
                out string courtType,
                out string status,
                out DateTime openingHour,
                out DateTime closingHour,
                out decimal hourlyRate,
                out string accessibility,
                out string inclusions,
                out int cityId,
                out int barangayId,
                out string streetAddress))
            {
                return;
            }

            if (courtManager.CourtNameExists(courtName, courtId))
            {
                lblManageMyCourtsMessage.Text = "A different court already uses that name.";
                return;
            }

            bool updated = courtManager.UpdateCourt(
                courtId,
                courtName,
                courtType,
                status,
                openingHour,
                closingHour,
                hourlyRate,
                accessibility,
                inclusions,
                cityId,
                barangayId,
                streetAddress);
            if (!updated)
            {
                lblManageMyCourtsMessage.Text = "Court could not be updated.";
                return;
            }

            lblManageMyCourtsMessage.ForeColor = Color.ForestGreen;
            lblManageMyCourtsMessage.Text = $"Court #{courtId} updated successfully.";
            RefreshCourtViews();
        }

        private void button3_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedManageMyCourtId(out int courtId))
            {
                lblManageMyCourtsMessage.Text = "Select a court to delete.";
                return;
            }

            if (courtManager.HasReservations(courtId))
            {
                lblManageMyCourtsMessage.Text = "This court already has reservation records. Update its status instead of deleting it.";
                return;
            }

            List<CourtPhoto> courtPhotos = courtPhotoManager.GetPhotosForCourt(courtId);
            string qrCodePath = dataGridView1.CurrentRow?.DataBoundItem is DataRowView selectedRow &&
                                selectedRow.Row.Table.Columns.Contains("QrCodePath")
                ? selectedRow["QrCodePath"]?.ToString() ?? string.Empty
                : string.Empty;
            bool deleted = courtManager.DeleteCourt(courtId);
            if (!deleted)
            {
                lblManageMyCourtsMessage.Text = "Court could not be deleted.";
                return;
            }

            DeleteCourtPhotoFiles(courtPhotos);
            DeleteCourtQrCodeFile(qrCodePath);
            courtPhotoManager.DeletePhotosForCourt(courtId);
            lblManageMyCourtsMessage.ForeColor = Color.ForestGreen;
            lblManageMyCourtsMessage.Text = $"Court #{courtId} deleted successfully.";
            ResetManageMyCourtForm();
            RefreshCourtViews();
        }

        private void textBox3_TextChanged(object? sender, EventArgs e)
        {
            LoadManageMyCourts();
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (suppressTabSelectionChanged)
            {
                return;
            }

            if (tabMain.SelectedTab != tabLogout)
            {
                lastSelectedTabIndex = tabMain.SelectedIndex;
                if (IsClient && tabMain.SelectedTab == tabMainDashboard)
                {
                    LoadBrowseCourts();
                }
                return;
            }

            if (!ModernConfirmDialog.ShowLogoutConfirmation(this))
            {
                suppressTabSelectionChanged = true;
                tabMain.SelectedIndex = Math.Max(0, lastSelectedTabIndex);
                suppressTabSelectionChanged = false;
                return;
            }

            LoginForm? loginForm = Application.OpenForms.OfType<LoginForm>().FirstOrDefault();
            if (loginForm == null || loginForm.IsDisposed)
            {
                loginForm = new LoginForm();
            }

            Hide();
            loginForm.PrepareForLogout(currentUsername);
            BeginInvoke(new Action(Dispose));
        }

        private bool TryGetCourtFormValues(out string courtName, out string courtType, out string status)
        {
            courtName = txtManageCourtName.Text.Trim();
            courtType = cboManageCourtType.SelectedItem?.ToString() ?? string.Empty;
            status = cboManageCourtStatus.SelectedItem?.ToString() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(courtName))
            {
                lblManageCourtsMessage.Text = "Enter a court name.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(courtType))
            {
                lblManageCourtsMessage.Text = "Select a court type.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(status))
            {
                lblManageCourtsMessage.Text = "Select a court status.";
                return false;
            }

            return true;
        }

        private bool TryGetManageMyCourtFormValues(
            out string courtName,
            out string courtType,
            out string status,
            out DateTime openingHour,
            out DateTime closingHour,
            out decimal hourlyRate,
            out string accessibility,
            out string inclusions,
            out int cityId,
            out int barangayId,
            out string streetAddress)
        {
            courtName = textBox1.Text.Trim();
            courtType = comboBox2.SelectedItem?.ToString() ?? string.Empty;
            status = comboBox1.SelectedItem?.ToString() ?? string.Empty;
            openingHour = DateTime.Today.Add(dtpOpeningHour.Value.TimeOfDay);
            closingHour = DateTime.Today.Add(dtpClosingHour.Value.TimeOfDay);
            hourlyRate = 0m;
            accessibility = cbxAccessibility.SelectedItem?.ToString() ?? string.Empty;
            inclusions = GetSelectedCourtInclusions();
            cityId = GetSelectedComboInt(cbxCourtCity) ?? 0;
            barangayId = GetSelectedComboInt(cbxCourtBarangay) ?? 0;
            streetAddress = tbxStreet.Text.Trim();

            lblManageMyCourtsMessage.ForeColor = Color.Firebrick;

            if (string.IsNullOrWhiteSpace(courtName))
            {
                lblManageMyCourtsMessage.Text = "Enter a court name.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(courtType))
            {
                lblManageMyCourtsMessage.Text = "Select a court type.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(status))
            {
                lblManageMyCourtsMessage.Text = "Select a court status.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(accessibility))
            {
                lblManageMyCourtsMessage.Text = "Select court accessibility.";
                return false;
            }

            if (openingHour >= closingHour)
            {
                lblManageMyCourtsMessage.Text = "Opening hour must be earlier than closing hour.";
                return false;
            }

            string hourlyRateText = tbxHourlyRate.Text.Trim();
            if (accessibility.Equals("Public", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(hourlyRateText))
            {
                hourlyRate = 0m;
            }
            else if (!decimal.TryParse(
                         hourlyRateText,
                         NumberStyles.Number | NumberStyles.AllowCurrencySymbol,
                         CultureInfo.CurrentCulture,
                         out hourlyRate) ||
                     hourlyRate < 0)
            {
                lblManageMyCourtsMessage.Text = accessibility.Equals("Public", StringComparison.OrdinalIgnoreCase)
                    ? "Enter a valid hourly rate or leave it blank for a free public court."
                    : "Enter a valid hourly rate.";
                return false;
            }

            if (cityId == 0)
            {
                lblManageMyCourtsMessage.Text = "Select a court city.";
                return false;
            }

            if (barangayId == 0)
            {
                lblManageMyCourtsMessage.Text = "Select a court barangay.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(streetAddress))
            {
                lblManageMyCourtsMessage.Text = "Enter the court street address.";
                return false;
            }

            return true;
        }

        private string GetSelectedCourtInclusions()
        {
            return string.Join(", ", clbInclusions.CheckedItems.Cast<object>().Select(item => item.ToString()));
        }

        private void SetCheckedCourtInclusions(string inclusions)
        {
            HashSet<string> selectedInclusions = inclusions
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            for (int index = 0; index < clbInclusions.Items.Count; index++)
            {
                string itemText = clbInclusions.Items[index]?.ToString() ?? string.Empty;
                clbInclusions.SetItemChecked(index, selectedInclusions.Contains(itemText));
            }
        }

        private void SetManageMyCourtDetails(DataRowView selectedRow)
        {
            dtpOpeningHour.Value = GetCourtTimeValue(selectedRow, "OpeningHour", DateTime.Today.AddHours(8));
            dtpClosingHour.Value = GetCourtTimeValue(selectedRow, "ClosingHour", DateTime.Today.AddHours(17));

            if (selectedRow.Row.Table.Columns.Contains("HourlyRate") && selectedRow["HourlyRate"] != DBNull.Value)
            {
                decimal hourlyRate = Convert.ToDecimal(selectedRow["HourlyRate"]);
                tbxHourlyRate.Text = hourlyRate.ToString("0.##", CultureInfo.CurrentCulture);
            }
            else
            {
                tbxHourlyRate.Text = string.Empty;
            }

            string accessibility = selectedRow.Row.Table.Columns.Contains("Accessibility")
                ? selectedRow["Accessibility"]?.ToString() ?? string.Empty
                : string.Empty;

            cbxAccessibility.SelectedItem = string.IsNullOrWhiteSpace(accessibility)
                ? "Private"
                : accessibility;
            UpdateManageMyCourtPaymentControls();

            string inclusions = selectedRow.Row.Table.Columns.Contains("Inclusions")
                ? selectedRow["Inclusions"]?.ToString() ?? string.Empty
                : string.Empty;

            SetCheckedCourtInclusions(inclusions);

            int? cityId = GetRowInt(selectedRow, "CityID");
            int? barangayId = GetRowInt(selectedRow, "BarangayID");
            if (cityId.HasValue)
            {
                cbxCourtCity.SelectedValue = cityId.Value;
                LoadCourtBarangays(cityId.Value, barangayId);
            }
            else
            {
                cbxCourtCity.SelectedIndex = cbxCourtCity.Items.Count > 0 ? 0 : -1;
                LoadCourtBarangays(GetSelectedComboInt(cbxCourtCity), barangayId);
            }

            tbxStreet.Text = selectedRow.Row.Table.Columns.Contains("StreetAddress")
                ? selectedRow["StreetAddress"]?.ToString() ?? string.Empty
                : string.Empty;
        }

        private static int? GetRowInt(DataRowView row, string columnName)
        {
            if (!row.Row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                return null;
            }

            return Convert.ToInt32(row[columnName]);
        }

        private static DateTime GetCourtTimeValue(DataRowView selectedRow, string columnName, DateTime fallback)
        {
            if (!selectedRow.Row.Table.Columns.Contains(columnName) || selectedRow[columnName] == DBNull.Value)
            {
                return fallback;
            }

            DateTime value = Convert.ToDateTime(selectedRow[columnName]);
            return DateTime.Today.Add(value.TimeOfDay);
        }

        private void ResetManageMyCourtDetails()
        {
            dtpOpeningHour.Value = DateTime.Today.AddHours(8);
            dtpClosingHour.Value = DateTime.Today.AddHours(17);
            tbxHourlyRate.Text = string.Empty;
            cbxAccessibility.SelectedIndex = cbxAccessibility.Items.Count > 0 ? 0 : -1;
            UpdateManageMyCourtPaymentControls();
            SetCheckedCourtInclusions(string.Empty);
            cbxCourtCity.SelectedIndex = cbxCourtCity.Items.Count > 0 ? 0 : -1;
            LoadCourtBarangays(GetSelectedComboInt(cbxCourtCity));
            tbxStreet.Text = string.Empty;
        }

        private void ResetManageCourtForm()
        {
            txtManageCourtId.Text = string.Empty;
            txtManageCourtName.Text = string.Empty;
            cboManageCourtType.SelectedIndex = cboManageCourtType.Items.Count > 0 ? 0 : -1;
            cboManageCourtStatus.SelectedIndex = cboManageCourtStatus.Items.Count > 0 ? 0 : -1;
        }

        private void ResetManageMyCourtForm()
        {
            selectedManageMyCourtId = null;
            textBox1.Text = string.Empty;
            comboBox2.SelectedIndex = comboBox2.Items.Count > 0 ? 0 : -1;
            comboBox1.SelectedIndex = comboBox1.Items.Count > 0 ? 0 : -1;
            ResetManageMyCourtDetails();
            ClearManageMyCourtPhotos();
            ClearManageMyCourtQrCode();
            ClearManageMyCourtReviews();
        }

        private static void DeleteCourtPhotoFiles(IEnumerable<CourtPhoto> courtPhotos)
        {
            foreach (CourtPhoto photo in courtPhotos)
            {
                string photoPath = ResolveCourtPhotoPath(photo.PhotoPath);
                if (File.Exists(photoPath))
                {
                    File.Delete(photoPath);
                }
            }
        }

        private void RefreshCourtViews()
        {
            LoadManageCourts();
            LoadManageMyCourts();
            LoadCourts();
            LoadBrowseCourts();
            LoadSelectedReservationCourtDetails();
            LoadReports();
        }

        private void ConfigureMessagesView()
        {
            Panel activePanel = IsAdminRole ? pnlAdminMessages : pnlClientMessages;
            Panel inactivePanel = IsAdminRole ? pnlClientMessages : pnlAdminMessages;

            activePanel.Visible = true;
            inactivePanel.Visible = false;
            activePanel.BackColor = ArenaCard;
            activePanel.BorderStyle = BorderStyle.None;
            activePanel.Location = new Point(90, 100);
            activePanel.Size = new Size(1728, 820);

            EnsureMessageSearchControls(activePanel);

            lstAdminConversations.Parent = activePanel;
            lstAdminConversations.Location = new Point(22, 64);
            lstAdminConversations.Size = new Size(390, 670);
            lstAdminConversations.BackColor = Color.FromArgb(247, 249, 244);
            lstAdminConversations.ForeColor = ArenaInk;
            lstAdminConversations.Font = BodyFont;

            ListBox messageList = CurrentMessageList;
            TextBox messageBox = CurrentMessageTextBox;
            Button sendButton = CurrentMessageSendButton;
            Label infoLabel = CurrentMessageInfoLabel;

            messageList.Parent = activePanel;
            messageList.Location = new Point(440, 64);
            messageList.Size = new Size(1258, 670);
            messageList.BackColor = Color.FromArgb(250, 251, 247);
            messageList.ForeColor = ArenaInk;
            messageList.Font = BodyFont;
            ConfigureWrappedMessageList(messageList);

            infoLabel.Parent = activePanel;
            infoLabel.Location = new Point(440, 22);
            infoLabel.AutoSize = false;
            infoLabel.Size = new Size(980, 28);
            infoLabel.Font = SectionFont;
            infoLabel.ForeColor = TurfGreenDark;

            messageBox.Parent = activePanel;
            messageBox.Location = new Point(440, 746);
            messageBox.Size = new Size(1010, 30);
            messageBox.Font = BodyFont;

            sendButton.Parent = activePanel;
            sendButton.Location = new Point(1460, 742);
            sendButton.Size = new Size(116, 38);
            sendButton.Text = "Send";
            StyleButton(sendButton, CourtOrange);

            btnDeleteClientConversation.Parent = activePanel;
            btnDeleteClientConversation.Location = new Point(22, 744);
            btnDeleteClientConversation.Size = new Size(180, 38);
            btnDeleteClientConversation.Text = "Delete Chat";
            btnDeleteClientConversation.Visible = true;
            btnDeleteClientConversation.Enabled = true;
            StyleButton(btnDeleteClientConversation, ArenaSlate);

            if (btnDeleteSelectedMessage != null)
            {
                btnDeleteSelectedMessage.Parent = activePanel;
                btnDeleteSelectedMessage.Location = new Point(1586, 742);
                btnDeleteSelectedMessage.Size = new Size(112, 38);
                btnDeleteSelectedMessage.Text = "Delete";
                StyleButton(btnDeleteSelectedMessage, ArenaSlate);
                btnDeleteSelectedMessage.BringToFront();
            }

            lblAdminPendingReservations.Visible = IsCourtAdmin || IsSystemOwner;
            lblAdminPendingReservations.Parent = activePanel;
            lblAdminPendingReservations.Location = new Point(1428, 24);

            lstAdminConversations.SelectedIndexChanged -= lstAdminConversations_SelectedIndexChanged;
            lstAdminConversations.SelectedIndexChanged += lstAdminConversations_SelectedIndexChanged;
        }

        private void ConfigureWrappedMessageList(ListBox listBox)
        {
            listBox.HorizontalScrollbar = false;
            listBox.DrawMode = DrawMode.OwnerDrawVariable;
            listBox.MeasureItem -= WrappedMessageList_MeasureItem;
            listBox.MeasureItem += WrappedMessageList_MeasureItem;
            listBox.DrawItem -= WrappedMessageList_DrawItem;
            listBox.DrawItem += WrappedMessageList_DrawItem;
        }

        private void WrappedMessageList_MeasureItem(object? sender, MeasureItemEventArgs e)
        {
            if (sender is not ListBox listBox || e.Index < 0 || e.Index >= listBox.Items.Count)
            {
                return;
            }

            string text = listBox.Items[e.Index]?.ToString() ?? string.Empty;
            Size proposedSize = new Size(Math.Max(80, listBox.ClientSize.Width - 16), int.MaxValue);
            Size textSize = TextRenderer.MeasureText(text, listBox.Font, proposedSize, TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
            e.ItemHeight = Math.Max(34, textSize.Height + 12);
            e.ItemWidth = proposedSize.Width;
        }

        private void WrappedMessageList_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (sender is not ListBox listBox || e.Index < 0 || e.Index >= listBox.Items.Count)
            {
                return;
            }

            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color backColor = selected ? Color.FromArgb(214, 234, 219) : listBox.BackColor;
            Color foreColor = ArenaInk;
            using SolidBrush backgroundBrush = new SolidBrush(backColor);
            e.Graphics.FillRectangle(backgroundBrush, e.Bounds);

            Rectangle textBounds = new Rectangle(e.Bounds.Left + 8, e.Bounds.Top + 6, e.Bounds.Width - 16, e.Bounds.Height - 10);
            TextRenderer.DrawText(
                e.Graphics,
                listBox.Items[e.Index]?.ToString() ?? string.Empty,
                listBox.Font,
                textBounds,
                foreColor,
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);

            e.DrawFocusRectangle();
        }

        private ListBox CurrentMessageList => IsAdminRole ? lstAdminMessages : lstClientMessages;
        private TextBox CurrentMessageTextBox => IsAdminRole ? txtAdminMessage : txtClientMessage;
        private Button CurrentMessageSendButton => IsAdminRole ? btnAdminSendMessage : btnClientSendMessage;
        private Label CurrentMessageInfoLabel => IsAdminRole ? lblAdminMessagesInfo : lblClientMessagesInfo;

        private void EnsureMessageSearchControls(Panel activePanel)
        {
            if (txtMessageContactSearch == null)
            {
                txtMessageContactSearch = new TextBox
                {
                    Font = BodyFont,
                    Location = new Point(22, 22),
                    Size = new Size(390, 30)
                };
                txtMessageContactSearch.TextChanged += MessageContactSearch_TextChanged;
            }

            if (btnDeleteSelectedMessage == null)
            {
                btnDeleteSelectedMessage = new Button();
                btnDeleteSelectedMessage.Click += btnDeleteSelectedMessage_Click;
            }

            txtMessageContactSearch.Parent = activePanel;
            txtMessageContactSearch.PlaceholderText = "Search contacts";
            txtMessageContactSearch.BringToFront();
        }

        private void LoadMessages()
        {
            LoadMessageContacts();
        }

        private void LoadMessageContacts()
        {
            if (!currentUserId.HasValue)
            {
                CurrentMessageInfoLabel.Text = "Messaging is unavailable until you log in.";
                return;
            }

            int? previousSelection = selectedMessageContactId;
            string searchText = txtMessageContactSearch?.Text ?? string.Empty;
            List<MessageConversationSummary> contacts = messageManager.GetContactSummaries(
                currentUserId.Value,
                IsClient,
                IsCourtAdmin,
                IsSystemOwner,
                searchText);

            if (!IsSystemOwner && previousSelection.HasValue && contacts.All(contact => contact.UserID != previousSelection.Value))
            {
                MessageConversationSummary? directContact = messageManager.GetUserSummary(previousSelection.Value);
                if (directContact != null)
                {
                    contacts.Insert(0, directContact);
                }
            }

            lstAdminConversations.DataSource = null;
            lstAdminConversations.DataSource = contacts;
            lstAdminConversations.DisplayMember = nameof(MessageConversationSummary.DisplayText);

            if (contacts.Count == 0)
            {
                CurrentMessageList.Items.Clear();
                CurrentMessageInfoLabel.Text = "No contacts match your history yet.";
                lblAdminPendingReservations.Text = "Pending reservations: 0";
                return;
            }

            int selectedIndex = previousSelection.HasValue
                ? contacts.FindIndex(contact => contact.UserID == previousSelection.Value)
                : 0;
            lstAdminConversations.SelectedIndex = selectedIndex >= 0 ? selectedIndex : 0;
            LoadSelectedConversation();
        }

        private void LoadClientMessages()
        {
            LoadSelectedConversation();
        }

        private void LoadAdminMessages()
        {
            LoadMessageContacts();
        }

        private void LoadSelectedConversation()
        {
            if (!currentUserId.HasValue || lstAdminConversations.SelectedItem is not MessageConversationSummary summary)
            {
                CurrentMessageList.Items.Clear();
                CurrentMessageInfoLabel.Text = "Select a contact.";
                lblAdminPendingReservations.Text = "Pending reservations: 0";
                return;
            }

            selectedMessageContactId = summary.UserID;
            DataTable conversation = messageManager.GetConversation(currentUserId.Value, summary.UserID);
            CurrentMessageList.Items.Clear();

            foreach (DataRow row in conversation.Rows)
            {
                int senderId = row["SenderUserID"] == DBNull.Value ? 0 : Convert.ToInt32(row["SenderUserID"]);
                DateTime sentAt = Convert.ToDateTime(row["SentAt"]);
                string messageText = row["MessageText"]?.ToString() ?? string.Empty;
                string senderLabel = senderId == currentUserId.Value ? "You" : summary.Username;
                CurrentMessageList.Items.Add(new MessageDisplayItem(
                    Convert.ToInt32(row["MessageID"]),
                    $"[{sentAt:MM/dd hh:mm tt}] {senderLabel}: {messageText}"));
            }

            CurrentMessageInfoLabel.Text = $"Conversation with {summary.Username}";
            lblAdminPendingReservations.Text = $"Pending reservations: {messageManager.GetPendingReservationsForUser(summary.UserID)}";
        }

        private void SendCurrentMessage()
        {
            if (!currentUserId.HasValue)
            {
                CurrentMessageInfoLabel.Text = "Messaging is unavailable until you log in.";
                return;
            }

            if (lstAdminConversations.SelectedItem is not MessageConversationSummary summary)
            {
                CurrentMessageInfoLabel.Text = "Select a contact first.";
                return;
            }

            string messageText = CurrentMessageTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(messageText))
            {
                CurrentMessageInfoLabel.Text = "Enter a message first.";
                return;
            }

            string senderRole = IsAdminRole ? "Admin" : "User";
            bool sent = messageManager.SendMessage(currentUserId.Value, summary.UserID, senderRole, messageText);
            if (!sent)
            {
                CurrentMessageInfoLabel.Text = "Message could not be sent.";
                return;
            }

            CurrentMessageTextBox.Clear();
            selectedMessageContactId = summary.UserID;
            LoadMessageContacts();
        }

        private void btnClientSendMessage_Click(object sender, EventArgs e)
        {
            SendCurrentMessage();
        }

        private void btnDeleteClientConversation_Click(object sender, EventArgs e)
        {
            if (!currentUserId.HasValue || lstAdminConversations.SelectedItem is not MessageConversationSummary summary)
            {
                CurrentMessageInfoLabel.Text = "Select a contact first.";
                return;
            }

            if (CurrentMessageList.Items.Count == 0)
            {
                CurrentMessageInfoLabel.Text = "There is no conversation to delete.";
                return;
            }

            if (!ModernConfirmDialog.ShowConversationDeleteConfirmation(this))
            {
                return;
            }

            bool deleted = messageManager.DeleteConversationForUser(currentUserId.Value, summary.UserID);
            if (!deleted)
            {
                CurrentMessageInfoLabel.Text = "Conversation could not be deleted.";
                return;
            }

            CurrentMessageTextBox.Clear();
            LoadMessageContacts();
            CurrentMessageInfoLabel.Text = "Conversation deleted.";
        }

        private void btnAdminSendMessage_Click(object sender, EventArgs e)
        {
            SendCurrentMessage();
        }

        private void lstAdminConversations_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadSelectedConversation();
        }

        private void MessageContactSearch_TextChanged(object? sender, EventArgs e)
        {
            LoadMessageContacts();
        }

        private void btnDeleteSelectedMessage_Click(object? sender, EventArgs e)
        {
            if (!currentUserId.HasValue || CurrentMessageList.SelectedItem is not MessageDisplayItem messageItem)
            {
                CurrentMessageInfoLabel.Text = "Select a message to delete.";
                return;
            }

            if (!messageManager.DeleteMessageForUser(messageItem.MessageID, currentUserId.Value))
            {
                CurrentMessageInfoLabel.Text = "Message could not be deleted.";
                return;
            }

            LoadSelectedConversation();
            CurrentMessageInfoLabel.Text = "Message deleted.";
        }

        private void OpenMessagesWithContact(int contactUserId, string? draftMessage = null)
        {
            selectedMessageContactId = contactUserId;
            if (tabMessages.Parent != null)
            {
                tabMain.SelectedTab = tabMessages;
            }

            LoadMessageContacts();
            CurrentMessageTextBox.Text = draftMessage ?? string.Empty;
            CurrentMessageTextBox.Focus();
        }

        private sealed class MessageDisplayItem
        {
            public MessageDisplayItem(int messageId, string displayText)
            {
                MessageID = messageId;
                DisplayText = displayText;
            }

            public int MessageID { get; }
            private string DisplayText { get; }
            public override string ToString() => DisplayText;
        }

        private void ConfigureSalesReportTab()
        {
            if (!IsCourtAdmin)
            {
                return;
            }

            tabReports.Text = "Sales Report";
            tabReports.BackColor = ArenaSurface;
            tabReports.Controls.Clear();
            salesReportGrids.Clear();

            pnlSalesReportContent = new Panel
            {
                AutoScroll = true,
                BackColor = ArenaSurface,
                Dock = DockStyle.Fill
            };

            Label title = new Label
            {
                AutoSize = false,
                Font = new Font("Bahnschrift SemiBold", 20F, FontStyle.Bold),
                ForeColor = TurfGreenDark,
                Location = new Point(34, 28),
                Size = new Size(680, 40),
                Text = "Sales Report"
            };

            Label subtitle = new Label
            {
                AutoSize = false,
                Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular),
                ForeColor = ArenaSlate,
                Location = new Point(36, 70),
                Size = new Size(820, 26),
                Text = "Owner-only booking, payment, and revenue tables"
            };

            pnlSalesReportContent.Controls.Add(title);
            pnlSalesReportContent.Controls.Add(subtitle);

            Panel allRecordsPanel = CreateSalesReportSection("All Records", new Point(34, 112), new Size(1818, 900), out dgvSalesReport);
            AddAllRecordsTools(allRecordsPanel);
            ConfigureSalesReportGridColumns(dgvSalesReport);
            salesReportGrids["all"] = dgvSalesReport;

            AddSalesAggregateSection("Daily Sales Report", "daily", new Point(34, 1040), new Size(1818, 420), CreateSalesSummaryColumns);
            AddSalesAggregateSection("Weekly Sales Report", "weekly", new Point(34, 1490), new Size(1818, 420), CreateSalesSummaryColumns);
            AddSalesAggregateSection("Monthly Sales Report", "monthly", new Point(34, 1940), new Size(1818, 420), CreateSalesSummaryColumns);
            AddSalesAggregateSection("Yearly Sales Report", "yearly", new Point(34, 2390), new Size(1818, 420), CreateSalesSummaryColumns);
            AddSalesAggregateSection("Revenue By Court", "courtRevenue", new Point(34, 2840), new Size(1818, 420), CreateCourtRevenueColumns);
            AddEventSalesBySelectionSection(new Point(34, 3290), new Size(1818, 420));
            AddTotalEventRevenueSection(new Point(34, 3740), new Size(1818, 420));

            pnlSalesReportContent.AutoScrollMinSize = new Size(0, 4200);
            tabReports.Controls.Add(pnlSalesReportContent);
            UpdateSalesReportActionState();
        }

        private void ConfigureAllSalesReportTab()
        {
            if (!IsSystemOwner)
            {
                return;
            }

            tabAllSalesReport.Text = "All Sales Report";
            tabAllSalesReport.BackColor = ArenaSurface;
            tabAllSalesReport.Controls.Clear();
            allSalesReportGrids.Clear();

            Panel content = new Panel
            {
                AutoScroll = true,
                BackColor = ArenaSurface,
                Dock = DockStyle.Fill
            };

            Label title = new Label
            {
                AutoSize = false,
                Font = new Font("Bahnschrift SemiBold", 20F, FontStyle.Bold),
                ForeColor = TurfGreenDark,
                Location = new Point(34, 28),
                Size = new Size(680, 40),
                Text = "All Sales Report"
            };

            Label subtitle = new Label
            {
                AutoSize = false,
                Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular),
                ForeColor = ArenaSlate,
                Location = new Point(36, 70),
                Size = new Size(860, 26),
                Text = "System-wide sales performance across all courts"
            };

            content.Controls.Add(title);
            content.Controls.Add(subtitle);
            AddAllSalesPeriodSection(content, "Daily Sales Report", "daily", new Point(34, 112));
            AddAllSalesPeriodSection(content, "Weekly Sales Report", "weekly", new Point(34, 562));
            AddAllSalesPeriodSection(content, "Monthly Sales Report", "monthly", new Point(34, 1012));
            AddAllSalesPeriodSection(content, "Yearly Sales Report", "yearly", new Point(34, 1462));
            AddAllEventSalesPeriodSection(content, "Monthly Event Sales Report", "eventMonthly", new Point(34, 1912));
            AddAllEventSalesPeriodSection(content, "Yearly Event Sales Report", "eventYearly", new Point(34, 2362));
            content.AutoScrollMinSize = new Size(0, 2820);
            tabAllSalesReport.Controls.Add(content);
        }

        private void AddAllSalesPeriodSection(Panel content, string title, string key, Point location)
        {
            Panel section = new Panel
            {
                BackColor = ArenaCard,
                BorderStyle = BorderStyle.FixedSingle,
                Location = location,
                Size = new Size(1818, 420)
            };

            Label titleLabel = new Label
            {
                AutoSize = false,
                Font = new Font("Bahnschrift SemiBold", 15F, FontStyle.Bold),
                ForeColor = TurfGreenDark,
                Location = new Point(22, 18),
                Size = new Size(520, 34),
                Text = title
            };

            DataGridView grid = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(24, 68),
                MultiSelect = false,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Size = new Size(1770, 324)
            };
            StyleDataGrid(grid);
            CreateSalesSummaryColumns(grid);

            section.Controls.Add(titleLabel);
            section.Controls.Add(grid);
            content.Controls.Add(section);
            allSalesReportGrids[key] = grid;
        }

        private void AddAllEventSalesPeriodSection(Panel content, string title, string key, Point location)
        {
            Panel section = new Panel
            {
                BackColor = ArenaCard,
                BorderStyle = BorderStyle.FixedSingle,
                Location = location,
                Size = new Size(1818, 420)
            };

            Label titleLabel = new Label
            {
                AutoSize = false,
                Font = new Font("Bahnschrift SemiBold", 15F, FontStyle.Bold),
                ForeColor = TurfGreenDark,
                Location = new Point(22, 18),
                Size = new Size(620, 34),
                Text = title
            };

            DataGridView grid = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(24, 68),
                MultiSelect = false,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Size = new Size(1770, 324)
            };
            StyleDataGrid(grid);
            CreateEventPeriodSalesColumns(grid);

            section.Controls.Add(titleLabel);
            section.Controls.Add(grid);
            content.Controls.Add(section);
            allSalesReportGrids[key] = grid;
        }

        private Panel CreateSalesReportSection(string title, Point location, Size size, out DataGridView grid)
        {
            Panel section = new Panel
            {
                BackColor = ArenaCard,
                BorderStyle = BorderStyle.FixedSingle,
                Location = location,
                Size = size
            };

            Label titleLabel = new Label
            {
                AutoSize = false,
                Font = new Font("Bahnschrift SemiBold", 15F, FontStyle.Bold),
                ForeColor = TurfGreenDark,
                Location = new Point(22, 18),
                Size = new Size(520, 34),
                Text = title
            };

            bool isAllRecords = title.Equals("All Records", StringComparison.OrdinalIgnoreCase);
            Button deleteButton = CreateSalesReportActionButton(
                "Delete Row",
                CourtOrange,
                isAllRecords ? new Point(size.Width - 156, 54) : new Point(size.Width - 190, 18));
            if (isAllRecords)
            {
                deleteButton.Size = new Size(132, 40);
            }
            deleteButton.Click += (_, _) => DeleteSelectedSalesReportRows((DataGridView)deleteButton.Tag!);

            grid = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(24, isAllRecords ? 204 : 136),
                MultiSelect = false,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Size = new Size(size.Width - 48, size.Height - (isAllRecords ? 232 : 164))
            };
            deleteButton.Tag = grid;
            StyleDataGrid(grid);
            grid.CellFormatting += dgvSalesReport_CellFormatting;

            section.Controls.Add(titleLabel);
            section.Controls.Add(deleteButton);
            section.Controls.Add(grid);
            pnlSalesReportContent!.Controls.Add(section);
            return section;
        }

        private void AddAllRecordsTools(Panel section)
        {
            Label searchLabel = new Label
            {
                AutoSize = false,
                Font = BodyFont,
                ForeColor = ArenaInk,
                Location = new Point(24, 62),
                Size = new Size(156, 24),
                Text = "Record ID"
            };

            txtSalesSearchReservationId = new TextBox
            {
                Location = new Point(150, 60),
                Size = new Size(150, 27)
            };

            Button searchButton = CreateSalesReportActionButton("Search", TurfGreen, new Point(316, 54));
            searchButton.Click += (_, _) => LoadSalesReport();

            Button clearButton = CreateSalesReportActionButton("Clear", ArenaSlate, new Point(494, 54));
            clearButton.Click += (_, _) =>
            {
                txtSalesSearchReservationId.Text = string.Empty;
                LoadSalesReport();
            };

            lblSalesReportMessage = new Label
            {
                AutoSize = false,
                Font = BodyFont,
                ForeColor = ArenaSlate,
                Location = new Point(24, 106),
                Size = new Size(720, 28),
                Text = "Search uses record IDs from your owner booking and event history."
            };

            btnSalesMarkSuccessful = CreateSalesReportActionButton("Mark Successful", TurfGreen, new Point(1060, 54));
            btnSalesMarkPending = CreateSalesReportActionButton("Mark Pending", ArenaSlate, new Point(1250, 54));
            btnSalesMarkUnsuccessful = CreateSalesReportActionButton("Mark Unsuccessful", CourtOrange, new Point(1440, 54));
            btnSalesMarkUnsuccessful.Size = new Size(210, 40);
            btnSalesMarkSuccessful.Click += (_, _) => UpdateSelectedSalesPaymentStatus("Successful");
            btnSalesMarkPending.Click += (_, _) => UpdateSelectedSalesPaymentStatus("Pending");
            btnSalesMarkUnsuccessful.Click += (_, _) => UpdateSelectedSalesPaymentStatus("Unsuccessful");

            AddSalesRecordInputs(section);

            section.Controls.Add(searchLabel);
            section.Controls.Add(txtSalesSearchReservationId);
            section.Controls.Add(searchButton);
            section.Controls.Add(clearButton);
            section.Controls.Add(lblSalesReportMessage);
            section.Controls.Add(btnSalesMarkSuccessful);
            section.Controls.Add(btnSalesMarkPending);
            section.Controls.Add(btnSalesMarkUnsuccessful);
            dgvSalesReport!.SelectionChanged += (_, _) => UpdateSalesReportActionState();
        }

        private void AddSalesRecordInputs(Panel section)
        {
            int y = 96;
            cbxSalesCourt = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(24, y + 54), Size = new Size(230, 28) };
            txtSalesReservistName = new TextBox { Location = new Point(268, y + 54), Size = new Size(190, 27), PlaceholderText = "Reservist" };
            dtpSalesBookingDate = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new Point(472, y + 54), Size = new Size(130, 27) };
            cbxSalesStartTime = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(616, y + 54), Size = new Size(105, 28) };
            cbxSalesEndTime = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(735, y + 54), Size = new Size(105, 28) };
            txtSalesAmountDue = new TextBox { Location = new Point(854, y + 54), Size = new Size(120, 27), PlaceholderText = "Amount" };
            cbxSalesPaymentMode = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(988, y + 54), Size = new Size(120, 28) };
            cbxSalesPaymentStatus = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(1122, y + 54), Size = new Size(140, 28) };
            Button addButton = CreateSalesReportActionButton("Add Record", TurfGreen, new Point(1280, y + 51));

            cbxSalesPaymentMode.Items.AddRange(new object[] { "Cash", "Cashless" });
            cbxSalesPaymentStatus.Items.AddRange(new object[] { "Pending", "Successful", "Unsuccessful" });
            cbxSalesStartTime.Items.AddRange(Enumerable.Range(6, 16).Select(hour => DateTime.Today.AddHours(hour).ToString("h tt", CultureInfo.InvariantCulture)).ToArray());
            cbxSalesEndTime.Items.AddRange(Enumerable.Range(7, 16).Select(hour => DateTime.Today.AddHours(hour).ToString("h tt", CultureInfo.InvariantCulture)).ToArray());
            cbxSalesPaymentMode.SelectedIndexChanged += (_, _) =>
            {
                if (cbxSalesPaymentMode.SelectedItem?.ToString()?.Equals("Cashless", StringComparison.OrdinalIgnoreCase) == true)
                {
                    cbxSalesPaymentStatus.SelectedItem = "Successful";
                }
                else if (cbxSalesPaymentMode.SelectedItem?.ToString()?.Equals("Cash", StringComparison.OrdinalIgnoreCase) == true)
                {
                    cbxSalesPaymentStatus.SelectedItem = "Pending";
                }
            };
            addButton.Click += (_, _) => AddSalesReportRecord();

            if (currentUserId.HasValue)
            {
                cbxSalesCourt.DataSource = courtManager.GetCourtsForOwner(currentUserId.Value);
                cbxSalesCourt.DisplayMember = "CourtName";
                cbxSalesCourt.ValueMember = "CourtID";
            }

            section.Controls.Add(cbxSalesCourt);
            section.Controls.Add(txtSalesReservistName);
            section.Controls.Add(dtpSalesBookingDate);
            section.Controls.Add(cbxSalesStartTime);
            section.Controls.Add(cbxSalesEndTime);
            section.Controls.Add(txtSalesAmountDue);
            section.Controls.Add(cbxSalesPaymentMode);
            section.Controls.Add(cbxSalesPaymentStatus);
            section.Controls.Add(addButton);
        }

        private void AddSalesAggregateSection(string title, string key, Point location, Size size, Action<DataGridView> configureColumns)
        {
            Panel section = CreateSalesReportSection(title, location, size, out DataGridView grid);
            grid.Location = new Point(24, 68);
            grid.Size = new Size(size.Width - 48, size.Height - 96);
            configureColumns(grid);
            salesReportGrids[key] = grid;
        }

        private void AddEventSalesBySelectionSection(Point location, Size size)
        {
            Panel section = CreatePlainSalesReportSection("Event Sales Report", location, size);

            Label filterLabel = new Label
            {
                AutoSize = false,
                Font = BodyFont,
                ForeColor = ArenaInk,
                Location = new Point(24, 62),
                Size = new Size(124, 24),
                Text = "Choose Event"
            };

            cbxSalesEventFilter = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(152, 60),
                Size = new Size(420, 28)
            };
            cbxSalesEventFilter.SelectedIndexChanged += SalesEventFilter_SelectedIndexChanged;

            dgvSalesEventReport = CreateSalesReportGrid(new Point(24, 108), new Size(size.Width - 48, size.Height - 136));
            ConfigureEventSalesGridColumns(dgvSalesEventReport);

            section.Controls.Add(filterLabel);
            section.Controls.Add(cbxSalesEventFilter);
            section.Controls.Add(dgvSalesEventReport);
            pnlSalesReportContent!.Controls.Add(section);
        }

        private void AddTotalEventRevenueSection(Point location, Size size)
        {
            Panel section = CreatePlainSalesReportSection("Total Revenue For All Events", location, size);
            dgvSalesEventRevenue = CreateSalesReportGrid(new Point(24, 68), new Size(size.Width - 48, size.Height - 96));
            ConfigureEventRevenueColumns(dgvSalesEventRevenue);
            section.Controls.Add(dgvSalesEventRevenue);
            pnlSalesReportContent!.Controls.Add(section);
        }

        private Panel CreatePlainSalesReportSection(string title, Point location, Size size)
        {
            Panel section = new Panel
            {
                BackColor = ArenaCard,
                BorderStyle = BorderStyle.FixedSingle,
                Location = location,
                Size = size
            };

            Label titleLabel = new Label
            {
                AutoSize = false,
                Font = new Font("Bahnschrift SemiBold", 15F, FontStyle.Bold),
                ForeColor = TurfGreenDark,
                Location = new Point(22, 18),
                Size = new Size(620, 34),
                Text = title
            };

            section.Controls.Add(titleLabel);
            return section;
        }

        private DataGridView CreateSalesReportGrid(Point location, Size size)
        {
            DataGridView grid = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = location,
                MultiSelect = false,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Size = size
            };

            StyleDataGrid(grid);
            grid.CellFormatting += dgvSalesReport_CellFormatting;
            return grid;
        }

        private Button CreateSalesReportActionButton(string text, Color color, Point location)
        {
            Button button = new Button
            {
                BackColor = color,
                FlatStyle = FlatStyle.Flat,
                Font = SectionFont,
                ForeColor = Color.White,
                Location = location,
                Size = new Size(168, 40),
                Text = text,
                UseVisualStyleBackColor = false
            };

            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        private void ConfigureSalesReportGridColumns(DataGridView? grid)
        {
            if (grid == null)
            {
                return;
            }

            grid.AutoGenerateColumns = false;
            grid.Columns.Clear();
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "RecordType", HeaderText = "Type", Width = 110 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "RecordID", HeaderText = "Record ID", Width = 130 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "BookingDate", HeaderText = "Booking Date", Width = 150 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CourtName", HeaderText = "Court Name", Width = 250 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ReservistName", HeaderText = "Reservist", Width = 220 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "StartTime", HeaderText = "Start", Width = 120 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "EndTime", HeaderText = "End", Width = 120 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AmountDue", HeaderText = "Amount", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PaymentMode", HeaderText = "Payment Mode", Width = 150 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PaymentStatus", HeaderText = "Payment Status", Width = 170 });
        }

        private static void ConfigureEventSalesGridColumns(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.Columns.Clear();
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "RecordID", HeaderText = "Record ID", Width = 130 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "EventName", HeaderText = "Event", Width = 240 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "BookingDate", HeaderText = "Event Date", Width = 150 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CourtName", HeaderText = "Court", Width = 220 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ReservistName", HeaderText = "Participant", Width = 220 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "StartTime", HeaderText = "Start", Width = 110 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "EndTime", HeaderText = "End", Width = 110 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AmountDue", HeaderText = "Fee", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PaymentMode", HeaderText = "Payment Mode", Width = 150 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PaymentStatus", HeaderText = "Payment Status", Width = 160 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ReservationStatus", HeaderText = "Registration", Width = 150 });
        }

        private static void ConfigureEventRevenueColumns(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.Columns.Clear();
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "EventName", HeaderText = "Event", Width = 300 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "EventDate", HeaderText = "Event Date", Width = 150 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CourtName", HeaderText = "Court", Width = 240 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Participants", HeaderText = "Participants", Width = 130 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Successful", HeaderText = "Successful", Width = 120 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Unsuccessful", HeaderText = "Unsuccessful", Width = 140 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Revenue", HeaderText = "Revenue", Width = 150, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
        }

        private static void CreateSalesSummaryColumns(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.Columns.Clear();
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Period", HeaderText = "Period", Width = 180 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Bookings", HeaderText = "Records", Width = 110 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Successful", HeaderText = "Successful", Width = 120 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Pending", HeaderText = "Pending", Width = 120 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Unsuccessful", HeaderText = "Unsuccessful", Width = 140 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Revenue", HeaderText = "Revenue", Width = 140, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
        }

        private static void CreateCourtRevenueColumns(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.Columns.Clear();
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CourtName", HeaderText = "Court", Width = 260 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Bookings", HeaderText = "Records", Width = 110 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Successful", HeaderText = "Successful", Width = 120 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Pending", HeaderText = "Pending", Width = 120 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Revenue", HeaderText = "Revenue", Width = 140, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
        }

        private static void CreateEventPeriodSalesColumns(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.Columns.Clear();
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Period", HeaderText = "Period", Width = 220 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Events", HeaderText = "Events", Width = 120 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Registrations", HeaderText = "Registrations", Width = 150 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Revenue", HeaderText = "Revenue", Width = 160, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalRevenue", HeaderText = "Total Revenue", Width = 170, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
        }

        private static void CreateBusyTimeColumns(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.Columns.Clear();
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Date", HeaderText = "Date", Width = 180 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Time", HeaderText = "Time", Width = 140 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Bookings", HeaderText = "Reservations", Width = 130 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Revenue", HeaderText = "Revenue", Width = 140, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
        }

        private void LoadSalesReport()
        {
            if (!IsCourtAdmin || !currentUserId.HasValue || dgvSalesReport == null)
            {
                return;
            }

            DataTable salesReport = reportsManager.GetSalesReportData(currentUserId.Value);
            DataTable allRecords = ApplySalesReservationSearch(salesReport);
            dgvSalesReport.DataSource = allRecords;

            if (salesReportGrids.TryGetValue("daily", out DataGridView? dailyGrid))
            {
                dailyGrid.DataSource = BuildSalesPeriodReport(salesReport, "day");
            }

            if (salesReportGrids.TryGetValue("weekly", out DataGridView? weeklyGrid))
            {
                weeklyGrid.DataSource = BuildSalesPeriodReport(salesReport, "week");
            }

            if (salesReportGrids.TryGetValue("monthly", out DataGridView? monthlyGrid))
            {
                monthlyGrid.DataSource = BuildSalesPeriodReport(salesReport, "month");
            }

            if (salesReportGrids.TryGetValue("yearly", out DataGridView? yearlyGrid))
            {
                yearlyGrid.DataSource = BuildSalesPeriodReport(salesReport, "year");
            }

            if (salesReportGrids.TryGetValue("courtRevenue", out DataGridView? courtGrid))
            {
                courtGrid.DataSource = BuildRevenueByCourtReport(salesReport);
            }

            LoadSalesEventFilterOptions();
            LoadSelectedEventSalesReport();
            LoadTotalEventRevenueReport();

            lblSalesReportMessage!.ForeColor = ArenaSlate;
            lblSalesReportMessage.Text = salesReport.Rows.Count == 0
                ? "No bookings have been made for your courts yet."
                : "Search uses record IDs from your owner booking and event history.";
            UpdateSalesReportActionState();
        }

        private void LoadSalesEventFilterOptions()
        {
            if (!currentUserId.HasValue || cbxSalesEventFilter == null)
            {
                return;
            }

            object? selectedValue = cbxSalesEventFilter.SelectedValue;
            DataTable events = reportsManager.GetSalesEventOptions(currentUserId.Value);
            events.Columns.Add("DisplayText", typeof(string));
            foreach (DataRow row in events.Rows)
            {
                row["DisplayText"] = $"{row["EventName"]} - {Convert.ToDateTime(row["EventDate"]):MMM d, yyyy} ({row["CourtName"]})";
            }

            cbxSalesEventFilter.SelectedIndexChanged -= SalesEventFilter_SelectedIndexChanged;
            cbxSalesEventFilter.DataSource = events;
            cbxSalesEventFilter.DisplayMember = "DisplayText";
            cbxSalesEventFilter.ValueMember = "EventID";
            if (selectedValue is int previousEventId &&
                events.AsEnumerable().Any(row => Convert.ToInt32(row["EventID"]) == previousEventId))
            {
                cbxSalesEventFilter.SelectedValue = previousEventId;
            }
            cbxSalesEventFilter.SelectedIndexChanged += SalesEventFilter_SelectedIndexChanged;
        }

        private void SalesEventFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadSelectedEventSalesReport();
        }

        private void LoadSelectedEventSalesReport()
        {
            if (!currentUserId.HasValue || dgvSalesEventReport == null)
            {
                return;
            }

            int? eventId = cbxSalesEventFilter?.SelectedValue is int selectedEventId
                ? selectedEventId
                : null;
            dgvSalesEventReport.DataSource = eventId.HasValue
                ? reportsManager.GetEventSalesReportData(currentUserId.Value, eventId.Value)
                : reportsManager.GetEventSalesReportData(currentUserId.Value);
        }

        private void LoadTotalEventRevenueReport()
        {
            if (!currentUserId.HasValue || dgvSalesEventRevenue == null)
            {
                return;
            }

            DataTable eventSales = reportsManager.GetEventSalesReportData(currentUserId.Value);
            dgvSalesEventRevenue.DataSource = BuildRevenueByEventReport(eventSales);
        }

        private void LoadAllSalesReport()
        {
            if (!IsSystemOwner || allSalesReportGrids.Count == 0)
            {
                return;
            }

            DataTable salesReport = reportsManager.GetAllSalesReportData();
            if (allSalesReportGrids.TryGetValue("daily", out DataGridView? dailyGrid))
            {
                dailyGrid.DataSource = BuildSalesPeriodReport(salesReport, "day");
            }

            if (allSalesReportGrids.TryGetValue("weekly", out DataGridView? weeklyGrid))
            {
                weeklyGrid.DataSource = BuildSalesPeriodReport(salesReport, "week");
            }

            if (allSalesReportGrids.TryGetValue("monthly", out DataGridView? monthlyGrid))
            {
                monthlyGrid.DataSource = BuildSalesPeriodReport(salesReport, "month");
            }

            if (allSalesReportGrids.TryGetValue("yearly", out DataGridView? yearlyGrid))
            {
                yearlyGrid.DataSource = BuildSalesPeriodReport(salesReport, "year");
            }

            if (allSalesReportGrids.TryGetValue("eventMonthly", out DataGridView? eventMonthlyGrid))
            {
                eventMonthlyGrid.DataSource = BuildEventPeriodSalesReport(salesReport, "month");
            }

            if (allSalesReportGrids.TryGetValue("eventYearly", out DataGridView? eventYearlyGrid))
            {
                eventYearlyGrid.DataSource = BuildEventPeriodSalesReport(salesReport, "year");
            }
        }

        private DataTable ApplySalesReservationSearch(DataTable source)
        {
            string searchText = txtSalesSearchReservationId?.Text.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return source.Copy();
            }

            DataTable filtered = source.Clone();
            foreach (DataRow row in source.AsEnumerable().Where(row =>
                         string.Equals(row["RecordID"]?.ToString(), searchText, StringComparison.OrdinalIgnoreCase) ||
                         row["ReservationID"]?.ToString() == searchText ||
                         row["EventID"]?.ToString() == searchText ||
                         row["ParticipantID"]?.ToString() == searchText))
            {
                filtered.ImportRow(row);
            }

            return filtered;
        }

        private static DataTable BuildSalesPeriodReport(DataTable source, string period)
        {
            DataTable report = CreateSalesSummaryTable();
            var groups = source.AsEnumerable()
                .GroupBy(row => GetSalesPeriodKey(Convert.ToDateTime(row["ReservationDateValue"]), period))
                .OrderByDescending(group => group.Max(row => Convert.ToDateTime(row["ReservationDateValue"])));

            foreach (var group in groups)
            {
                AddSalesSummaryRow(report, group.Key, group);
            }

            AddSalesSummaryRow(report, "TOTAL", source.AsEnumerable());

            return report;
        }

        private static DataTable BuildRevenueByCourtReport(DataTable source)
        {
            DataTable report = new DataTable();
            report.Columns.Add("CourtName", typeof(string));
            report.Columns.Add("Bookings", typeof(int));
            report.Columns.Add("Successful", typeof(int));
            report.Columns.Add("Pending", typeof(int));
            report.Columns.Add("Revenue", typeof(decimal));
            report.Columns.Add("ReservationIDs", typeof(string));

            foreach (var group in source.AsEnumerable().GroupBy(row => row["CourtName"]?.ToString() ?? "Unknown").OrderByDescending(GetSuccessfulRevenue))
            {
                report.Rows.Add(
                    group.Key,
                    group.Count(),
                    CountPaymentStatus(group, "Successful"),
                    CountPaymentStatus(group, "Pending"),
                    GetSuccessfulRevenue(group),
                    JoinReservationIds(group));
            }

            return report;
        }

        private static DataTable BuildRevenueByEventReport(DataTable source)
        {
            DataTable report = new DataTable();
            report.Columns.Add("EventName", typeof(string));
            report.Columns.Add("EventDate", typeof(string));
            report.Columns.Add("CourtName", typeof(string));
            report.Columns.Add("Participants", typeof(int));
            report.Columns.Add("Successful", typeof(int));
            report.Columns.Add("Unsuccessful", typeof(int));
            report.Columns.Add("Revenue", typeof(decimal));

            var eventRows = source.AsEnumerable()
                .Where(row => string.Equals(row["RecordType"]?.ToString(), "Event", StringComparison.OrdinalIgnoreCase));

            foreach (var group in eventRows
                         .GroupBy(row => new
                         {
                             EventID = row["EventID"] == DBNull.Value ? 0 : Convert.ToInt32(row["EventID"]),
                             EventName = row["EventName"]?.ToString() ?? "Unknown Event",
                             EventDate = Convert.ToDateTime(row["ReservationDateValue"]).Date,
                             CourtName = row["CourtName"]?.ToString() ?? "Unknown"
                         })
                         .OrderByDescending(group => group.Key.EventDate)
                         .ThenBy(group => group.Key.EventName))
            {
                report.Rows.Add(
                    group.Key.EventName,
                    group.Key.EventDate.ToString("MMM d, yyyy", CultureInfo.InvariantCulture),
                    group.Key.CourtName,
                    group.Count(),
                    CountPaymentStatus(group, "Successful"),
                    CountPaymentStatus(group, "Unsuccessful"),
                    GetSuccessfulRevenue(group));
            }

            if (report.Rows.Count > 0)
            {
                report.Rows.Add(
                    "TOTAL",
                    string.Empty,
                    string.Empty,
                    eventRows.Count(),
                    CountPaymentStatus(eventRows, "Successful"),
                    CountPaymentStatus(eventRows, "Unsuccessful"),
                    GetSuccessfulRevenue(eventRows));
            }

            return report;
        }

        private static DataTable BuildEventPeriodSalesReport(DataTable source, string period)
        {
            DataTable report = new DataTable();
            report.Columns.Add("Period", typeof(string));
            report.Columns.Add("Events", typeof(int));
            report.Columns.Add("Registrations", typeof(int));
            report.Columns.Add("Revenue", typeof(decimal));
            report.Columns.Add("TotalRevenue", typeof(decimal));

            var eventRows = source.AsEnumerable()
                .Where(row => string.Equals(row["RecordType"]?.ToString(), "Event", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            decimal runningTotal = 0m;
            var groups = eventRows
                .GroupBy(row => new
                {
                    SortDate = GetEventPeriodSortDate(Convert.ToDateTime(row["ReservationDateValue"]), period),
                    Label = GetSalesPeriodKey(Convert.ToDateTime(row["ReservationDateValue"]), period)
                })
                .OrderBy(group => group.Key.SortDate)
                .ToArray();

            foreach (var group in groups)
            {
                decimal revenue = GetSuccessfulRevenue(group);
                runningTotal += revenue;
                report.Rows.Add(
                    group.Key.Label,
                    group
                        .Where(row => row["EventID"] != DBNull.Value)
                        .Select(row => Convert.ToInt32(row["EventID"]))
                        .Distinct()
                        .Count(),
                    group.Count(),
                    revenue,
                    runningTotal);
            }

            if (eventRows.Length > 0)
            {
                report.Rows.Add(
                    "TOTAL",
                    eventRows
                        .Where(row => row["EventID"] != DBNull.Value)
                        .Select(row => Convert.ToInt32(row["EventID"]))
                        .Distinct()
                        .Count(),
                    eventRows.Length,
                    GetSuccessfulRevenue(eventRows),
                    GetSuccessfulRevenue(eventRows));
            }

            return report;
        }

        private static DateTime GetEventPeriodSortDate(DateTime date, string period)
        {
            return period switch
            {
                "year" => new DateTime(date.Year, 1, 1),
                _ => new DateTime(date.Year, date.Month, 1)
            };
        }

        private static DataTable BuildBusyDateTimeReport(DataTable source)
        {
            DataTable report = new DataTable();
            report.Columns.Add("Date", typeof(string));
            report.Columns.Add("Time", typeof(string));
            report.Columns.Add("Bookings", typeof(int));
            report.Columns.Add("Revenue", typeof(decimal));
            report.Columns.Add("ReservationIDs", typeof(string));

            var groups = source.AsEnumerable()
                .GroupBy(row => new
                {
                    Date = Convert.ToDateTime(row["ReservationDateValue"]).Date,
                    Hour = Convert.ToInt32(row["StartHour"])
                })
                .OrderByDescending(group => group.Count())
                .ThenByDescending(group => group.Key.Date)
                .ThenBy(group => group.Key.Hour);

            foreach (var group in groups)
            {
                report.Rows.Add(
                    group.Key.Date.ToString("MMM d, yyyy", CultureInfo.InvariantCulture),
                    DateTime.Today.AddHours(group.Key.Hour).ToString("h tt", CultureInfo.InvariantCulture),
                    group.Count(),
                    GetSuccessfulRevenue(group),
                    JoinReservationIds(group));
            }

            return report;
        }

        private static DataTable CreateSalesSummaryTable()
        {
            DataTable report = new DataTable();
            report.Columns.Add("Period", typeof(string));
            report.Columns.Add("Bookings", typeof(int));
            report.Columns.Add("Successful", typeof(int));
            report.Columns.Add("Pending", typeof(int));
            report.Columns.Add("Unsuccessful", typeof(int));
            report.Columns.Add("Revenue", typeof(decimal));
            report.Columns.Add("ReservationIDs", typeof(string));
            return report;
        }

        private static void AddSalesSummaryRow(DataTable report, string period, IEnumerable<DataRow> rows)
        {
            DataRow[] rowArray = rows.ToArray();
            report.Rows.Add(
                period,
                rowArray.Length,
                CountPaymentStatus(rowArray, "Successful"),
                CountPaymentStatus(rowArray, "Pending"),
                CountPaymentStatus(rowArray, "Unsuccessful"),
                GetSuccessfulRevenue(rowArray),
                JoinReservationIds(rowArray));
        }

        private static string GetSalesPeriodKey(DateTime date, string period)
        {
            return period switch
            {
                "week" => $"{GetStartOfWeek(date):MMM d} - {GetStartOfWeek(date).AddDays(6):MMM d, yyyy}",
                "month" => date.ToString("MMMM yyyy", CultureInfo.InvariantCulture),
                "year" => date.ToString("yyyy", CultureInfo.InvariantCulture),
                _ => date.ToString("MMM d, yyyy", CultureInfo.InvariantCulture)
            };
        }

        private static int CountPaymentStatus(IEnumerable<DataRow> rows, string status)
        {
            return rows.Count(row => string.Equals(row["PaymentStatus"]?.ToString(), status, StringComparison.OrdinalIgnoreCase));
        }

        private static decimal GetSuccessfulRevenue(IEnumerable<DataRow> rows)
        {
            return rows
                .Where(row => string.Equals(row["PaymentStatus"]?.ToString(), "Successful", StringComparison.OrdinalIgnoreCase))
                .Sum(row => row["AmountDue"] == DBNull.Value ? 0m : Convert.ToDecimal(row["AmountDue"]));
        }

        private static string JoinReservationIds(IEnumerable<DataRow> rows)
        {
            return string.Join(",", rows.Select(row => row["ReservationID"]?.ToString()).Where(id => !string.IsNullOrWhiteSpace(id)));
        }

        private void AddSalesReportRecord()
        {
            if (!currentUserId.HasValue || cbxSalesCourt?.SelectedItem is not CourtOption selectedCourt)
            {
                SetSalesReportMessage("Select one of your courts.", true);
                return;
            }

            string reservistName = txtSalesReservistName?.Text.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(reservistName))
            {
                SetSalesReportMessage("Enter the reservist name.", true);
                return;
            }

            if (cbxSalesStartTime?.SelectedItem == null || cbxSalesEndTime?.SelectedItem == null)
            {
                SetSalesReportMessage("Select start and end times.", true);
                return;
            }

            if (cbxSalesPaymentMode?.SelectedItem == null || cbxSalesPaymentStatus?.SelectedItem == null)
            {
                SetSalesReportMessage("Select payment mode and payment status.", true);
                return;
            }

            DateTime bookingDate = dtpSalesBookingDate?.Value.Date ?? DateTime.Today;
            DateTime startTime = BuildReservationTime(bookingDate, cbxSalesStartTime.SelectedItem.ToString());
            DateTime endTime = BuildReservationTime(bookingDate, cbxSalesEndTime.SelectedItem.ToString());
            if (startTime >= endTime)
            {
                SetSalesReportMessage("End time must be later than start time.", true);
                return;
            }

            DataTable courtDetails = courtManager.GetCourtDetails(selectedCourt.CourtID);
            decimal amountDue = courtDetails.Rows.Count > 0
                ? CalculateReservationAmount(courtDetails.Rows[0], startTime, endTime)
                : 0m;
            if (amountDue <= 0m &&
                (!decimal.TryParse(txtSalesAmountDue?.Text.Trim(), NumberStyles.Currency, CultureInfo.CurrentCulture, out amountDue) || amountDue < 0m))
            {
                SetSalesReportMessage("Set an hourly rate for the court or enter a valid amount.", true);
                return;
            }

            string paymentMode = cbxSalesPaymentMode.SelectedItem.ToString() ?? string.Empty;
            string paymentStatus = cbxSalesPaymentStatus.SelectedItem.ToString() ?? string.Empty;
            if (!reservationManager.CreateOwnerSalesRecord(reservistName, bookingDate, startTime, endTime, selectedCourt.CourtID, paymentMode, paymentStatus, amountDue))
            {
                SetSalesReportMessage("Record could not be added.", true);
                return;
            }

            txtSalesReservistName!.Text = string.Empty;
            txtSalesAmountDue!.Text = string.Empty;
            SetSalesReportMessage("Record added.", false);
            LoadReports();
            LoadMyReservations();
            LoadDashboardWeek();
        }

        private void DeleteSelectedSalesReportRows(DataGridView grid)
        {
            if (!currentUserId.HasValue || grid.CurrentRow?.DataBoundItem is not DataRowView rowView)
            {
                SetSalesReportMessage("Select a row to delete.", true);
                return;
            }

            List<int> reservationIds = GetReservationIdsFromReportRow(rowView.Row);
            if (reservationIds.Count == 0)
            {
                SetSalesReportMessage("Only reservation rows can be deleted from this table. Event rows are managed in Court Events.", true);
                return;
            }

            string message = reservationIds.Count == 1
                ? $"Delete reservation #{reservationIds[0]}?"
                : $"Delete {reservationIds.Count} reservations represented by this report row?";

            if (!ModernConfirmDialog.ShowConfirmation(this, "Delete Report Row", message, "Delete", "Cancel"))
            {
                return;
            }

            int deleted = 0;
            foreach (int reservationId in reservationIds)
            {
                if (reservationManager.DeleteOwnerReservation(reservationId, currentUserId.Value))
                {
                    deleted++;
                }
            }

            SetSalesReportMessage(deleted == 0 ? "No records were deleted." : $"{deleted} record(s) deleted.", deleted == 0);
            LoadReports();
            LoadMyReservations();
            LoadDashboardWeek();
        }

        private static List<int> GetReservationIdsFromReportRow(DataRow row)
        {
            if (row.Table.Columns.Contains("ReservationID") && row["ReservationID"] != DBNull.Value)
            {
                return new List<int> { Convert.ToInt32(row["ReservationID"]) };
            }

            if (!row.Table.Columns.Contains("ReservationIDs"))
            {
                return new List<int>();
            }

            return (row["ReservationIDs"]?.ToString() ?? string.Empty)
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(value => int.TryParse(value, out int id) ? id : (int?)null)
                .Where(id => id.HasValue)
                .Select(id => id!.Value)
                .ToList();
        }

        private void SetSalesReportMessage(string message, bool isError)
        {
            if (lblSalesReportMessage == null)
            {
                return;
            }

            lblSalesReportMessage.ForeColor = isError ? Color.Firebrick : TurfGreenDark;
            lblSalesReportMessage.Text = message;
        }

        private void UpdateSelectedSalesPaymentStatus(string paymentStatus)
        {
            if (!IsCourtAdmin || !currentUserId.HasValue || dgvSalesReport?.CurrentRow?.DataBoundItem is not DataRowView rowView)
            {
                return;
            }

            if (!IsReservationSalesRow(rowView.Row))
            {
                lblSalesReportMessage!.ForeColor = Color.Firebrick;
                lblSalesReportMessage.Text = "Only reservation rows can have payment status changed here.";
                return;
            }

            int reservationId = Convert.ToInt32(rowView["ReservationID"]);
            if (!reservationManager.UpdatePaymentStatus(reservationId, paymentStatus, currentUserId.Value))
            {
                lblSalesReportMessage!.ForeColor = Color.Firebrick;
                lblSalesReportMessage.Text = "Payment status could not be updated.";
                return;
            }

            lblSalesReportMessage!.ForeColor = TurfGreenDark;
            lblSalesReportMessage.Text = $"Payment status updated to {paymentStatus}.";
            LoadSalesReport();
            LoadMyReservations();
            LoadDashboardWeek();
        }

        private void UpdateSalesReportActionState()
        {
            bool hasSelection = dgvSalesReport?.CurrentRow?.DataBoundItem is DataRowView rowView && IsReservationSalesRow(rowView.Row);
            if (btnSalesMarkSuccessful == null || btnSalesMarkPending == null || btnSalesMarkUnsuccessful == null)
            {
                return;
            }

            btnSalesMarkSuccessful.Enabled = hasSelection;
            btnSalesMarkPending.Enabled = hasSelection;
            btnSalesMarkUnsuccessful.Enabled = hasSelection;
        }

        private static bool IsReservationSalesRow(DataRow row)
        {
            return row.Table.Columns.Contains("ReservationID") &&
                   row["ReservationID"] != DBNull.Value &&
                   (!row.Table.Columns.Contains("RecordType") ||
                    string.Equals(row["RecordType"]?.ToString(), "Reservation", StringComparison.OrdinalIgnoreCase));
        }

        private void dgvSalesReport_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (sender is not DataGridView grid || grid.Columns[e.ColumnIndex].DataPropertyName != "PaymentStatus")
            {
                return;
            }

            string paymentStatus = e.Value?.ToString() ?? string.Empty;
            if (paymentStatus.Equals("Successful", StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.BackColor = Color.FromArgb(219, 242, 224);
                e.CellStyle.ForeColor = TurfGreenDark;
            }
            else if (paymentStatus.Equals("Unsuccessful", StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.BackColor = Color.FromArgb(255, 229, 219);
                e.CellStyle.ForeColor = Color.FromArgb(132, 47, 24);
            }
            else
            {
                e.CellStyle.BackColor = Color.FromArgb(255, 246, 222);
                e.CellStyle.ForeColor = Color.FromArgb(123, 84, 22);
            }
        }

        private void LoadReports()
        {
            DataTable reservations = reportsManager.GetReservationAnalyticsData(CurrentCourtOwnerFilter);
            PopulateDashboardAnalytics(reservations);
            LoadSalesReport();
            LoadAllSalesReport();
        }

        private string BuildInsightsText(DataTable reservations, int approvedReservations, int pendingReservations, int rejectedReservations)
        {
            if (reservations.Rows.Count == 0)
            {
                return "Analytics will appear here once reservations start coming in.";
            }

            string busiestDay = reservations.AsEnumerable()
                .GroupBy(row => Convert.ToDateTime(row["ReservationDate"]).DayOfWeek)
                .OrderByDescending(group => group.Count())
                .First().Key.ToString();

            string peakHour = reservations.AsEnumerable()
                .GroupBy(row => Convert.ToDateTime(row["StartTime"]).ToString("h tt", CultureInfo.InvariantCulture))
                .OrderByDescending(group => group.Count())
                .First().Key;

            return $"Busiest day: {busiestDay} | Peak start time: {peakHour} | Approved: {approvedReservations}, Pending: {pendingReservations}, Rejected: {rejectedReservations}";
        }

       

        private static void PopulateBarPanel(FlowLayoutPanel panel, IEnumerable<(string Label, int Value)> items)
        {
            panel.SuspendLayout();
            panel.Controls.Clear();

            List<(string Label, int Value)> itemList = items.ToList();
            int maxValue = itemList.Count == 0 ? 1 : Math.Max(1, itemList.Max(item => item.Value));

            foreach ((string label, int value) in itemList)
            {
                Panel rowPanel = new Panel
                {
                    Width = panel.ClientSize.Width - 25,
                    Height = 56,
                    Margin = new Padding(3)
                };

                Label titleLabel = new Label
                {
                    AutoSize = false,
                    Text = label,
                    Width = 180,
                    Height = 20,
                    Location = new Point(0, 4)
                };

                Label valueLabel = new Label
                {
                    AutoSize = false,
                    Text = value.ToString(),
                    Width = 60,
                    Height = 20,
                    TextAlign = ContentAlignment.MiddleRight,
                    Location = new Point(rowPanel.Width - 65, 4)
                };

                ProgressBar progressBar = new ProgressBar
                {
                    Minimum = 0,
                    Maximum = maxValue,
                    Value = Math.Min(value, maxValue),
                    Width = rowPanel.Width - 10,
                    Height = 22,
                    Location = new Point(0, 28),
                    Style = ProgressBarStyle.Continuous
                };

                rowPanel.Controls.Add(titleLabel);
                rowPanel.Controls.Add(valueLabel);
                rowPanel.Controls.Add(progressBar);
                panel.Controls.Add(rowPanel);
            }

            panel.ResumeLayout();
        }

        private void guna2cbxCityFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBrowseBarangays(GetSelectedComboInt(guna2cbxCityFilter));
        }
    }
}
