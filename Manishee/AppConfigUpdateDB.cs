using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Configuration;
using System.Data.SqlClient;
using System.Collections.Specialized;
using System.Data.OleDb;

namespace Manishee
{
    class AppConfigUpdateDB
    {

        public void updateConfigFileDB(string con)
        {
            //updating config file
           // XmlDocument XmlDoc = new XmlDocument();
            //Loading the Config file
            //XmlDoc.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
            //foreach (XmlElement xElement in XmlDoc.DocumentElement)
            //{
            //    if (xElement.Name == "connectionStrings")
            //    {
            //        //setting the coonection string



            //        xElement.FirstChild.Attributes[1].Value = con;

                   

            //        //  xElement.Attributes[1].Value = con;

            //    }
            //}
            ////writing the connection string in config file
            //XmlDoc.Save(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);

            try
            {

                var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                var connectionStringsSection = (ConnectionStringsSection)config.GetSection("connectionStrings");
                connectionStringsSection.ConnectionStrings["companycon"].ConnectionString = "" + con + "";
                config.Save();
                ConfigurationManager.RefreshSection("connectionStrings");



                //System.Configuration.Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

                //config.AppSettings.Settings["UserId"].Value = "test";



                //config.Save(ConfigurationSaveMode.Modified);

                //ConfigurationManager.RefreshSection(config.AppSettings.SectionInformation.Name); 

            }

            catch (Exception E)
            {
                
            }


        }


        //serverdb
        //public void updateConfigFileLocalAndServerDB(string con, string conname)
        //{


        //    try
        //    {

        //        var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
        //        var connectionStringsSection = (ConnectionStringsSection)config.GetSection("connectionStrings");
        //        connectionStringsSection.ConnectionStrings["" + conname + ""].ConnectionString = "" + con + "";
        //        config.Save();
        //        ConfigurationManager.RefreshSection("connectionStrings");




        //    }

        //    catch (Exception E)
        //    {

        //    }


        //}
        //serverdb

    }
}
