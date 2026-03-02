using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace rynel
{
    public partial class login1 : Form
    {
        public login1()
        {
            InitializeComponent();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            //get username and password from textboxes,remove extra spaces 
            string username = txtusername.Text.Trim();
            string password = txtpassword.Text.Trim();
            //check if username or password is empty
            if (username == "" || password == "")
            { 
                MessageBox.Show("please enter username and password");
                return;//stop the login process/program 
            }
            //call db connection string 
            DBConnect db = new DBConnect();
            try
            {
                db.Open();//open datbase connection
                //SQL querry to count matching username and password
                string querry = "SELECT COUNT(*) FROM users WHERE username=@username AND password=@password";

                //create my sqlcommand
             MySql.Data.MySqlClient.MySqlCommand cmd =
                     new MySql.Data.MySqlClient.MySqlCommand(querry, db.Connection);
                //ADD PARAMETERS TO PREVENT SQL INJECTIO
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                //execute querry and get result
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if(count == 1)
                {
                    // if 1 record found , login succesful
                    MessageBox.Show("Login successful");
                    //open dashboard
                    dashboard dashboard = new dashboard();
                    dashboard.Show();
                    this.Hide();

                }
                else { 
                    //no match found
                    MessageBox.Show("Invalid username or password");
                }
            }
            catch (Exception ex)
            {
                //show error mesasge if something goes wrong
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close();//closse database
            }
        }
    }
}
