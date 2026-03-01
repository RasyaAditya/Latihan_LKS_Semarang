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
        public TransactionForm()
        {
            InitializeComponent();
        }

        private void TransactionForm_Load(object sender, EventArgs e)
        {
            getID();
            lblDate.Text = $"{DateTime.Now.ToString("yyyy-MM-dd")}";
        }

        private void getID()
        {
            string lastId = db.HeaderTrxes.OrderByDescending(x=> x.TrxId).FirstOrDefault().TrxId;
            int Id = lastId != null ? (int.Parse(lastId.Substring(7, 4)) + 1) : 1;
            string result = $"{DateTime.Now.Year}{DateTime.Now.Month}{Id.ToString().PadLeft(6, '0')}";

            lblTrxID.Text = result;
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

                    var queryPromo = db.Promos.FirstOrDefault(x => x.ProdukId == query.ProdukId && x.StartDate >= DateTime.Now.Date && DateTime.Now.Date <= x.EndDate);
                    if(queryPromo != null)
                    {
                        promoId = queryPromo.PromoId;
                        if(queryPromo.Type == "DISC")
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
    }
}
