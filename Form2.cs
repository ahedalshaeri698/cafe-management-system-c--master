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
    public partial class Form2 : Form
    {
       SqlConnection con = new SqlConnection("server=DESKTOP-D8H2EMG;DataBase=ho;Integrated Security=true");
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
       // int i = 0;
        private void button1_Click(object sender, EventArgs e)
        {

            //if (string.IsNullOrWhiteSpace( txtName.Text)){
            //   MessageBox.Show("enter userName ");
            //    return;
            //}
            //else
            //    if (string.IsNullOrWhiteSpace( txtPassword.Text)){
            //        MessageBox.Show("enter password ");
            //        return;
            //    }
            //    else
            //    {
            //      SqlConnection con;
            //      SqlCommand cmd;
            //        SqlDataReader dr;
            //        con = new SqlConnection("Data Source=DESKTOP-D8H2EMG;Initial Catalog=ho;Integrated Security=True");

            //        cmd = new SqlCommand("select * from Users where userName='" + txtName.Text + "' and password='" + txtPassword.Text + "'", con);
            //        if (con.State == ConnectionState.Open)
            //            con.Close();
            //        else
            //            con.Open();

            //        dr = cmd.ExecuteReader();
            //        if (dr.Read())
            //        {
            //            Form1 f = new Form1();

            //            f.Tag = dr[1].ToString();
            //            f.Tag = dr[2].ToString();
            //            f.Show();
            //            this.Hide();
            //        }
            //        else
            //        {
            //            MessageBox.Show("ادخال خاطى");
            //            i++;
            //            if (i > 2)
            //            {
            //                MessageBox.Show("المحاولات انتهت");
            //                Application.Exit();
            //            }






                        SqlDataAdapter ad = new SqlDataAdapter("select * from Users where UsersName='"+txtName.Text+"' and Password='"+txtPassword.Text+"'",con);
                        DataTable dt = new DataTable();
                       // ad.Fill(dt);
                        if (txtName.Text=="ahed"&&txtPassword.Text=="12345")
                        {
                            Form1 m = new Form1();
                            m.Show();
                            this.Hide();
                            
                        }

                        else
                        {
                            MessageBox.Show("User is here "); 
                         
                        }

                       
                    }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
                }
        }

