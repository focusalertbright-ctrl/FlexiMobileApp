using System.Data;
using Dapper;
using Manishee.Data.Connections;
using Manishee.Domain.Gst;
using Manishee.Domain.Masters;

namespace Manishee.Data.Gst;

/// <summary>GST menu: GST Configuration (Igstconfiguration) and GST Offline Filling (Igstoffline).</summary>
public interface IGstRepository
{
    /// <summary>fl_gstconfiguration row of the company (getconfigname: by the company's name), or null when none is saved.</summary>
    Task<GstConfiguration?> ConfigurationAsync(CancellationToken ct = default);

    /// <summary>Getloadd / stateload / taxpayerload: the company's GST details (fl_companydetails, fstatus 1).</summary>
    Task<GstCompanyDetails?> CompanyDetailsAsync(CancellationToken ct = default);

    /// <summary>
    /// InsertGstConfiguration (a new row: the company details as given) or an update of the form's fields; the stored
    /// company details are kept and only state and taxpayer type are re-read from the company (btn_save_Click). Empty
    /// passwords keep the stored ones.
    /// </summary>
    Task SaveConfigurationAsync(int id, GstCompanyDetails company, GstConfigurationInput input, CancellationToken ct = default);

    Task<IReadOnlyList<GstVoucherMapping>> MappingsAsync(CancellationToken ct = default);
    Task<GstVoucherMapping?> MappingAsync(int id, CancellationToken ct = default);

    /// <summary>LoadVoucherType: fl_vouchertypes by name.</summary>
    Task<IReadOnlyList<LookupItem>> VoucherTypesAsync(CancellationToken ct = default);

    /// <summary>Countgetlistview: another mapping of the voucher type has this business type.</summary>
    Task<bool> MappingExistsAsync(int voucherType, string businessType, int id, CancellationToken ct = default);

    /// <summary>Insertgstvouchertype / Updategstvouchertype.</summary>
    Task<int> SaveMappingAsync(int id, int voucherType, string businessType, string natureOfDocument, CancellationToken ct = default);
    Task<bool> DeleteMappingAsync(int id, CancellationToken ct = default);

    /// <summary>fl_gstconfiguration.fgstin of row 1 (the export file name).</summary>
    Task<string> ConfiguredGstinAsync(CancellationToken ct = default);

    /// <summary>Igstoffline.exceltable: a sheet's rows (columns in the template's order) for a month's sales invoices.</summary>
    Task<IReadOnlyList<object?[]>> OfflineRowsAsync(int sheet, int month, int year, CancellationToken ct = default);
}

