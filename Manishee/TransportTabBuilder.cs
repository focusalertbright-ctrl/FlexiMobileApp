


using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Services.Description;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.AxHost;

namespace Manishee
{
    public class TransportTabBuilder
    {
        // Expose controls via properties to access them from your Form
        public TabPage EwayTabPage { get; private set; }
        public ComboBox cmb_TransportMode { get; private set; }
        public TextBox txt_Distance { get; private set; }
        public TextBox txt_Transporterame { get; private set; }
        public TextBox txt_TransporterId { get; private set; }
        public TextBox txt_TransDocNo { get; private set; }
        public DateTimePicker Dtp_TransDocDate { get; private set; }
        public TextBox txt_VehicleNo { get; private set; }

        

        public ComboBox cmb_subType { get; private set; }
        public ComboBox cmb_SubSupplyType { get; private set; }

        public ComboBox cmb_Doctype { get; private set; }

        public ComboBox cmb_ewbcanrea { get; private set; }

        public ComboBox cmb_eTransType { get; private set; }

        public TextBox txt_Remaingdistance { get; private set; }

        public TextBox txt_EWB_Validupto { get; private set; }

        public TextBox txt_TripSheetNo { get; private set; }

        public DateTimePicker Dtp_EWB_Gendt { get; private set; }

        public DateTimePicker Dtp_EWBCancel_dt { get; private set; }

        public DateTimePicker Dtp_EWBReject_dt { get; private set; }

        public DateTimePicker Dtp_TripSheet_Date { get; private set; }

        public TextBox txt_ewaybillno { get; private set; }

        public ComboBox cmb_claimrefund { get; private set; }

        public ComboBox cmb_exporttype { get; private set; }

        public TextBox txt_Port_Code { get; private set; }

        public TextBox txt_Shipping_BillNo { get; private set; }

        public DateTimePicker Dtp_Shipping_BillDate { get; private set; }

        public TextBox txt_Port_of_Loading { get; private set; }

        public TextBox txt_Destination { get; private set; }

        public TextBox txt_Mode_of_Shipment { get; private set; }



        public TabPage EinvoiceTabPage { get; private set; }
        public ComboBox cmb_einvtransType { get; private set; }

        public TextBox txt_IRN_Number { get; private set; }

        public TextBox txt_QR_Code { get; private set; }

        public TextBox txt_QRSigned_Code { get; private set; }

        public TextBox txt_Ack_No { get; private set; }

        public DateTimePicker Dtp_Ack_Date { get; private set; }

        public DateTimePicker Dtp_EinvoiceCancel_Dt { get; private set; }

        public ComboBox cmb_Einvoice_Reason { get; private set; }


        public Label lbl_despatchname;

        public Label lbl_despatchaddress1;

        public Label lbl_despatchaddress2;

        public Label lbl_despatchcity;

        public Label lbl_despatchpin;

        public Label lbl_despatchstate;

        public TextBox txt_despatchname { get; private set; }

        public TextBox txt_despatchaddress1 { get; private set; }

        public TextBox txt_despatchaddress2 { get; private set; }

        public ComboBox cmb_despatchcity { get; private set; }

        public TextBox txt_despatchpin { get; private set; }

        public ComboBox cmb_despatchstate { get; private set; }


        public TabPage EExportTabPage { get; private set; }

