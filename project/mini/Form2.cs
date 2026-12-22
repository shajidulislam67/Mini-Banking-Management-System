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
    public partial class Form2 : Form
    {
        MySqlConnection conn = new MySqlConnection(Db.ConnectionString);
        public Form2()
        {
            InitializeComponent();
        }

        

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        public bool empty()
        {
            if (textBox1.Text == "" || textBox2.Text == "")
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

                        string selectAccount = "SELECT * FROM admins WHERE username=@usern AND password=@pass ";

                        using (MySqlCommand cmd = new MySqlCommand(selectAccount, conn))
                        {
                            cmd.Parameters.AddWithValue("@usern", textBox1.Text.Trim());
                            cmd.Parameters.AddWithValue("@pass", textBox2.Text.Trim());
                           

                            MySqlDataAdapter adp = new MySqlDataAdapter(cmd);
                            DataTable tb = new DataTable();
                            adp.Fill(tb);

                            if (tb.Rows.Count >= 1)
                            {
                                MessageBox.Show("Login Succesfull!");

                                admin ad = new admin();
                                ad.Show();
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

