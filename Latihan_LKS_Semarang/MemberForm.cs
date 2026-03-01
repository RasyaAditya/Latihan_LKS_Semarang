using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Latihan_LKS_Semarang
{
    public partial class MemberForm : Form
    {
        private DataLKSSemarangDataContext db = new DataLKSSemarangDataContext();
        int currentSelectdRow = -1;
        string status = "";
        
        public MemberForm()
        {
            InitializeComponent();
        }

        private void MemberForm_Load(object sender, EventArgs e)
        {
            loadDgv();
            dtpDate.CustomFormat = "dd MMMM yyyy";
            enableButtonAndField(true);
            getID();
        }

        private void getID()
        {
            string lastId = db.Members.OrderByDescending(x => x.MemberId).FirstOrDefault().MemberId;
            int id = lastId != null ? (int.Parse(lastId.Substring(5, 5)) + 1) : 1;
            string result = $"M{DateTime.Now.Year.ToString()}{id.ToString().PadLeft(5, '0')}";

            tbMemberId.Text = result;
        }

        

        private void loadDgv()
        {
            dgvData.Rows.Clear();

            var query = db.Members.Select(x => new
            {
                MemberID = x.MemberId,
                x.Name,
                x.Email,
                x.Handphone,
                Expired = x.Expired
            });

            dgvData.DataSource = query;
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                currentSelectdRow = e.RowIndex;
                tbMemberId.Text = dgvData.Rows[e.RowIndex].Cells["MemberID"].Value.ToString();
                tbName.Text = dgvData.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                tbEmail.Text = dgvData.Rows[e.RowIndex].Cells["Email"].Value.ToString();
                tbHP.Text = dgvData.Rows[e.RowIndex].Cells["Handphone"].Value.ToString();
                dtpDate.Value = Convert.ToDateTime(dgvData.Rows[e.RowIndex].Cells["Expired"].Value);

                enableButtonAndField(true);
            }
        }

        private void enableField(bool e)
        {
            tbMemberId.Enabled = !e;
            tbName.Enabled = !e;
            tbEmail.Enabled = !e;
            tbHP.Enabled = !e;
            dtpDate.Enabled = !e;
        }

        private void enableButton(bool e)
        {
            btnInsert.Enabled = e;
            btnUpdate.Enabled = e;
            btnSave.Enabled = !e;
            btnCancel.Enabled = !e;
        }

        private void enableButtonAndField(bool e)
        {
            enableButton(e);
            enableField(e);
        }

        private bool isValidNumber(string number)
        {
            return Regex.IsMatch(number, @"^\d{10,12}$");
        }

        private bool isValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^\S+@\S+\.\S+$");
        }

        private bool Validation()
        {
            
            if (tbEmail.Text ==  string.Empty || tbHP.Text == string.Empty || tbMemberId.Text == string.Empty || tbName.Text == string.Empty || dtpDate.Text == string.Empty)
            {
                Support.MSE("all data must be filled");
                return false;
            }

            if (!isValidEmail(tbEmail.Text))
            {
                Support.MSE("email must use the '@' and '.' signs");
                return false;
            }

            if (!isValidNumber(tbHP.Text))
            {
                Support.MSE("Phone must be numeric and between 10-12 digits");
                return false;
            }

            if(dtpDate.Value <= DateTime.Now)
            {
                Support.MSE("Expiry date must be greater than today");
                return false;
            }

            return true;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            status = "insert";
            enableButtonAndField(false);
            Support.clearFields(this);
            getID();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (currentSelectdRow  == -1)
            {
                Support.MSW("Click Row");

            }
            else
            {
                status = "update";
                enableButtonAndField(false);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            status = "";
            enableButtonAndField(true);
            Support.clearFields(this);
            getID() ;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (status == "insert")
            {
                if (Validation())
                {
                    try
                    {
                        var c = new Member();
                        c.MemberId = tbMemberId.Text;
                        c.Name = tbName.Text;
                        c.Email = tbEmail.Text;
                        c.Handphone = tbHP.Text;
                        c.Expired = dtpDate.Value;

                        db.Members.InsertOnSubmit(c);
                        db.SubmitChanges();
                        loadDgv();
                        enableButtonAndField(true);
                        Support.clearFields(this);
                        Support.MSI("Insert Success"); 
                        getID();
                    }
                    catch (Exception ex)
                    {
                        Support.MSE(ex.Message);
                    }
                }
            }
            if(status == "update")
            {
                var queryUpdate = db.Members.FirstOrDefault(x => x.MemberId == tbMemberId.Text);
                try
                {
                    if (queryUpdate != null)
                    {
                        queryUpdate.MemberId = tbMemberId.Text;
                        queryUpdate.Name = tbName.Text;
                        queryUpdate.Email = tbEmail.Text;
                        queryUpdate.Handphone = tbHP.Text;
                        queryUpdate.Expired = dtpDate.Value;

                        db.SubmitChanges();
                        loadDgv();
                        Support.clearFields(this);
                        enableButtonAndField(true);
                        Support.MSI("update success");
                        getID();
                    }
                }
                catch(Exception ex)
                {
                    Support.MSE(ex.Message); 
            }   }
        }
    } 
}
