using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using System.Data.SqlClient;
using System.Drawing.Imaging;
using System.IO;
using Microsoft.Reporting.WinForms;
using Microsoft.ReportingServices.OnDemandReportRendering;
using System.Xml;
using System.Xml.Linq;
using System.Diagnostics;
using System.Configuration;
using System.Threading;

namespace Manishee
{
    public partial class frm_BrQr : Form
    {

        private Form callingForm;
        ICompanyTableCreation icompcreation = new CompanyTableCreation();
        GetRegistryValues getreg = new GetRegistryValues();
        public event EventHandler Form2Opened;
        IBrQr Barcd = new BrQR();
        Ibarcodesetting Bsetting = new fl_barcode();
        ICommonFunctions icomon = new CommonFunctionClass();
        Ibarcdfilesetting pntsetting = new fl_Xmlfile();
        bool isgenerated = false;
        int gapBetweenBarcodes = 0;
        string INvo = "";
        string fvtype = "";
        string countclick = "0";
        double fixedBarcodeWidth = 0;  // Set the desired width
        double fixedBarcodeHeight = 0;

        double Leftmgn = 0;
        double Gap = 0;
        DataTable bartable;
        int rowspace = 0;
        int colum = 0;
        Button salbtn;
        string bar = "";
        string qr = "";
        Form setting;
        string bc = "";
        string flg = "";
        double vergap = 0;
        double imgwidth = 0;
        string proname = "";
        string cus1 = "";
        string cus2 = "";

