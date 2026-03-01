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
    public partial class ProductForm : Form
    {
        private DataLKSSemarangDataContext db = new DataLKSSemarangDataContext();
        int currentSelectedRow = -1;
        public ProductForm()
        {
            InitializeComponent();
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            loadDgv();
        }

        private void loadDgv()
        {
            dgvData.Rows.Clear();

            var query = db.Produks.Where(x=> x.Name.Contains(tbSearch.Text)).Select(x => new
            {
                ProductID = x.ProdukId,
                x.Name,
                x.Specification,
                Price = x.SellPrice,

            });

            dgvData.DataSource = query;

        }

        public static string id;
        public static string name;
        public static string price;

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                currentSelectedRow = e.RowIndex;
                id = dgvData.Rows[e.RowIndex].Cells["ProductID"].Value.ToString();
                name = dgvData.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                price = dgvData.Rows[e.RowIndex].Cells["Price"].Value.ToString();
            }
        }

       

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            loadDgv();
        }

        private void btnChoose_Click(object sender, EventArgs e)
        {
            if(id == "")
            {
                Support.MSE("select data");
                return;
            }

            DialogResult = DialogResult.Yes;
            Hide();
        }
    }
}
