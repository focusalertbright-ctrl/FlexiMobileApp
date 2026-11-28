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
using System.Data.OleDb;
using System.Windows.Forms;

namespace Manishee
{
    interface Ibilladjust
    {

        int Insertfl_billadjust(int fRefId, String fRef, String fDate_, int faccid, int fcostid, String fDueDate, string z, string dc, int newref, int onacc, int dgvaccf, String tds, String debitamt, String vno, int vtype, int finid, String ffduedate);

        String BillWiseReference(int accid, int reftype, String vno, int vtype, int finid);
    
    }
    class fl_billadjust : Ibilladjust
     {
        
         Connection connget = new Connection();
         public SqlConnection con;
         DataTable _acountsTb = new DataTable();
         public SqlCommand cmd;
         ICommonFunctions icommon = new CommonFunctionClass();
         IData icomm = new fl_dataClass();




         public int Insertfl_billadjust(int fRefId, String fRef, String fDate_, int faccid, int fcostid, String fDueDate, string z, string dc, int newref, int onacc, int dgvaccf, String tds, String debitamt, String vno, int vtype, int finid, String ffduedate)
         {
             int id = 0;
             
             try
             {
                 con = connget.Getcompanyconnection();
                 SqlCommand cmd = new SqlCommand();
                 cmd.Connection = con;
                 cmd.CommandType = CommandType.StoredProcedure;

                 cmd.CommandText = "[dbo].[Insertfl_billadjust]";




                string[] separatorss = { "," };
                String[] strlistt = z.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                
                String[] refstr = fRef.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);


                String[] Duedatestr = fDueDate.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                String[] tdsstr = tds.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

                

                String[] debtamtstr = debitamt.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

               

                int cnt = strlistt.Count();
                int refcnt = refstr.Count();
                
                if (dc == "dr")
                {
                    for (int i = 0; i < cnt; i++)
                    {
                        
                        if (newref != 0)
                        {
                            long frefs = 0;
                            try
                            {
                                frefs = Convert.ToInt64(refstr[i]);
                            }
                            catch
                            {
                                frefs = 0;
                            }

                            if (frefs <= 0)
                            {
                                String val = "";
                                
                                val = BillWiseReference(faccid, 1, vno, vtype, finid);

                                try
                                {
                                    frefs = Convert.ToInt64(val);
                                }
                                catch
                                {
                                    frefs = 0;
                                }
                                
                            }

                            String duedate = "";
                            try
                            {
                                duedate = ffduedate;
                            }
                            catch
                            {

                            }
                            
                                cmd.Parameters.AddWithValue("@fRefId", fRefId);
                                cmd.Parameters.AddWithValue("@fRef", frefs);
                                cmd.Parameters.AddWithValue("@fDate_", fDate_);
                                cmd.Parameters.AddWithValue("@faccid", faccid);
                                cmd.Parameters.AddWithValue("@fcostid", fcostid);

                                cmd.Parameters.AddWithValue("@fAmount", -Convert.ToDouble(strlistt[i]));
                                cmd.Parameters.AddWithValue("@fDueDate", duedate);

                                cmd.Parameters.AddWithValue("@freftype", newref);



                                
                                cmd.Parameters.Add("@dataid", SqlDbType.Int);
                                cmd.Parameters["@dataid"].Direction = ParameterDirection.Output;

                                SqlParameter returnParameter = cmd.Parameters.Add("@dataid", SqlDbType.Int);
                                returnParameter.Direction = ParameterDirection.ReturnValue;


                                cmd.ExecuteNonQuery();
                                id = (int)returnParameter.Value;
                                cmd.Parameters.Clear();
                                newref = 0;
                                
                                continue;
                                
                        }
                        if (onacc != 0)
                        {
                            long frefs = 0;
                            try
                            {
                                frefs = Convert.ToInt64(refstr[i]);
                            }
                            catch
                            {
                                frefs = 0;
                            }

                            if (frefs <= 0)
                            {
                                String val = "";

                                val = BillWiseReference(faccid, 2, vno, vtype, finid);

                                try
                                {
                                    frefs = Convert.ToInt64(val);
                                }
                                catch
                                {
                                    frefs = 0;
                                }

                            }


                            String duedate = "";
                            try
                            {
                                duedate = ffduedate;
                            }
                            catch
                            {

                            }
                            
                            cmd.Parameters.AddWithValue("@fRefId", fRefId);
                            cmd.Parameters.AddWithValue("@fRef", frefs);
                            cmd.Parameters.AddWithValue("@fDate_", fDate_);
                            cmd.Parameters.AddWithValue("@faccid", faccid);
                            cmd.Parameters.AddWithValue("@fcostid", fcostid);

                            cmd.Parameters.AddWithValue("@fAmount", -Convert.ToDouble(strlistt[i]));
                            cmd.Parameters.AddWithValue("@fDueDate", duedate);

                            cmd.Parameters.AddWithValue("@freftype", onacc);



                            
                            cmd.Parameters.Add("@dataid", SqlDbType.Int);
                            cmd.Parameters["@dataid"].Direction = ParameterDirection.Output;

                            SqlParameter returnParameter = cmd.Parameters.Add("@dataid", SqlDbType.Int);
                            returnParameter.Direction = ParameterDirection.ReturnValue;


                            cmd.ExecuteNonQuery();
                            id = (int)returnParameter.Value;
                            cmd.Parameters.Clear();
                            onacc = 0;
                            
                            continue;
                        
                            }
                        if (dgvaccf != 0)
                        {
                            long frefs = 0;
                            try
                            {
                                frefs = Convert.ToInt64(refstr[i]);
                            }
                            catch
                            {
                                frefs = 0;
                            }
                            String duedate = "";
                            try
                            {
                                duedate = Duedatestr[i];
                            }
                            catch
                            {

                            }
                            
                                cmd.Parameters.AddWithValue("@fRefId", fRefId);
                                cmd.Parameters.AddWithValue("@fRef", frefs);
                                cmd.Parameters.AddWithValue("@fDate_", fDate_);
                                cmd.Parameters.AddWithValue("@faccid", faccid);
                                cmd.Parameters.AddWithValue("@fcostid", fcostid);

                                cmd.Parameters.AddWithValue("@fAmount", -Convert.ToDouble(strlistt[i]));
                                cmd.Parameters.AddWithValue("@fDueDate", duedate);

                                cmd.Parameters.AddWithValue("@freftype", dgvaccf);



                                
                                cmd.Parameters.Add("@dataid", SqlDbType.Int);
                                cmd.Parameters["@dataid"].Direction = ParameterDirection.Output;

                                SqlParameter returnParameter = cmd.Parameters.Add("@dataid", SqlDbType.Int);
                                returnParameter.Direction = ParameterDirection.ReturnValue;


                                cmd.ExecuteNonQuery();
                                id = (int)returnParameter.Value;
                                cmd.Parameters.Clear();

                                Double tdschk = 0;
                                try
                                {
                                    tdschk = Convert.ToDouble(tdsstr[i]);
                                }
                                catch
                                {
                                    tdschk = 0;
                                }

                                Double debtamtchk = 0;
                                try
                                {
                                    debtamtchk = Convert.ToDouble(debtamtstr[i]);
                                }
                                catch
                                {
                                    debtamtchk = 0;
                                }


                                if (tdschk != 0)
                                {
                                    cmd.Parameters.AddWithValue("@fRefId", fRefId);
                                    cmd.Parameters.AddWithValue("@fRef", frefs);
                                    cmd.Parameters.AddWithValue("@fDate_", fDate_);
                                    cmd.Parameters.AddWithValue("@faccid", faccid);
                                    cmd.Parameters.AddWithValue("@fcostid", fcostid);

                                    cmd.Parameters.AddWithValue("@fAmount", -(tdschk));
                                    cmd.Parameters.AddWithValue("@fDueDate", duedate);

                                    cmd.Parameters.AddWithValue("@freftype", 4);




                                    cmd.Parameters.Add("@dataid", SqlDbType.Int);
                                    cmd.Parameters["@dataid"].Direction = ParameterDirection.Output;

                                    returnParameter = cmd.Parameters.Add("@dataid", SqlDbType.Int);
                                    returnParameter.Direction = ParameterDirection.ReturnValue;


                                    cmd.ExecuteNonQuery();
                                    id = (int)returnParameter.Value;
                                    cmd.Parameters.Clear();
                                }
                                if (debtamtchk != 0)
                                {
                                    cmd.Parameters.AddWithValue("@fRefId", fRefId);
                                    cmd.Parameters.AddWithValue("@fRef", frefs);
                                    cmd.Parameters.AddWithValue("@fDate_", fDate_);
                                    cmd.Parameters.AddWithValue("@faccid", faccid);
                                    cmd.Parameters.AddWithValue("@fcostid", fcostid);

                                    cmd.Parameters.AddWithValue("@fAmount", -debtamtchk);
                                    cmd.Parameters.AddWithValue("@fDueDate", duedate);

                                    cmd.Parameters.AddWithValue("@freftype", 5);




                                    cmd.Parameters.Add("@dataid", SqlDbType.Int);
                                    cmd.Parameters["@dataid"].Direction = ParameterDirection.Output;

                                    returnParameter = cmd.Parameters.Add("@dataid", SqlDbType.Int);
                                    returnParameter.Direction = ParameterDirection.ReturnValue;


                                    cmd.ExecuteNonQuery();
                                    id = (int)returnParameter.Value;
                                    cmd.Parameters.Clear();
                                }
                                
                                continue;
                            
                        }

                    }
                }





                else if (dc == "cr")
                {
                    for (int i = 0; i < cnt; i++)
                    {
                        


                        if ( newref != 0)
                        {
                            long frefs = 0;
                            try
                            {
                                frefs = Convert.ToInt64(refstr[i]);
                            }
                            catch
                            {
                                frefs = 0;
                            }


                            if (frefs <= 0)
                            {
                                String val = "";

                                val = BillWiseReference(faccid, 1, vno, vtype, finid);

                                try
                                {
                                    frefs = Convert.ToInt64(val);
                                }
                                catch
                                {
                                    frefs = 0;
                                }

                            }
                            

                            String duedate = "";
                            try
                            {
                                duedate = ffduedate;
                            }
                            catch
                            {

                            }
                                cmd.Parameters.AddWithValue("@fRefId", fRefId);
                                cmd.Parameters.AddWithValue("@fRef", frefs);
                                cmd.Parameters.AddWithValue("@fDate_", fDate_);
                                cmd.Parameters.AddWithValue("@faccid", faccid);
                                cmd.Parameters.AddWithValue("@fcostid", fcostid);

                                cmd.Parameters.AddWithValue("@fAmount", Convert.ToDouble(strlistt[i]));
                                cmd.Parameters.AddWithValue("@fDueDate", duedate);

                                cmd.Parameters.AddWithValue("@freftype", newref);



                                
                                cmd.Parameters.Add("@dataid", SqlDbType.Int);
                                cmd.Parameters["@dataid"].Direction = ParameterDirection.Output;

                                SqlParameter returnParameter = cmd.Parameters.Add("@dataid", SqlDbType.Int);
                                returnParameter.Direction = ParameterDirection.ReturnValue;


                                cmd.ExecuteNonQuery();
                                id = (int)returnParameter.Value;
                                cmd.Parameters.Clear();
                                newref = 0;
                                continue;
                            
                        }
                        if ( onacc != 0)
                        {
                            long frefs = 0;
                            try
                            {
                                frefs = Convert.ToInt64(refstr[i]);
                            }
                            catch
                            {
                                frefs = 0;
                            }

                            if (frefs <= 0)
                            {
                                String val = "";

                                val = BillWiseReference(faccid, 2, vno, vtype, finid);

                                try
                                {
                                    frefs = Convert.ToInt64(val);
                                }
                                catch
                                {
                                    frefs = 0;
                                }

                            }


                            String duedate = "";
                            try
                            {
                                duedate = ffduedate;
                            }
                            catch
                            {

                            }
                                cmd.Parameters.AddWithValue("@fRefId", fRefId);
                                cmd.Parameters.AddWithValue("@fRef", frefs);
                                cmd.Parameters.AddWithValue("@fDate_", fDate_);
                                cmd.Parameters.AddWithValue("@faccid", faccid);
                                cmd.Parameters.AddWithValue("@fcostid", fcostid);

                                cmd.Parameters.AddWithValue("@fAmount", Convert.ToDouble(strlistt[i]));
                                cmd.Parameters.AddWithValue("@fDueDate", duedate);

                                cmd.Parameters.AddWithValue("@freftype", onacc);



                                
                                cmd.Parameters.Add("@dataid", SqlDbType.Int);
                                cmd.Parameters["@dataid"].Direction = ParameterDirection.Output;

                                SqlParameter returnParameter = cmd.Parameters.Add("@dataid", SqlDbType.Int);
                                returnParameter.Direction = ParameterDirection.ReturnValue;


                                cmd.ExecuteNonQuery();
                                id = (int)returnParameter.Value;
                                cmd.Parameters.Clear();
                                onacc = 0;
                                continue;
                            
                        }
                        if (dgvaccf != 0)
                        {
                            long frefs = 0;
                            try
                            {
                                frefs = Convert.ToInt64(refstr[i]);
                            }
                            catch
                            {
                                frefs = 0;
                            }
                            String duedate = "";
                            try
                            {
                                duedate = Duedatestr[i];
                            }
                            catch
                            {

                            }
                                cmd.Parameters.AddWithValue("@fRefId", fRefId);
                                cmd.Parameters.AddWithValue("@fRef", frefs);
                                cmd.Parameters.AddWithValue("@fDate_", fDate_);
                                cmd.Parameters.AddWithValue("@faccid", faccid);
                                cmd.Parameters.AddWithValue("@fcostid", fcostid);

                                cmd.Parameters.AddWithValue("@fAmount", Convert.ToDouble(strlistt[i]));
                                cmd.Parameters.AddWithValue("@fDueDate", duedate);

                                cmd.Parameters.AddWithValue("@freftype", dgvaccf);



                                
                                cmd.Parameters.Add("@dataid", SqlDbType.Int);
                                cmd.Parameters["@dataid"].Direction = ParameterDirection.Output;

                                SqlParameter returnParameter = cmd.Parameters.Add("@dataid", SqlDbType.Int);
                                returnParameter.Direction = ParameterDirection.ReturnValue;


                                cmd.ExecuteNonQuery();
                                id = (int)returnParameter.Value;
                                cmd.Parameters.Clear();


                                Double tdschk = 0;
                                try
                                {
                                    tdschk = Convert.ToDouble(tdsstr[i]);
                                }
                                catch
                                {
                                    tdschk = 0;
                                }

                                Double debtamtchk = 0;
                                try
                                {
                                    debtamtchk = Convert.ToDouble(debtamtstr[i]);
                                }
                                catch
                                {
                                    debtamtchk = 0;
                                }

                                if (tdschk != 0)
                                {
                                    cmd.Parameters.AddWithValue("@fRefId", fRefId);
                                    cmd.Parameters.AddWithValue("@fRef", frefs);
                                    cmd.Parameters.AddWithValue("@fDate_", fDate_);
                                    cmd.Parameters.AddWithValue("@faccid", faccid);
                                    cmd.Parameters.AddWithValue("@fcostid", fcostid);

                                    cmd.Parameters.AddWithValue("@fAmount", tdschk);
                                    cmd.Parameters.AddWithValue("@fDueDate", duedate);

                                    cmd.Parameters.AddWithValue("@freftype", 4);




                                    cmd.Parameters.Add("@dataid", SqlDbType.Int);
                                    cmd.Parameters["@dataid"].Direction = ParameterDirection.Output;

                                    returnParameter = cmd.Parameters.Add("@dataid", SqlDbType.Int);
                                    returnParameter.Direction = ParameterDirection.ReturnValue;


                                    cmd.ExecuteNonQuery();
                                    id = (int)returnParameter.Value;
                                    cmd.Parameters.Clear();
                                }
                                if (debtamtchk != 0)
                                {
                                    cmd.Parameters.AddWithValue("@fRefId", fRefId);
                                    cmd.Parameters.AddWithValue("@fRef", frefs);
                                    cmd.Parameters.AddWithValue("@fDate_", fDate_);
                                    cmd.Parameters.AddWithValue("@faccid", faccid);
                                    cmd.Parameters.AddWithValue("@fcostid", fcostid);

                                    cmd.Parameters.AddWithValue("@fAmount", debtamtchk);
                                    cmd.Parameters.AddWithValue("@fDueDate", duedate);

                                    cmd.Parameters.AddWithValue("@freftype", 5);




                                    cmd.Parameters.Add("@dataid", SqlDbType.Int);
                                    cmd.Parameters["@dataid"].Direction = ParameterDirection.Output;

                                    returnParameter = cmd.Parameters.Add("@dataid", SqlDbType.Int);
                                    returnParameter.Direction = ParameterDirection.ReturnValue;


                                    cmd.ExecuteNonQuery();
                                    id = (int)returnParameter.Value;
                                    cmd.Parameters.Clear();
                                }

                                continue;
                        }
                    }
                }
              con.Close();

                 return id;
             }
                