public sealed class GstRepository(ICompanyConnectionFactory connections) : IGstRepository
{
    public async Task<GstConfiguration?> ConfigurationAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var name = await conn.ExecuteScalarAsync<string?>(new CommandDefinition("SELECT TOP 1 fname FROM fl_companydetails WHERE fmasterid = 1", cancellationToken: ct));
        var r = (IDictionary<string, object?>?)await conn.QueryFirstOrDefaultAsync(new CommandDefinition("""
            SELECT g.*, ISNULL(s.fname, '') AS _state, ISNULL(t.name, '') AS _taxpayer
            FROM fl_gstconfiguration g
            LEFT JOIN fl_state s ON s.fmasterid = g.fstate
            LEFT JOIN flview_taxpayermastersearch t ON t.id = g.ftaxpayertype
            WHERE g.fname = @Name ORDER BY g.fmasterid
            """, new { Name = name ?? "" }, cancellationToken: ct));
        if (r is null)
            return null;
        string S(string k) => r.TryGetValue(k, out var v) && v is not null and not DBNull ? Convert.ToString(v)?.Trim() ?? "" : "";
        int I(string k) => r.TryGetValue(k, out var v) && v is not null and not DBNull ? Convert.ToInt32(v) : 0;
        double F(string k) => r.TryGetValue(k, out var v) && v is not null and not DBNull ? Convert.ToDouble(v) : 0;
        DateTime? D(string k) => r.TryGetValue(k, out var v) && v is DateTime d ? d : null;
        var company = new GstCompanyDetails(S("fname"), S("fgstin"), D("fgstdate"), S("_state"), I("fstate"), S("fpin"), F("faggregate1"), S("fpan"), S("_taxpayer"), I("ftaxpayertype"));
        var applyFrom = D("fdateapplyfrom") ?? DateTime.Today;
        var input = new GstConfigurationInput
        {
            LegalName = S("flegalname"), BankName = S("fbankname"), Branch = S("fbranch"), AccountNo = S("faccountno"), BranchIfsc = S("fbranchifsc"),
            ContactPerson = S("fcontactperson"), Mobile = S("fmobileno"), Phone = S("fphoneno"), Address1 = S("faddress1"), Address2 = S("faddress2"),
            City = S("fcity"), District = S("fdistrict"), Email = S("femail"),
            NoInvoiceValidationInCnDn = I("finvoiceno") == 1, VoucherValidation = I("fgstvoucher") == 1, ValidateGstinInAccounts = I("faccountmaster") == 1,
            CnDnDelinking = I("fcol1") == 1, ApplyFrom = new DateTime(applyFrom.Year, applyFrom.Month, 1), EInvoiceHsn = I("feinvoicehsn") == 1,
            B2cQrCode = I("fqrcode") == 1, EWayBillActive = I("fcol2") == 1, EWayBillUser = S("fcol11"), EInvoiceActive = I("fcol3") == 1, EInvoiceUser = S("fcol13")
        };
        return new GstConfiguration(I("fmasterid"), company, input, S("fcol12").Length > 0, S("fcol14").Length > 0);
    }

    public async Task<GstCompanyDetails?> CompanyDetailsAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.QueryFirstOrDefaultAsync<GstCompanyDetails>(new CommandDefinition("""
            SELECT LTRIM(RTRIM(ISNULL(c.fname, ''))) AS Name, LTRIM(RTRIM(ISNULL(c.fgstin, ''))) AS Gstin, CAST(c.fgstindate AS datetime) AS GstDate,
                   ISNULL(s.fname, '') AS State, ISNULL(c.fstate, 0) AS StateId, LTRIM(RTRIM(ISNULL(c.fpin, ''))) AS Pin, ISNULL(c.fTurnover, 0) AS Turnover,
                   LTRIM(RTRIM(ISNULL(c.fpan, ''))) AS Pan, ISNULL(t.name, '') AS Taxpayer, ISNULL(c.ftaxpayertype, 0) AS TaxpayerId
            FROM fl_companydetails c
            LEFT JOIN fl_state s ON s.fmasterid = c.fstate
            LEFT JOIN flview_taxpayermastersearch t ON t.id = c.ftaxpayertype
            WHERE c.fstatus = 1 ORDER BY c.fmasterid
            """, cancellationToken: ct));
    }

    public async Task SaveConfigurationAsync(int id, GstCompanyDetails company, GstConfigurationInput input, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        string T(string? s) => s?.Trim() ?? "";
        var args = new DynamicParameters();
        args.Add("@flegalname", T(input.LegalName)); args.Add("@fbankname", T(input.BankName)); args.Add("@fbranch", T(input.Branch));
        args.Add("@faccountno", T(input.AccountNo)); args.Add("@fbranchifsc", T(input.BranchIfsc));
        args.Add("@finvoiceno", input.NoInvoiceValidationInCnDn ? 1 : 0); args.Add("@fgstvoucher", input.VoucherValidation ? 1 : 0);
        args.Add("@faccountmaster", input.ValidateGstinInAccounts ? 1 : 0); args.Add("@fdateapplyfrom", input.ApplyFrom, DbType.DateTime);
        args.Add("@feinvoicehsn", input.EInvoiceHsn ? 1 : 0); args.Add("@fqrcode", input.B2cQrCode ? 1 : 0);
        args.Add("@fcontactperson", T(input.ContactPerson)); args.Add("@fmobileno", T(input.Mobile)); args.Add("@fphoneno", T(input.Phone));
        args.Add("@faddress1", T(input.Address1)); args.Add("@faddress2", T(input.Address2)); args.Add("@fcity", T(input.City));
        args.Add("@fdistrict", T(input.District)); args.Add("@femail", T(input.Email));
        args.Add("@fcol1", input.CnDnDelinking ? 1 : 0); args.Add("@fcol2", input.EWayBillActive ? 1 : 0); args.Add("@fcol3", input.EInvoiceActive ? 1 : 0);
        // Not active: the desktop saves the user and password empty (fcol11-14 stay "").
        args.Add("@fcol11", input.EWayBillActive ? T(input.EWayBillUser) : ""); args.Add("@fcol13", input.EInvoiceActive ? T(input.EInvoiceUser) : "");
        args.Add("@fcol12", input.EWayBillActive ? input.EWayBillPassword ?? "" : ""); args.Add("@fcol14", input.EInvoiceActive ? input.EInvoicePassword ?? "" : "");
        args.Add("@KeepEWay", input.EWayBillActive && string.IsNullOrEmpty(input.EWayBillPassword));
        args.Add("@KeepEInvoice", input.EInvoiceActive && string.IsNullOrEmpty(input.EInvoicePassword));
        args.Add("@fstate", company.StateId); args.Add("@ftaxpayertype", company.TaxpayerId);
        if (id > 0)
        {
            args.Add("@Id", id);
            await conn.ExecuteAsync(new CommandDefinition("""
                UPDATE fl_gstconfiguration SET flegalname = @flegalname, fstate = @fstate, ftaxpayertype = @ftaxpayertype, fbankname = @fbankname,
                    fbranch = @fbranch, faccountno = @faccountno, fbranchifsc = @fbranchifsc, finvoiceno = @finvoiceno, fgstvoucher = @fgstvoucher,
                    faccountmaster = @faccountmaster, fdateapplyfrom = @fdateapplyfrom, feinvoicehsn = @feinvoicehsn, fqrcode = @fqrcode,
                    fcontactperson = @fcontactperson, fmobileno = @fmobileno, fphoneno = @fphoneno, faddress1 = @faddress1, faddress2 = @faddress2,
                    fcity = @fcity, fdistrict = @fdistrict, femail = @femail, fcol1 = @fcol1, fcol2 = @fcol2, fcol3 = @fcol3,
                    fcol11 = @fcol11, fcol12 = CASE WHEN @KeepEWay = 1 THEN fcol12 ELSE @fcol12 END,
                    fcol13 = @fcol13, fcol14 = CASE WHEN @KeepEInvoice = 1 THEN fcol14 ELSE @fcol14 END
                WHERE fmasterid = @Id
                """, args, cancellationToken: ct));
            return;
        }
        // A new configuration (frm_gstconfiguration_Load with none saved): InsertGstConfiguration with the company's details.
        // Its parameters are the update's minus the Keep flags, plus the company columns and the unused fcol4-10 / 15-30.
        var sp = new DynamicParameters();
        foreach (var name in args.ParameterNames.Where(n => n is not ("KeepEWay" or "KeepEInvoice")))
            sp.Add("@" + name, ((SqlMapper.IParameterLookup)args)[name]);
        sp.Add("@fmasid", 0); sp.Add("@fname", company.Name); sp.Add("@fgstin", company.Gstin);
        sp.Add("@fgstdate", company.GstDate ?? DateTime.Today, DbType.DateTime); sp.Add("@ftin", "");
        sp.Add("@fpin", company.Pin); sp.Add("@faggregate1", company.Turnover); sp.Add("@fpan", company.Pan);
        sp.Add("@fcol4", 0); sp.Add("@fcol5", 0);
        foreach (var n in Enumerable.Range(6, 5).Concat(Enumerable.Range(15, 6))) sp.Add($"@fcol{n}", "");
        foreach (var n in Enumerable.Range(21, 10)) sp.Add($"@fcol{n}", 0d);
        sp.Add("@fmasterid", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync(new CommandDefinition("dbo.InsertGstConfiguration", sp, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<GstVoucherMapping>> MappingsAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<GstVoucherMapping>(new CommandDefinition(MappingSql + " WHERE g.fmasterid <> 0 ORDER BY g.fmasterid", cancellationToken: ct))).AsList();
    }

    public async Task<GstVoucherMapping?> MappingAsync(int id, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<GstVoucherMapping>(new CommandDefinition(MappingSql + " WHERE g.fmasterid = @Id AND g.fmasterid <> 0", new { Id = id }, cancellationToken: ct));
    }

    private const string MappingSql = """
        SELECT g.fmasterid AS Id, g.fvouchertype AS VoucherType, ISNULL((SELECT TOP 1 v.fvouchername FROM fl_vouchertypes v WHERE v.fvouchertype = g.fvouchertype), '') AS VoucherName,
               ISNULL(g.fbusinesstype, '') AS BusinessType, ISNULL(g.fnatureofdoc, '') AS NatureOfDocument
        FROM fl_gstvouchertype g
        """;

    public async Task<IReadOnlyList<LookupItem>> VoucherTypesAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.QueryAsync<LookupItem>(new CommandDefinition(
            "SELECT fvouchertype AS Id, fvouchername AS Name FROM fl_vouchertypes WHERE fvouchertype <> 0 ORDER BY fvouchername", cancellationToken: ct))).AsList();
    }

    public async Task<bool> MappingExistsAsync(int voucherType, string businessType, int id, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "SELECT COUNT(*) FROM fl_gstvouchertype WHERE fvouchertype = @V AND fbusinesstype = @B AND fmasterid <> @Id",
            new { V = voucherType, B = businessType, Id = id }, cancellationToken: ct)) > 0;
    }

    public async Task<int> SaveMappingAsync(int id, int voucherType, string businessType, string natureOfDocument, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        var p = new DynamicParameters();
        p.Add("@fvouchertype", voucherType); p.Add("@fbusinesstype", businessType); p.Add("@fnatureofdoc", natureOfDocument);
        for (var i = 1; i <= 5; i++) p.Add($"@fcol{i}", 0);
        for (var i = 6; i <= 10; i++) p.Add($"@fcol{i}", "");
        for (var i = 11; i <= 15; i++) p.Add($"@fcol{i}", 0d);
        if (id > 0)
        {
            p.Add("@fmasterid", id);
            p.Add("@status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            await conn.ExecuteAsync(new CommandDefinition("dbo.Updategstvouchertype", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
            return id;
        }
        p.Add("@fmasterid", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync(new CommandDefinition("dbo.Insertgstvouchertype", p, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return p.Get<int?>("@fmasterid") ?? 0;
    }

    public async Task<bool> DeleteMappingAsync(int id, CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return await conn.ExecuteAsync(new CommandDefinition("DELETE FROM fl_gstvouchertype WHERE fmasterid = @Id AND fmasterid <> 0", new { Id = id }, cancellationToken: ct)) > 0;
    }

    public async Task<string> ConfiguredGstinAsync(CancellationToken ct = default)
    {
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        return (await conn.ExecuteScalarAsync<string?>(new CommandDefinition("SELECT fgstin FROM fl_gstconfiguration WHERE fmasterid = 1", cancellationToken: ct)))?.Trim() ?? "";
    }

    public async Task<IReadOnlyList<object?[]>> OfflineRowsAsync(int sheet, int month, int year, CancellationToken ct = default)
    {
        if (!OfflineSql.TryGetValue(sheet, out var sql))
            return [];
        await using var conn = await connections.OpenCompanyConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.CommandTimeout = 300;
        void Add(string name, int value) { var p = cmd.CreateParameter(); p.ParameterName = name; p.Value = value; cmd.Parameters.Add(p); }
        Add("@Month", month);
        Add("@Year", year);
        var rows = new List<object?[]>();
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            var values = new object?[reader.FieldCount];
            reader.GetValues(values!);
            rows.Add(values.Select(v => v is DBNull ? null : v).ToArray());
        }
        return rows;
    }

    /// <summary>Igstoffline.exceltable's queries (sales invoices, fvchindex 3000) by sheet, month and year as parameters.</summary>
    private static readonly IReadOnlyDictionary<int, string> OfflineSql = new Dictionary<int, string>
    {
        // b2b,sez,de: B2B customers or SEZ taxpayers, per invoice and tax. Reverse charge and taxpayer come from the rows themselves
        // (fl_data.freservflag / ftaxpayer): the desktop reads them from flview_datareport, which not every company's view has.
        [2] = """
            select (select fGSTIN from fl_customermaster where fmasterid=max(flview_datareport.fdebitacc1)) as 'GSTIN/UIN of Recipient',
                (select fname from fl_customermaster where fmasterid=max(flview_datareport.fdebitacc1)) as 'Receiver Name', max(InvoiceNo) as 'Invoice Number',
                max(Date) As 'Invoice date', min(fscreenvalue16)-min(fscreenvalue15) As 'Invoice Value', max(fdebitaccstate) As 'Place Of Supply',
                max(dd.ReverseCharge) as 'Reverse Charge', '' as 'Applicable % of Tax Rate',
                (select fname from fl_businesstype where fmasterid=max(fl_customermaster.fbusinesstype)) as 'Invoice Type', '' as 'E-Commerce GSTIN',
                max(fcgstper)+max(fsgstper)+max(figstper) as 'Rate', sum(ftaxableval) as 'Taxable Value', max(fcessval) as 'Cess Amount'
            from flview_datareport inner join fl_customermaster on flview_datareport.fdebitacc1=fl_customermaster.fmasterid
                outer apply (select d.freservflag as ReverseCharge, d.ftaxpayer as Taxpayer from fl_data d where d.fbid = flview_datareport.fbid) dd
            where MONTH(convert(date,flview_datareport.Date,103))=@Month and YEAR(convert(date,flview_datareport.Date,103))=@Year and fvchindex=3000
                and fcgstper+fsgstper+figstper<>''
            group by InvoiceNo,ftax
            HAVING (SELECT fname FROM fl_businesstype WHERE fmasterid = MAX(fl_customermaster.fbusinesstype)) = 'B2B'
                OR (SELECT fname FROM fl_taxpayer WHERE fmasterid = MAX(dd.Taxpayer)) = 'SEZ'
            order by MAX(TRY_CAST(InvoiceNo AS INT)) ASC
            """,
        // b2cl: inter-state B2C invoices of 2,50,000 and more.
        [4] = """
            select max(InvoiceNo) as 'Invoice Number', max(Date) as 'Invoice date', min(fscreenvalue16)-min(fscreenvalue15) As 'Invoice Value',
                max(fdebitaccstate) as 'Place Of Supply', '' as 'Applicable % of Tax Rate', max(figstper) AS 'Rate', sum(ftaxableval) as 'Taxable Value',
                MAX(fcessval) as 'Cell Amount', (select fGSTIN from fl_customermaster where fmasterid=max(flview_datareport.fdebitacc1)) as 'E-Commerce GSTIN'
            from flview_datareport INNER JOIN fl_customermaster ON flview_datareport.fdebitacc1 = fl_customermaster.fmasterid
            WHERE MONTH(CONVERT(DATE, flview_datareport.Date, 103)) = @Month AND YEAR(CONVERT(DATE, flview_datareport.Date, 103)) = @Year AND fvchindex = 3000
                AND (SELECT fname FROM fl_businesstype WHERE fmasterid = fl_customermaster.fbusinesstype) = 'B2C' and figstper <>''
            GROUP BY InvoiceNo, ftax, fl_customermaster.fbusinesstype
            having min(fscreenvalue16)-min(fscreenvalue15)>=250000
            ORDER BY InvoiceNo, ftax DESC
            """,
        // b2cs: the other B2C sales, per tax and place of supply.
        [6] = """
            SELECT 'OE' AS 'Type', MAX(fdebitaccstate) AS 'Place Of Supply', '' AS 'Applicable % of Tax Rate', MAX(figstper)+max(fcgstper)+max(fsgstper) AS 'Rate',
                SUM(ftaxableval) AS 'Taxable Value', MAX(fcessval) AS 'Cess Amount', '' AS 'E-Commerce GSTIN'
            FROM flview_datareport INNER JOIN fl_customermaster ON flview_datareport.fdebitacc1 = fl_customermaster.fmasterid
            WHERE MONTH(CONVERT(DATE, flview_datareport.Date, 103)) = @Month AND YEAR(CONVERT(DATE, flview_datareport.Date, 103)) = @Year AND fvchindex = 3000
                AND (SELECT fname FROM fl_businesstype WHERE fmasterid = fl_customermaster.fbusinesstype) = 'B2C' and figstper+fcgstper+fsgstper <>''
            GROUP BY ftax, fdebitaccstate, fl_customermaster.fbusinesstype
            having NOT (max(figstper) <> '' AND MIN(fscreenvalue16) - MIN(fscreenvalue15) > 250000)
            ORDER BY ftax DESC
            """,
        // hsn: per HSN code and tax.
        [19] = """
            SELECT MAX(fHSNCode) AS 'HSN', '' AS 'Description', 'NOS-NUMBERS' AS 'UQC', SUM(fqty) AS 'Total Quantity',
                SUM(ftaxableval)+SUM(fcgstval)+SUM(fsgstval)+SUM(figstval) AS 'Total Value',
                CASE WHEN MAX(fsgstper) + MAX(fcgstper) <> 0 THEN MAX(fsgstper) + MAX(fcgstper) WHEN MAX(figstper) <> 0 THEN MAX(figstper) ELSE 0 END AS 'Rate',
                SUM(ftaxableval) AS 'Taxable Value', SUM(figstval) AS 'Intergrated Tax Amount', sum(fcgstval) AS 'Central Tax Amount',
                sum(fsgstval) AS 'State/UT Tax Amount', MAX(fcessval) AS 'Cess Amount'
            FROM flview_datareport INNER JOIN fl_customermaster ON flview_datareport.fdebitacc1 = fl_customermaster.fmasterid
            WHERE MONTH(CONVERT(date, flview_datareport.Date, 103)) = @Month AND YEAR(CONVERT(date, flview_datareport.Date, 103)) = @Year
                AND fvchindex = 3000 AND fHSNCode <> '' and ftax <>''
            GROUP BY fHSNCode, ftax
            ORDER BY ftax desc
            """
    };
}
