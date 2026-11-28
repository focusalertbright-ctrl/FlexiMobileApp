using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Data.Linq;
using System.Net;
using System.Net.Mail;
namespace Manishee
{
    interface Iemailsettings
    {
        int Insertfl_emailsettings(int fmasterid, int femaildepartment, int fservertype, string fincomingaddress, String fincomingportno, String foutgoingaddress, string foutgoingportno, string fusername, string fpassword);


        bool Getfl_emailsettings(int fmasterid, ComboBox femaildepartment, ComboBox fservertype, TextBox fincomingaddress, TextBox fincomingportno, TextBox foutgoingaddress, TextBox foutgoingportno, TextBox fusername, MaskedTextBox fpassword);

        string email_settings(string incoming, string outgoing, string outgoingptno, string username, string password);
        string username();
    
    }
    class fl_emailsetting : Iemailsettings
    {
        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();
        string uspass = "";


        public int Insertfl_emailsettings(int fmasterid, int femaildepartment, int fservertype, string fincomingaddress, String fincomingportno, String foutgoingaddress, string foutgoingportno, string fusername, string fpassword)
        {
            int id = 0;
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = "[dbo].[Insertfl_emailsettings]";

                cmd.Parameters.AddWithValue("@fmasterid", fmasterid);
                cmd.Parameters.AddWithValue("@femaildepartment", femaildepartment);
                cmd.Parameters.AddWithValue("@fservertype", fservertype);
                cmd.Parameters.AddWithValue("@fincomingaddress", fincomingaddress);
                cmd.Parameters.AddWithValue("@fincomingportno", fincomingportno);
                cmd.Parameters.AddWithValue("@foutgoingaddress", foutgoingaddress);
                cmd.Parameters.AddWithValue("@foutgoingportno", foutgoingportno);
                cmd.Parameters.AddWithValue("@fusername", fusername);
                cmd.Parameters.AddWithValue("@fpassword", fpassword);
                cmd.Parameters.Add("@dataid", SqlDbType.Int);
                cmd.Parameters["@dataid"].Direction = ParameterDirection.Output;

                SqlParameter returnParameter = cmd.Parameters.Add("@dataid", SqlDbType.Int);
                returnParameter.Direction = ParameterDirection.ReturnValue;

                cmd.ExecuteNonQuery();
                id = (int)returnParameter.Value;



                con.Close();

                return id;

            }


            catch (SqlException E)
            {
                con.Close();

                if (E.Number == 2627)
                {
                    //Violation of primary key. Handle Exception

                    MessageBox.Show("Not Saved, Resave Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {

                    MessageBox.Show("Not Saved, Try Again", "Manishee - Master", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }
                return 0;
            }
        }


        public bool Getfl_emailsettings(int fmasterid, ComboBox femaildepartment, ComboBox fservertype, TextBox fincomingaddress, TextBox fincomingportno, TextBox foutgoingaddress, TextBox foutgoingportno, TextBox fusername, MaskedTextBox fpassword)
        {
            try
            {
                con = connget.Getcompanyconnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[dbo].[Getfl_emailsettings]";
                cmd.Parameters.AddWithValue("@fmasterid", fmasterid);

                cmd.Parameters.Add("@femaildepartment", SqlDbType.Int);
                cmd.Parameters["@femaildepartment"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fservertype", SqlDbType.Int);
                cmd.Parameters["@fservertype"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fincomingaddress", SqlDbType.VarChar, 70);
                cmd.Parameters["@fincomingaddress"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fincomingportno", SqlDbType.VarChar, 10);
                cmd.Parameters["@fincomingportno"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@foutgoingaddress", SqlDbType.VarChar, 70);
                cmd.Parameters["@foutgoingaddress"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@foutgoingportno", SqlDbType.VarChar, 10);
                cmd.Parameters["@foutgoingportno"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fusername", SqlDbType.VarChar, 150);
                cmd.Parameters["@fusername"].Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@fpassword", SqlDbType.VarChar, 100);
                cmd.Parameters["@fpassword"].Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();

                int masterid = (int)cmd.Parameters["@fmasterid"].Value ;

                int emaildepartment = (int)cmd.Parameters["@femaildepartment"].Value;
                femaildepartment.SelectedIndex = emaildepartment;

                int servertype = (int)cmd.Parameters["@fservertype"].Value;
                fservertype.SelectedIndex = servertype;

                string incomingaddress = (string)cmd.Parameters["@fincomingaddress"].Value;
                fincomingaddress.Text= incomingaddress;

                string incomingportno = (string)cmd.Parameters["@fincomingportno"].Value;
                fincomingportno.Text= incomingportno;

                string outgoingaddress = (string)cmd.Parameters["@foutgoingaddress"].Value;
                foutgoingaddress.Text= outgoingaddress;

                string outgoingportno = (string)cmd.Parameters["@foutgoingportno"].Value;
                foutgoingportno.Text= outgoingportno;

                string username = (string)cmd.Parameters["@fusername"].Value;
                fusername.Text= username;

                string password = (string)cmd.Parameters["@fpassword"].Value;
                fpassword.Text= password;

                return true;

            }
            catch (Exception E)
            {

                MessageBox.Show("" + E);

                con.Close();

                return false;

            }
            }

        public string email_settings(string incoming, string outgoing, string outgoingptno, string username, string password)
        {
            string usernamepass = "";
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(username);
                mail.To.Add(new MailAddress(incoming));
                mail.Subject = "This is test mail";
                
                SmtpClient clientDetails = new SmtpClient();

                clientDetails.Port = Convert.ToInt32(outgoingptno);//465
                //clientDetails.Host = outgoing;
                clientDetails.Host = "smtp.gmail.com";


                clientDetails.DeliveryMethod = SmtpDeliveryMethod.Network;

                clientDetails.UseDefaultCredentials = false;
                clientDetails.Credentials = new NetworkCredential(username, password);


                clientDetails.EnableSsl = true;
                //ywaw mecv grqd ecbx   vijinavika01@gmail.com
                //aath zvgm dgfa nkxf 1992gbvijayalakshmi@gmail.com

                //aath zvgm dgfa nkxf


                mail.BodyEncoding = Encoding.UTF8;
                mail.Priority = MailPriority.Normal;

                usernamepass = username + "," + password;
                uspass = usernamepass;
                clientDetails.Send(mail);

                
                MessageBox.Show("Test Message Sent Successfully", "Manishee - Email Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return usernamepass;
                
            }

            catch (SmtpException ex)
            {
                //MessageBox.Show("Sending Failed", "Manishee - Email Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "";
            }
        
        }



        public string username()
        {
            string usernpass = "";
            try
            {
                usernpass = uspass;

                return usernpass;
            }
            catch
            {
                return "";
            }
        }
        
    }


}