        /// <summary>
        /// Builds and inserts the Transport Details tab as the 5th page (Index 4) 
        /// with a blue background and a 2-column layout (X and Y axis layout).
        /// </summary>
        public void BuildTransportTab(TabControl targetTabControl)
        {
            // 1. Create the Tab Page
            EwayTabPage = new TabPage("E_Way Bill");
            EwayTabPage.BackColor = Color.FromArgb(61, 140, 240);

            // --- Define Fonts ---
            Font labelFont = new Font("Segoe UI", 9f, FontStyle.Bold);
            Font inputFont = new Font("Segoe UI", 9f, FontStyle.Regular);

            // --- Layout Configuration for 2 Columns ---
            int startXCol1 = 20;   // X position for Column 1
            int startXCol2 = 420;  // X position for Column 2 (Right side)
            int startXCol3 = 820;
            int startXCol4 = 1220;
            int startY = 10;       // Starting Y position
            int rowSpacing = 30;   // Vertical space between rows
            int labelWidth = 160;
            int controlWidth = 200;
            int maxRowsPerCol = 6;

            // Helper function to position items across 2 columns (4 fields per column max)
            Func<int, int> getX = (index) => index < 6 ? startXCol1 : (index < 12 ? startXCol2 : (index < 18 ? startXCol3 : startXCol4));
            Func<int, int> getY = (index) => startY + ((index % maxRowsPerCol) * rowSpacing);

            // --- Instantiate Controls ---

            // 1. Transport Mode (Col 1, Row 0)
            Label lbl_Mode = new Label() { Text = "Transport Mode:", Left = getX(0), Top = getY(0), Width = labelWidth, BackColor = Color.Transparent, ForeColor = Color.White, Font = labelFont };
            cmb_TransportMode = new ComboBox() { Left = getX(0) + labelWidth + 10, Top = getY(0), Width = controlWidth, DropDownStyle = ComboBoxStyle.DropDown,AutoCompleteMode= AutoCompleteMode.Suggest, AutoCompleteSource= AutoCompleteSource.ListItems,DropDownWidth=350, Font = inputFont };
            cmb_TransportMode.Items.AddRange(new string[] { "NA", "Road-Regular", "Rail", "Air", "Ship", "Road-ODC", "Ship-ODC" });
            cmb_TransportMode.SelectedIndex = 0;

            // 2. Distance (KM) (Col 1, Row 1)
            Label lbl_Distance = new Label() { Text = "Distance (KM):", Left = getX(1), Top = getY(1), Width = labelWidth, BackColor = Color.Transparent, ForeColor = Color.White, Font = labelFont };
            txt_Distance = new TextBox() { Left = getX(1) + labelWidth + 10, Top = getY(1), Width = controlWidth, Font = inputFont };
            txt_Distance.KeyPress += TxtDistance_KeyPress;

            // 3. Transporter ID (Col 1, Row 2)

            Label lbl_Transname = new Label() { Text = "Transp.Name:", Left = getX(2), Top = getY(2), Width = labelWidth, BackColor = Color.Transparent, ForeColor = Color.White, Font = labelFont };
            txt_Transporterame = new TextBox() { Left = getX(2) + labelWidth + 10, Top = getY(2), Width = controlWidth, Font = inputFont };


            Label lbl_TransId = new Label() { Text = "Transp.ID:", Left = getX(3), Top = getY(3), Width = labelWidth, BackColor = Color.Transparent, ForeColor = Color.White, Font = labelFont };
            txt_TransporterId = new TextBox() { Left = getX(3) + labelWidth + 10, Top = getY(3), Width = controlWidth, Font = inputFont };

            // 4. Transport Doc No (Col 1, Row 3)
            Label lbl_TransDocNo = new Label() { Text = "Transp.Doc No:", Left = getX(4), Top = getY(4), Width = labelWidth, BackColor = Color.Transparent, ForeColor = Color.White, Font = labelFont };
            txt_TransDocNo = new TextBox() { Left = getX(4) + labelWidth + 10, Top = getY(4), Width = controlWidth, Font = inputFont };

            // 5. Transport Doc Date (Col 2, Row 0)
            Label lbl_TransDocDate = new Label() { Text = "Transp.Doc Date:", Left = getX(5), Top = getY(5), Width = labelWidth, BackColor = Color.Transparent, ForeColor = Color.White, Font = labelFont };
            Dtp_TransDocDate = new DateTimePicker() { Left = getX(5) + labelWidth + 10, Top = getY(5), Width = controlWidth, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Font = inputFont };

            // 6. Vehicle Number (Col 2, Row 1)
            Label lbl_VehicleNo = new Label() { Text = "Vehicle Number:", Left = getX(6), Top = getY(6), Width = labelWidth, BackColor = Color.Transparent, ForeColor = Color.White, Font = labelFont };
            txt_VehicleNo = new TextBox() { Left = getX(6) + labelWidth + 10, Top = getY(6), Width = controlWidth, Font = inputFont };
            txt_VehicleNo.TextChanged += TxtVehicleNo_TextChanged;


            Label lbl_subType = new Label()
            {
                Text = "Supply Type:",
                Left = getX(7),
                Top = getY(7),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont
            };

            cmb_subType = new ComboBox()
            {
                Left = getX(7) + labelWidth + 10,
                Top = getY(7),
                Width = controlWidth,
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.Suggest,
                AutoCompleteSource = AutoCompleteSource.ListItems,
                DropDownWidth = 350,
                Font = inputFont
            };
            cmb_subType.Items.AddRange(new string[] { "Outward", "Inward" });
            cmb_subType.SelectedIndex = 0; // Default to Outward

            // 2. Supply Sub-Type Label & ComboBox
            Label lbl_SubSupplyType = new Label()
            {
                Text = "Sub Type:",
                Left = getX(8),
                Top = getY(8),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont
            };

            cmb_SubSupplyType = new ComboBox()
            {
                Left = getX(8) + labelWidth + 10,
                Top = getY(8),
                Width = controlWidth,
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.Suggest,
                AutoCompleteSource = AutoCompleteSource.ListItems,
                DropDownWidth = 350,
                Font = inputFont
            };
            cmb_SubSupplyType.Items.AddRange(new string[]
            {
            "Supply","Import","Export","Job Work","For Own Use","Job work Returns","Sales Return","Others","SKD/CKD/Lots","Line Sales","Recipient Not Known","Exhibition or Fairs"
            });
            cmb_SubSupplyType.SelectedIndex = 0;


            Label lbl_DocType = new Label()
            {
                Text = "Doc Type:",
                Left = getX(9),
                Top = getY(9),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont
            };

            cmb_Doctype = new ComboBox()
            {
                Left = getX(9) + labelWidth + 10,
                Top = getY(9),
                Width = controlWidth,
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.Suggest,
                AutoCompleteSource = AutoCompleteSource.ListItems,
                DropDownWidth = 350,
                Font = inputFont
            };
            cmb_Doctype.Items.AddRange(new string[]
            {
            "Tax Invoice","Bill of Supply","Bill of Entry","Challan","Credit Note","Others"
            });
            cmb_Doctype.SelectedIndex = 0;


            Label lbl_ewbcanrea = new Label()
            {
                Text = "Ewb Cancel Reason:",
                Left = getX(10),
                Top = getY(10),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont
            };

            cmb_ewbcanrea = new ComboBox()
            {
                Left = getX(10) + labelWidth + 10,
                Top = getY(10),
                Width = controlWidth,
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.Suggest,
                AutoCompleteSource = AutoCompleteSource.ListItems,
                DropDownWidth = 350,
                Font = inputFont
            };
            cmb_ewbcanrea.Items.AddRange(new string[]
            {
             "","U1-Due to Break Down","U2-Due to Transshipment","U3-Others","U4-First Time","C1-Duplicate","C2-Order Cancelled","C3-Data Entry mistake","C4-Others","E1-Natural Calamity","E2-Law and Order Situation","E3-Accident","E4-Transshipment","E5-Other"
            });
            cmb_ewbcanrea.SelectedIndex = 0;



            Label lbl_eTransType = new Label()
            {
                Text = "eTransType:",
                Left = getX(11),
                Top = getY(11),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont
            };

            cmb_eTransType = new ComboBox()
            {
                Left = getX(11) + labelWidth + 10,
                Top = getY(11),
                Width = controlWidth,
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.Suggest,
                AutoCompleteSource = AutoCompleteSource.ListItems,
                DropDownWidth = 350,
                Font = inputFont
            };
            cmb_eTransType.Items.AddRange(new string[]
            {
             "NA","OSUP–Outward Supply","OEXP–Outward Export","OJOB–Outward Job Work","OSCD–Outward SKD/CKD","ORNK–Outward Recipient Not Known","OFOU-Outward For Own Use","OEOF-Outward Exhibitions & Fairs","OLNS-Outward Line Sales","OOTH-Outward Others","ISUP-Inward Supply","IIMP-Inward Import","ISCD-Inward SKD/CKD","IJWR-Inward Job Work Returns","ISLR-Inward Sales Returns","IEOF-Inward Exhibitions & Fairs","IOTH-Inward Others"
            });
            cmb_eTransType.SelectedIndex = 0;



            Label lbl_Remaingdistance = new Label()
            {
                Text = "Remaing Distance",
                Left = getX(12),
                Top = getY(12),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont
            };
            txt_Remaingdistance = new TextBox() { Left = getX(12) + labelWidth + 10, Top = getY(12), Width = controlWidth, Font = inputFont };
            txt_Remaingdistance.KeyPress += TxtDistance_KeyPress;

            Label lbl_EWB_Gendt = new Label()
            {
                Text = "EWB Gendt",
                Left = getX(13),
                Top = getY(13),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont
            };
            Dtp_EWB_Gendt = new DateTimePicker() { Left = getX(13) + labelWidth + 10, Top = getY(13), Width = controlWidth, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Font = inputFont, Enabled = false };



            Label lbl_EWB_Validupto = new Label()
            {
                Text = "EWB Valid upto",
                Left = getX(14),
                Top = getY(14),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont
            };
            txt_EWB_Validupto = new TextBox() { Left = getX(14) + labelWidth + 10, Top = getY(14), Width = controlWidth, Font = inputFont, Enabled = false };
            

            Label lbl_EWBCancel_dt = new Label()
            {
                Text = "EWB Cancel dt",
                Left = getX(15),
                Top = getY(15),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont
            };
            Dtp_EWBCancel_dt = new DateTimePicker() { Left = getX(15) + labelWidth + 10, Top = getY(15), Width = controlWidth, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Font = inputFont };




            Label lbl_EWBReject_dt = new Label()
            {
                Text = "EWB Reject dt",
                Left = getX(16),
                Top = getY(16),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont
            };
            Dtp_EWBReject_dt = new DateTimePicker() { Left = getX(16) + labelWidth + 10, Top = getY(16), Width = controlWidth, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Font = inputFont };

            Label lbl_TripSheetNo = new Label()
            {
                Text = "Trip Sheet No",
                Left = getX(17),
                Top = getY(17),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont
            };
            txt_TripSheetNo = new TextBox() { Left = getX(17) + labelWidth + 10, Top = getY(17), Width = controlWidth, Font = inputFont };



            Label lbl_TripSheet_Date = new Label()
            {
                Text = "Trip Sheet Date",
                Left = getX(18),
                Top = getY(18),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont
            };
            Dtp_TripSheet_Date = new DateTimePicker() { Left = getX(18) + labelWidth + 10, Top = getY(18), Width = controlWidth, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Font = inputFont };


            Label lbl_ewaybillno = new Label()
            {
                Text = "E-Way Bill No",
                Left = getX(19),
                Top = getY(19),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont
            };
            txt_ewaybillno = new TextBox() { Left = getX(19) + labelWidth + 10, Top = getY(19), Width = controlWidth, Font = inputFont, Enabled = false };




            // Add controls to the Tab Page container
            EwayTabPage.Controls.AddRange(new Control[] {
                lbl_Mode, cmb_TransportMode,
                lbl_Distance, txt_Distance,
                lbl_Transname,txt_Transporterame,
                lbl_TransId, txt_TransporterId,
                lbl_TransDocNo, txt_TransDocNo,
                lbl_TransDocDate, Dtp_TransDocDate,
                lbl_VehicleNo, txt_VehicleNo,
                lbl_subType, cmb_subType,
                lbl_SubSupplyType, cmb_SubSupplyType,
                lbl_DocType, cmb_Doctype,
                lbl_ewbcanrea, cmb_ewbcanrea,
                lbl_eTransType, cmb_eTransType,
                lbl_Remaingdistance,txt_Remaingdistance,
                lbl_EWB_Gendt, Dtp_EWB_Gendt,
                lbl_EWB_Validupto, txt_EWB_Validupto,
                lbl_EWBCancel_dt, Dtp_EWBCancel_dt,
                lbl_EWBReject_dt,Dtp_EWBReject_dt,
                lbl_TripSheetNo,txt_TripSheetNo,
                lbl_TripSheet_Date,Dtp_TripSheet_Date,
                lbl_ewaybillno,txt_ewaybillno


            });

            // Safely insert as the 5th tab (Index 4) if 4 or more tabs already exist
            if (targetTabControl.TabPages.Count >= 4)
            {
                targetTabControl.TabPages.Insert(4, EwayTabPage);
            }
            else
            {
                targetTabControl.TabPages.Add(EwayTabPage);
            }
        }

