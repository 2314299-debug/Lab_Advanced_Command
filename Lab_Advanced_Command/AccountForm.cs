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
    public partial class AccountForm : Form
    {
        string connectionString = "server=DUCK; database=Restaurant Management; Integrated Security=true;";
        public AccountForm()
        {
            InitializeComponent();
        }

        private void AccountForm_Load(object sender, EventArgs e)
        {
            LoadAccountList();
        }
        private void LoadAccountList()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT AccountName, Password, FullName, Email, Tell, DateCreated FROM Account";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dt = new DataTable();
                try
                {
                    connection.Open();
                    adapter.Fill(dt);
                    dgvAcc.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        
        private void btnAddRoleAccount_Click(object sender, EventArgs e)
        {
            string newRole = Microsoft.VisualBasic.Interaction.InputBox("Nhập tên vai trò mới:", "Thêm Vai Trò", "");
            if (string.IsNullOrWhiteSpace(newRole)) return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Role(RoleName) VALUES(@RoleName)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoleName", newRole);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Đã thêm vai trò mới!");
            
        }
        

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAccountName.Text))
            {
                MessageBox.Show("Vui lòng nhập AccountName");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Account(AccountName, Password, FullName, Email, Tell, RoleName, DateCreated)
                                 VALUES(@AccountName, @Password, @FullName, @Email, @Tell, @RoleName, GETDATE())";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@AccountName", txtAccountName.Text);
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text);
                cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@Tell", txtTell.Text);
                

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Đã thêm tài khoản mới!");
            LoadAccountList();
        }

        private void btnUpdateAccount_Click(object sender, EventArgs e)
        {
            if (dgvAcc.CurrentRow == null) return;

            string accName = dgvAcc.CurrentRow.Cells["AccountName"].Value.ToString();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Account SET Password=@Password, FullName=@FullName, Email=@Email, Tell=@Tell, RoleName=@RoleName
                                 WHERE AccountName=@AccountName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text);
                cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@Tell", txtTell.Text);               
                cmd.Parameters.AddWithValue("@AccountName", accName);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Cập nhật thành công!");
            LoadAccountList();
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (dgvAcc.CurrentRow == null) return;
            string accName = dgvAcc.CurrentRow.Cells["AccountName"].Value.ToString();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Account SET Password = '123456' WHERE AccountName = @Name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", accName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Đặt lại mật khẩu thành công!");
        }

        private void dgvAcc_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAcc.Rows[e.RowIndex];
                txtAccountName.Text = row.Cells["AccountName"].Value.ToString();
                txtPassword.Text = row.Cells["Password"].Value.ToString();
                txtFullName.Text = row.Cells["FullName"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtTell.Text = row.Cells["Tell"].Value.ToString();
                
            }
        }
        int selectedRoleID = 0;
        private void cbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void xemDanhSáchCácVaiTròToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RoleAccount roleAccount = new RoleAccount();
            roleAccount.ShowDialog();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void xemNhậtKýHoạtĐộngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ActivityLogForm activityLogForm = new ActivityLogForm(txtAccountName.Text);
            activityLogForm.ShowDialog();
        }
    }
}
