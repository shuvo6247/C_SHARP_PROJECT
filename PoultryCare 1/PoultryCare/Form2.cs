using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Text.RegularExpressions; // Validation-er jonno eta oboshoy lagbe

namespace PoultryCare
{
    public partial class Form2 : Form
    {
        // Connection String
        string connectionString = @"Data Source=DESKTOP-87GQG5E\SQLEXPRESS;Initial Catalog=POULTRY;Integrated Security=True";

        public Form2()
        {
            InitializeComponent();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            // --- 1️⃣ Empty Field Check ---
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtGmail.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) || string.IsNullOrWhiteSpace(txtFarm.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please fill in all fields!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           

            // Name Validation (Shudhu letters ebong space allowed)
            if (!Regex.IsMatch(txtName.Text, @"^[a-zA-Z\s]+$"))
            {
                MessageBox.Show("Name can only contain letters and spaces!", "Invalid Name", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Farm Name Validation (Letters, Numbers ebong space allowed)
            if (!Regex.IsMatch(txtFarm.Text, @"^[a-zA-Z0-9\s]+$"))
            {
                MessageBox.Show("Farm Name can only contain letters and numbers!", "Invalid Farm Name", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Phone Validation (Shudhu 11 ta digit hote hobe)
            if (!Regex.IsMatch(txtPhone.Text, @"^\d{11}$"))
            {
                MessageBox.Show("Phone number must be exactly 11 digits!", "Invalid Phone", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Email Validation (Sothik format check)
            if (!Regex.IsMatch(txtGmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Please enter a valid Email address!", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // --- 3️⃣ Database Operation ---
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // Query-te kono extra comma ba space nei
                string query = "INSERT INTO Signup (Name, FarmName, Phone, Email, Password) " +
                               "VALUES (@Name, @FarmName, @Phone, @Email, @Password)";

                SqlCommand cmd = new SqlCommand(query, con);

                // Parameters mapping (.Text.Trim() bebohar kora hoyeche)
                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@FarmName", txtFarm.Text.Trim());
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@Email", txtGmail.Text.Trim());
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Signup Successful!");

                    // ডাটাবেস থেকে আইডি রিড করা
                    string getIdQuery = "SELECT ID FROM Signup WHERE Email = @Email";
                    SqlCommand getIdCmd = new SqlCommand(getIdQuery, con);
                    getIdCmd.Parameters.AddWithValue("@Email", txtGmail.Text); 
                    object result = getIdCmd.ExecuteScalar();

                    if (result != null)
                    {
                        int userId = Convert.ToInt32(result);
                        string userFarmName = txtFarm.Text.Trim();

                      
                        Form4 f4 = new Form4(userId, userFarmName);
                        f4.Show();
                        this.Hide();
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        MessageBox.Show("This Email is already registered!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                    else
                    {
                        MessageBox.Show("Database Error: " + ex.Message);
                    }
                }
                finally
                {
                    con.Close();
                }
            }
           // Form1 f1 = new Form1();
           // f1.Show();
            //this.Hide();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            f1.Show();
            this.Hide();
        }

        // Khali method gulo delete korben na jodi designer file-e reference thake
        private void Form2_Load(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}
