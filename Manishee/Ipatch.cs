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
using System.IO;
using System.Net.Mime;
using System.Text.RegularExpressions;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.IO.Compression;
using System.Threading;
using System.Collections;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;
using System.Xml;
namespace Manishee
{
    interface Ipatch
    {

        string GetCompanynameFromDatabase(string databaseName);
     
        void ExecuteQueries(string xmlContent, string selectedDatabase);

        string GetConnectionString(string databaseName);

        DateTime GetLastUpdatedDate(string selectedDatabase);

        List<string> GetDatabaseNames();

       // DateTime GetLastUpdatedDate();

        //int InsertPatchStatus(int patchVersion);
        int InsertPatchStatus(int patchVersion, string selectedDatabase);
    }

    class patch : Ipatch
    {

        Connection connget = new Connection();
        public SqlConnection con;
        DataTable _acountsTb = new DataTable();
        public SqlCommand cmd;
        ICommonFunctions icommon = new CommonFunctionClass();
        GetFirstCompany getfirst = new GetFirstCompany();
        GetRegistryValues getreg = new GetRegistryValues();



        public List<string> GetDatabaseNames()
        {
            List<string> databaseNames = new List<string>();
            string databaseselect = "";

            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=" + databaseselect + ";Integrated Security=true"))
                {
                    con.Open();

                    DataTable databases = con.GetSchema("Databases");

                    foreach (DataRow database in databases.Rows)
                    {
                        string databaseName = database.Field<string>("database_name");
                        if (databaseName.StartsWith("Manishee"))
                        {
                            databaseNames.Add(databaseName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading databases: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return databaseNames;
        }

      


        public string GetCompanynameFromDatabase(string databaseName)
        {
            try
            {

                using (SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=" + databaseName + ";Integrated Security=true"))
                {
                    con.Open();

                    SqlCommand command = new SqlCommand("SELECT fname FROM fl_companydetails WHERE fstatus=1", con);

                    string companyName = command.ExecuteScalar().ToString();

                    return companyName;

                    //string name = command.ExecuteScalar().ToString();

                    //return name;


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving company name:.... " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "";
            }
        }




        public void ExecuteQueries(string xmlContent, string selectedDatabase)
        {
            if (string.IsNullOrEmpty(selectedDatabase))
            {
                MessageBox.Show("Please choose a database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=" + selectedDatabase + ";Integrated Security=true"))

          
            {
                try
                {
                    con.Open();

                    using (XmlReader reader = XmlReader.Create(new StringReader(xmlContent)))
                    {

                        while (reader.Read())
                        {
                            if (reader.NodeType == XmlNodeType.XmlDeclaration)
                            {
                                // Handle XML declaration, e.g., reader.Value contains '<?xml version="1.0" encoding="utf-8"?>'
                                string query = reader.Value.Trim();
                                ExecuteQuery(query, con);
                            }
                            else if (reader.NodeType == XmlNodeType.Element && reader.Name == "Queries")
                            {

                                reader.Read();
                                while (!reader.EOF && !(reader.NodeType == XmlNodeType.EndElement && reader.Name == "Queries"))
                                {
                                    if (reader.NodeType == XmlNodeType.CDATA)
                                    {

                                        string query = reader.Value.Trim();
                                        ExecuteQuery(query, con);
                                    }

                                    reader.Read();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error opening database connection: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ExecuteQuery(string query, SqlConnection con)
        {
            if (!string.IsNullOrWhiteSpace(query))
            {
                try
                {
                    if (query.Contains("CREATE TABLE") && query.Contains("fl_tempatch"))
                    {
                        if (!TableExists("fl_tempatch", con))
                        {
                            query = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'fl_tempatch') BEGIN " + query + " END";

                            using (SqlCommand createTableCommand = new SqlCommand(query, con))
                            {
                                createTableCommand.ExecuteNonQuery();
                            }
                        }
                    }
                    else
                    {
                        using (SqlCommand sqlCommand = new SqlCommand(query, con))
                        {
                            sqlCommand.ExecuteNonQuery();
                        }
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("SQL Error executing query:\n" + query + "\nError message: " + ex.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error executing query:\n" + query + "\nError message: " + ex.Message);
                }
            }
        }


        public bool TableExists(string tableName, SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand("SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = '" + tableName + "'", connection))
            {
                return command.ExecuteScalar() != null;
            }
        }


       

        public string GetConnectionString(string databaseName)
        {
            return "Data Source=.;Initial Catalog=" + databaseName + ";Integrated Security=true";//User ID=sa;Password=focus@123
        }



        public DateTime GetLastUpdatedDate(string selectedDatabase)
        {
            try
            {
                string con = GetConnectionString(selectedDatabase);

                using (SqlConnection connection = new SqlConnection(con))
                {
                    connection.Open();

                    string checkQuery = "SELECT COUNT(*) FROM fl_patchstatus";
                    using (SqlCommand cmdCheck = new SqlCommand(checkQuery, connection))
                    {
                        int recordCount = Convert.ToInt32(cmdCheck.ExecuteScalar());

                        if (recordCount > 0)
                        {
                            string selectQuery = "SELECT TOP 1 lastupdatedate FROM fl_patchstatus ORDER BY lastupdatedate DESC";
                            using (SqlCommand cmdSelect = new SqlCommand(selectQuery, connection))
                            {
                                object result = cmdSelect.ExecuteScalar();

                                if (result != null && result != DBNull.Value)
                                {
                                    DateTime lastUpdatedDate = Convert.ToDateTime(result);
                                    return lastUpdatedDate;
                                    //return lastUpdatedDate.Date;
                                }
                            }
                        }
                    }
                }


                return DateTime.MinValue;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving last updated date: " + ex.Message);
            }
        }


        public int InsertPatchStatus(int patchVersion, string selectedDatabase)
        {
            try
            {
                string con = GetConnectionString(selectedDatabase);

                using (SqlConnection connection = new SqlConnection(con))
                {
                    connection.Open();

                    string insertQuery = "INSERT INTO fl_patchstatus (patchversion, lastupdatedate) VALUES (1.1, @lastupdatedate); SELECT SCOPE_IDENTITY();";

                    using (SqlCommand cmdInsert = new SqlCommand(insertQuery, connection))
                    {
                        cmdInsert.Parameters.AddWithValue("@patchVersion", patchVersion);
                        cmdInsert.Parameters.AddWithValue("@lastupdatedate", DateTime.Now);
                        //cmdInsert.Parameters.AddWithValue("@currentDate", DateTime.Now);

                        object result = cmdInsert.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            return Convert.ToInt32(result);
                        }
                        else
                        {
                            //throw new Exception("Error retrieving the inserted record ID.");
                            return 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting record: " + ex.Message);
            }
        }


    }
}
