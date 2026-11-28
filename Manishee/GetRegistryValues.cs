using System;
using System.Collections.Generic;


using System.ComponentModel;
using System.Linq;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using Microsoft.Win32;

namespace Manishee
{
    class GetRegistryValues
    {
       public  String servertype = "";
       public  String server = "";
       public String uname = "";
       public String pass = "";
        public bool GetServer()
        {

            try
            {

                servertype = "";
                server = "";
                uname = "";
                pass = "";
                               
                RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\TManishee");

                if (key != null)
                {
                    servertype = key.GetValue("ServerType").ToString();
                    server = key.GetValue("Server").ToString();
                    uname = key.GetValue("Uname").ToString();
                    pass = key.GetValue("pass").ToString();

                    key.Close();
                   if ((servertype != "") && (server != "") && (uname != "") && (pass != ""))
                   // if((servertype!="" ) && (server!=""))
                    {

                        return true;
                    }

                    else
                    {
                        return false;
                    }


                }

                else
                {

                    return false;
                }

                
            }

            catch (Exception E)
            {
                
                return false;
            }

        }

        public String GetRegistryName(String name)
        {
            String retstr = "";

            try
            {

                

                RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\TManishee");

                if (key != null)
                {
                    retstr = key.GetValue(name).ToString();
                                    
                    key.Close();

                    return retstr;

                }
            }
            catch (Exception E)
            {
                return "";
            }

            return "";

        }


        public bool SetServer(String wservertype,String wserver,String wuname,String wpass)
        {

            try
            {


                RegistryKey key = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\TManishee");

                if (key != null)
                {
                    key.SetValue("ServerType", wservertype);
                    key.SetValue("Server", wserver);
                    key.SetValue("Uname", wuname);
                    key.SetValue("pass", wpass);
                    key.Close();
                    return true;

                }

                else
                {

                    return false;
                }

            }

            catch (Exception E)
            {
                return false;
            }

        }



        public void SetLogin(String name, String value)
        {

            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\TManishee", true))
                {
                    if (key != null)
                    {
                        try
                        {
                            key.DeleteValue(name);
                        }
                        catch
                        {

                        }

                        key.SetValue(name, value);

                        key.Close();
                    }
                }

                
            }
            catch (Exception E)
            {
                
            }
        }

    }
}
