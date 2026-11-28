namespace Manishee.Web.Infrastructure;

/// <summary>
/// Button icons: icon-only toolbar buttons (report page: filters, export, print; the button's title names them) and
/// icons beside a button's text (voucher Save / Suspend / Cancel, New).
/// </summary>
public static class ToolbarIcons
{
    private const string Svg = "<svg viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\" focusable=\"false\">";

    /// <summary>A funnel.</summary>
    public const string Filter = Svg + "<path d=\"M3 4h18l-7 8.5V19l-4 2v-8.5z\"/></svg>";

    /// <summary>An arrow down into a tray.</summary>
    public const string Export = Svg + "<path d=\"M12 3v12\"/><path d=\"m7 10 5 5 5-5\"/><path d=\"M4 17v3h16v-3\"/></svg>";

    /// <summary>A floppy disk (Save / Update).</summary>
    public const string Save = Svg + "<path d=\"M5 3h11l4 4v13a1 1 0 0 1-1 1H5a1 1 0 0 1-1-1V4a1 1 0 0 1 1-1z\"/><path d=\"M8 3v5h7V3\"/><path d=\"M7 21v-7h10v7\"/></svg>";

    /// <summary>A pause sign in a circle (Suspend).</summary>
    public const string Suspend = Svg + "<circle cx=\"12\" cy=\"12\" r=\"9\"/><path d=\"M10 9v6M14 9v6\"/></svg>";

    /// <summary>A tick (OK).</summary>
    public const string Ok = Svg + "<path d=\"M5 12.5l4.5 4.5L19 7.5\"/></svg>";

    /// <summary>A cross (Cancel).</summary>
    public const string Cancel = Svg + "<path d=\"M6 6l12 12M18 6 6 18\"/></svg>";

    /// <summary>A bulleted list (back to the register).</summary>
    public const string List = Svg + "<path d=\"M9 6h11M9 12h11M9 18h11\"/><path d=\"M4 6h.01M4 12h.01M4 18h.01\" stroke-width=\"2.6\"/></svg>";

    /// <summary>An arrow pointing left (back to where the page was opened from).</summary>
    public const string Back = Svg + "<path d=\"M19 12H5\"/><path d=\"m11 18-6-6 6-6\"/></svg>";

    /// <summary>A person (login: user name).</summary>
    public const string User = Svg + "<circle cx=\"12\" cy=\"8\" r=\"4\"/><path d=\"M4 21a8 8 0 0 1 16 0\"/></svg>";

    /// <summary>A padlock (login: password).</summary>
    public const string Lock = Svg + "<path d=\"M5 11h14v10H5z\"/><path d=\"M8 11V7a4 4 0 0 1 8 0v4\"/><path d=\"M12 15v2\"/></svg>";

    /// <summary>An office building (login: company).</summary>
    public const string Company = Svg + "<path d=\"M4 21V4h11v17\"/><path d=\"M15 9h5v12\"/><path d=\"M3 21h18\"/><path d=\"M8 8h3M8 12h3M8 16h3\"/></svg>";

    /// <summary>A door with an arrow leaving (log out).</summary>
    public const string Logout = Svg + "<path d=\"M14 4h5v16h-5\"/><path d=\"M10 8l-4 4 4 4\"/><path d=\"M6 12h10\"/></svg>";

    /// <summary>A bar chart (report graph).</summary>
    public const string Chart = Svg + "<path d=\"M3 3v18h18\"/><path d=\"M8 17v-5M13 17V8M18 17v-8\"/></svg>";

    /// <summary>A plus (New).</summary>
    public const string Add = Svg + "<path d=\"M12 5v14M5 12h14\"/></svg>";

    /// <summary>A printer.</summary>
    public const string Print = Svg + "<path d=\"M6 9V3h12v6\"/><path d=\"M6 18H4a1 1 0 0 1-1-1v-6a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2v6a1 1 0 0 1-1 1h-2\"/><path d=\"M6 14h12v7H6z\"/></svg>";

    // ---- point of sale

