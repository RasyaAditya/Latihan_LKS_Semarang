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
    public partial class PromoForm : Form
    {
        private DataLKSSemarangDataContext db = new DataLKSSemarangDataContext();
        int currentSelectedRow = -1;
        string status = "";
        public PromoForm()
        {
            InitializeComponent();
        }

        private void PromoForm_Load(object sender, EventArgs e)
        {
            loadDgv();
            enableButtonAndField(true);
        }

        private void enableFields(bool e)
        {
            tbProductId.Enabled = !e;
            tbName.Enabled = !e;
            tbQty.Enabled = !e;
            cbPromo.Enabled = !e;
            tbReward.Enabled = !e;
            dtpStart.Enabled = !e;
            dtpEnd.Enabled = !e;
        }

        private void enableButtons(bool e)
        {
            btnInsert.Enabled = e;
            btnUpdate.Enabled = e;
            btnSave.Enabled = !e;
            btnCancel.Enabled = !e;
            btnProduct.Enabled = !e;
        }

        private void enableButtonAndField(bool e)
        {
            enableButtons(e);
            enableFields(e);
        }
        private void loadDgv()
        {
            dgvData.Rows.Clear();

            var query = db.Promos.Select(x => new
            {
                x.PromoId,
                x.ProdukId,
                Name = x.Produk.Name,
                x.BuyQty,
                x.Type,
                x.Reward,
                Start = x.StartDate,
                End = x.EndDate,
            });

            dgvData.DataSource = query;
            
        }

       

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                currentSelectedRow = e.RowIndex;
                currentSelectedRow = Convert.ToInt32( dgvData.Rows[e.RowIndex].Cells["PromoId"].Value);
                tbProductId.Text = dgvData.Rows[e.RowIndex].Cells["ProdukId"].Value.ToString();
                tbName.Text = dgvData.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                tbQty.Text = dgvData.Rows[e.RowIndex].Cells["BuyQty"].Value.ToString();
                cbPromo.Text = dgvData.Rows[e.RowIndex].Cells["Type"].Value.ToString();
                tbReward.Text = dgvData.Rows[e.RowIndex].Cells["Reward"].Value.ToString();
                dtpStart.Value = Convert.ToDateTime(dgvData.Rows[e.RowIndex].Cells["Start"].Value);
                dtpEnd.Value = Convert.ToDateTime(dgvData.Rows[e.RowIndex].Cells["End"].Value);

                enableButtonAndField(true);

            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            status = "insert";
            enableButtonAndField(false);
            Support.clearFields(this);
        }

        private bool validation()
        {
            if(tbProductId.Text == string.Empty || tbName.Text == string.Empty || tbQty.Text == string.Empty|| tbReward.Text == string.Empty || cbPromo.Text == string.Empty)
            {
                Support.MSE("all data must be filled");
                return false;
            }
            if(dtpStart.Value > DateTime.Now || dtpEnd.Value < DateTime.Now)
            {
                Support.MSE("Expired Date cannot be older than current date");
                return false;
            }

            return true;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if(currentSelectedRow == -1)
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
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (status == "insert")
            {
                if (validation())
                {
                    try
                    {
                        var f = new Promo();
                        f.ProdukId = tbProductId.Text;
                        f.BuyQty = Convert.ToInt32(tbQty.Text);
                        f.Type = cbPromo.Text;
                        f.Reward = Convert.ToInt32(tbReward.Text);
                        f.StartDate = dtpStart.Value;
                        f.EndDate = dtpEnd.Value;

                        db.Promos.InsertOnSubmit(f);
                        db.SubmitChanges();
                        loadDgv();
                        Support.MSI("Insert Success");
                        enableButtonAndField(true);
                        Support.clearFields(this);
                    }
                    catch (Exception ex)
                    {
                         Support.MSE(ex.Message);
                    }
                }

            }

            if (status == "update")
            {
                try
                {
                    var queryUpdate = db.Promos.FirstOrDefault(x => x.PromoId == currentSelectedRow);
                    if (queryUpdate != null)
                    {
                        queryUpdate.ProdukId = tbProductId.Text;
                        queryUpdate.BuyQty = Convert.ToInt32(tbQty.Text);
                        queryUpdate.Type = cbPromo.Text;
                        queryUpdate.Reward = Convert.ToInt32(tbReward.Text);
                        queryUpdate.StartDate = Convert.ToDateTime(dtpStart.Value);
                        queryUpdate.EndDate = Convert.ToDateTime(dtpEnd.Value);

                        db.SubmitChanges();
                        loadDgv();
                        Support.MSI("Update Success");
                        enableButtonAndField(true);
                        Support.clearFields(this);
                    }
                }
                catch (Exception ex)
                {
                    Support.MSE(ex.Message);
                }

            }
        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            var f = new ProductForm();
            f.ShowDialog();

            if(f.DialogResult == DialogResult.Yes)
            {
                tbProductId.Text = ProductForm.id;
                tbName.Text = ProductForm.name;
            }
        }
    }
}
