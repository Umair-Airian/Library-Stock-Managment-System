using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Library_Stock_Managment_System
{
    public partial class UpdateBook : Form
    {
        public UpdateBook()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int BookID = int.Parse(textBox9.Text);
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
            string query =
    "UPDATE Books SET " +
    "Title = '" + title + "', " +
    "Author = '" + author + "', " +
    "Publisher = '" + publisher + "', " +
    "Category = '" + category + "', " +
    "ISBN = '" + isbn + "', " +
    "Quantity = '" + quan + "', " +
    "Price = '" + price + "', " +
    "RackNo = '" + rackNo + "', " +
    "DateAdded = '" + dateAdded + "' " +
    "WHERE BookID = '" + BookID + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Book Updated Successfully!");


        }
    }
}
