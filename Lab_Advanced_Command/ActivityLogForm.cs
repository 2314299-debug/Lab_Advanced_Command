using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_Advanced_Command
{
    public partial class ActivityLogForm : Form
    {
        string connectionString = "server=DUCK; database= Restaurant Management; Integrated Security=true;";
        string accountName;
        public ActivityLogForm(string accName)
        {
            InitializeComponent();
            accountName = accName;
        }

        private void ActivityLogForm_Load(object sender, EventArgs e)
        {
            lblAccount.Text = "Tài khoản: " + accountName;
            LoadBillDates();
            LoadSummary();
        }
        private void LoadBillDates()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT DISTINCT CONVERT(date, CheckoutDate) AS BillDate
                    FROM Bills
                    WHERE Account = @Account
                    ORDER BY BillDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Account", accountName);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                lstDates.Items.Clear();

                while (reader.Read())
                {
                    DateTime date = reader.GetDateTime(0);
                    lstDates.Items.Add(date.ToString("dd/MM/yyyy"));
                }
            }
        }

        private void lstDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstDates.SelectedItem == null) return;

            DateTime selectedDate = DateTime.ParseExact(lstDates.SelectedItem.ToString(), "dd/MM/yyyy", null);
            LoadBillDetails(selectedDate);
        }

        private void LoadBillDetails(DateTime selectedDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT b.Name AS BillCode,
                           f.Name AS FoodName,
                           d.Quantity,
                           f.Price,
                           (d.Quantity * f.Price) AS Total
                    FROM Bills b
                    JOIN BillDetails d ON b.ID = d.InvoiceID
                    JOIN Food f ON d.FoodID = f.ID
                    WHERE b.Account = @Account
                      AND CONVERT(date, b.CheckoutDate) = @Date";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Account", accountName);
                cmd.Parameters.AddWithValue("@Date", selectedDate.Date); // ✅ bắt buộc thêm dòng này

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvBillDetails.DataSource = dt;

                dgvBillDetails.Columns["BillCode"].HeaderText = "Mã HĐ";
                dgvBillDetails.Columns["FoodName"].HeaderText = "Tên món";
                dgvBillDetails.Columns["Quantity"].HeaderText = "Số lượng";
                dgvBillDetails.Columns["Price"].HeaderText = "Đơn giá";
                dgvBillDetails.Columns["Total"].HeaderText = "Thành tiền";
            }
        }

        private void LoadSummary()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT COUNT(*) AS BillCount, SUM(Amount) AS TotalAmount
                    FROM Bills
                    WHERE Account = @Account";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Account", accountName);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lblTotalBills.Text = "Tổng số hóa đơn: " + reader["BillCount"].ToString();
                    lblTotalAmount.Text = "Tổng tiền: " +
                        string.Format("{0:N0} VNĐ", reader["TotalAmount"] == DBNull.Value ? 0 : reader["TotalAmount"]);
                }
            }
        }
    }
}
