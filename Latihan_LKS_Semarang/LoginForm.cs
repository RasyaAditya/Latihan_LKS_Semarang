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
    public partial class LoginForm : Form
    {
        private DataLKSSemarangDataContext db = new DataLKSSemarangDataContext();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            tbEmail.Text = "mariz@gmail.com";
            tbPassword.Text = "mariz123";

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Employee emp = db.Employees.FirstOrDefault(x=> x.Email == tbEmail.Text);
           
            if (emp == null)
            {
                MessageBox.Show("Username not found");
                return;
            }
            if (tbPassword.Text != emp.Password)
            {
                MessageBox.Show("Incorrect Password");
                return;
            }
            if (emp != null)
            {
                MainForm f = new MainForm();
                DataStorage.roleId = emp.Position;
                DataStorage.userId = emp.EmployeeID;
                f.Show();
                this.Hide();
            }
        }
    }
}
