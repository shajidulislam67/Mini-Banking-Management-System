using MySqlConnector;
using System;
using System.Windows.Forms;

namespace mini
{
    public partial class profile : Form
    {
        // Same connection string as the other forms (from Db.cs)
        MySqlConnection conn = new MySqlConnection(Db.ConnectionString);

        string account_no;

        // The customer form passes in the logged-in account number
        public profile(string account_no)
        {
            InitializeComponent();
            this.account_no = account_no;
            LoadProfile();
        }

        // Reads this customer's row and fills the boxes
        private void LoadProfile()
        {
            try
            {
                string query = @"SELECT account_no, username, phone, email, status, balance
                                 FROM customers
                                 WHERE account_no = @account_no";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@account_no", account_no);
                    conn.Open();

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtAccount.Text = reader["account_no"].ToString();
                            txtUsername.Text = reader["username"].ToString();
                            txtPhone.Text = reader["phone"].ToString();
                            txtEmail.Text = reader["email"].ToString();
                            txtStatus.Text = reader["status"].ToString();
                            txtBalance.Text = Convert.ToDecimal(reader["balance"]).ToString("0.00");
                        }
                        else
                        {
                            MessageBox.Show("Account not found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        // Saves changes to phone and email (the only editable fields)
        private void save_button_Click(object sender, EventArgs e)
        {
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (phone == "" || email == "")
            {
                MessageBox.Show("Phone and email cannot be empty.");
                return;
            }

            if (!email.Contains("@"))
            {
                MessageBox.Show("Please enter a valid email.");
                return;
            }

            try
            {
                string query = @"UPDATE customers
                                 SET phone = @phone, email = @email
                                 WHERE account_no = @account_no";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@account_no", account_no);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Profile updated.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void close_button_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void profile_Load(object sender, EventArgs e)
        {

        }
    }
}