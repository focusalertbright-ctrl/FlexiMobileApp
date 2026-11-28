using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Data;
using System.Globalization;
using System.Threading;

namespace Manishee
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            
            //screen resolution 
            if (Environment.OSVersion.Version.Major >= 6)
            {
                SetProcessDPIAware();


            }
            //screen resolution 

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

           
            

            //String servertype = "";
            //String server = "";
            //String uname = "";
            //String pass = "";

            //RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\TManishee");

            //if (key != null)
            //{

                

            //    servertype = key.GetValue("ServerType").ToString();


               
                
                
            //}

            //else
            //{
            //    servertype = key.GetValue("ServerType").ToString();

            //    MessageBox.Show(servertype);

            //   // Application.Run(new frm_connectionsettings());
            //}



           // Application.Run(new frm_main());


            bool regist = false;
            String servertype = "";
            String serverip = "";
            GetRegistryValues getreg = new GetRegistryValues();
            GetFirstCompany getcompany = new GetFirstCompany();
            Connection clsconn = new Connection();

            bool getcomp = false;
            bool checkconn = false;

           

            regist=getreg.GetServer();

            if (regist == true)

            { 

            getcomp = getcompany.IsCompanyExists();

            checkconn = clsconn.Checkconnection();

            servertype = getreg.GetRegistryName("ServerType");
            serverip = getreg.GetRegistryName("Server");

              
            }
            

            if (regist==false ) 
            {
                Application.Run(new frm_connectionsettings());
                                
            }

            else if ((regist ==true ) && (checkconn ==false ) && (servertype=="Node"))
            {
                Application.Run(new frm_connectionfailed(serverip));
            }

            

            else if ((regist == true) && (getcomp == false) && (checkconn == true ))

            {
               // Application.Run(new frm_main());
               // MessageBox.Show("Install Setup", "Connection - Manishee");

              Application.Run(new frm_companydetails("1"));

            }

            else if ((regist == true) && (getcomp == false) && (checkconn == false))
            {
                // Application.Run(new frm_main());
                MessageBox.Show("Connection Not Updating in Web Config ", "Connection - Manishee");

                Application.Run(new frm_connectionsettings());

            }

            else if ((regist == false ) && (getcomp == true))
            {
                // Application.Run(new frm_main());
                // MessageBox.Show("Install Setup", "Connection - Manishee");

                Application.Run(new frm_connectionsettings());

            }

            else if ((regist == true) && (getcomp == true))
            {
                Application.Run(new frm_login());
                // MessageBox.Show("Install Setup", "Connection - Manishee");

              //  Application.Run(new frm_connectionsettings());

            }


            

        }

        //screen resolution 
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();
        //screen resolution 


    }
}
