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

namespace PoultryCare
{
    
    public partial class FrmAddFlock : Form
    {
        private int _flockId = -1;
        
        string connectionString = @"Data Source=DESKTOP-87GQG5E\SQLEXPRESS;Initial Catalog=POULTRY;Integrated Security=True";
        private int _userId;
        public FrmAddFlock(int userId)
        {
            InitializeComponent();
           this._userId = userId;
        }
        public FrmAddFlock(int userId,int flockId)
        {
            InitializeComponent();
            this._userId = userId;
            this._flockId = flockId;

            LoadDataForUpdate();
        }

        private void LoadDataForUpdate()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM PoultryFlocks WHERE Id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", _flockId);
                    conn.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        // Purono data-gula box-e set korche jeno  bujhte pari
                        cmbFlockName.Text = dr["FlockName"].ToString();
                        txtBreedName.Text = dr["BreedName"].ToString();
                        txtBirdsCount.Text = dr["OpeningBirds"].ToString();
                        txtShedNumber.Text = dr["ShedNumber"].ToString();
                        txtStartAge.Text = dr["StartAge"].ToString();
                        cmbStatus.Text = dr["Status"].ToString();
                        dtpEntryDate.Value = Convert.ToDateTime(dr["StartDate"]);

                        // Button-er nam change kore UPDATE kora hocche
                        guna2Button1.Text = "UPDATE DATA";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Error: " + ex.Message);
            }
        }

        


        private void guna2Button1_Click(object sender, EventArgs e)
        {
            // 1. Validation: Check if any field is empty
            if (string.IsNullOrEmpty(cmbFlockName.Text) ||
                string.IsNullOrEmpty(cmbStatus.Text) ||
                string.IsNullOrEmpty(txtBirdsCount.Text) ||
                string.IsNullOrEmpty(txtShedNumber.Text) ||
                string.IsNullOrEmpty(txtStartAge.Text) ||
                string.IsNullOrEmpty(cmbStatus.Text))
            {
                MessageBox.Show("Please fill all the fields before saving.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Stop saving if fields are empty
            }

            // 2. Data Type Validation: Ensure Start Age and Birds Count are numbers
            int startAge, birdsCount;
            if (!int.TryParse(txtStartAge.Text, out startAge))
            {
                MessageBox.Show("Please enter a valid number for Start Age.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!int.TryParse(txtBirdsCount.Text, out birdsCount))
            {
                MessageBox.Show("Please enter a valid number for Birds Count.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. Database Connection and Saving

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query;
                    if (_flockId > 0)
                    { 
                        query = "UPDATE PoultryFlocks SET FlockName=@flock, BreedName=@breed, StartDate=@date, StartAge=@age, OpeningBirds=@birds, ShedNumber=@shed, Status=@status WHERE Id=@id";
                    }
                    else
                    { 
                        query = "INSERT INTO PoultryFlocks (FlockName, BreedName, StartDate, StartAge, OpeningBirds, ShedNumber, Status, User_ID) VALUES (@flock, @breed, @date, @age, @birds, @shed, @status, @uID)";
                    }

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@flock", cmbFlockName.Text);
                    cmd.Parameters.AddWithValue("@breed", txtBreedName.Text);
                    cmd.Parameters.AddWithValue("@date", dtpEntryDate.Value);
                    cmd.Parameters.AddWithValue("@age", startAge);
                    cmd.Parameters.AddWithValue("@birds", birdsCount);
                    cmd.Parameters.AddWithValue("@shed", txtShedNumber.Text);
                    cmd.Parameters.AddWithValue("@status", cmbStatus.Text);

                    if (_flockId > 0)
                    {
                        cmd.Parameters.AddWithValue("@id", _flockId);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@uID", _userId);
                    }

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show(_flockId > 0 ? "Successfully Updated!" : "Successfully Saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {

        }
    }
}