        // --- Validation & Formatting Event Handlers ---

        private void TxtDistance_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtVehicleNo_TextChanged(object sender, EventArgs e)
        {
            int selectionStart = txt_VehicleNo.SelectionStart;
            txt_VehicleNo.Text = txt_VehicleNo.Text.ToUpper();
            txt_VehicleNo.SelectionStart = selectionStart;
        }



        public void BuildEinvoiceTab(TabControl targetTabControl)
        {
            // 1. Create the Tab Page
            EinvoiceTabPage = new TabPage("E-Invoice");
            EinvoiceTabPage.BackColor = Color.FromArgb(61, 140, 240);

            // --- Define Fonts ---
            Font labelFont = new Font("Segoe UI", 9f, FontStyle.Bold);
            Font inputFont = new Font("Segoe UI", 9f, FontStyle.Regular);

            // --- Layout Configuration for 2 Columns ---
            int startXCol1 = 20;   // X position for Column 1
            int startXCol2 = 420;  // X position for Column 2 (Right side)
            int startXCol3 = 820;
            int startY = 10;       // Starting Y position
            int rowSpacing = 30;   // Vertical space between rows
            int labelWidth = 160;
            int controlWidth = 200;
            int maxRowsPerCol = 6;
            // Helper function to position items across 2 columns (4 fields per column max)
            Func<int, int> getX = (index) => index < 6 ? startXCol1 : (index < 12 ? startXCol2 : startXCol3);
            
            Func<int, int> getY = (index) => startY + ((index % maxRowsPerCol) * rowSpacing);

            // --- Instantiate Controls ---



            Label lbl_einvtransType = new Label()
            {
                Text = "Transaction Type",
                Left = getX(0),
                Top = getY(0),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont
            };

            cmb_einvtransType = new ComboBox()
            {
                Left = getX(0) + labelWidth + 10,
                Top = getY(0),
                Width = controlWidth,
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.Suggest,
                AutoCompleteSource = AutoCompleteSource.ListItems,
                DropDownWidth = 350,
                Font = inputFont
            };
            cmb_einvtransType.Items.AddRange(new string[] { "", "Regular", "Bill to Shipto", "Bill From Ship From", "Combination 2 and 3" });
            cmb_einvtransType.SelectedIndex = 0;
            cmb_einvtransType.SelectedIndexChanged += new EventHandler(cmb_SupTyp_SelectedIndexChanged);
            



            Label lbl_IRN_Number = new Label() { Text = "IRN Number", Left = getX(1), Top = getY(1), Width = labelWidth, BackColor = Color.Transparent, ForeColor = Color.White, Font = labelFont };
            txt_IRN_Number = new TextBox() { Left = getX(1) + labelWidth + 10, Top = getY(1), Width = controlWidth, Font = inputFont,Enabled=false };


            Label lbl_QR_Code = new Label() { Text = "QR Code", Left = getX(2), Top = getY(2), Width = labelWidth, BackColor = Color.Transparent, ForeColor = Color.White, Font = labelFont };
            txt_QR_Code = new TextBox() { Left = getX(2) + labelWidth + 10, Top = getY(2), Width = controlWidth, Font = inputFont, Enabled = false };

            Label lbl_QRSigned_Code = new Label() { Text = "QR Signed Code", Left = getX(3), Top = getY(3), Width = labelWidth, BackColor = Color.Transparent, ForeColor = Color.White, Font = labelFont };
            txt_QRSigned_Code = new TextBox() { Left = getX(3) + labelWidth + 10, Top = getY(3), Width = controlWidth, Font = inputFont, Enabled = false };


            

            Label lbl_Ack_No = new Label() { Text = "Ack No", Left = getX(4), Top = getY(4), Width = labelWidth, BackColor = Color.Transparent, ForeColor = Color.White, Font = labelFont };
            txt_Ack_No = new TextBox() { Left = getX(4) + labelWidth + 10, Top = getY(4), Width = controlWidth, Font = inputFont, Enabled = false };


            Label lbl_Ack_Date = new Label() { Text = "Ack Date", Left = getX(5), Top = getY(5), Width = labelWidth, BackColor = Color.Transparent, ForeColor = Color.White, Font = labelFont };
            Dtp_Ack_Date = new DateTimePicker() { Left = getX(5) + labelWidth + 10, Top = getY(5), Width = controlWidth, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Font = inputFont, Enabled = false };


            Label lbl_EinvoiceCancel_Dt = new Label() { Text = "Einvoice Cancel Dt", Left = getX(6), Top = getY(6), Width = labelWidth, BackColor = Color.Transparent, ForeColor = Color.White, Font = labelFont };
            Dtp_EinvoiceCancel_Dt = new DateTimePicker() { Left = getX(6) + labelWidth + 10, Top = getY(6), Width = controlWidth, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Font = inputFont };


            


            Label lbl_Einvoice_Reason = new Label()
            {
                Text = "Einvoice Reason",
                Left = getX(7),
                Top = getY(7),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont
            };

            cmb_Einvoice_Reason = new ComboBox()
            {
                Left = getX(7) + labelWidth + 10,
                Top = getY(7),
                Width = controlWidth,
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.Suggest,
                AutoCompleteSource = AutoCompleteSource.ListItems,
                DropDownWidth = 350,
                Font = inputFont
            };
            cmb_Einvoice_Reason.Items.AddRange(new string[] { "", "Duplicate", "Data Entry Mistake" });
            cmb_Einvoice_Reason.SelectedIndex = 0;



            lbl_despatchname = new Label()
            {
                Text = "Despatch name",
                Left = getX(8),
                Top = getY(8),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont,
                Visible = false

            };

            txt_despatchname = new TextBox() { Left = getX(8) + labelWidth + 10, Top = getY(8), Width = controlWidth, Font = inputFont,
                Visible = false
            };

            String[] myLines = new string[] { "" };

            lbl_despatchaddress1 = new Label()
            {
                Text = "Despatch address1",
                Left = getX(9),
                Top = getY(9),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont,
                Visible = false
            };

            txt_despatchaddress1 = new TextBox() { Left = getX(9) + labelWidth + 10, Top = getY(9), Width = controlWidth, Height = 81, Multiline = true, Font = inputFont, Lines = myLines, AcceptsReturn = true,
                Visible = false
            };


            lbl_despatchaddress2 = new Label()
            {
                Text = "Despatch address2",
                Left = getX(12),
                Top = getY(12),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont,
                Visible = false
            };

            txt_despatchaddress2 = new TextBox() { Left = getX(12) + labelWidth + 10, Top = getY(12), Width = controlWidth, Height = 81, Multiline = true, Font = inputFont, Lines = myLines, AcceptsReturn = true,
                Visible = false
            };

            

            lbl_despatchcity = new Label()
            {
                Text = "Despatch city",
                Left = getX(15),
                Top = getY(15),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont,
                Visible = false
            };

            cmb_despatchcity = new ComboBox()
            {
                Left = getX(15) + labelWidth + 10,
                Top = getY(15),
                Width = controlWidth,
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.Suggest,
                AutoCompleteSource = AutoCompleteSource.ListItems,
                DropDownWidth = 350,
                Font = inputFont,
                Visible = false
            };


            lbl_despatchpin = new Label()
            {
                Text = "Despatch pin",
                Left = getX(16),
                Top = getY(16),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont,
                Visible = false
            };

            txt_despatchpin = new TextBox() { Left = getX(16) + labelWidth + 10, Top = getY(16), Width = controlWidth, Font = inputFont,
                Visible = false
            };
            txt_despatchpin.KeyPress += TxtDistance_KeyPress;



            lbl_despatchstate = new Label()
            {
                Text = "Despatch state",
                Left = getX(17),
                Top = getY(17),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont,
                Visible = false
            };

            cmb_despatchstate = new ComboBox()
            {
                Left = getX(17) + labelWidth + 10,
                Top = getY(17),
                Width = controlWidth,
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.Suggest,
                AutoCompleteSource = AutoCompleteSource.ListItems,
                DropDownWidth = 350,
                Font = inputFont,
                Visible = false
            };


            // Add controls to the Tab Page container
            EinvoiceTabPage.Controls.AddRange(new Control[] {

                lbl_einvtransType, cmb_einvtransType,
                lbl_IRN_Number, txt_IRN_Number,
                lbl_QR_Code, txt_QR_Code,
                lbl_QRSigned_Code, txt_QRSigned_Code,
                lbl_Ack_No, txt_Ack_No,
                lbl_Ack_Date, Dtp_Ack_Date,
                lbl_EinvoiceCancel_Dt, Dtp_EinvoiceCancel_Dt,
                lbl_Einvoice_Reason, cmb_Einvoice_Reason,
                lbl_despatchname,txt_despatchname,
                lbl_despatchaddress1,txt_despatchaddress1,
                lbl_despatchaddress2,txt_despatchaddress2,
                lbl_despatchcity,cmb_despatchcity,
                lbl_despatchpin,txt_despatchpin,
                lbl_despatchstate,cmb_despatchstate

            });

            // Safely insert as the 5th tab (Index 4) if 4 or more tabs already exist
            if (targetTabControl.TabPages.Count >= 5)
            {
                targetTabControl.TabPages.Insert(5, EinvoiceTabPage);
            }
            else
            {
                targetTabControl.TabPages.Add(EinvoiceTabPage);
            }
        }






