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
        public partial class TransactionForm : Form
        {
            public DataLKSSemarangDataContext db = new DataLKSSemarangDataContext();
            string id = "";
            int index = -1;
            int buyPrice = 0;
            int promoId = -1;
            int reward = 0;

            public static int subTotal = 0;
            public static string trxId;
            public static DataGridView dgv;

            public TransactionForm()
            {
                InitializeComponent();
            }

            private void TransactionForm_Load(object sender, EventArgs e)
            {
                lblTrxID.Text = getID();
                lblDate.Text = $"{DateTime.Now.ToString("yyyy-MM-dd")}";
                //promoCheck();
            }

            string getID()
            {
                string lastId = db.HeaderTrxes.OrderByDescending(x => x.TrxId).FirstOrDefault().TrxId;
                int Id = lastId != null ? (int.Parse(lastId.Substring(7, 4)) + 1) : 1;
                string result = $"{DateTime.Now.Year}{DateTime.Now.Month}{Id.ToString().PadLeft(6, '0')}";

                return result;
            }

            private void btnProduct_Click(object sender, EventArgs e)
            {
                var f = new ProductForm();
                f.ShowDialog();

                if (f.DialogResult == DialogResult.Yes)
                {
                    var query = db.Produks.FirstOrDefault(x => x.ProdukId == ProductForm.id);
                    if (query != null)
                    {
                        tbProductId.Text = query.ProdukId;
                        tbName.Text = query.Name;
                        tbPrice.Text = query.SellPrice.ToString();
                        buyPrice = Convert.ToInt32(query.BuyPrice);

                        var queryPromo = db.Promos.FirstOrDefault(x => x.ProdukId == query.ProdukId && x.StartDate <= DateTime.Now.Date && DateTime.Now.Date <= x.EndDate);
                        if (queryPromo != null)
                        {
                            promoId = queryPromo.PromoId;
                            if (queryPromo.Type == "DISC")
                            {
                                lblPromo.Text = $"Buy {queryPromo.BuyQty} Discount {queryPromo.Reward}";
                            }
                            else
                            {
                                lblPromo.Text = $"Buy {queryPromo.BuyQty} Get {queryPromo.Reward}";
                            }
                        }

                    }
                    else
                    {
                        promoId = -1;
                        lblPromo.Text = "No Promo";
                    }
                }
            }


            void countTotal()
            {
                var total = 0;
                foreach (DataGridViewRow row in dgvData.Rows)
                {
                    if (row.Cells[4].Value != null)
                    {
                        total = total + Convert.ToInt32(row.Cells[4].Value);
                    }
                }
                lblTotal.Text = $"Total {total.ToString("N0")}";
                subTotal = total;
            }

            private void btnAdd_Click(object sender, EventArgs e)
            {
                if (tbProductId.Text == string.Empty || tbQty.Text == string.Empty)
                {
                    Support.MSW("All field must be filled");
                    return;
                }

                foreach (DataGridViewRow row in dgvData.Rows)
                {
                    
                    if (row.Cells[0].Value != null && row.Cells[0].Value.ToString() == tbProductId.Text)
                    {
                        row.Cells[2].Value = Convert.ToInt32(row.Cells[2].Value) + Convert.ToInt32(tbQty.Text);
                        row.Cells[4].Value = Convert.ToInt32(row.Cells[4].Value) * Convert.ToInt32(row.Cells[3].Value);
                        Support.clearFields(this);
                        countTotal();
                        return;
                    }
                }

                if (promoId != -1)
                {
                    var queryPromo = db.Promos.FirstOrDefault(x => x.PromoId == promoId);
                    var total = Convert.ToInt32(tbPrice.Text) * Convert.ToInt32(tbQty.Text);

                    if (queryPromo != null)
                    {
                        if (queryPromo.Type == "FREE")
                        {
                            var buyQty = (Convert.ToInt32(tbQty.Text) / queryPromo.BuyQty) * queryPromo.Reward;
                            var price = Convert.ToInt32(tbQty.Text) * Convert.ToInt32(tbPrice.Text);
                            dgvData.Rows.Add(tbProductId.Text, tbName.Text, (Convert.ToInt32(tbQty.Text) + buyQty), tbPrice.Text, total, buyPrice, promoId);

                        }

                        if (queryPromo.Type == "DISC")
                        {
                            var price = (Convert.ToInt32(tbQty.Text) / queryPromo.BuyQty) * queryPromo.Reward;
                            total = total - Convert.ToInt32(price);
                            dgvData.Rows.Add(tbProductId.Text, tbName.Text, tbQty.Text, tbPrice.Text, total, buyPrice, promoId);
                        }

                    
                    }

                }

                else
                {
                    dgvData.Rows.Add(tbProductId.Text, tbName.Text, tbQty.Text, tbPrice.Text, (Convert.ToInt32(tbPrice.Text) * Convert.ToInt32(tbQty.Text)), (Convert.ToInt32(tbPrice.Text) * Convert.ToInt32(tbQty.Text)), null, tbPrice.Text);
                }

                promoId = -1;
                Support.clearFields(this);
                countTotal();

            }

            private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0)
                {
                    id = dgvData.Rows[e.RowIndex].Cells[0].Value.ToString();

                    index = e.RowIndex;
                }
            }

            private void btnRemove_Click(object sender, EventArgs e)
            {
                if (index == -1)
                {
                    MessageBox.Show("Select data first!!");
                    return;
                }

                dgvData.Rows.RemoveAt(index);
                index = -1;
            }

            private void btnNext_Click(object sender, EventArgs e)
            {
                if (dgvData.Rows.Count == 0 || subTotal == 0)
                {
                    MessageBox.Show("Cart minimal 1");
                    return;
                }

                trxId = getID();
                dgv = dgvData;

                var f = new PaymetForm();
                f.Show();
            
            }
        }
    }