    /// <summary>A magnifying glass (Search).</summary>
    public const string Search = Svg + "<circle cx=\"11\" cy=\"11\" r=\"7\"/><path d=\"m21 21-4.3-4.3\"/></svg>";

    /// <summary>A rubbish bin (Delete).</summary>
    public const string Delete = Svg + "<path d=\"M3 6h18\"/><path d=\"M8 6V4h8v2\"/><path d=\"M19 6l-1 14H6L5 6\"/><path d=\"M10 11v6M14 11v6\"/></svg>";

    /// <summary>A chevron left (Previous).</summary>
    public const string Previous = Svg + "<path d=\"m15 18-6-6 6-6\"/></svg>";

    /// <summary>A chevron right (Next).</summary>
    public const string Next = Svg + "<path d=\"m9 18 6-6-6-6\"/></svg>";

    /// <summary>A calculator (Estimation).</summary>
    public const string Estimate = Svg + "<path d=\"M5 2h14v20H5z\"/><path d=\"M8 6h8v4H8z\"/><path d=\"M8 14h.01M12 14h.01M16 14h.01M8 18h.01M12 18h.01M16 18h.01\" stroke-width=\"2.6\"/></svg>";

    /// <summary>A chat bubble with a handset (send on WhatsApp).</summary>
    public const string Chat = Svg + "<path d=\"M3.5 20.5 5 16.3A8.5 8.5 0 1 1 8 19.3z\"/><path d=\"M9.5 9.5c0 2.8 2.2 5 5 5l1-1.4-1.8-.9-.9.8a3.6 3.6 0 0 1-2-2l.8-.9-.9-1.8z\"/></svg>";

    /// <summary>An envelope (Email).</summary>
    public const string Email = Svg + "<path d=\"M3 5h18v14H3z\"/><path d=\"m3 6 9 7 9-7\"/></svg>";

    /// <summary>A play sign in a circle (Un Hold: carry on with a held bill).</summary>
    public const string Resume = Svg + "<circle cx=\"12\" cy=\"12\" r=\"9\"/><path d=\"M10 8.5v7l5.5-3.5z\"/></svg>";

    /// <summary>A delivery truck (E-Way Bill).</summary>
    public const string Truck = Svg + "<path d=\"M2 6h11v10H2z\"/><path d=\"M13 9h4l3.5 3.5V16H13\"/><circle cx=\"6.5\" cy=\"18\" r=\"1.8\"/><circle cx=\"16.5\" cy=\"18\" r=\"1.8\"/></svg>";

    /// <summary>A wallet (Payment Mode).</summary>
    public const string Wallet = Svg + "<path d=\"M3 7h16a2 2 0 0 1 2 2v9a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2z\"/><path d=\"M3 7l12-4v4\"/><path d=\"M16.5 13.5h.01\" stroke-width=\"2.6\"/></svg>";

    /// <summary>A person with a plus (New customer).</summary>
    public const string UserAdd = Svg + "<circle cx=\"10\" cy=\"8\" r=\"4\"/><path d=\"M3 21a7 7 0 0 1 12.5-4.3\"/><path d=\"M19 14v6M16 17h6\"/></svg>";

    /// <summary>Corners pointing out (Full screen).</summary>
    public const string Expand = Svg + "<path d=\"M4 9V4h5M15 4h5v5M20 15v5h-5M9 20H4v-5\"/></svg>";

    /// <summary>Corners pointing in (Exit full screen).</summary>
    public const string Shrink = Svg + "<path d=\"M9 4v5H4M20 9h-5V4M15 20v-5h5M4 15h5v5\"/></svg>";

    // ---- point of sale: payment modes

    /// <summary>A bank note (Cash).</summary>
    public const string Cash = Svg + "<path d=\"M2 6h20v12H2z\"/><circle cx=\"12\" cy=\"12\" r=\"2.5\"/><path d=\"M6 9.5v5M18 9.5v5\"/></svg>";

    /// <summary>A payment card (Card).</summary>
    public const string Card = Svg + "<path d=\"M2 5h20v14H2z\"/><path d=\"M2 10h20\"/><path d=\"M6 15h4\"/></svg>";

