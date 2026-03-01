using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Latihan_LKS_Semarang
{
    public partial class MainForm : Form
    {
        private DataLKSSemarangDataContext db = new DataLKSSemarangDataContext();
        public MainForm()
        {
            InitializeComponent();
        }

        private void loginToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoginForm f = new LoginForm();
            f.Show();
            this.Hide();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            accessible();
        }

        private void accessible()
        {
            var emp = db.Employees.FirstOrDefault();

            if(DataStorage.userId == 0)
            {
                masterToolStripMenuItem.Enabled = false;
                transactoionToolStripMenuItem.Enabled = false;
                viewToolStripMenuItem.Enabled = false;
                logoutToolStripMenuItem.Visible = false;
                exitToolStripMenuItem.Visible = false;
            }
            if(DataStorage.userId == emp.EmployeeID)
            {
                loginToolStripMenuItem.Visible = false;
            }
            if(DataStorage.roleId == "manager")
            {
                masterToolStripMenuItem.Enabled = true;
                transactionToolStripMenuItem.Enabled = true;
                viewToolStripMenuItem.Enabled = true;
            }else if (DataStorage.roleId == "kasir"){
                masterToolStripMenuItem.Visible = false;
                transactoionToolStripMenuItem.Enabled = true;
                viewToolStripMenuItem.Enabled = true;
            }
        }

        private void transactoionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TransactionForm f = new TransactionForm();
            f.MdiParent = this;
            f.Show();
        }

        private void memberToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MemberForm f = new MemberForm();
            f.MdiParent = this;
            f.Show();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DataStorage.userId = 0;
            DataStorage.roleId = "";
            MainForm form = new MainForm();
            form.Show();
            this.Hide();
        }

        private void promoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PromoForm p = new PromoForm();
            p.MdiParent = this;
            p.Show();
        }
    }
}