        public void BuildTransportTabExport(TabControl targetTabControl)
        {
            // 1. Create the Tab Page
            EExportTabPage = new TabPage("Export");
            EExportTabPage.BackColor = Color.FromArgb(61, 140, 240);

            // --- Define Fonts ---
            Font labelFont = new Font("Segoe UI", 9f, FontStyle.Bold);
            Font inputFont = new Font("Segoe UI", 9f, FontStyle.Regular);

            // --- Layout Configuration for 2 Columns ---
            int startXCol1 = 20;   // X position for Column 1
            int startXCol2 = 420;  // X position for Column 2 (Right side)
            int startXCol3 = 820;
            int startXCol4 = 1220;
            int startY = 10;       // Starting Y position
            int rowSpacing = 30;   // Vertical space between rows
            int labelWidth = 160;
            int controlWidth = 200;
            int maxRowsPerCol = 6;

            // Helper function to position items across 2 columns (4 fields per column max)
            Func<int, int> getX = (index) => index < 6 ? startXCol1 : (index < 12 ? startXCol2 : (index < 18 ? startXCol3 : startXCol4));
            Func<int, int> getY = (index) => startY + ((index % maxRowsPerCol) * rowSpacing);



            Label lbl_claimrefund = new Label()
            {
                Text = "Claim Refund",
                Left = getX(0),
                Top = getY(0),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont
            };

            cmb_claimrefund = new ComboBox()
            {
                Left = getX(0) + labelWidth + 10,
                Top = getY(0),
                Width = controlWidth,
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.Suggest,
                AutoCompleteSource = AutoCompleteSource.ListItems,
                DropDownWidth = 350,
                Font = inputFont
            };
            cmb_claimrefund.Items.AddRange(new string[]
            {
            "No", "Yes"
            });
            cmb_claimrefund.SelectedIndex = 0;


            Label lbl_exporttype = new Label()
            {
                Text = "Export Type",
                Left = getX(1),
                Top = getY(1),
                Width = labelWidth,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = labelFont
            };

            cmb_exporttype = new ComboBox()
            {
                Left = getX(1) + labelWidth + 10,
                Top = getY(1),
                Width = controlWidth,
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.Suggest,
                AutoCompleteSource = AutoCompleteSource.ListItems,
                DropDownWidth = 350,
                Font = inputFont
            };
            cmb_exporttype.Items.AddRange(new string[]
            {
            "WPAY","WOPAY","SEWP","SEWOP","DE"
            });
            cmb_exporttype.SelectedIndex = 0;


            Label lbl_Port_Code = new Label() { Text = "Port Code", Left = getX(2), Top = getY(2), Width = labelWidth, BackColor = Color.Transparent, ForeColor = Color.White, Font = labelFont};
            txt_Port_Code = new TextBox() { Left = getX(2) + labelWidth + 10, Top = getY(2), Width = controlWidth, Font = inputFont
            };


            Label lbl_Shipping_BillNo = new Label() { Text = "Shipping Bill No", Left = getX(3), Top = getY(3), Width = labelWidth, BackColor = Color.Transparent, ForeColor = Color.White, Font = labelFont };
            txt_Shipping_BillNo = new TextBox() { Left = getX(3) + labelWidth + 10, Top = getY(3), Width = controlWidth, Font = inputFont
            };


            Label lbl_Shipping_BillDate = new Label() { Text = "Shipping Bill Date", Left = getX(4), Top = getY(4), Width = labelWidth, BackColor = Color.Transparent, ForeColor = Color.White, Font = labelFont };
            Dtp_Shipping_BillDate = new DateTimePicker() { Left = getX(4) + labelWidth + 10, Top = getY(4), Width = controlWidth, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Font = inputFont
            };


            Label lbl_Port_of_Loading = new Label() { Text = "Port of Loading", Left = getX(5), Top = getY(5), Width = labelWidth, BackColor = Color.Transparent, ForeColor = Color.White, Font = labelFont };
            txt_Port_of_Loading = new TextBox() { Left = getX(5) + labelWidth + 10, Top = getY(5), Width = controlWidth, Font = inputFont
            };


            Label lbl_Destination = new Label() { Text = "Destination", Left = getX(6), Top = getY(6), Width = labelWidth, BackColor = Color.Transparent, ForeColor = Color.White, Font = labelFont };
            txt_Destination = new TextBox() { Left = getX(6) + labelWidth + 10, Top = getY(6), Width = controlWidth, Font = inputFont
            };


            Label lbl_Mode_of_Shipment = new Label() { Text = "Mode of Shipment", Left = getX(7), Top = getY(7), Width = labelWidth, BackColor = Color.Transparent, ForeColor = Color.White, Font = labelFont };
            txt_Mode_of_Shipment = new TextBox() { Left = getX(7) + labelWidth + 10, Top = getY(7), Width = controlWidth, Font = inputFont
            };



            // Add controls to the Tab Page container
            EExportTabPage.Controls.AddRange(new Control[] {
                
                lbl_claimrefund, cmb_claimrefund,
                lbl_exporttype, cmb_exporttype,
                lbl_Port_Code, txt_Port_Code,
                lbl_Shipping_BillNo, txt_Shipping_BillNo,
                lbl_Shipping_BillDate, Dtp_Shipping_BillDate,
                lbl_Port_of_Loading, txt_Port_of_Loading,
                lbl_Destination, txt_Destination,
                lbl_Mode_of_Shipment, txt_Mode_of_Shipment

            });

            // Safely insert as the 5th tab (Index 4) if 4 or more tabs already exist
            if (targetTabControl.TabPages.Count >= 6)
            {
                targetTabControl.TabPages.Insert(6, EExportTabPage);
            }
            else
            {
                targetTabControl.TabPages.Add(EExportTabPage);
            }
        }


