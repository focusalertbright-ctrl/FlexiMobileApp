using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



using System.Globalization;

namespace Manishee
{
   
    class DGVHelper 
    {
        
       
        public int fpdid { get; set; }
        public int fwhouse { get; set; }

        
       
    }

    class DGVpreloadchk
    {

        public String DGVdbname { get; set; }

        public String DGVpreload { get; set; }
        
    }


    class DGVmandatorychk
    {
        
        public String DGVdbname { get; set; }

        public String DGVview { get; set; }

    }



    class DGVList
    {
        public int DGVaccpost { get; set; }

        public String DGVdbname { get; set; }

        public String DGVaddtonet { get; set; }

    }


    class DGVSaveBodylist
    {
        public int DGVaccpost { get; set; }

        public String DGVdbname { get; set; }

        public Double DGVRowValue { get; set; }

    }


    class DGVgrosslist
    {
        public String DGVdbname { get; set; }

    }


    class Footer
    {
        public int FooterAccPost { get; set; }

        public String Footerdbname { get; set; }

        public String Footerformulatype { get; set; }

        public String Footerformula { get; set; }

    }


    //class TestingBill
    //{
    //    public string AdjAmt { get; set; }
    //}

    //class TestingBill1
    //{
    //    public static void Map<T>(this IEnumerable<T> source, Action<T> func)
    //    {
    //        foreach (T i in source)
    //            func(i);
    //    }

    //    public static DataTable ToDataTable(List<T> source)
    //    {
    //        var dt = new DataTable();
    //        var properties = typeof(T).GetProperties();
    //        dt.Columns.AddRange(properties.Select(x => new DataColumn(x.Name, x.PropertyType)).ToArray());
    //        //source.Select(x => dt.NewRow().ItemArray = properties.Select(y => y.GetValue(x, null)).ToArray()).Map(x => dt.Rows.Add(x));
    //        source.Select(x => dt.NewRow().ItemArray = properties.Select(y => y.GetValue(x, null)).ToArray());
    //        return dt;
    //    }
    //}

    class BillAdjustment
    {
        public String VoucherType { get; set; }

        public String Voucher { get; set; }

        public String BillNo { get; set; }

        public String faccid { get; set; }

        public String fRef { get; set; }

        public String Date { get; set; }

        public String DueDate { get; set; }

        public String BillAmount { get; set; }

        public String PendingAmount { get; set; }

        public String AdjAmt { get; set; }

        public String tds { get; set; }

        public String DebitAmt { get; set; }

    }


    class DGVExtraInfo
    {
        public String dbname { get; set; }
        
        public String fieldtypes{ get; set; }
    }


    class VnumFinidVindex
    {
        public String vno { get; set; }

        public int vindex { get; set; }

        public int ffinid { get; set; }

        public String savechk { get; set; }

        public int savheaderchk { get; set; }


        public String finyearname { get; set; }

        public int updatestock { get; set; }

        public Double Convrate { get; set; }
    }


    class VnumFinidVindexExists
    {
        public String vno { get; set; }

        public int vindex { get; set; }

        public int ffinid { get; set; }

        public String savechk { get; set; }

        public int savheaderchk { get; set; }

        public String finyearname { get; set; }

    }


    class stockledger
    {
        public int row { get; set; }

        public int warehouse { get; set; }

        public int productid { get; set; }
    }

    class Stocklegerpage
    {
        public int startpage { get; set; }

        public int endpage { get; set; }

        public int pagenumber { get; set; }
    }


    class StockReconciliation
    {
        public String Product { get; set; }

        public String PhysicalStock { get; set; }
    }


   //
    class BillAdjustmentTesting
    {
        public String VoucherType { get; set; }

        public String Voucher { get; set; }

        public String BillNo { get; set; }

        public String faccid { get; set; }

        public String fRef { get; set; }

        public String Date { get; set; }

        public String DueDate { get; set; }

        public String BillAmount { get; set; }

        public String PendingAmount { get; set; }

        public String AdjAmt { get; set; }

        public String tds { get; set; }

        public String DebitAmt { get; set; }

    }
    //
    
}
