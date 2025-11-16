using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient; 


namespace Library_Stock_Managment_System
{
    public partial class AddBookForm : Form
    {
        public AddBookForm()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string title = textBox1.Text.Trim();
            string author = textBox2.Text.Trim();
            string publisher = textBox3.Text.Trim();
            string category = textBox4.Text.Trim();
            string isbn = textBox5.Text.Trim();
            int quan = int.Parse(textBox6.Text);
            int price = int.Parse(textBox7.Text);
            string rackNo = textBox8.Text.Trim();
            DateTime dateAdded = dateTimePicker1.Value.Date;
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-SFA0M5P\\SQLEXPRESS;Initial Catalog=LibraryStockDB;Integrated Security=True;Trust Server Certificate=True");
            con.Open();
           

            string query = "INSERT INTO Books (Title, Author, Publisher, Category, ISBN, Quantity, Price, RackNo, DateAdded) " +
                           "VALUES ('" + title + "', '" + author + "', '" + publisher + "', '" + category + "', '" + isbn + "', " + quan + ", " + price + ", '" + rackNo + "', '" + dateAdded.ToString("yyyy-MM-dd") + "')";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Book Added Successfully!");


        }
    }
}
