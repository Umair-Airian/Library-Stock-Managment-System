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
    public partial class DeleteBook : Form
    {
        public DeleteBook()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int BookId= int.Parse(textBox1.Text);
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-SFA0M5P\\SQLEXPRESS;Initial Catalog=LibraryStockDB;Integrated Security=True;Trust Server Certificate=True");
            con.Open();
            string query = "Delete from Books where BookId='" + BookId + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Book Deleted Successfully!");
        }
    }
}
