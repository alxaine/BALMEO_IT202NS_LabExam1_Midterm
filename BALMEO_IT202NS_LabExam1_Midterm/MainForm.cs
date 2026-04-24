using System;
using System.Windows.Forms;

namespace BALMEO_IT202NS_LabExam1_Midterm
{
    public class MainForm : Form
    {
        private MenuStrip menuStrip;
        private ToolStrip toolStrip;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.IsMdiContainer = true;
            this.Text = "MainForm - MDI Demo";
            this.Width = 1000;
            this.Height = 700;

            menuStrip = new MenuStrip();
            toolStrip = new ToolStrip();

            // Top-level menus
            var posCashierMenu = new ToolStripMenuItem("POS Cashier");
            var posAdminMenu = new ToolStripMenuItem("POS Administrator");
            var userAccountMenu = new ToolStripMenuItem("User Account");
            var payrollMenu = new ToolStripMenuItem("Payroll");
            var employeeInfoMenu = new ToolStripMenuItem("Employee Information");
            var reportsMenu = new ToolStripMenuItem("Reports");
            var windowMenu = new ToolStripMenuItem("Window");

            // POS Cashier submenus
            var cashier4Jee = new ToolStripMenuItem("4Jee POS Inc.");
            cashier4Jee.Click += (s, e) => OpenChild(new PosCashier4JeeForm());
            var cashierOrdering = new ToolStripMenuItem("4Jee POS Ordering");
            cashierOrdering.Click += (s, e) => OpenChild(new PosCashierOrderingForm());
            var simplePos = new ToolStripMenuItem("Simple POS");
            simplePos.Click += (s, e) => OpenChild(new SimplePosForm());
            var logout = new ToolStripMenuItem("Logout");
            logout.Click += (s, e) => OpenChild(new LogoutForm());

            posCashierMenu.DropDownItems.AddRange(new ToolStripItem[] { cashier4Jee, cashierOrdering, simplePos, logout });

            // POS Administrator submenus
            var admin4Jee = new ToolStripMenuItem("4Jee POS Inc.");
            admin4Jee.Click += (s, e) => OpenChild(new PosAdmin4JeeForm());
            var adminOrdering = new ToolStripMenuItem("4Jee POS Ordering");
            adminOrdering.Click += (s, e) => OpenChild(new PosAdminOrderingForm());
            posAdminMenu.DropDownItems.AddRange(new ToolStripItem[] { admin4Jee, adminOrdering });

            // User Account
            var userAccountPage = new ToolStripMenuItem("User Account Page");
            userAccountPage.Click += (s, e) => OpenChild(new UserAccountForm());
            userAccountMenu.DropDownItems.Add(userAccountPage);

            // Payroll, Employee Info, Reports open child forms
            payrollMenu.Click += (s, e) => OpenChild(new PayrollForm());
            employeeInfoMenu.Click += (s, e) => OpenChild(new EmployeeInfoForm());
            reportsMenu.Click += (s, e) => OpenChild(new ReportsForm());

            // Window menu items
            var cascadeItem = new ToolStripMenuItem("Cascade");
            cascadeItem.Click += (s, e) => this.LayoutMdi(MdiLayout.Cascade);
            var tileHorizontalItem = new ToolStripMenuItem("Tile Horizontal");
            tileHorizontalItem.Click += (s, e) => this.LayoutMdi(MdiLayout.TileHorizontal);
            var tileVerticalItem = new ToolStripMenuItem("Tile Vertical");
            tileVerticalItem.Click += (s, e) => this.LayoutMdi(MdiLayout.TileVertical);
            var arrangeIconsItem = new ToolStripMenuItem("Arrange Icons");
            arrangeIconsItem.Click += (s, e) => this.LayoutMdi(MdiLayout.ArrangeIcons);

            windowMenu.DropDownItems.AddRange(new ToolStripItem[] { cascadeItem, tileHorizontalItem, tileVerticalItem, arrangeIconsItem });

            menuStrip.Items.AddRange(new ToolStripItem[] {
                posCashierMenu,
                posAdminMenu,
                userAccountMenu,
                payrollMenu,
                employeeInfoMenu,
                reportsMenu,
                windowMenu
            });

            // ToolStrip buttons
            var newButton = new ToolStripButton("New");
            newButton.Click += (s, e) => OpenChild(new SimplePosForm());
            var openButton = new ToolStripButton("Open");
            openButton.Click += OpenButton_Click;
            var closeButton = new ToolStripButton("Close");
            closeButton.Click += CloseButton_Click;

            toolStrip.Items.AddRange(new ToolStripItem[] { newButton, openButton, closeButton });

            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);
            this.Controls.Add(toolStrip);

            // Layout: put toolStrip below menuStrip
            menuStrip.Dock = DockStyle.Top;
            toolStrip.Dock = DockStyle.Top;
            toolStrip.Location = new System.Drawing.Point(0, menuStrip.Height);
        }

        private void OpenButton_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Open a file (demo)";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    var child = new GenericOpenForm(ofd.FileName);
                    OpenChild(child);
                }
            }
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild != null)
            {
                this.ActiveMdiChild.Close();
            }
            else
            {
                MessageBox.Show("No active child to close.", "Close", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void OpenChild(Form child)
        {
            child.MdiParent = this;
            child.Show();
        }
    }
}
