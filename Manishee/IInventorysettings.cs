using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Data.Linq;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;

namespace Manishee
{
    interface Inventorysettings
    {
        int Getinventorysetting(string name);
        //int Getinventorysettingss();
       
    }
    class InventorysettingsClass : Inventorysettings
    {

        Connection connget = new Connection();
        public SqlConnection con;
        public SqlCommand cmd;
        ICommonFunctions icomon = new CommonFunctionClass();
        GetRegistryValues getreg = new GetRegistryValues();

        public int Getinventorysetting(string name)
        {



            try
            {
                con = connget.Getcompanyconnection();


                String sql = "select" + name + " from dbo.fl_inventorysettings where fmasterid =0";



                SqlCommand command = new SqlCommand("select " + name + " from dbo.fl_inventorysettings where fmasterid =0", con);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int result = reader.GetInt32(0);
                        con.Close();
                        return result;

                    }

                    else
                    {
                        con.Close();

                        return 0;
                    }
                }


            }

            catch (Exception E)
            {
                con.Close();
                return 0;
            }

        }


        //public int Getinventorysettingss( int decimal)
        //{



        //    try
        //    {
        //        con = connget.Getcompanyconnection();


        //        String sql = "";



        //        SqlCommand command = new SqlCommand("select +decimal+  from dbo.fl_inventorysettings where fmasterid =0", con);

        //        using (SqlDataReader reader = command.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                int result = reader.GetInt32(0);
        //                con.Close();
        //                return result;

        //            }

        //            else
        //            {
        //                con.Close();

        //                return 0;
        //            }
        //        }


        //    }

        //    catch (Exception E)
        //    {
        //        con.Close();
        //        return 0;
        //    }

        //}

        // public int Getinventorysetting()
        // {



        //     try
        //     {
        //         con = connget.Getcompanyconnection();


        //         String sql = "";



        //         SqlCommand command = new SqlCommand("select fenablewarehousestock from dbo.fl_inventorysettings where fmasterid =0", con);

        //         using (SqlDataReader reader = command.ExecuteReader())
        //         {
        //             if (reader.Read())
        //             {
        //                 int result = reader.GetInt32(0);
        //                 con.Close();
        //                 return result;

        //             }

        //             else
        //             {
        //                 con.Close();

        //                 return 0;
        //             }
        //         }


        //     }

        //     catch (Exception E)
        //     {
        //         con.Close();
        //         return 0;
        //     }

        // }


        // public int Getinventorysetting()
        // {



        //     try
        //     {
        //         con = connget.Getcompanyconnection();


        //         String sql = "";



        //         SqlCommand command = new SqlCommand("select fenableserialno from dbo.fl_inventorysettings where fmasterid =0", con);

        //         using (SqlDataReader reader = command.ExecuteReader())
        //         {
        //             if (reader.Read())
        //             {
        //                 int result = reader.GetInt32(0);
        //                 con.Close();
        //                 return result;

        //             }

        //             else
        //             {
        //                 con.Close();

        //                 return 0;
        //             }
        //         }


        //     }

        //     catch (Exception E)
        //     {
        //         con.Close();
        //         return 0;
        //     }

        // }
        // public int Getinventorysetting()
        // {



        //     try
        //     {
        //         con = connget.Getcompanyconnection();


        //         String sql = "";



        //         SqlCommand command = new SqlCommand("select fenablebatch from dbo.fl_inventorysettings where fmasterid =0", con);

        //         using (SqlDataReader reader = command.ExecuteReader())
        //         {
        //             if (reader.Read())
        //             {
        //                 int result = reader.GetInt32(0);
        //                 con.Close();
        //                 return result;

        //             }

        //             else
        //             {
        //                 con.Close();

        //                 return 0;
        //             }
        //         }


        //     }

        //     catch (Exception E)
        //     {
        //         con.Close();
        //         return 0;
        //     }

        // }
        // public int Getinventorysetting()
        // {



        //     try
        //     {
        //         con = connget.Getcompanyconnection();


        //         String sql = "";



        //         SqlCommand command = new SqlCommand("select fdisablexpirydate from dbo.fl_inventorysettings where fmasterid =0", con);

        //         using (SqlDataReader reader = command.ExecuteReader())
        //         {
        //             if (reader.Read())
        //             {
        //                 int result = reader.GetInt32(0);
        //                 con.Close();
        //                 return result;

        //             }

        //             else
        //             {
        //                 con.Close();

        //                 return 0;
        //             }
        //         }


        //     }

        //     catch (Exception E)
        //     {
        //         con.Close();
        //         return 0;
        //     }

        // }
        //public int Getinventorysetting()
        // {



        //     try
        //     {
        //         con = connget.Getcompanyconnection();


        //         String sql = "";



        //         SqlCommand command = new SqlCommand("select fexipirymmdd from dbo.fl_inventorysettings where fmasterid =0", con);

        //         using (SqlDataReader reader = command.ExecuteReader())
        //         {
        //             if (reader.Read())
        //             {
        //                 int result = reader.GetInt32(0);
        //                 con.Close();
        //                 return result;

        //             }

        //             else
        //             {
        //                 con.Close();

        //                 return 0;
        //             }
        //         }


        //     }

        //     catch (Exception E)
        //     {
        //         con.Close();
        //         return 0;
        //     }

        // }
        //public int Getinventorysetting()
        //{



        //    try
        //    {
        //        con = connget.Getcompanyconnection();


        //        String sql = "";



        //        SqlCommand command = new SqlCommand("select fshowalterunit from dbo.fl_inventorysettings where fmasterid =0", con);

        //        using (SqlDataReader reader = command.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                int result = reader.GetInt32(0);
        //                con.Close();
        //                return result;

        //            }

        //            else
        //            {
        //                con.Close();

        //                return 0;
        //            }
        //        }


        //    }

        //    catch (Exception E)
        //    {
        //        con.Close();
        //        return 0;
        //    }

        //}
    }

}