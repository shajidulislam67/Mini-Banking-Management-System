using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySqlConnector;

namespace mini
{
    public partial class admin : Form
    {
        MySqlConnection conn = new MySqlConnection(Db.ConnectionString);
        public admin()
        {
            InitializeComponent();
            conn.Open();

            MySqlCommand cnn = new MySqlCommand("SELECT * FROM customers", conn);
            MySqlDataAdapter ad = new MySqlDataAdapter(cnn);
            DataTable tb = new DataTable();
            ad.Fill(tb);
            dataGridView1.DataSource = tb;
            conn.Close();

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        public bool empty()
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }




        private void button2_Click(object sender, EventArgs e)
        {
            if (empty())
            {
                MessageBox.Show(
                    "All Fields Are Required To Be Filled!",
                    "Error Message"
                );

                return;
            }

            if (textBox3.Text.Length < 8)
            {
                MessageBox.Show(
                    "Invalid password, at least 8 characters are needed.",
                    "Error Message",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            try
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }


                string selectUsername =
                    "SELECT COUNT(*) FROM customers WHERE username = @usern OR account_no = @acc";

                using (MySqlCommand checkUsername =
                    new MySqlCommand(selectUsername, conn))
                {
                    checkUsername.Parameters.AddWithValue(
                        "@usern",
                        textBox2.Text.Trim()
                    );
                    checkUsername.Parameters.AddWithValue(
                        "@acc",
                        textBox1.Text.Trim()
                    );

                    int count = Convert.ToInt32(checkUsername.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show(
                            "Username or account number is already taken.",
                            "Error Message",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );

                        return;
                    }
                }



                string insertData =
                     "INSERT INTO customers " +
                     "(account_no,username, password, phone, email, status) " +
                     "VALUES (@acc_no,@usern, @pass, @phone, @email, @status)";

                using (MySqlCommand cmd =
                    new MySqlCommand(insertData, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@acc_no",
                        textBox1.Text.Trim()
                    );

                    cmd.Parameters.AddWithValue(
                        "@usern",
                        textBox2.Text.Trim()
                    );

                    cmd.Parameters.AddWithValue(
                        "@pass",
                        textBox3.Text.Trim()

                    );
                    cmd.Parameters.AddWithValue(
                       "@phone",
                       textBox4.Text.Trim()

                   );

                    cmd.Parameters.AddWithValue(
                      "@email",
                      textBox5.Text.Trim()

                  );

                    cmd.Parameters.AddWithValue(
                        "@status",
                        "customer"
                    );



                    cmd.ExecuteNonQuery();

                }

                MessageBox.Show(
                    "Registered successfully!",
                    "Information Message",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                conn.Close();

                conn.Open();

                MySqlCommand cnn = new MySqlCommand("SELECT * FROM customers", conn);
                MySqlDataAdapter ad = new MySqlDataAdapter(cnn);
                DataTable tb = new DataTable();

                ad.Fill(tb);

                dataGridView1.DataSource = tb;

                conn.Close();

                // Open Login Form
                Form1 loginForm = new Form1();
                loginForm.Show();

                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Connection failed:\n\n" + ex.Message,
                    "Error Message",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }







        private void button3_Click(object sender, EventArgs e)
        {

            try
            {
                string query = @"
                UPDATE customers
                SET 
                    username = @username,
                    password = @password,
                    phone = @phone,
                    email = @email
                WHERE account_no = @account_no";





                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {

                    cmd.Parameters.AddWithValue("@account_no", textBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@username", textBox2.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", textBox3.Text.Trim());
                    cmd.Parameters.AddWithValue("@phone", textBox4.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", textBox5.Text.Trim());


                    conn.Open();


                    int result = cmd.ExecuteNonQuery();


                    if (result > 0)
                    {
                        MessageBox.Show(
                            "Customer information updated successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                    else
                    {
                        MessageBox.Show(
                            "Customer not found!",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                RefreshGrid();
            }

        }


        private void button4_Click(object sender, EventArgs e)
        {

            try
            {





                string query2 = @"
                DELETE FROM customers
                WHERE account_no = @account_no";

                using (MySqlCommand cmd = new MySqlCommand(query2, conn))
                {

                    cmd.Parameters.AddWithValue(
                        "@account_no",
                        textBox1.Text.Trim()
                    );


                    conn.Open();


                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show(
                            "Customer deleted successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );


                        textBox1.Clear();
                        textBox2.Clear();
                        textBox3.Clear();
                        textBox4.Clear();
                        textBox5.Clear();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Customer not found!",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                RefreshGrid();
            }
        }

        private void RefreshGrid()
        {
            try
            {
                using (MySqlConnection c = new MySqlConnection(Db.ConnectionString))
                using (MySqlDataAdapter ad = new MySqlDataAdapter("SELECT * FROM customers", c))
                {
                    DataTable tb = new DataTable();
                    ad.Fill(tb);
                    dataGridView1.DataSource = tb;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not refresh list:\n\n" + ex.Message);
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           

        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