        DataGridView dgv_bar = new DataGridView();
        public frm_BrQr(DataGridView dgv_salin, string invoiceno, string vtype, Button barcode, string f)
        {

            dgv_bar = dgv_salin;
            int c = dgv_bar.Columns.Count;
            INvo = invoiceno;
            fvtype = vtype;

            salbtn = barcode;

       
            this.callingForm = callingForm;
            flg = f;
            InitializeComponent();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {
            
        }

        private void btn_barcod_Click(object sender, EventArgs e)
        {
            this.Refresh();
            qr = "";
            bar = "br";
            // pic_Qr.Visible = false;
            // pic_bar.Visible = true;
            pic_bar.Controls.Clear();
            DataTable dataTable = new DataTable();




            DataTable tble = Barcd.printset(INvo, fvtype,flg,proname,cus1,cus2);
            DataTable barcodeTable = new DataTable();
            barcodeTable.Columns.Add("Product", typeof(string));
            barcodeTable.Columns.Add("Customize1", typeof(string));
            barcodeTable.Columns.Add("Customize2", typeof(string));
            barcodeTable.Columns.Add("Quantity", typeof(int));

            foreach (DataRow row in tble.Rows)
            {
                if(row[4].ToString() !="")
                {
               // double Rat = 0;
                string barcstring = row[4].ToString();
                string productName = row[5].ToString();
                /*if (row[6].ToString() == "")
                {
                    Rat = 0;
                }
                else
                {
                   Rat = Convert.ToDouble(row[6].ToString());
                }*/
                string Rat = row[6].ToString();
                int quantity = Convert.ToInt32(row[1].ToString());
                int pid = Convert.ToInt32(row[0].ToString());

                barcodeTable.Rows.Add(barcstring, productName, Rat,quantity);
                }
                else{
                    MessageBox.Show("product is empty");
                    return;
                }
            }

            for (int c = 0; c < tble.Rows.Count; c++)
            {
                //double prate = 0;
                object Bstring = tble.Rows[c][4];
                string bstring = Bstring.ToString();

                object prodt = tble.Rows[c][5];
                string pdt = prodt.ToString();

                object rte =tble.Rows[c][6];
                /*if (rte.ToString() == "")
                {
                    prate = 0;
                }
                else
                {
                  prate = Convert.ToDouble(rte);
                }*/
               string prate = rte.ToString();
                object qt = Convert.ToInt32(tble.Rows[c][1]);
                int q = Convert.ToInt32(qt);


                txt_Barcode.Text = bstring;

                if (txt_Barcode.Text != "")
                {
                    isgenerated = true;








                    int barcodeIdCounter = 1; // Declare barcodeIdCounter outside any using or for loop



                    this.brQr1.Clear();
                    using (MemoryStream ms = new MemoryStream())
                    {
                        // Display barcodes for all rows
                        for (int r = 0; r < barcodeTable.Rows.Count; r++)
                        {
                            DataRow row = barcodeTable.Rows[r];
                            string barcstring = row["Product"].ToString();
                            string Custom1 = row["Customize1"].ToString();
                            string Custom2 = row["Customize2"].ToString();
                            int quantity = Convert.ToInt32(row["Quantity"]);






                            for (int j = 0; j < quantity; j++)
                            {

                                string currentProductName = barcstring; // Create a local copy
                                string Ctm1 = Custom1;
                                string Ctm2 = Custom2;
                               
                                    // Generate a new MemoryStream for each barcode
                                    using (MemoryStream barcodeMs = new MemoryStream())
                                    {
                                        Zen.Barcode.Code128BarcodeDraw barcd = Zen.Barcode.BarcodeDrawFactory.Code128WithChecksum;




                                        // Image im = barcd.Draw(currentProductName, 1, 40);
                                        Image im = barcd.Draw(currentProductName, 40, 1);

                                        im.Save(barcodeMs, ImageFormat.Png);

                                        // DataRow barcodeRow = this.brQr1.Barcode.NewRow();
                                        DataRow barcodeRow = this.brQr1._BrQr.NewRow();
                                        barcodeRow["id"] = barcodeIdCounter++; // Use unique 'id' values
                                        //barcodeRow["Tex"] = currentProductName + "_" + j; // Append loop index to make each barcode text unique
                                        barcodeRow["Product"] = currentProductName;
                                        barcodeRow["Customize1"] = Ctm1;
                                        barcodeRow["Customize2"] = Ctm2;
                                        barcodeRow["Image"] = barcodeMs.ToArray();
                                        this.brQr1._BrQr.Rows.Add(barcodeRow);
                                    }
                                
                               
                            }
                        }
                    }
                    this.reportViewer1.RefreshReport();

                    //string originalFilePath = "C:\\New folder\\Moosa\\Moosa\\Moosa Projects\\Manishee\\Manishee\\barcodnew.rdlc";
                      // string FilePath1 = "D:\\Manishee\\Reports\\Manishee00058\\3000\\barcode\\barcodeaddcolex.rdlc";
                      //File.Copy(originalFilePath, FilePath1, true);
                      //string m = File.ReadAllText(FilePath1);
                      //XDocument xmlDoc = XDocument.Parse(m);
                    
                     // xmlDoc.Save("D:\\Manishee\\Reports\\Manishee00058\\3000\\barcode\\barcodeaddcolex.xml");
                       string destinationSubdirectoryPath = "";
                     //string mx = File.ReadAllText(FilePath1);
                     // XDocument Mfile = XDocument.Parse(mx);
                      // Mfile.Save("D:\\Manishee\\Reports\\Manishee00058\\3000\\barcode\\barcodeaddcolex.xml");

                       //string basePath = @"D:\Manishee\Reports\Manishee00058\3000\barcode";
                       string fullPath = string.Empty;

                       String basePath = getreg.GetRegistryName("ReportsDirectory");

                       //string m = File.ReadAllText(basePath);

                       //pntsetting.Insertfl_mainbarcfile(0, "barcodemaninfile", m);

                   
                      

                 
                       
                           string relativePath = "barcode"; // Remove leading backslash for relativePath
                           fullPath = Path.Combine(basePath, relativePath);
    
                      
                           if (!Directory.Exists(fullPath))
                           {
                               Directory.CreateDirectory(fullPath);
                              
                          

                           }
                       
                           // Get the files in the source folder
                        
                    
                    
                       
                

                       if (Directory.Exists(fullPath))
                       {
                           File.Delete(fullPath + "\\barcodeaddcolex.rdlc");
                           //File.Delete(fullPath + "\\barcodeaddcolex.xml");
                           int vtpe = Convert.ToInt32(fvtype.ToString());
                           string orgfile = pntsetting.getfl_mainbarcfile();
                           // MessageBox.Show(orgfile);
                           XDocument MxmlDoc = XDocument.Parse(orgfile);



                           MxmlDoc.Save(fullPath + "\\barcodeaddcolex.rdlc");
                          // MxmlDoc.Save(fullPath + "\\barcodeaddcolex.xml");





                           string modifiedString = "";

                           string Lefm = "";
                           //MessageBox.Show(fullPath);
                           File.Delete(fullPath + "\\newbarcodeaddcolex.rdlc");
                          // File.Delete(fullPath + "\\newbarcodeaddcolex.xml");


                           string FilePath = fullPath + "\\barcodeaddcolex.rdlc";
                           string basefile = File.ReadAllText(FilePath);


                           string destinationPath = fullPath + "\\newbarcodeaddcolex.rdlc";

                           File.Copy(FilePath, destinationPath, true);
                           string xmlString = File.ReadAllText(destinationPath);
                           string Tablix1doc = "";
                           int rows = 1;
                           double imgheight = fixedBarcodeHeight;
                           double height = 0;

                           Double imgWidth = fixedBarcodeWidth;
                           double hig = 0;
                            double txttop1=0;
                            double txttop2 = 0;
                            double txttop3 = 0;

                           hig = 1;
                           height = fixedBarcodeHeight +1.9;
                           txttop1 = fixedBarcodeHeight + 0.0001;
                           txttop2 = txttop1+0.4 + 0.0002;

                           txttop3 =txttop2 + 0.4 + 0.0002;
                      

                               if (Leftmgn != 0)
                               {
                                   //xmlString = icomon.printInsertsettings(xmlString, newCode, "</Left>");




                                   string startString = @"<Tablix Name=""Tablix1"">";
                                   string endString = "</Tablix>";

                                   string lefmargin = Leftmgn.ToString();
                                  // string tablix1 = @"<TablixBody><TablixColumns><TablixColumn><Width>" + fixedBarcodeWidth + "cm</Width></TablixColumn></TablixColumns><TablixRows><TablixRow><Height>" + height + "cm</Height><TablixCells><TablixCell><CellContents><Rectangle Name=\"Rectangle1\"><ReportItems><Image Name=\"Image1\"><Source>Database</Source><Value>=Fields!Image.Value</Value><MIMEType>image/png</MIMEType><Sizing>Fit</Sizing><Height>" + fixedBarcodeHeight + "cm</Height><Width>" + fixedBarcodeWidth + "cm</Width> <Style><Border><Style>None</Style></Border></Style></Image><Textbox Name=\"Textbox2\"><KeepTogether>true</KeepTogether><Paragraphs><Paragraph><TextRuns><TextRun><Value>=Fields!Tex.Value</Value><Style /></TextRun></TextRuns><Style /></Paragraph></Paragraphs><rd:DefaultName>Textbox2</rd:DefaultName><Top>" + txttop + "cm</Top><Height>0.4cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><ZIndex>1</ZIndex><Style><Border><Style>None</Style></Border><PaddingLeft>0.1pt</PaddingLeft><PaddingRight>0.1pt</PaddingRight><PaddingTop>0.1pt</PaddingTop><PaddingBottom>0.1pt</PaddingBottom></Style></Textbox></ReportItems><KeepTogether>true</KeepTogether><Style><Border><Style>None</Style></Border></Style></Rectangle></CellContents></TablixCell></TablixCells></TablixRow>   </TablixRows></TablixBody><TablixColumnHierarchy><TablixMembers><TablixMember /></TablixMembers></TablixColumnHierarchy><TablixRowHierarchy><TablixMembers><TablixMember><Group Name=\"Details\" /><Visibility><Hidden>=IIf((RowNumber(Nothing) - 1) Mod " + colum + " = 0, False, True)</Hidden></Visibility></TablixMember>   </TablixMembers></TablixRowHierarchy> <DataSetName>DataSet1</DataSetName><Top>1.1cm</Top><Left>" + lefmargin + "cm</Left><Height>" + height + "cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><Style><Border><Style>None</Style></Border></Style>";
                                   string tablix1 = @"<TablixBody><TablixColumns><TablixColumn><Width>" + fixedBarcodeWidth + "cm</Width></TablixColumn></TablixColumns><TablixRows><TablixRow><Height>" + height + "cm</Height><TablixCells><TablixCell><CellContents><Rectangle Name=\"Rectangle1\"><ReportItems><Image Name=\"Image1\"><Source>Database</Source><Value>=Fields!image.Value</Value><MIMEType>image/png</MIMEType><Sizing>Fit</Sizing><Height>" + fixedBarcodeHeight + "cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><Style><Border><Style>None</Style></Border></Style></Image>  <Textbox Name=\"Textbox1\"><KeepTogether>true</KeepTogether><Paragraphs><Paragraph><TextRuns><TextRun><Value>=Fields!Product.Value</Value><Style /></TextRun></TextRuns><Style><TextAlign>Center</TextAlign></Style></Paragraph></Paragraphs><rd:DefaultName>Textbox1</rd:DefaultName><Top>" + txttop1 + "cm</Top><Height>0.4cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><ZIndex>1</ZIndex><Style><Border><Style>None</Style></Border><PaddingLeft>0.1pt</PaddingLeft><PaddingRight>0.1pt</PaddingRight><PaddingTop>0.1pt</PaddingTop><PaddingBottom>0.1pt</PaddingBottom></Style></Textbox>   <Textbox Name=\"Textbox2\"><KeepTogether>true</KeepTogether><Paragraphs><Paragraph><TextRuns><TextRun>  <Value>=Fields!Customize1.Value</Value>   <Style /></TextRun></TextRuns><Style><TextAlign>Center</TextAlign></Style></Paragraph></Paragraphs><rd:DefaultName>Textbox2</rd:DefaultName><Top>" + txttop2 + "cm</Top><Height>0.4cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><ZIndex>2</ZIndex><Style><Border><Style>None</Style></Border><PaddingLeft>0.1pt</PaddingLeft><PaddingRight>0.1pt</PaddingRight><PaddingTop>0.1pt</PaddingTop><PaddingBottom>0.1pt</PaddingBottom></Style></Textbox>    <Textbox Name=\"Textbox3\"><KeepTogether>true</KeepTogether><Paragraphs><Paragraph><TextRuns><TextRun>  <Value>=Fields!Customize2.Value</Value>   <Style /></TextRun></TextRuns><Style><TextAlign>Center</TextAlign></Style></Paragraph></Paragraphs><rd:DefaultName>Textbox3</rd:DefaultName><Top>" + txttop3 + "cm</Top><Height>0.4cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><ZIndex>3</ZIndex><Style><Border><Style>None</Style></Border><PaddingLeft>0.1pt</PaddingLeft><PaddingRight>0.1pt</PaddingRight><PaddingTop>0.1pt</PaddingTop><PaddingBottom>0.1pt</PaddingBottom></Style></Textbox>    </ReportItems><KeepTogether>true</KeepTogether><Style><Border><Style>None</Style></Border></Style></Rectangle></CellContents></TablixCell></TablixCells></TablixRow></TablixRows></TablixBody><TablixColumnHierarchy><TablixMembers><TablixMember /></TablixMembers></TablixColumnHierarchy><TablixRowHierarchy><TablixMembers><TablixMember><Group Name=\"Details\" /><Visibility><Hidden>=IIf((RowNumber(Nothing) - 1) Mod " + colum + "  = 0, False, True)</Hidden></Visibility></TablixMember></TablixMembers></TablixRowHierarchy>  <Top>1.1cm</Top><Left>" + lefmargin + "cm</Left><Height>" + height + "cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><Style><Border><Style>None</Style></Border></Style>";
                                   string result = RemoveTextBetween(xmlString, startString, endString);



                                   //MessageBox.Show(result);   //imp




                                   Tablix1doc = icomon.printInsertsettings(result, tablix1, @"<Tablix Name=""Tablix1"">");






                               }





                           string newCode = "";
                           int cou = 1;
                           double left = 0;
                           double leftwdth = 0;
                           //left = 2.84937 + Convert.ToDouble(Leftmgn);
                           left = fixedBarcodeWidth + Leftmgn + Gap;
                           double tablef = left;
                           leftwdth = left;
                          int textcnt = 3;
                          
                          for (int colcnt = 2; colcnt <= colum; colcnt++)
                           {

                               //double a = 3.14382 + Gap;
                               //leftwdth += tablef + Gap;
                              

                               int txtbox1 = textcnt + 1;

                               int txtbox2 = textcnt + 2;

                               int txtbox3 = textcnt + 3;

                               newCode += "<Tablix Name=\"Tablix" + colcnt + "\"><TablixBody><TablixColumns><TablixColumn><Width>" + fixedBarcodeWidth + "cm</Width></TablixColumn></TablixColumns><TablixRows><TablixRow><Height>" + height + "cm</Height><TablixCells><TablixCell><CellContents><Rectangle Name=\"Rectangle" + colcnt + "\"><ReportItems><Image Name=\"Image" + colcnt + "\"><Source>Database</Source><Value>=Fields!image.Value</Value><MIMEType>image/png</MIMEType><Sizing>Fit</Sizing><Height>" + fixedBarcodeHeight + "cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><Style><Border><Style>None</Style></Border></Style></Image><Textbox Name=\"Textbox" + txtbox1 + "\"><KeepTogether>true</KeepTogether><Paragraphs><Paragraph><TextRuns><TextRun><Value>=Fields!Product.Value</Value><Style /></TextRun></TextRuns><Style><TextAlign>Center</TextAlign></Style></Paragraph></Paragraphs><rd:DefaultName>Textbox1</rd:DefaultName><Top>" + txttop1 + "cm</Top><Height>0.4cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><ZIndex>1</ZIndex><Style><Border><Style>None</Style></Border><PaddingLeft>0.1pt</PaddingLeft><PaddingRight>0.1pt</PaddingRight><PaddingTop>1pt</PaddingTop><PaddingBottom>0.1pt</PaddingBottom></Style></Textbox><Textbox Name=\"Textbox" + txtbox2 + "\"><KeepTogether>true</KeepTogether><Paragraphs><Paragraph><TextRuns><TextRun>   <Value>=Fields!Customize1.Value</Value>    <Style /></TextRun></TextRuns><Style><TextAlign>Center</TextAlign></Style></Paragraph></Paragraphs><rd:DefaultName>Textbox2</rd:DefaultName><Top>" + txttop2 + "cm</Top><Height>0.4cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><ZIndex>2</ZIndex><Style><Border><Style>None</Style></Border><PaddingLeft>0.1pt</PaddingLeft><PaddingRight>0.1pt</PaddingRight><PaddingTop>0.1pt</PaddingTop><PaddingBottom>0.1pt</PaddingBottom></Style></Textbox>       <Textbox Name=\"Textbox" + txtbox3 + "\"><KeepTogether>true</KeepTogether><Paragraphs><Paragraph><TextRuns><TextRun>  <Value>=Fields!Customize2.Value</Value>   <Style /></TextRun></TextRuns><Style><TextAlign>Center</TextAlign></Style></Paragraph></Paragraphs><rd:DefaultName>Textbox3</rd:DefaultName><Top>" + txttop3 + "cm</Top><Height>0.4cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><ZIndex>3</ZIndex><Style><Border><Style>None</Style></Border><PaddingLeft>0.1pt</PaddingLeft><PaddingRight>0.1pt</PaddingRight><PaddingTop>0.1pt</PaddingTop><PaddingBottom>0.1pt</PaddingBottom></Style></Textbox>         </ReportItems><KeepTogether>true</KeepTogether><Style><Border><Style>None</Style></Border></Style></Rectangle></CellContents></TablixCell></TablixCells></TablixRow></TablixRows></TablixBody><TablixColumnHierarchy><TablixMembers><TablixMember /></TablixMembers></TablixColumnHierarchy><TablixRowHierarchy><TablixMembers><TablixMember><Group Name=\"Details" + colcnt + "\" /><Visibility><Hidden>=IIf((RowNumber(Nothing) - 1) Mod " + colum + " = " + cou + ", False, True)</Hidden></Visibility></TablixMember></TablixMembers></TablixRowHierarchy>  <Top>1.1cm</Top><Left>" + leftwdth + "cm</Left><Height>" + height + "cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><Style><Border><Style>None</Style></Border></Style></Tablix>";
                               //newCode += "<Tablix Name=\"Tablix" + colcnt + "\"><TablixBody><TablixColumns><TablixColumn><Width>2.92333cm</Width></TablixColumn></TablixColumns><TablixRows><TablixRow><Height>1.85306cm</Height><TablixCells><TablixCell><CellContents><Rectangle Name=\"Rectangle" + colcnt + "\"><ReportItems><Image Name=\"Image" + colcnt + "\"><Source>Database</Source><Value>=First(Fields!Image.Value, \"DataSet1\")</Value><MIMEType>image/png</MIMEType><Height>1.26187cm</Height><Width>2.92333cm</Width><Style><Border><Style>None</Style></Border></Style></Image><Textbox Name=\"Textbox" + colcnt + 2 + "\"> <CanGrow>true</CanGrow><KeepTogether>true</KeepTogether><Paragraphs> <Paragraph><TextRuns><TextRun><Value>=Fields!Tex.Value</Value><Style /></TextRun></TextRuns><Style /></Paragraph></Paragraphs><rd:DefaultName>Textbox" + colcnt + 1 + "</rd:DefaultName><Top>1.33243cm</Top><Height>0.52062cm</Height><Width>2.92333cm</Width><ZIndex>1</ZIndex><Style><Border><Style>None</Style></Border><PaddingLeft>2pt</PaddingLeft><PaddingRight>2pt</PaddingRight> <PaddingTop>2pt</PaddingTop> <PaddingBottom>2pt</PaddingBottom> </Style></Textbox></ReportItems><KeepTogether>true</KeepTogether><Style><Border><Style>None</Style></Border></Style></Rectangle></CellContents></TablixCell></TablixCells></TablixRow></TablixRows></TablixBody><TablixColumnHierarchy><TablixMembers><TablixMember /></TablixMembers></TablixColumnHierarchy><TablixRowHierarchy><TablixMembers><TablixMember><Group Name=\"Details" + colcnt + "\" /><Visibility><Hidden>=IIf((RowNumber(Nothing) - 1) Mod 4 = " + cou + ", False, True)</Hidden></Visibility></TablixMember></TablixMembers></TablixRowHierarchy><Top>0.2822cm</Top> <Left>" + leftwdth + "cm</Left><Height>1.85306cm</Height><Width>2.92333cm</Width><Style><Border><Style>None</Style></Border></Style></Tablix>";//old
                               //newCode += "<Tablix Name=\"Tablix" + colcnt + "\"><TablixBody><TablixColumns><TablixColumn><Width>" + fixedBarcodeWidth + "cm</Width></TablixColumn></TablixColumns><TablixRows><TablixRow><Height>" + height + "cm</Height><TablixCells><TablixCell><CellContents><Rectangle Name=\"Rectangle" + colcnt + "\"><ReportItems><Image Name=\"Image" + colcnt + "\"><Source>Database</Source><Value>=Fields!Image.Value</Value><MIMEType>image/png</MIMEType><Sizing>Fit</Sizing><Height>" + fixedBarcodeHeight + "cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><Style><Border><Style>None</Style></Border></Style></Image><Textbox Name=\"Textbox" + txtbox + "\"><KeepTogether>true</KeepTogether><Paragraphs><Paragraph><TextRuns><TextRun><Value>=Fields!Tex.Value</Value><Style /></TextRun></TextRuns><Style /></Paragraph></Paragraphs><rd:DefaultName>Textbox2</rd:DefaultName><Top>" + txttop + "cm</Top><Height>0.4cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><ZIndex>1</ZIndex><Style><Border><Style>None</Style></Border><PaddingLeft>0.1pt</PaddingLeft><PaddingRight>0.1pt</PaddingRight><PaddingTop>0.1pt</PaddingTop><PaddingBottom>0.1pt</PaddingBottom></Style></Textbox></ReportItems><KeepTogether>true</KeepTogether><Style><Border><Style>None</Style></Border></Style></Rectangle></CellContents></TablixCell></TablixCells></TablixRow>   </TablixRows></TablixBody><TablixColumnHierarchy><TablixMembers><TablixMember /></TablixMembers></TablixColumnHierarchy><TablixRowHierarchy><TablixMembers><TablixMember><Group Name=\"Details" + colcnt + "\" /><Visibility><Hidden>=IIf((RowNumber(Nothing) - 1) Mod " + colum + " = " + cou + ", False, True)</Hidden></Visibility></TablixMember>  </TablixMembers></TablixRowHierarchy>  <DataSetName>DataSet1</DataSetName>  <Top>1.1cm</Top><Left>" + leftwdth + "cm</Left><Height>" + height + "cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><ZIndex>" + cou + "</ZIndex><Style><Border><Style>None</Style></Border></Style></Tablix>";
                               cou++;

                               leftwdth += fixedBarcodeWidth + Gap;
                               //hig += height;

                               textcnt = txtbox3;
                              // colcnt++;


                           }

                          // MessageBox.Show(Tablix1doc);  //imp
                          // MessageBox.Show(newCode);     //imp
                           
                           modifiedString = icomon.printInsertsettings(Tablix1doc, newCode, "</Tablix>");//insert body






                           XDocument xmlDoc = XDocument.Parse(modifiedString);

                           xmlDoc.Save(destinationPath);
                           xmlDoc.Save(fullPath + "\\newbarcodeaddcolex.xml");
                          // xmlDoc.Save(fullPath + "\\barcodeaddcolex.xml");
                       
                            //xmlDoc.Save("D:\\Manishee\\Reports\\Manishee00058\\3000\\barcodeaddcolex.xml");

                           reportViewer1.LocalReport.ReportPath = destinationPath;


                           ReportDataSource rep = new ReportDataSource();
                           rep.Name = "DataSet1";
                           rep.Value = this.brQr1._BrQr;

                           reportViewer1.LocalReport.DataSources.Clear();
                           reportViewer1.LocalReport.DataSources.Add(rep);

                           // Enable external images if needed

                           reportViewer1.LocalReport.EnableExternalImages = true;

                      


                           this.reportViewer1.RefreshReport();



                       }
                   

                }
                
                break;
            }
        }

        private void btn_Qrcode_Click(object sender, EventArgs e)
        {
            /*  qr = "qr";
            bar = "";
            // pic_Qr.Visible = false;
            //pic_bar.Visible = true;
            pic_bar.Controls.Clear();
            // int initialX = 30;
            // int initialY = 10;
            //int product = dgv_sal.Columns["fprodid"].Index;
            //int qty = dgv_sal.Columns["fqty"].Index;

            // int fixedBarcodeWidth = 30;  // Set the desired width
            // int fixedBarcodeHeight = 20;  // Set the desired height

            DataTable tble = Barcd.printset(INvo, fvtype,flg);
            DataTable barcodeTable = new DataTable();
            barcodeTable.Columns.Add("Tex", typeof(string));
            barcodeTable.Columns.Add("Quantity", typeof(int));

            foreach (DataRow row in tble.Rows)
            {
                string productName = row[0].ToString();
                int quantity = Convert.ToInt32(row[1]);

                barcodeTable.Rows.Add(productName, quantity);
            }

            for (int c = 0; c < tble.Rows.Count; c++)
            {
                object prodt = tble.Rows[c][0];
                string pdt = prodt.ToString();
                object qt = Convert.ToInt32(tble.Rows[c][1]);
                int q = Convert.ToInt32(qt);
                txt_Qrcode.Text = pdt;

                if (txt_Qrcode.Text != "")
                {
                    /* isgenerated = true;

                     pic_bar.SizeMode = PictureBoxSizeMode.AutoSize;
                     Zen.Barcode.CodeQrBarcodeDraw qrbarcode = Zen.Barcode.BarcodeDrawFactory.CodeQr;

                 
                     Image img = qrbarcode.Draw(txt_Barcode.Text, fixedBarcodeWidth);
                     for (int i = 0; i < q; i++)
                     {
                         PictureBox barcodePictureBox = new PictureBox();
                         barcodePictureBox.Image = img;

                         // Calculate row and column indices
                         int row = i / 3;
                         int col = i % 3;

                         // Set position based on row and column, adjust the Y-coordinate
                         barcodePictureBox.Location = new Point(Leftmgn + col * (fixedBarcodeWidth), Gap + row * (fixedBarcodeHeight));

                         // Set the fixed size for the PictureBox
                         barcodePictureBox.Size = new Size(fixedBarcodeWidth, fixedBarcodeHeight);

                         pic_bar.Controls.Add(barcodePictureBox);
                     }*/

                    /* this.barcode1.Clear();
                     using (MemoryStream ms = new MemoryStream())
                     {
                         int barcodeIdCounter = 1; // Start the counter

                         // Display barcodes for the first two products in the first row
                         for (int r = 0; r < Math.Min(2, barcodeTable.Rows.Count); r++)
                         {
                             DataRow rowFirst = barcodeTable.Rows[r];
                             string productNameFirst = rowFirst["Tex"].ToString();
                             int quantityFirst = Convert.ToInt32(rowFirst["Quantity"]);

                             for (int j = 0; j < quantityFirst; j++)
                             {
                                 // Generate a new MemoryStream for each barcode
                                 using (MemoryStream barcodeMs = new MemoryStream())
                                 {
                                     Zen.Barcode.CodeQrBarcodeDraw qrcode = Zen.Barcode.BarcodeDrawFactory.CodeQr;

                                     Image im = qrcode.Draw(productNameFirst, fixedBarcodeWidth, fixedBarcodeHeight);
                                     im.Save(barcodeMs, ImageFormat.Png);

                                     DataRow barcodeRow = this.barcode1.Barcode.NewRow();
                                     barcodeRow["id"] = barcodeIdCounter++; // Use unique 'id' values
                                     barcodeRow["Tex"] = productNameFirst;
                                     barcodeRow["Image"] = barcodeMs.ToArray();
                                     this.barcode1.Barcode.Rows.Add(barcodeRow);
                                 }
                             }
                         }

                         // Display barcodes for the remaining products continuously
                         for (int d = 2; d < barcodeTable.Rows.Count; d++) // Changed the variable name to 'd'
                         {
                             DataRow rowRemaining = barcodeTable.Rows[d];
                             string productNameRemaining = rowRemaining["Tex"].ToString();
                             int quantityRemaining = Convert.ToInt32(rowRemaining["Quantity"]);

                             for (int k = 0; k < quantityRemaining; k++)
                             {
                                 // Generate a new MemoryStream for each barcode
                                 using (MemoryStream barcodeMs = new MemoryStream())
                                 {
                                     Zen.Barcode.CodeQrBarcodeDraw qrcode = Zen.Barcode.BarcodeDrawFactory.CodeQr;
                                     Image im = qrcode.Draw(productNameRemaining, fixedBarcodeWidth, fixedBarcodeHeight);
                                     im.Save(barcodeMs, ImageFormat.Png);

                                     DataRow barcodeRow = this.barcode1.Barcode.NewRow();
                                     barcodeRow["id"] = barcodeIdCounter++; // Use unique 'id' values
                                     barcodeRow["Tex"] = productNameRemaining;
                                     barcodeRow["Image"] = barcodeMs.ToArray();
                                     this.barcode1.Barcode.Rows.Add(barcodeRow);
                                 }
                             }
                         
                         }
                     }
                  




                    int barcodeIdCounter = 1; // Declare barcodeIdCounter outside any using or for loop

                    this.brQr1.Clear();
                    using (MemoryStream ms = new MemoryStream())
                    {
                        // Display barcodes for all rows
                        for (int r = 0; r < barcodeTable.Rows.Count; r++)
                        {
                            DataRow row = barcodeTable.Rows[r];
                            string productName = row["Tex"].ToString();
                            int quantity = Convert.ToInt32(row["Quantity"]);

                            for (int j = 0; j < quantity; j++)
                            {
                                // Generate a new MemoryStream for each barcode
                                using (MemoryStream barcodeMs = new MemoryStream())
                                {
                                    Zen.Barcode.CodeQrBarcodeDraw qrcode = Zen.Barcode.BarcodeDrawFactory.CodeQr;
                                    Image im = qrcode.Draw(productName, 2, 2);
                                    im.Save(barcodeMs, ImageFormat.Png);

                                    DataRow barcodeRow = this.brQr1.Barcode.NewRow();
                                    barcodeRow["id"] = barcodeIdCounter++; // Use unique 'id' values
                                    barcodeRow["Tex"] = productName;
                                    barcodeRow["Image"] = barcodeMs.ToArray();
                                    this.brQr1.Barcode.Rows.Add(barcodeRow);

                                }
                            }
                        }
                    }
                   this.reportViewer1.RefreshReport();
                 
                   // string originalFilePath = "C:\\New folder\\Moosa\\Moosa\\Moosa Projects\\Manishee\\Manishee\\barcoderpt.rdlc";
                   // string FilePath1 = "D:\\Manishee\\Reports\\Manishee00058\\3000\\barcode\\barcodeaddcolex.rdlc";
                   //File.Copy(originalFilePath, FilePath1, true);
                    string destinationSubdirectoryPath = "";
                  //string mx = File.ReadAllText(FilePath1);
                  // XDocument Mfile = XDocument.Parse(mx);
                   // Mfile.Save("D:\\Manishee\\Reports\\Manishee00058\\3000\\barcode\\barcodeaddcolex.xml");

                    //string basePath = @"D:\Manishee\Reports\Manishee00058\3000\barcode";
                    string fullPath = string.Empty;




                    String basePath = getreg.GetRegistryName("ReportsDirectory");

                    //string m = File.ReadAllText(basePath);

                    //pntsetting.Insertfl_mainbarcfile(0, "barcodemaninfile", m);






                    string relativePath = "barcode"; // Remove leading backslash for relativePath
                    fullPath = Path.Combine(basePath, relativePath);

                        if (!Directory.Exists(fullPath))
                        {
                           
                         
                            Directory.CreateDirectory(fullPath);

                            string orgfile = pntsetting.getfl_mainbarcfile();
                            MessageBox.Show(orgfile);
                            XDocument xmlDoc = XDocument.Parse(orgfile);

                            xmlDoc.Save(fullPath + "\\barcodeaddcolex.rdlc");

                        }
                       
                        // Get the files in the source folder






                        if (Directory.Exists(fullPath))
                        {
                            string modifiedString = "";

                            string Lefm = "";
                            MessageBox.Show(fullPath);
                            File.Delete(fullPath + "\\newbarcodeaddcolex.rdlc");
                            File.Delete(fullPath + "\\newbarcodeaddcolex.xml");


                            string FilePath = fullPath + "\\barcodeaddcolex.rdlc";

                            string destinationPath = fullPath + "\\newbarcodeaddcolex.rdlc";

                            File.Copy(FilePath, destinationPath, true);
                            string xmlString = File.ReadAllText(destinationPath);
                            string Tablix1doc = "";
                            int rows = 1;
                            double imgheight = fixedBarcodeHeight;
                            double height = 0;

                            Double imgWidth = fixedBarcodeWidth;
                            double hig = 0;
                            double txttop = 0;
                            hig = 1;
                            height = fixedBarcodeHeight + 0.9;
                            txttop = fixedBarcodeHeight + 0.0001;


                            if (Leftmgn != 0)
                            {
                                //xmlString = icomon.printInsertsettings(xmlString, newCode, "</Left>");




                                string startString = @"<Tablix Name=""Tablix1"">";
                                string endString = "</Tablix>";

                                string lefmargin = Leftmgn.ToString();
                                string tablix1 = @"<TablixBody><TablixColumns><TablixColumn><Width>" + fixedBarcodeWidth + "cm</Width></TablixColumn></TablixColumns><TablixRows><TablixRow><Height>" + height + "cm</Height><TablixCells><TablixCell><CellContents><Rectangle Name=\"Rectangle1\"><ReportItems><Image Name=\"Image1\"><Source>Database</Source><Value>=Fields!Image.Value</Value><MIMEType>image/png</MIMEType><Sizing>Fit</Sizing><Height>" + fixedBarcodeHeight + "cm</Height><Width>" + fixedBarcodeWidth + "cm</Width> <Style><Border><Style>None</Style></Border></Style></Image><Textbox Name=\"Textbox2\"><KeepTogether>true</KeepTogether><Paragraphs><Paragraph><TextRuns><TextRun><Value>=Fields!Tex.Value</Value><Style /></TextRun></TextRuns><Style /></Paragraph></Paragraphs><rd:DefaultName>Textbox2</rd:DefaultName><Top>" + txttop + "cm</Top><Height>0.4cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><ZIndex>1</ZIndex><Style><Border><Style>None</Style></Border><PaddingLeft>0.1pt</PaddingLeft><PaddingRight>0.1pt</PaddingRight><PaddingTop>0.1pt</PaddingTop><PaddingBottom>0.1pt</PaddingBottom></Style></Textbox></ReportItems><KeepTogether>true</KeepTogether><Style><Border><Style>None</Style></Border></Style></Rectangle></CellContents></TablixCell></TablixCells></TablixRow>   </TablixRows></TablixBody><TablixColumnHierarchy><TablixMembers><TablixMember /></TablixMembers></TablixColumnHierarchy><TablixRowHierarchy><TablixMembers><TablixMember><Group Name=\"Details\" /><Visibility><Hidden>=IIf((RowNumber(Nothing) - 1) Mod " + colum + " = 0, False, True)</Hidden></Visibility></TablixMember>   </TablixMembers></TablixRowHierarchy> <DataSetName>DataSet1</DataSetName><Top>1.1cm</Top><Left>" + lefmargin + "cm</Left><Height>" + height + "cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><Style><Border><Style>None</Style></Border></Style>";

                                string result = RemoveTextBetween(xmlString, startString, endString);



                                MessageBox.Show(result);




                                Tablix1doc = icomon.printInsertsettings(result, tablix1, @"<Tablix Name=""Tablix1"">");






                            }





                            string newCode = "";
                            int cou = 1;
                            double left = 0;
                            double leftwdth = 0;
                            //left = 2.84937 + Convert.ToDouble(Leftmgn);
                            left = fixedBarcodeWidth + Leftmgn + Gap;
                            double tablef = left;
                            leftwdth = left;


                            for (int colcnt = 2; colcnt <= colum; colcnt++)
                            {

                                //double a = 3.14382 + Gap;
                                //leftwdth += tablef + Gap;


                                int txtbox = colcnt + 1;




                                //newCode += "<Tablix Name=\"Tablix" + colcnt + "\"><TablixBody><TablixColumns><TablixColumn><Width>2.92333cm</Width></TablixColumn></TablixColumns><TablixRows><TablixRow><Height>1.85306cm</Height><TablixCells><TablixCell><CellContents><Rectangle Name=\"Rectangle" + colcnt + "\"><ReportItems><Image Name=\"Image" + colcnt + "\"><Source>Database</Source><Value>=First(Fields!Image.Value, \"DataSet1\")</Value><MIMEType>image/png</MIMEType><Height>1.26187cm</Height><Width>2.92333cm</Width><Style><Border><Style>None</Style></Border></Style></Image><Textbox Name=\"Textbox" + colcnt + 2 + "\"> <CanGrow>true</CanGrow><KeepTogether>true</KeepTogether><Paragraphs> <Paragraph><TextRuns><TextRun><Value>=Fields!Tex.Value</Value><Style /></TextRun></TextRuns><Style /></Paragraph></Paragraphs><rd:DefaultName>Textbox" + colcnt + 1 + "</rd:DefaultName><Top>1.33243cm</Top><Height>0.52062cm</Height><Width>2.92333cm</Width><ZIndex>1</ZIndex><Style><Border><Style>None</Style></Border><PaddingLeft>2pt</PaddingLeft><PaddingRight>2pt</PaddingRight> <PaddingTop>2pt</PaddingTop> <PaddingBottom>2pt</PaddingBottom> </Style></Textbox></ReportItems><KeepTogether>true</KeepTogether><Style><Border><Style>None</Style></Border></Style></Rectangle></CellContents></TablixCell></TablixCells></TablixRow></TablixRows></TablixBody><TablixColumnHierarchy><TablixMembers><TablixMember /></TablixMembers></TablixColumnHierarchy><TablixRowHierarchy><TablixMembers><TablixMember><Group Name=\"Details" + colcnt + "\" /><Visibility><Hidden>=IIf((RowNumber(Nothing) - 1) Mod 4 = " + cou + ", False, True)</Hidden></Visibility></TablixMember></TablixMembers></TablixRowHierarchy><Top>0.2822cm</Top> <Left>" + leftwdth + "cm</Left><Height>1.85306cm</Height><Width>2.92333cm</Width><Style><Border><Style>None</Style></Border></Style></Tablix>";
                                newCode += "<Tablix Name=\"Tablix" + colcnt + "\"><TablixBody><TablixColumns><TablixColumn><Width>" + fixedBarcodeWidth + "cm</Width></TablixColumn></TablixColumns><TablixRows><TablixRow><Height>" + height + "cm</Height><TablixCells><TablixCell><CellContents><Rectangle Name=\"Rectangle" + colcnt + "\"><ReportItems><Image Name=\"Image" + colcnt + "\"><Source>Database</Source><Value>=Fields!Image.Value</Value><MIMEType>image/png</MIMEType><Sizing>Fit</Sizing><Height>" + fixedBarcodeHeight + "cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><Style><Border><Style>None</Style></Border></Style></Image><Textbox Name=\"Textbox" + txtbox + "\"><KeepTogether>true</KeepTogether><Paragraphs><Paragraph><TextRuns><TextRun><Value>=Fields!Tex.Value</Value><Style /></TextRun></TextRuns><Style /></Paragraph></Paragraphs><rd:DefaultName>Textbox2</rd:DefaultName><Top>" + txttop + "cm</Top><Height>0.4cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><ZIndex>1</ZIndex><Style><Border><Style>None</Style></Border><PaddingLeft>0.1pt</PaddingLeft><PaddingRight>0.1pt</PaddingRight><PaddingTop>0.1pt</PaddingTop><PaddingBottom>0.1pt</PaddingBottom></Style></Textbox></ReportItems><KeepTogether>true</KeepTogether><Style><Border><Style>None</Style></Border></Style></Rectangle></CellContents></TablixCell></TablixCells></TablixRow>   </TablixRows></TablixBody><TablixColumnHierarchy><TablixMembers><TablixMember /></TablixMembers></TablixColumnHierarchy><TablixRowHierarchy><TablixMembers><TablixMember><Group Name=\"Details" + colcnt + "\" /><Visibility><Hidden>=IIf((RowNumber(Nothing) - 1) Mod " + colum + " = " + cou + ", False, True)</Hidden></Visibility></TablixMember>  </TablixMembers></TablixRowHierarchy>  <DataSetName>DataSet1</DataSetName>  <Top>1.1cm</Top><Left>" + leftwdth + "cm</Left><Height>" + height + "cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><ZIndex>" + cou + "</ZIndex><Style><Border><Style>None</Style></Border></Style></Tablix>";
                                cou++;

                                leftwdth += fixedBarcodeWidth + Gap;
                                //hig += height;




                            }



                            modifiedString = icomon.printInsertsettings(Tablix1doc, newCode, "</Tablix>");//insert body






                            XDocument xmlDoc = XDocument.Parse(modifiedString);

                            xmlDoc.Save(destinationPath);
                            //xmlDoc.Save(fullPath + "\\newbarcodeaddcolex.xml");

                            //xmlDoc.Save("D:\\Manishee\\Reports\\Manishee00058\\3000\\barcodeaddcolex.xml");

                            reportViewer1.LocalReport.ReportPath = destinationPath;


                            ReportDataSource rep = new ReportDataSource();
                            rep.Name = "DataSet1";
                            rep.Value = this.brQr1.Barcode;

                            reportViewer1.LocalReport.DataSources.Clear();
                            reportViewer1.LocalReport.DataSources.Add(rep);

                            // Enable external images if needed

                            reportViewer1.LocalReport.EnableExternalImages = true;




                            this.reportViewer1.RefreshReport();

                        }
                }
                break;
            }*/



            this.Refresh();
            qr = "";
            bar = "br";
            // pic_Qr.Visible = false;
            // pic_bar.Visible = true;
            pic_bar.Controls.Clear();
            DataTable dataTable = new DataTable();




            DataTable tble = Barcd.printset(INvo, fvtype, flg, proname, cus1, cus2);
            DataTable qrTable = new DataTable();
            qrTable.Columns.Add("Product", typeof(string));
            qrTable.Columns.Add("Customize1", typeof(string));
            qrTable.Columns.Add("Customize2", typeof(string));
            qrTable.Columns.Add("Quantity", typeof(int));

            foreach (DataRow row in tble.Rows)
            {
                if (row[4].ToString() != "")
                {
                    // double Rat = 0;
                    string barcstring = row[4].ToString();
                    string productName = row[5].ToString();
                    /*if (row[6].ToString() == "")
                    {
                        Rat = 0;
                    }
                    else
                    {
                       Rat = Convert.ToDouble(row[6].ToString());
                    }*/
                    string Rat = row[6].ToString();
                    int quantity = Convert.ToInt32(row[1].ToString());
                    int pid = Convert.ToInt32(row[0].ToString());

                    qrTable.Rows.Add(barcstring, productName, Rat, quantity);
                }
                else
                {
                    MessageBox.Show("product is empty");
                    return;
                }
            }

            for (int c = 0; c < tble.Rows.Count; c++)
            {
                //double prate = 0;
                object Bstring = tble.Rows[c][4];
                string bstring = Bstring.ToString();

                object prodt = tble.Rows[c][5];
                string pdt = prodt.ToString();

                object rte = tble.Rows[c][6];
                /*if (rte.ToString() == "")
                {
                    prate = 0;
                }
                else
                {
                  prate = Convert.ToDouble(rte);
                }*/
                string prate = rte.ToString();
                object qt = Convert.ToInt32(tble.Rows[c][1]);
                int q = Convert.ToInt32(qt);


                txt_Qrcode.Text = bstring;

                if (txt_Qrcode.Text != "")
                {
                    isgenerated = true;








                    int barcodeIdCounter = 1; // Declare barcodeIdCounter outside any using or for loop



                    this.brQr1.Clear();
                    using (MemoryStream ms = new MemoryStream())
                    {
                        // Display barcodes for all rows
                        for (int r = 0; r < qrTable.Rows.Count; r++)
                        {
                            DataRow row = qrTable.Rows[r];
                            string barcstring = row["Product"].ToString();
                            string Custom1 = row["Customize1"].ToString();
                            string Custom2 = row["Customize2"].ToString();
                            int quantity = Convert.ToInt32(row["Quantity"]);






                            for (int j = 0; j < quantity; j++)
                            {

                                string currentProductName = barcstring; // Create a local copy
                                string Ctm1 = Custom1;
                                string Ctm2 = Custom2;

                                // Generate a new MemoryStream for each barcode
                                using (MemoryStream barcodeMs = new MemoryStream())
                                {
                                   
                                    Zen.Barcode.CodeQrBarcodeDraw qrcode = Zen.Barcode.BarcodeDrawFactory.CodeQr;



                                    // Image im = barcd.Draw(currentProductName, 1, 40);
                                    Image im = qrcode.Draw(currentProductName, 2, 2);

                                    im.Save(barcodeMs, ImageFormat.Png);

                                    // DataRow barcodeRow = this.brQr1.Barcode.NewRow();
                                    DataRow barcodeRow = this.brQr1._BrQr.NewRow();
                                    barcodeRow["id"] = barcodeIdCounter++; // Use unique 'id' values
                                    //barcodeRow["Tex"] = currentProductName + "_" + j; // Append loop index to make each barcode text unique
                                    barcodeRow["Product"] = currentProductName;
                                    barcodeRow["Customize1"] = Ctm1;
                                    barcodeRow["Customize2"] = Ctm2;
                                    barcodeRow["Image"] = barcodeMs.ToArray();
                                    this.brQr1._BrQr.Rows.Add(barcodeRow);
                                }


                            }
                        }
                    }
                    this.reportViewer1.RefreshReport();

                    //string originalFilePath = "C:\\New folder\\Moosa\\Moosa\\Moosa Projects\\Manishee\\Manishee\\barcodnew.rdlc";
                    // string FilePath1 = "D:\\Manishee\\Reports\\Manishee00058\\3000\\barcode\\barcodeaddcolex.rdlc";
                    //File.Copy(originalFilePath, FilePath1, true);
                    //string m = File.ReadAllText(FilePath1);
                    //XDocument xmlDoc = XDocument.Parse(m);

                    // xmlDoc.Save("D:\\Manishee\\Reports\\Manishee00058\\3000\\barcode\\barcodeaddcolex.xml");
                    string destinationSubdirectoryPath = "";
                    //string mx = File.ReadAllText(FilePath1);
                    // XDocument Mfile = XDocument.Parse(mx);
                    // Mfile.Save("D:\\Manishee\\Reports\\Manishee00058\\3000\\barcode\\barcodeaddcolex.xml");

                    //string basePath = @"D:\Manishee\Reports\Manishee00058\3000\barcode";
                    string fullPath = string.Empty;

                    String basePath = getreg.GetRegistryName("ReportsDirectory");

                    //string m = File.ReadAllText(basePath);

                    //pntsetting.Insertfl_mainbarcfile(0, "barcodemaninfile", m);






                    string relativePath = "barcode"; // Remove leading backslash for relativePath
                    fullPath = Path.Combine(basePath, relativePath);


                    if (!Directory.Exists(fullPath))
                    {
                        Directory.CreateDirectory(fullPath);



                    }

                    // Get the files in the source folder






                    if (Directory.Exists(fullPath))
                    {
                        File.Delete(fullPath + "\\barcodeaddcolex.rdlc");
                        //File.Delete(fullPath + "\\barcodeaddcolex.xml");
                        int vtpe = Convert.ToInt32(fvtype.ToString());
                        string orgfile = pntsetting.getfl_mainbarcfile();
                        // MessageBox.Show(orgfile);
                        XDocument MxmlDoc = XDocument.Parse(orgfile);



                        MxmlDoc.Save(fullPath + "\\barcodeaddcolex.rdlc");
                        //MxmlDoc.Save(fullPath + "\\barcodeaddcolex.xml");





                        string modifiedString = "";

                        string Lefm = "";
                        //MessageBox.Show(fullPath);
                        File.Delete(fullPath + "\\newbarcodeaddcolex.rdlc");
                       // File.Delete(fullPath + "\\newbarcodeaddcolex.xml");


                        string FilePath = fullPath + "\\barcodeaddcolex.rdlc";
                        string basefile = File.ReadAllText(FilePath);


                        string destinationPath = fullPath + "\\newbarcodeaddcolex.rdlc";

                        File.Copy(FilePath, destinationPath, true);
                        string xmlString = File.ReadAllText(destinationPath);
                        string Tablix1doc = "";
                        int rows = 1;
                        double imgheight = fixedBarcodeHeight;
                        double height = 0;

                        Double imgWidth = fixedBarcodeWidth;
                        double hig = 0;
                        double txttop1 = 0;
                        double txttop2 = 0;
                        double txttop3 = 0;

                        hig = 1;
                        height = fixedBarcodeHeight + 1.9;
                        txttop1 = fixedBarcodeHeight + 0.0001;
                        txttop2 = txttop1 + 0.4 + 0.0002;

                        txttop3 = txttop2 + 0.4 + 0.0002;


                        if (Leftmgn != 0)
                        {
                            //xmlString = icomon.printInsertsettings(xmlString, newCode, "</Left>");




                            string startString = @"<Tablix Name=""Tablix1"">";
                            string endString = "</Tablix>";

                            string lefmargin = Leftmgn.ToString();
                            // string tablix1 = @"<TablixBody><TablixColumns><TablixColumn><Width>" + fixedBarcodeWidth + "cm</Width></TablixColumn></TablixColumns><TablixRows><TablixRow><Height>" + height + "cm</Height><TablixCells><TablixCell><CellContents><Rectangle Name=\"Rectangle1\"><ReportItems><Image Name=\"Image1\"><Source>Database</Source><Value>=Fields!Image.Value</Value><MIMEType>image/png</MIMEType><Sizing>Fit</Sizing><Height>" + fixedBarcodeHeight + "cm</Height><Width>" + fixedBarcodeWidth + "cm</Width> <Style><Border><Style>None</Style></Border></Style></Image><Textbox Name=\"Textbox2\"><KeepTogether>true</KeepTogether><Paragraphs><Paragraph><TextRuns><TextRun><Value>=Fields!Tex.Value</Value><Style /></TextRun></TextRuns><Style /></Paragraph></Paragraphs><rd:DefaultName>Textbox2</rd:DefaultName><Top>" + txttop + "cm</Top><Height>0.4cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><ZIndex>1</ZIndex><Style><Border><Style>None</Style></Border><PaddingLeft>0.1pt</PaddingLeft><PaddingRight>0.1pt</PaddingRight><PaddingTop>0.1pt</PaddingTop><PaddingBottom>0.1pt</PaddingBottom></Style></Textbox></ReportItems><KeepTogether>true</KeepTogether><Style><Border><Style>None</Style></Border></Style></Rectangle></CellContents></TablixCell></TablixCells></TablixRow>   </TablixRows></TablixBody><TablixColumnHierarchy><TablixMembers><TablixMember /></TablixMembers></TablixColumnHierarchy><TablixRowHierarchy><TablixMembers><TablixMember><Group Name=\"Details\" /><Visibility><Hidden>=IIf((RowNumber(Nothing) - 1) Mod " + colum + " = 0, False, True)</Hidden></Visibility></TablixMember>   </TablixMembers></TablixRowHierarchy> <DataSetName>DataSet1</DataSetName><Top>1.1cm</Top><Left>" + lefmargin + "cm</Left><Height>" + height + "cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><Style><Border><Style>None</Style></Border></Style>";
                            string tablix1 = @"<TablixBody><TablixColumns><TablixColumn><Width>" + fixedBarcodeWidth + "cm</Width></TablixColumn></TablixColumns><TablixRows><TablixRow><Height>" + height + "cm</Height><TablixCells><TablixCell><CellContents><Rectangle Name=\"Rectangle1\"><ReportItems><Image Name=\"Image1\"><Source>Database</Source><Value>=Fields!image.Value</Value><MIMEType>image/png</MIMEType><Sizing>Fit</Sizing><Height>" + fixedBarcodeHeight + "cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><Style><Border><Style>None</Style></Border></Style></Image>  <Textbox Name=\"Textbox1\"><KeepTogether>true</KeepTogether><Paragraphs><Paragraph><TextRuns><TextRun><Value>=Fields!Product.Value</Value><Style /></TextRun></TextRuns><Style><TextAlign>Center</TextAlign></Style></Paragraph></Paragraphs><rd:DefaultName>Textbox1</rd:DefaultName><Top>" + txttop1 + "cm</Top><Height>0.4cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><ZIndex>1</ZIndex><Style><Border><Style>None</Style></Border><PaddingLeft>0.1pt</PaddingLeft><PaddingRight>0.1pt</PaddingRight><PaddingTop>0.1pt</PaddingTop><PaddingBottom>0.1pt</PaddingBottom></Style></Textbox>   <Textbox Name=\"Textbox2\"><KeepTogether>true</KeepTogether><Paragraphs><Paragraph><TextRuns><TextRun>  <Value>=Fields!Customize1.Value</Value>   <Style /></TextRun></TextRuns><Style><TextAlign>Center</TextAlign></Style></Paragraph></Paragraphs><rd:DefaultName>Textbox2</rd:DefaultName><Top>" + txttop2 + "cm</Top><Height>0.4cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><ZIndex>2</ZIndex><Style><Border><Style>None</Style></Border><PaddingLeft>0.1pt</PaddingLeft><PaddingRight>0.1pt</PaddingRight><PaddingTop>0.1pt</PaddingTop><PaddingBottom>0.1pt</PaddingBottom></Style></Textbox>    <Textbox Name=\"Textbox3\"><KeepTogether>true</KeepTogether><Paragraphs><Paragraph><TextRuns><TextRun>  <Value>=Fields!Customize2.Value</Value>   <Style /></TextRun></TextRuns><Style><TextAlign>Center</TextAlign></Style></Paragraph></Paragraphs><rd:DefaultName>Textbox3</rd:DefaultName><Top>" + txttop3 + "cm</Top><Height>0.4cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><ZIndex>3</ZIndex><Style><Border><Style>None</Style></Border><PaddingLeft>0.1pt</PaddingLeft><PaddingRight>0.1pt</PaddingRight><PaddingTop>0.1pt</PaddingTop><PaddingBottom>0.1pt</PaddingBottom></Style></Textbox>    </ReportItems><KeepTogether>true</KeepTogether><Style><Border><Style>None</Style></Border></Style></Rectangle></CellContents></TablixCell></TablixCells></TablixRow></TablixRows></TablixBody><TablixColumnHierarchy><TablixMembers><TablixMember /></TablixMembers></TablixColumnHierarchy><TablixRowHierarchy><TablixMembers><TablixMember><Group Name=\"Details\" /><Visibility><Hidden>=IIf((RowNumber(Nothing) - 1) Mod " + colum + "  = 0, False, True)</Hidden></Visibility></TablixMember></TablixMembers></TablixRowHierarchy>  <Top>1.1cm</Top><Left>" + lefmargin + "cm</Left><Height>" + height + "cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><Style><Border><Style>None</Style></Border></Style>";
                            string result = RemoveTextBetween(xmlString, startString, endString);



                            //MessageBox.Show(result);   //imp




                            Tablix1doc = icomon.printInsertsettings(result, tablix1, @"<Tablix Name=""Tablix1"">");






                        }





                        string newCode = "";
                        int cou = 1;
                        double left = 0;
                        double leftwdth = 0;
                        //left = 2.84937 + Convert.ToDouble(Leftmgn);
                        left = fixedBarcodeWidth + Leftmgn + Gap;
                        double tablef = left;
                        leftwdth = left;
                        int textcnt = 3;

                        for (int colcnt = 2; colcnt <= colum; colcnt++)
                        {

                            //double a = 3.14382 + Gap;
                            //leftwdth += tablef + Gap;


                            int txtbox1 = textcnt + 1;

                            int txtbox2 = textcnt + 2;

                            int txtbox3 = textcnt + 3;

                            newCode += "<Tablix Name=\"Tablix" + colcnt + "\"><TablixBody><TablixColumns><TablixColumn><Width>" + fixedBarcodeWidth + "cm</Width></TablixColumn></TablixColumns><TablixRows><TablixRow><Height>" + height + "cm</Height><TablixCells><TablixCell><CellContents><Rectangle Name=\"Rectangle" + colcnt + "\"><ReportItems><Image Name=\"Image" + colcnt + "\"><Source>Database</Source><Value>=Fields!image.Value</Value><MIMEType>image/png</MIMEType><Sizing>Fit</Sizing><Height>" + fixedBarcodeHeight + "cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><Style><Border><Style>None</Style></Border></Style></Image><Textbox Name=\"Textbox" + txtbox1 + "\"><KeepTogether>true</KeepTogether><Paragraphs><Paragraph><TextRuns><TextRun><Value>=Fields!Product.Value</Value><Style /></TextRun></TextRuns><Style><TextAlign>Center</TextAlign></Style></Paragraph></Paragraphs><rd:DefaultName>Textbox1</rd:DefaultName><Top>" + txttop1 + "cm</Top><Height>0.4cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><ZIndex>1</ZIndex><Style><Border><Style>None</Style></Border><PaddingLeft>0.1pt</PaddingLeft><PaddingRight>0.1pt</PaddingRight><PaddingTop>1pt</PaddingTop><PaddingBottom>0.1pt</PaddingBottom></Style></Textbox><Textbox Name=\"Textbox" + txtbox2 + "\"><KeepTogether>true</KeepTogether><Paragraphs><Paragraph><TextRuns><TextRun>   <Value>=Fields!Customize1.Value</Value>    <Style /></TextRun></TextRuns><Style><TextAlign>Center</TextAlign></Style></Paragraph></Paragraphs><rd:DefaultName>Textbox2</rd:DefaultName><Top>" + txttop2 + "cm</Top><Height>0.4cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><ZIndex>2</ZIndex><Style><Border><Style>None</Style></Border><PaddingLeft>0.1pt</PaddingLeft><PaddingRight>0.1pt</PaddingRight><PaddingTop>0.1pt</PaddingTop><PaddingBottom>0.1pt</PaddingBottom></Style></Textbox>       <Textbox Name=\"Textbox" + txtbox3 + "\"><KeepTogether>true</KeepTogether><Paragraphs><Paragraph><TextRuns><TextRun>  <Value>=Fields!Customize2.Value</Value>   <Style /></TextRun></TextRuns><Style><TextAlign>Center</TextAlign></Style></Paragraph></Paragraphs><rd:DefaultName>Textbox3</rd:DefaultName><Top>" + txttop3 + "cm</Top><Height>0.4cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><ZIndex>3</ZIndex><Style><Border><Style>None</Style></Border><PaddingLeft>0.1pt</PaddingLeft><PaddingRight>0.1pt</PaddingRight><PaddingTop>0.1pt</PaddingTop><PaddingBottom>0.1pt</PaddingBottom></Style></Textbox>         </ReportItems><KeepTogether>true</KeepTogether><Style><Border><Style>None</Style></Border></Style></Rectangle></CellContents></TablixCell></TablixCells></TablixRow></TablixRows></TablixBody><TablixColumnHierarchy><TablixMembers><TablixMember /></TablixMembers></TablixColumnHierarchy><TablixRowHierarchy><TablixMembers><TablixMember><Group Name=\"Details" + colcnt + "\" /><Visibility><Hidden>=IIf((RowNumber(Nothing) - 1) Mod " + colum + " = " + cou + ", False, True)</Hidden></Visibility></TablixMember></TablixMembers></TablixRowHierarchy>  <Top>1.1cm</Top><Left>" + leftwdth + "cm</Left><Height>" + height + "cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><Style><Border><Style>None</Style></Border></Style></Tablix>";
                            //newCode += "<Tablix Name=\"Tablix" + colcnt + "\"><TablixBody><TablixColumns><TablixColumn><Width>2.92333cm</Width></TablixColumn></TablixColumns><TablixRows><TablixRow><Height>1.85306cm</Height><TablixCells><TablixCell><CellContents><Rectangle Name=\"Rectangle" + colcnt + "\"><ReportItems><Image Name=\"Image" + colcnt + "\"><Source>Database</Source><Value>=First(Fields!Image.Value, \"DataSet1\")</Value><MIMEType>image/png</MIMEType><Height>1.26187cm</Height><Width>2.92333cm</Width><Style><Border><Style>None</Style></Border></Style></Image><Textbox Name=\"Textbox" + colcnt + 2 + "\"> <CanGrow>true</CanGrow><KeepTogether>true</KeepTogether><Paragraphs> <Paragraph><TextRuns><TextRun><Value>=Fields!Tex.Value</Value><Style /></TextRun></TextRuns><Style /></Paragraph></Paragraphs><rd:DefaultName>Textbox" + colcnt + 1 + "</rd:DefaultName><Top>1.33243cm</Top><Height>0.52062cm</Height><Width>2.92333cm</Width><ZIndex>1</ZIndex><Style><Border><Style>None</Style></Border><PaddingLeft>2pt</PaddingLeft><PaddingRight>2pt</PaddingRight> <PaddingTop>2pt</PaddingTop> <PaddingBottom>2pt</PaddingBottom> </Style></Textbox></ReportItems><KeepTogether>true</KeepTogether><Style><Border><Style>None</Style></Border></Style></Rectangle></CellContents></TablixCell></TablixCells></TablixRow></TablixRows></TablixBody><TablixColumnHierarchy><TablixMembers><TablixMember /></TablixMembers></TablixColumnHierarchy><TablixRowHierarchy><TablixMembers><TablixMember><Group Name=\"Details" + colcnt + "\" /><Visibility><Hidden>=IIf((RowNumber(Nothing) - 1) Mod 4 = " + cou + ", False, True)</Hidden></Visibility></TablixMember></TablixMembers></TablixRowHierarchy><Top>0.2822cm</Top> <Left>" + leftwdth + "cm</Left><Height>1.85306cm</Height><Width>2.92333cm</Width><Style><Border><Style>None</Style></Border></Style></Tablix>";//old
                            //newCode += "<Tablix Name=\"Tablix" + colcnt + "\"><TablixBody><TablixColumns><TablixColumn><Width>" + fixedBarcodeWidth + "cm</Width></TablixColumn></TablixColumns><TablixRows><TablixRow><Height>" + height + "cm</Height><TablixCells><TablixCell><CellContents><Rectangle Name=\"Rectangle" + colcnt + "\"><ReportItems><Image Name=\"Image" + colcnt + "\"><Source>Database</Source><Value>=Fields!Image.Value</Value><MIMEType>image/png</MIMEType><Sizing>Fit</Sizing><Height>" + fixedBarcodeHeight + "cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><Style><Border><Style>None</Style></Border></Style></Image><Textbox Name=\"Textbox" + txtbox + "\"><KeepTogether>true</KeepTogether><Paragraphs><Paragraph><TextRuns><TextRun><Value>=Fields!Tex.Value</Value><Style /></TextRun></TextRuns><Style /></Paragraph></Paragraphs><rd:DefaultName>Textbox2</rd:DefaultName><Top>" + txttop + "cm</Top><Height>0.4cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><ZIndex>1</ZIndex><Style><Border><Style>None</Style></Border><PaddingLeft>0.1pt</PaddingLeft><PaddingRight>0.1pt</PaddingRight><PaddingTop>0.1pt</PaddingTop><PaddingBottom>0.1pt</PaddingBottom></Style></Textbox></ReportItems><KeepTogether>true</KeepTogether><Style><Border><Style>None</Style></Border></Style></Rectangle></CellContents></TablixCell></TablixCells></TablixRow>   </TablixRows></TablixBody><TablixColumnHierarchy><TablixMembers><TablixMember /></TablixMembers></TablixColumnHierarchy><TablixRowHierarchy><TablixMembers><TablixMember><Group Name=\"Details" + colcnt + "\" /><Visibility><Hidden>=IIf((RowNumber(Nothing) - 1) Mod " + colum + " = " + cou + ", False, True)</Hidden></Visibility></TablixMember>  </TablixMembers></TablixRowHierarchy>  <DataSetName>DataSet1</DataSetName>  <Top>1.1cm</Top><Left>" + leftwdth + "cm</Left><Height>" + height + "cm</Height><Width>" + fixedBarcodeWidth + "cm</Width><ZIndex>" + cou + "</ZIndex><Style><Border><Style>None</Style></Border></Style></Tablix>";
                            cou++;

                            leftwdth += fixedBarcodeWidth + Gap;
                            //hig += height;

                            textcnt = txtbox3;
                            // colcnt++;


                        }

                        // MessageBox.Show(Tablix1doc);  //imp
                        // MessageBox.Show(newCode);     //imp

                        modifiedString = icomon.printInsertsettings(Tablix1doc, newCode, "</Tablix>");//insert body






                        XDocument xmlDoc = XDocument.Parse(modifiedString);

                        xmlDoc.Save(destinationPath);
                        xmlDoc.Save(fullPath + "\\newbarcodeaddcolex.xml");
                        // xmlDoc.Save(fullPath + "\\barcodeaddcolex.xml");

                        //xmlDoc.Save("D:\\Manishee\\Reports\\Manishee00058\\3000\\barcodeaddcolex.xml");

                        reportViewer1.LocalReport.ReportPath = destinationPath;


                        ReportDataSource rep = new ReportDataSource();
                        rep.Name = "DataSet1";
                        rep.Value = this.brQr1._BrQr;

                        reportViewer1.LocalReport.DataSources.Clear();
                        reportViewer1.LocalReport.DataSources.Add(rep);

                        // Enable external images if needed

                        reportViewer1.LocalReport.EnableExternalImages = true;




                        this.reportViewer1.RefreshReport();



                    }


                }

                break;
            }
        }


          static string RemoveTextBetween(string input, string startString, string endString)
        {
            int startIndex = input.IndexOf(startString);
            int endIndex = input.IndexOf(endString);

            if (startIndex != -1 && endIndex != -1 && startIndex < endIndex)
            {
                string textBetween = input.Substring(startIndex + startString.Length, endIndex - startIndex - startString.Length);
                string replacement = startString + endString;

                return input.Replace(startString + textBetween + endString, replacement);
            }

            return input;
        }

          private void frm_BrQr_Load(object sender, EventArgs e)
          {

              this.reportViewer1.RefreshReport();

              if (bartable != null)
              {
                  bartable.Clear();
              }
              else
              {

              }
              //bartable = Bsetting.getsetting(dgv_sal, fvtype);
              string row = Barcd.VBarcodeset(fvtype);
              //MessageBox.Show(row);
              string[] separatorss = { ";" };
              String[] sett = row.Split(separatorss, StringSplitOptions.RemoveEmptyEntries);

              int fs = sett.Count();

              for (int i = 0; i < fs; i++)
              {
                  if (i == 0)
                  {
                      fixedBarcodeWidth = Convert.ToDouble(sett[i].ToString());
                  }
                  if (i == 1)
                  {
                      fixedBarcodeHeight = Convert.ToDouble(sett[i].ToString());
                  }
                  if (i == 2)
                  {
                      Leftmgn = Convert.ToDouble(sett[i].ToString());
                  }
                  if (i == 3)
                  {
                      Gap = Convert.ToDouble(sett[i].ToString());
                  }
                  if (i == 4)
                  {
                      colum = Convert.ToInt32(sett[i].ToString());
                  }
                  if (i == 5)
                  {
                      proname = sett[i].ToString();
                  }
                  if (i == 6)
                  {
                      cus1 = sett[i].ToString();
                  }
                  if (i == 7)
                  {
                      cus2 = sett[i].ToString();
                  }

              }
              // object invo = bartable.Rows[0][1];
              //INvo = invo.ToString();

              /*object width = bartable.Rows[0][3];
              fixedBarcodeWidth = Convert.ToDouble(width.ToString());
              object height = bartable.Rows[0][4];
              fixedBarcodeHeight = Convert.ToDouble(height.ToString());


              object leftmargin = bartable.Rows[0][5];
              Leftmgn = Convert.ToDouble(leftmargin.ToString());
              object gap = bartable.Rows[0][6];
              Gap = Convert.ToDouble(gap.ToString());
              object horizontal = bartable.Rows[0][7];
              colum = Convert.ToInt32(horizontal.ToString());
            /*  object vertical = bartable.Rows[0][8];
              vergap = Convert.ToDouble(vertical.ToString());
              object imagewidth = bartable.Rows[0][9];
              imgwidth = Convert.ToDouble(imagewidth.ToString());*/

              // bc = Bsetting.code();
              /*if (flg == "1")
              {
                  btn_barcod.PerformClick();
              }
              else if (flg == "0")
              {
                  btn_Qrcode.PerformClick();
              }*/

              btn_barcod.PerformClick();
              this.reportViewer1.RefreshReport();
          }
    }
}