        private void ToggleDespatchFields(bool isVisible)
        {
            // Make sure to include all your dispatch controls here
            lbl_despatchname.Visible = isVisible;
            txt_despatchname.Visible = isVisible;

            lbl_despatchaddress1.Visible = isVisible;
            txt_despatchaddress1.Visible = isVisible;

            lbl_despatchaddress2.Visible = isVisible;
            txt_despatchaddress2.Visible = isVisible;

            lbl_despatchcity.Visible = isVisible;
            cmb_despatchcity.Visible = isVisible;

            lbl_despatchpin.Visible = isVisible;
            txt_despatchpin.Visible = isVisible;

            lbl_despatchstate.Visible = isVisible;
            cmb_despatchstate.Visible = isVisible; 
        }

        private void cmb_SupTyp_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedType = cmb_einvtransType.SelectedItem?.ToString() ?? string.Empty;

           
            if (selectedType == "Bill From Ship From")
            {
                ToggleDespatchFields(true);  
            }
            else
            {
                ToggleDespatchFields(false); 
            }
        }





        public int ShowOptionSelectionDialog(Form parentForm)
        {
            int selectedIndex = -1;

            // Create the dialog form programmatically on the fly
            using (Form popupForm = new Form())
            {
                popupForm.Text = "Select Option";
                popupForm.Size = new Size(330, 210);
                popupForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                popupForm.MaximizeBox = false;
                popupForm.MinimizeBox = false;
                popupForm.StartPosition = FormStartPosition.CenterParent;

                // 1. Label
                Label lblTitle = new Label();
                lblTitle.Text = "Select Generation Option:";
                lblTitle.Location = new Point(20, 20);
                lblTitle.Size = new Size(260, 20);
                lblTitle.Font = new Font(popupForm.Font, FontStyle.Bold);

                // 2. ComboBox
                ComboBox cmbOptions = new ComboBox();
                cmbOptions.Location = new Point(20, 50);
                cmbOptions.Size = new Size(260, 25);
                cmbOptions.DropDownStyle = ComboBoxStyle.DropDownList;
                cmbOptions.Items.AddRange(new object[] { "None", "e-Invoice", "e-Way Bill", "Both" });
                cmbOptions.SelectedIndex = 0;

                // 3. Continue Button
                Button btnContinue = new Button();
                btnContinue.Text = "Continue";
                btnContinue.Location = new Point(20, 105);
                btnContinue.Size = new Size(120, 30);
                btnContinue.DialogResult = DialogResult.OK;
                btnContinue.Click += (s, e) => {
                    selectedIndex = cmbOptions.SelectedIndex;
                };

                // 4. Cancel Button
                Button btnCancel = new Button();
                btnCancel.Text = "Cancel";
                btnCancel.Location = new Point(160, 105);
                btnCancel.Size = new Size(120, 30);
                btnCancel.DialogResult = DialogResult.Cancel;

                // Add controls to popup form
                popupForm.Controls.Add(lblTitle);
                popupForm.Controls.Add(cmbOptions);
                popupForm.Controls.Add(btnContinue);
                popupForm.Controls.Add(btnCancel);

                popupForm.AcceptButton = btnContinue;
                popupForm.CancelButton = btnCancel;

                // Show as a modal dialog centered over your main/sub form
                DialogResult result = popupForm.ShowDialog(parentForm);

                if (result == DialogResult.OK)
                {
                    return selectedIndex;
                }
            }

            return -1; // Default if cancelled
        }








    }
}