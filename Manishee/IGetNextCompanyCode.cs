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
using System.Text.RegularExpressions;

namespace Manishee
{
    interface IGetNextCompanyCode
    {

        String GetNextCode();



    }

    class GetNextCompCodeClass : IGetNextCompanyCode
    {
        GetFirstCompany getfirst = new GetFirstCompany();
        String maxcomp = "";
        String p1;
        public String GetNextCode()
        {

            try
            {

                maxcomp = getfirst.Getmaxcompanycode();

                string p = maxcomp;

                string newString = Regex.Replace(Convert.ToString(p), "[^.0-9]", "");
                int b = Convert.ToInt32(newString);


                for (int i = b + 1; i <= b + 1; i++)
                {
                    p1 = p + i;
                    string i2 = i.ToString();
                    int h = i2.Length;
                    int u = p.Length - h;
                    string y = p1.Substring(0, u);
                    p1 = y + i;



                }


                return p1;

            }

            catch (Exception E)
            {
               
                return "";
            }


        }


       




    }



}