             catch (SqlException E)
             {
                 con.Close();

                 if (E.Number == 2627)
                 {
                     //Violation of primary key. Handle Exception

                     MessageBox.Show("Data Saved", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);

                 }
                 else
                 {

                     MessageBox.Show("Not Saved, Try Again", "Manishee", MessageBoxButtons.OK, MessageBoxIcon.Error);


                 }
                 return 0;
             }
         }





         public String BillWiseReference(int accid, int reftype, String vno, int vtype, int finid)
         {

             String result = "";
             try
             {
                 con = connget.Getcompanyconnection();


                 SqlDataAdapter da = new SqlDataAdapter("SELECT fl_billadjust.fRef FROM fl_billadjust INNER JOIN fl_data ON fl_billadjust.fRefId = fl_data.fbid where fl_billadjust.freftype=" + reftype + " and fl_billadjust.faccid=" + accid + " and fl_data.fvoucherno='" + vno + "' and fl_data.fvchindex=" + vtype + " and fl_data.ffinid=" + finid + "", con);

                 DataTable dt = new DataTable();

                 da.Fill(dt);

                 result = dt.Rows[0]["fRef"].ToString();

                 con.Close();

                 return result;

             }

             catch (Exception E)
             {
                 con.Close();

                 return "";

             }

         }


        

        
         }
     }

