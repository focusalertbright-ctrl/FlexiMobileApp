using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Manishee
{
    class DGVReportSettings
    {
        

            public String fieldname { get; set; }
            public String fdbname { get; set; }
            public int findex { get; set; }

            public Double fwidth { get; set; }

            public String fRoff { get; set; }

            public String fformula { get; set; }

            public String ftotal { get; set; }

            public String fcolumnhbold { get; set; }

            public String frowhbold { get; set; }

            public String fcolumntalign { get; set; }

            public String frowtalign { get; set; }
       
    }



    class DGVPrintRowSettings
    {


        public String fieldname { get; set; }
        public String fdbname { get; set; }
        public Double findex { get; set; }

        public String fRoff { get; set; }

        public String fformula { get; set; }

        public String fcolumnhbold { get; set; }

        public String frowhbold { get; set; }

        public String fcolumntalign { get; set; }

        public String frowtalign { get; set; }

    }


    class Companydetails
    {


        public String companyname { get; set; }
        public String Address { get; set; }
        public String state { get; set; }
        public String gstin { get; set; }

        public String city { get; set; }
        public String code { get; set; }

        public byte[] logo { get; set; }

    }

    class DGVPrintsettings
    {


        
        public String fdbname { get; set; }

        public String froff { get; set; }

        public String fformula { get; set; }

        public String findex { get; set; }

        public String fwidth { get; set; }

        public String ftotal { get; set; }

    }



    class DGVPrintCustom
    {



        public String cusfield { get; set; }

        public String cusfieldname { get; set; }

        public String cuscapcha { get; set; }

        public int cusindex { get; set; }

        public String cusdtype { get; set; }

    }



    class DGVPrintCustom1
    {



        public String cusfield { get; set; }

        public String cusfieldname { get; set; }

        public String cuscapcha { get; set; }

        public int cusindex { get; set; }

        public String cusdtype { get; set; }

    }

    class Dt_Invoice
    {
        public String InvoiceNo { get; set; }
        public String Date { get; set; }
        public String fdebitacc { get; set; }
        public String fdebitaccaddress { get; set; }
        public String fdebitacccity { get; set; }
        public String fdebitaccpincode { get; set; }
        public String fdebitaccmobile { get; set; }
        public String fdebitaccstate { get; set; }
        public String fprodid { get; set; }
        public String ftax { get; set; }
        public String funit { get; set; }
        public String fqty { get; set; }
        public String frate { get; set; }
        public String fgross { get; set; }
        public String fdisper { get; set; }
        public String fdisval { get; set; }
        public String fdisvalueper { get; set; }
        public String fdisvalueval { get; set; }
        public String fpackingper { get; set; }
        public String fpackingval { get; set; }
        public String ffreightper { get; set; }
        public String ffrieightval { get; set; }
        public String fbeforetaxper0 { get; set; }
        public String fbeforetaxval0 { get; set; }
        public String fbeforetaxper1 { get; set; }
        public String fbeforetaxval1 { get; set; }
        public String fbeforetaxper2 { get; set; }
        public String fbeforetaxval2 { get; set; }
        public String fbeforetaxper3 { get; set; }
        public String fbeforetaxval3 { get; set; }
        public String fbeforetaxper4 { get; set; }
        public String fbeforetaxval4 { get; set; }
        public String fbeforetaxper5 { get; set; }
        public String fbeforetaxval5 { get; set; }
        public String fbeforetaxper6 { get; set; }
        public String fbeforetaxval6 { get; set; }
        public String fbeforetaxper7 { get; set; }
        public String fbeforetaxval7 { get; set; }
        public String fbeforetaxper8 { get; set; }
        public String fbeforetaxval8 { get; set; }
        public String fbeforetaxper9 { get; set; }
        public String fbeforetaxval9 { get; set; }
        public String fbeforetaxper10 { get; set; }
        public String fbeforetaxval10 { get; set; }
        public String fbeforetaxper11 { get; set; }
        public String fbeforetaxval11 { get; set; }
        public String fbeforetaxper12 { get; set; }
        public String fbeforetaxval12 { get; set; }
        public String fbeforetaxper13 { get; set; }
        public String fbeforetaxval13 { get; set; }
        public String fbeforetaxper14 { get; set; }
        public String fbeforetaxval14 { get; set; }
        public String fbeforetaxper15 { get; set; }
        public String fbeforetaxval15 { get; set; }
        public String fbeforetaxper16 { get; set; }
        public String fbeforetaxval16 { get; set; }
        public String fbeforetaxper17 { get; set; }
        public String fbeforetaxval17 { get; set; }
        public String fbeforetaxper18 { get; set; }
        public String fbeforetaxval18 { get; set; }
        public String fbeforetaxper19 { get; set; }
        public String fbeforetaxval19 { get; set; }
        public String fbeforetaxper20 { get; set; }
        public String fbeforetaxval20 { get; set; }
        public String ftaxableper { get; set; }
        public String ftaxableval { get; set; }
        public String fcgstper { get; set; }
        public String fcgstval { get; set; }
        public String fsgstper { get; set; }
        public String fsgstval { get; set; }
        public String figstper { get; set; }
        public String figstval { get; set; }
        public String fcessper { get; set; }
        public String fcessval { get; set; }
        public String ftaxper1 { get; set; }
        public String ftaxval1 { get; set; }
        public String ftaxper2 { get; set; }
        public String ftaxval2 { get; set; }
        public String ftaxper3 { get; set; }
        public String ftaxval3 { get; set; }
        public String ftaxper4 { get; set; }
        public String ftaxval4 { get; set; }
        public String ftaxper5 { get; set; }
        public String ftaxval5 { get; set; }
        public String ftaxper6 { get; set; }
        public String ftaxval6 { get; set; }
        public String ftaxper7 { get; set; }
        public String ftaxval7 { get; set; }
        public String ftaxper8 { get; set; }
        public String ftaxval8 { get; set; }
        public String ftaxper9 { get; set; }
        public String ftaxval9 { get; set; }
        public String ftaxper10 { get; set; }
        public String ftaxval10 { get; set; }
        public String faftertaxper1 { get; set; }
        public String faftertaxval1 { get; set; }
        public String faftertaxper2 { get; set; }
        public String faftertaxval2 { get; set; }
        public String faftertaxper3 { get; set; }
        public String faftertaxval3 { get; set; }
        public String faftertaxper4 { get; set; }
        public String faftertaxval4 { get; set; }
        public String faftertaxper5 { get; set; }
        public String faftertaxval5 { get; set; }
        public String faftertaxper6 { get; set; }
        public String faftertaxval6 { get; set; }
        public String faftertaxper7 { get; set; }
        public String faftertaxval7 { get; set; }
        public String faftertaxper8 { get; set; }
        public String faftertaxval8 { get; set; }
        public String faftertaxper9 { get; set; }
        public String faftertaxval9 { get; set; }
        public String faftertaxper10 { get; set; }
        public String faftertaxval10 { get; set; }
        public String faftertaxper11 { get; set; }
        public String faftertaxval11 { get; set; }
        public String faftertaxper12 { get; set; }
        public String faftertaxval12 { get; set; }
        public String faftertaxper13 { get; set; }
        public String faftertaxval13 { get; set; }
        public String faftertaxper14 { get; set; }
        public String faftertaxval14 { get; set; }
        public String faftertaxper15 { get; set; }
        public String faftertaxval15 { get; set; }
        public String fnettotalper { get; set; }
        public String fnettotalval { get; set; }
        public String fdebitaccgstin { get; set; }
        public String fcreditacc { get; set; }
        public String fcreditaccaddress { get; set; }
        public String fcreditacccity { get; set; }
        public String fcreditaccpincode { get; set; }
        public String fcreditaccmobile { get; set; }
        public String fcreditaccstate { get; set; }
        public String fcreditaccgstin { get; set; }
        public String fshiptoname { get; set; }
        public String fshiptoaddress { get; set; }
        public String fshiptogstin { get; set; }
        public String fshiptostate { get; set; }
        public String fshiptocity { get; set; }
        public String fshiptomobile { get; set; }
        public String fHSNCode { get; set; }
        public String description { get; set; }
        public String fscreenper0 { get; set; }
        public String fscreenvalue0 { get; set; }
        public String fscreenper1 { get; set; }
        public String fscreenvalue1 { get; set; }
        public String fscreenper2 { get; set; }
        public String fscreenvalue2 { get; set; }
        public String fscreenper3 { get; set; }
        public String fscreenvalue3 { get; set; }
        public String fscreenper4 { get; set; }
        public String fscreenvalue4 { get; set; }
        public String fscreenper5 { get; set; }
        public String fscreenvalue5 { get; set; }
        public String fscreenper6 { get; set; }
        public String fscreenvalue6 { get; set; }
        public String fscreenper7 { get; set; }
        public String fscreenvalue7 { get; set; }
        public String fscreenper8 { get; set; }
        public String fscreenvalue8 { get; set; }
        public String fscreenper9 { get; set; }
        public String fscreenvalue9 { get; set; }
        public String fscreenper10 { get; set; }
        public String fscreenvalue10 { get; set; }
        public String fscreenper11 { get; set; }
        public String fscreenvalue11 { get; set; }
        public String fscreenper12 { get; set; }
        public String fscreenvalue12 { get; set; }
        public String fscreenper13 { get; set; }
        public String fscreenvalue13 { get; set; }
        public String fscreenper14 { get; set; }
        public String fscreenvalue14 { get; set; }
        public String fscreenper15 { get; set; }
        public String fscreenvalue15 { get; set; }
        public String fscreenper16 { get; set; }
        public String fscreenvalue16 { get; set; }
        public String fcurrencyname { get; set; }
        public String fcurrencychange { get; set; }
        public String fcurrencyAccdecimal { get; set; }

        public String flag { get; set; }

    }


    class Withoutdecimal
    {
        public string name { get; set; }
    }

    class Withdecimal
    {
        public string name { get; set; }
    }

    class withextra
    {
        public string name { get; set; }
        //16092023
        public string type { get; set; }
        //16092023
    }

    class WithScreenFoot
    {
        public string name { get; set; }
    }

    //class Testchk
    //{
    //    public string testvalues { get; set; }
    //}

}
