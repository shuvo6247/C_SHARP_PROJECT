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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace PoultryCare
{
    public partial class UserControl1 : UserControl
    {
        string connectionString = @"Data Source=DESKTOP-87GQG5E\SQLEXPRESS;Initial Catalog=POULTRY;Integrated Security=True";
        private int _userId;
        public UserControl1()
        {

            InitializeComponent();
            
        }
        public UserControl1(int loggedInUserId)
        {

            InitializeComponent();
           this._userId = loggedInUserId;
            LoadData();
        }

        public void LoadData()
        {
            string query = "SELECT Id, StartDate, FlockName,BreedName, OpeningBirds as Birds, ShedNumber as [Shed No], Status, StartAge " +
                   "FROM PoultryFlocks WHERE User_ID = @uID ORDER BY Id DESC";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@uID", _userId);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    guna2DataGridView1.DataSource = dt;

                  
                    if (guna2DataGridView1.Columns["Id"] != null)
                        guna2DataGridView1.Columns["Id"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
           
            FrmAddFlock entryForm = new FrmAddFlock(_userId);

           
            entryForm.ShowDialog();

         
            LoadData();
        }
        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          
            if (e.RowIndex < 0) return;

        
            if (guna2DataGridView1.Columns[e.ColumnIndex].Name == "Edit")
            {
                int id = Convert.ToInt32(guna2DataGridView1.Rows[e.RowIndex].Cells["Id"].Value);
                OpenEditForm(id);
            }

            if (guna2DataGridView1.Columns[e.ColumnIndex].Name == "Delete")
            {
                DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(guna2DataGridView1.Rows[e.RowIndex].Cells["Id"].Value);
                    DeleteData(id);
                }
            }
        }

        private void OpenEditForm(int id)
        {
            MessageBox.Show("Edit form for ID: " + id);
        }

        private void DeleteData(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM PoultryFlocks WHERE Id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Record deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

               
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while deleting: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
     
             if (guna2DataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(guna2DataGridView1.SelectedRows[0].Cells["Id"].Value);

                FrmAddFlock editForm = new FrmAddFlock(_userId, id);
                editForm.ShowDialog();

                LoadData();
            }
            else
            {
               
                MessageBox.Show("Please select a Row from the list first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {

            if (guna2DataGridView1.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("Are you sure you want to delete this record permanently?",
                                                    "Confirm Deletion",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int id = Convert.ToInt32(guna2DataGridView1.SelectedRows[0].Cells["Id"].Value);

                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            string query = "DELETE FROM PoultryFlocks WHERE Id = @id";
                            SqlCommand cmd = new SqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@id", id);

                            conn.Open();
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Record deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            LoadData();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error while deleting: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a row from the list first to remove.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
    }
    
}
