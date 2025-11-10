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
    public partial class RoleAccount : Form
    {
        string connectionString = "server=DUCK; database=Restaurant Management; Integrated Security=true;";
        public RoleAccount()
        {
            InitializeComponent();
        }

        private void RoleAccount_Load(object sender, EventArgs e)
        {
            LoadRoleList();
        }
        private void LoadRoleList()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ID, RoleName, Path, Notes FROM Role";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                conn.Open();
                adapter.Fill(dt);
                dgvRole.DataSource = dt;
            }
            dgvRole.Columns["ID"].Visible = true;
            if (!dgvRole.Columns.Contains("Select"))
            {
                DataGridViewCheckBoxColumn chkCol = new DataGridViewCheckBoxColumn();
                chkCol.Name = "Select";
                chkCol.HeaderText = "Chọn";
                chkCol.Width = 50;
                dgvRole.Columns.Insert(0, chkCol);
            }
        }
        private void dgvRole_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRole.Rows[e.RowIndex];
                lblID.Text = row.Cells["ID"].Value.ToString();
                txtRoleName.Text = row.Cells["RoleName"].Value.ToString();
                txtPath.Text = row.Cells["Path"].Value.ToString();
                txtNotes.Text = row.Cells["Notes"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(lblID.Text))
            {
                MessageBox.Show("Hãy chọn vai trò cần cập nhật!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Role 
                                 SET RoleName=@RoleName, Path=@Path, Notes=@Notes 
                                 WHERE ID=@ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoleName", txtRoleName.Text);
                cmd.Parameters.AddWithValue("@Path", txtPath.Text);
                cmd.Parameters.AddWithValue("@Notes", txtNotes.Text);
                cmd.Parameters.AddWithValue("@ID", lblID.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Cập nhật thành công!");
            ClearForm();
            LoadRoleList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoleName.Text))
            {
                MessageBox.Show("Vui lòng nhập RoleName!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Role(RoleName, Path, Notes) VALUES(@RoleName, @Path, @Notes)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoleName", txtRoleName.Text);
                cmd.Parameters.AddWithValue("@Path", txtPath.Text);
                cmd.Parameters.AddWithValue("@Notes", txtNotes.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Đã thêm vai trò mới!");
            ClearForm();
            LoadRoleList();
        }

       
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void ClearForm()
        {
            lblID.Text = "";
            txtRoleName.Text = "";
            txtPath.Text = "";
            txtNotes.Text = "";
        }
    }
}
