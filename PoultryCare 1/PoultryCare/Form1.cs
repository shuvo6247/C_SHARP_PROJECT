using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PoultryCare
{
    public partial class Form1 : Form
    {
        string connectionString = @"Data Source=DESKTOP-87GQG5E\SQLEXPRESS;Initial Catalog=POULTRY;Integrated Security=True";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(guna2TextBox1.Text) || string.IsNullOrWhiteSpace(guna2TextBox2.Text))
            {
                MessageBox.Show("Email and password are required.");
                return;
            }

            if (!IsValidEmail(guna2TextBox1.Text))
            {
                MessageBox.Show("Please enter a valid email address");
                guna2TextBox1.Focus();
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // 1. Query change: Shudhu COUNT na, FarmName o select korbo
                string query = "SELECT ID, FarmName FROM Signup WHERE Email=@Email AND Password=@Password";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", guna2TextBox1.Text);
                cmd.Parameters.AddWithValue("@Password", guna2TextBox2.Text);

                try
                {
                    con.Open();
                    // 2. ExecuteScalar bebohar kore FarmName variable-e rakhbo
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read()) // Jodi data khuje pay
                    {
                        int userId = Convert.ToInt32(reader["ID"]);
                        string userFarmName = reader["FarmName"].ToString(); // Database theke ana FarmName

                        MessageBox.Show("Login Successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 3. Form4 e FarmName pathano
                        Form4 f4 = new Form4(userId,userFarmName);
                        f4.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Email or Password", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 f1=new Form2();
            f1.Show();
        }
    }
}


