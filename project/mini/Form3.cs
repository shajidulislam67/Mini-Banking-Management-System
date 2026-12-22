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

    public partial class Form3 : Form
    {
        MySqlConnection conn = new MySqlConnection(Db.ConnectionString);
        public Form3()
        {
            InitializeComponent();
        }



        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

       

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        public bool empty()
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "")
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
                MessageBox.Show("All Fields Are Required To Be Filled!");


            }

            else
            {
                if (conn.State == ConnectionState.Closed)
                {
                    try
                    {
                        conn.Open();

                        string selectAccount = "SELECT * FROM customers WHERE username=@usern AND password=@pass AND account_no=@acc AND status=@status";

                        using (MySqlCommand cmd = new MySqlCommand(selectAccount, conn))
                        {
                            cmd.Parameters.AddWithValue("@usern", textBox1.Text.Trim());
                            cmd.Parameters.AddWithValue("@pass", textBox2.Text.Trim());
                            cmd.Parameters.AddWithValue("@acc", textBox3.Text.Trim());
                            cmd.Parameters.AddWithValue("@status", "customer");

                            MySqlDataAdapter adp = new MySqlDataAdapter(cmd);
                            DataTable tb = new DataTable();
                            adp.Fill(tb);

                            if (tb.Rows.Count >= 1)
                            {
                                MessageBox.Show("Login Succesfull!");
                                String username = tb.Rows[0]["username"].ToString();
                                String account_no = tb.Rows[0]["account_no"].ToString();

                                customer c3 = new customer(username,account_no);
                                c3.Show();

                                this.Hide();

                            }
                            else
                            {
                                MessageBox.Show("This Id Is Not In DataBase!");
                            }
                        }
                    }

                    catch (Exception ex)
                    {
                        MessageBox.Show(
                    "Connection Failed" + ex,
                    "Error Message"
                );
                    }
                    finally
                    {
                        conn.Close();
                    }

                }

            }
        }


    }
}