    /// <summary>A mobile phone (UPI).</summary>
    public const string Phone = Svg + "<path d=\"M7 2h10v20H7z\"/><path d=\"M11 18h2\"/></svg>";

    /// <summary>A bank building (Bank Transfer).</summary>
    public const string Bank = Svg + "<path d=\"M3 9.5 12 4l9 5.5\"/><path d=\"M5 10v8M9.5 10v8M14.5 10v8M19 10v8\"/><path d=\"M3 21h18\"/></svg>";

    /// <summary>A cheque leaf with a signature line (Cheque).</summary>
    public const string Cheque = Svg + "<path d=\"M2 6h20v12H2z\"/><path d=\"M5 10h8M5 14h4\"/><path d=\"M13 15c1-1.5 2-1.5 2.5 0s1.5 1.5 3.5-1\"/></svg>";

    /// <summary>A ticket with a notch (Coupon).</summary>
    public const string Coupon = Svg + "<path d=\"M3 7h18v3a2 2 0 0 0 0 4v3H3v-3a2 2 0 0 0 0-4z\"/><path d=\"M14 7v2M14 11v2M14 15v2\"/></svg>";

    /// <summary>A ledger book (Customer Credit: on the customer's account).</summary>
    public const string Credit = Svg + "<path d=\"M5 4a2 2 0 0 1 2-2h12v17H7a2 2 0 0 0-2 2z\"/><path d=\"M5 21a2 2 0 0 1 2-2h12v3H7a2 2 0 0 1-2-1\"/><path d=\"M9 7h6M9 11h6\"/></svg>";

    /// <summary>One arrow splitting in two (Split Payment).</summary>
    public const string Split = Svg + "<path d=\"M12 21v-7L6 8\"/><path d=\"M12 14l6-6\"/><path d=\"M6 13V8h5M18 13V8h-5\"/></svg>";

    /// <summary>A gear (a report's Setting).</summary>
    public const string Settings = Svg + "<circle cx=\"12\" cy=\"12\" r=\"3\"/><path d=\"M19.4 15a1.7 1.7 0 0 0 .3 1.8l.1.1a2 2 0 1 1-2.8 2.8l-.1-.1a1.7 1.7 0 0 0-1.8-.3 1.7 1.7 0 0 0-1 1.5V21a2 2 0 0 1-4 0v-.1a1.7 1.7 0 0 0-1.1-1.5 1.7 1.7 0 0 0-1.8.3l-.1.1a2 2 0 1 1-2.8-2.8l.1-.1a1.7 1.7 0 0 0 .3-1.8 1.7 1.7 0 0 0-1.5-1H3a2 2 0 0 1 0-4h.1a1.7 1.7 0 0 0 1.5-1.1 1.7 1.7 0 0 0-.3-1.8l-.1-.1a2 2 0 1 1 2.8-2.8l.1.1a1.7 1.7 0 0 0 1.8.3H9a1.7 1.7 0 0 0 1-1.5V3a2 2 0 0 1 4 0v.1a1.7 1.7 0 0 0 1 1.5 1.7 1.7 0 0 0 1.8-.3l.1-.1a2 2 0 1 1 2.8 2.8l-.1.1a1.7 1.7 0 0 0-.3 1.8V9a1.7 1.7 0 0 0 1.5 1H21a2 2 0 0 1 0 4h-.1a1.7 1.7 0 0 0-1.5 1z\"/></svg>";

    /// <summary>A cart with a plus (Add the item to the bill).</summary>
    public const string CartAdd = Svg + "<circle cx=\"9\" cy=\"20\" r=\"1.3\"/><circle cx=\"18\" cy=\"20\" r=\"1.3\"/><path d=\"M2 3h3l2.6 12.2a1 1 0 0 0 1 .8h9.6a1 1 0 0 0 1-.8L21 7H6\"/><path d=\"M13.5 8.5v4M11.5 10.5h4\"/></svg>";
}
