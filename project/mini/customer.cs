using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace mini
{
    public partial class customer : Form
    {
        MySqlConnection conn = new MySqlConnection(Db.ConnectionString);


        string username;
        string account_no;



        public customer(String username, String account_no)
        {
            InitializeComponent();

            this.username = username;
            this.account_no = account_no;

            LoadCustomerData();
        }



        private void LoadCustomerData()
        {
            try
            {
                string query = @"
                    SELECT username, account_no, balance
                    FROM customers
                    WHERE username = @username
                    AND account_no = @account_no";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@account_no", account_no);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Connection Failed\n\n" + ex.Message,
                    "Error Message",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }



        public bool empty()
        {
            if (textBox1.Text.Trim() == "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        private void add_button_Click(object sender, EventArgs e)
        {
            if (empty())
            {
                MessageBox.Show(
                    "Please Enter Amount!",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }


            decimal amount;

            if (!decimal.TryParse(textBox1.Text.Trim(), out amount))
            {
                MessageBox.Show(
                    "Please enter a valid amount!",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }


            if (amount <= 0)
            {
                MessageBox.Show(
                    "Amount must be greater than 0!",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }


            try
            {
                string query = @"
                    UPDATE customers
                    SET balance = balance + @amount
                    WHERE account_no = @account_no";


                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {


                    cmd.Parameters.AddWithValue(
                        "@amount",
                        amount
                    );

                    cmd.Parameters.AddWithValue(
                        "@account_no",
                        account_no
                    );


                    conn.Open();



                    int rows = cmd.ExecuteNonQuery();


                    if (rows > 0)
                    {
                        MessageBox.Show(
                            amount.ToString("0.00") +
                            " Tk Added Successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );


                        textBox1.Clear();


                        LoadCustomerData();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Account Not Found!",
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
                    "Connection Failed\n\n" + ex.Message,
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




        public bool empty1()
        {
            if (textBox2.Text.Trim() == "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }




        private void withdraw_button_Click(object sender, EventArgs e)
        {
            if (empty1())
            {
                MessageBox.Show(
                    "Please Enter Amount!",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }


            decimal amount;

            if (!decimal.TryParse(textBox2.Text.Trim(), out amount))
            {
                MessageBox.Show(
                    "Please enter a valid amount!",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }


            if (amount <= 0)
            {
                MessageBox.Show(
                    "Amount must be greater than 0!",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }


            try
            {
                string query = @"
                    UPDATE customers
                    SET balance = balance - @amount
                    WHERE account_no = @account_no
                    AND balance >= @amount";


                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@amount",
                        amount
                    );

                    cmd.Parameters.AddWithValue(
                        "@account_no",
                        account_no
                    );


                    conn.Open();


                    int rows = cmd.ExecuteNonQuery();


                    if (rows > 0)
                    {
                        MessageBox.Show(
                            amount.ToString("0.00") +
                            " Tk Withdraw Successful!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        textBox2.Clear();


                        LoadCustomerData();
                    }
                    else
                    {


                        string checkQuery = @"
                            SELECT balance
                            FROM customers
                            WHERE account_no = @account_no";


                        using (MySqlCommand checkCmd =
                            new MySqlCommand(checkQuery, conn))
                        {
                            checkCmd.Parameters.AddWithValue("@account_no", account_no);
                            object result =
                                checkCmd.ExecuteScalar();


                            if (result == null)
                            {
                                MessageBox.Show(
                                    "Account Does Not Exist!",
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error
                                );
                            }
                            else
                            {
                                decimal currentBalance =
                                    Convert.ToDecimal(result);


                                MessageBox.Show(
                                    "Insufficient Balance!\n\n" +
                                    "Current Balance: " +
                                    currentBalance.ToString("0.00") +
                                    " Tk",
                                    "Withdraw Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Connection Failed\n\n" + ex.Message,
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





        private void transfer_buttom_Click(object sender, EventArgs e)
        {
            decimal amount;

            // Check amount
            if (!decimal.TryParse(textBox3.Text.Trim(), out amount))
            {
                MessageBox.Show(
                    "Please enter a valid amount!",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }


            if (amount <= 0)
            {
                MessageBox.Show(
                    "Amount must be greater than 0!",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }



            string receiverAccount =
                textBox4.Text.Trim();


            if (receiverAccount == "")
            {
                MessageBox.Show(
                    "Please Enter Receiver Account No!",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }


            if (receiverAccount == account_no)
            {
                MessageBox.Show(
                    "You Cannot Transfer Money To Your Own Account!",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }


            try
            {
                conn.Open();


                MySqlTransaction transaction =
                    conn.BeginTransaction();


                try
                {


                    string checkReceiver = @"
                        SELECT COUNT(*)
                        FROM customers
                        WHERE account_no = @receiver";


                    using (MySqlCommand cmd =
                        new MySqlCommand(
                            checkReceiver,
                            conn,
                            transaction))
                    {
                        cmd.Parameters.AddWithValue(
                            "@receiver",
                            receiverAccount
                        );


                        int exists =
                            Convert.ToInt32(
                                cmd.ExecuteScalar()
                            );


                        if (exists == 0)
                        {
                            transaction.Rollback();

                            MessageBox.Show(
                                "Account Does Not Exist!",
                                "Transfer Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );

                            return;
                        }
                    }




                    string checkBalance = @"
                        SELECT balance
                        FROM customers
                        WHERE account_no = @sender";


                    decimal senderBalance;


                    using (MySqlCommand cmd =
                        new MySqlCommand(
                            checkBalance,
                            conn,
                            transaction))
                    {
                        cmd.Parameters.AddWithValue(
                            "@sender",
                            account_no
                        );


                        object result =
                            cmd.ExecuteScalar();


                        if (result == null)
                        {
                            transaction.Rollback();

                            MessageBox.Show(
                                "Your Account Does Not Exist!",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );

                            return;
                        }


                        senderBalance =
                            Convert.ToDecimal(result);
                    }




                    if (amount > senderBalance)
                    {
                        transaction.Rollback();

                        MessageBox.Show(
                            "Insufficient Balance!\n\n" +
                            "Current Balance: " +
                            senderBalance.ToString("0.00") +
                            " Tk",
                            "Transfer Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );

                        return;
                    }





                    string senderQuery = @"
                        UPDATE customers
                        SET balance = balance - @amount
                        WHERE account_no = @sender";


                    using (MySqlCommand cmd =
                        new MySqlCommand(
                            senderQuery,
                            conn,
                            transaction))
                    {
                        cmd.Parameters.AddWithValue(
                            "@amount",
                            amount
                        );

                        cmd.Parameters.AddWithValue(
                            "@sender",
                            account_no
                        );

                        cmd.ExecuteNonQuery();
                    }





                    string receiverQuery = @"
                        UPDATE customers
                        SET balance = balance + @amount
                        WHERE account_no = @receiver";


                    using (MySqlCommand cmd =
                        new MySqlCommand(
                            receiverQuery,
                            conn,
                            transaction))
                    {
                        cmd.Parameters.AddWithValue(
                            "@amount",
                            amount
                        );

                        cmd.Parameters.AddWithValue(
                            "@receiver",
                            receiverAccount
                        );

                        cmd.ExecuteNonQuery();
                    }




                    transaction.Commit();


                    MessageBox.Show(
                        amount.ToString("0.00") +
                        " Tk Transferred Successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );


                    textBox3.Clear();
                    textBox4.Clear();



                    LoadCustomerData();
                }
                catch
                {
                    transaction.Rollback();

                    throw;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Transfer Failed\n\n" + ex.Message,
                    "Error",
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

        private void MyProfile_Click(object sender, EventArgs e)
        {
            profile p = new profile(account_no);
            p.ShowDialog();
            LoadCustomerData();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void customer_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
