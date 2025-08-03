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
using System.Data;

namespace Cafe_Management_Systems
{
    public partial class Form3 : Form
    {
        SqlConnection con = new SqlConnection("server=DESKTOP-D8H2EMG;DataBase=ho;Integrated Security=true");
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("insert into Users values('" + txtUser.Text + "','" + txtPassword.Text + "','" + txtAddress.Text + "','" + txtphone.Text + "')", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Add User new");
            txtUser.Text = "";
            txtPassword.Text = "";
            txtAddress.Text = "";
            txtphone.Text = "";
        }
    }
}
