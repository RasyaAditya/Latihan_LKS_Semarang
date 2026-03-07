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
    public partial class PaymetForm : Form
    {
        public DataLKSSemarangDataContext db = new DataLKSSemarangDataContext();
        public PaymetForm()
        {
            InitializeComponent();
        }

        int total;

        private void btnCheck_Click(object sender, EventArgs e)
        {
            if (tbMemberId.Text == string.Empty)
            {
                MessageBox.Show("Field id must be filled");
                return;
            }

            var query = db.Members.FirstOrDefault(x => x.MemberId == tbMemberId.Text);

            if (query == null)
            {
                MessageBox.Show("Member not found");
                return;
            }

            if (query.Expired < DateTime.Now)
            {
                MessageBox.Show("Member has been expired");
                return;
            }

            btnPay.Enabled = true;
        }

        private void PaymetForm_Load(object sender, EventArgs e)
        {
            btnPay.Enabled = false;
            tbCN.Enabled = false;

            lblSubtotal.Text = TransactionForm.subTotal.ToString("N0");
            int discount = 0;

            foreach (DataGridViewRow row in TransactionForm.dgv.Rows)
            {
                if (row.Cells[0].Value != null)
                {
                    string produkId = row.Cells[0].Value.ToString();
                    int qty = Convert.ToInt32(row.Cells[2].Value);
                    int price = Convert.ToInt32(row.Cells[3].Value);

                    var promo = db.Promos.FirstOrDefault(x =>
                        x.ProdukId == produkId &&
                        x.Type == "DISC" &&
                        x.StartDate <= DateTime.Now &&
                        x.EndDate >= DateTime.Now);

                    if (promo != null)
                    {
                        int disc = (qty / promo.BuyQty.Value) * promo.Reward.Value;
                        discount += disc;
                    }
                }
            }

            lblDisc.Text = discount.ToString("N0");

            total = TransactionForm.subTotal - discount;

            lblTotal.Text = total.ToString("N0");
        }

        private void rbCard_CheckedChanged(object sender, EventArgs e)
        {
            if (rbCard.Checked)
            {
                tbCN.Enabled = true;
            }

            else
            {
                tbCN.Enabled = false;
            }
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            var queryValidate = db.Members.FirstOrDefault(x => x.MemberId == tbMemberId.Text);

            if (queryValidate == null)
            {
                MessageBox.Show("Member not found!");
                return;
            }


            if (rbCard.Checked)
            {
                if (tbCN.Text == string.Empty || tbCN.Text.Length != 16)
                {
                    MessageBox.Show("Card Number must be 16-digit long.");
                    return;
                }
            }

            var queryHeader = new HeaderTrx();
            queryHeader.TrxId = TransactionForm.trxId;
            queryHeader.MemberId = tbMemberId.Text;
            queryHeader.Date = DateTime.Now;
            queryHeader.EmployeeId = DataStorage.userId;

            db.HeaderTrxes.InsertOnSubmit(queryHeader);
            db.SubmitChanges();

            foreach (DataGridViewRow row in TransactionForm.dgv.Rows)
            {
                if (row.Cells[0].Value != null)
                {
                    var queryDetail = new DetailTrx();
                    queryDetail.TrxId = queryHeader.TrxId;
                    queryDetail.ProdukId = row.Cells[0].Value.ToString();
                    queryDetail.Qty = Convert.ToInt32(row.Cells[2].Value);
                    queryDetail.BuyPrice = Convert.ToInt32(row.Cells[5].Value);
                    queryDetail.SellPrice = Convert.ToInt32(row.Cells[3].Value);

                    if (row.Cells[6].Value != null)
                    {
                        queryDetail.PromoId = Convert.ToInt32(row.Cells[6].Value);
                    }

                    else
                    {
                        queryDetail.PromoId = null;
                    }

                    db.DetailTrxes.InsertOnSubmit(queryDetail);
                    db.SubmitChanges();
                }
            }

            db.SubmitChanges();
            MessageBox.Show("Payment success");
            this.Close();
            var f = new StruckForm();
            f.Show();
        }

        
    }
}
