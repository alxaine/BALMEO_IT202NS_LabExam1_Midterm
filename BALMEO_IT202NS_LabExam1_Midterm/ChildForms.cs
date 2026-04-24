using System;
using System.Windows.Forms;

namespace BALMEO_IT202NS_LabExam1_Midterm
{
    public class PosCashier4JeeForm : Form
    {
        public PosCashier4JeeForm()
        {
            this.Text = "POS Cashier - 4Jee POS Inc.";
            var lbl = new Label { Text = "POS Cashier - 4Jee POS Inc.", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleCenter };
            this.Controls.Add(lbl);
            this.Width = 600; this.Height = 400;
        }
    }

    public class PosCashierOrderingForm : Form
    {
        public PosCashierOrderingForm()
        {
            this.Text = "POS Cashier - 4Jee POS Ordering";
            var lbl = new Label { Text = "POS Cashier - 4Jee POS Ordering", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleCenter };
            this.Controls.Add(lbl);
            this.Width = 600; this.Height = 400;
        }
    }

    public class SimplePosForm : Form
    {
        public SimplePosForm()
        {
            this.Text = "POS Cashier - Simple POS";
            var lbl = new Label { Text = "POS Cashier - Simple POS", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleCenter };
            this.Controls.Add(lbl);
            this.Width = 500; this.Height = 350;
        }
    }

    public class LogoutForm : Form
    {
        public LogoutForm()
        {
            this.Text = "Logout";
            var lbl = new Label { Text = "You have been logged out (demo).", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleCenter };
            this.Controls.Add(lbl);
            this.Width = 400; this.Height = 200;
        }
    }

    public class PosAdmin4JeeForm : Form
    {
        public PosAdmin4JeeForm()
        {
            this.Text = "POS Administrator - 4Jee POS Inc.";
            var lbl = new Label { Text = "POS Administrator - 4Jee POS Inc.", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleCenter };
            this.Controls.Add(lbl);
            this.Width = 600; this.Height = 400;
        }
    }

    public class PosAdminOrderingForm : Form
    {
        public PosAdminOrderingForm()
        {
            this.Text = "POS Administrator - 4Jee POS Ordering";
            var lbl = new Label { Text = "POS Administrator - 4Jee POS Ordering", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleCenter };
            this.Controls.Add(lbl);
            this.Width = 600; this.Height = 400;
        }
    }

    public class UserAccountForm : Form
    {
        public UserAccountForm()
        {
            this.Text = "User Account Page";
            var lbl = new Label { Text = "User Account Page", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleCenter };
            this.Controls.Add(lbl);
            this.Width = 500; this.Height = 350;
        }
    }

    public class PayrollForm : Form
    {
        public PayrollForm()
        {
            this.Text = "Payroll";
            var lbl = new Label { Text = "Payroll", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleCenter };
            this.Controls.Add(lbl);
            this.Width = 600; this.Height = 400;
        }
    }

    public class EmployeeInfoForm : Form
    {
        public EmployeeInfoForm()
        {
            this.Text = "Employee Information";
            var lbl = new Label { Text = "Employee Information", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleCenter };
            this.Controls.Add(lbl);
            this.Width = 600; this.Height = 400;
        }
    }

    public class ReportsForm : Form
    {
        public ReportsForm()
        {
            this.Text = "Reports";
            var lbl = new Label { Text = "Reports", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleCenter };
            this.Controls.Add(lbl);
            this.Width = 600; this.Height = 400;
        }
    }

    public class GenericOpenForm : Form
    {
        public GenericOpenForm(string path)
        {
            this.Text = "Opened: " + System.IO.Path.GetFileName(path);
            var lbl = new Label { Text = "Opened file:\n" + path, Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleCenter };
            this.Controls.Add(lbl);
            this.Width = 600; this.Height = 300;
        }
    }
}
