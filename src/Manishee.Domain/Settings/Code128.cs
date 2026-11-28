using System.Globalization;
using System.Text;

namespace Manishee.Domain.Settings;

/// <summary>
/// Code 128 with its checksum (frm_BrQr draws labels with Zen.Barcode Code128WithChecksum), as SVG bars. All digits
/// (an even count of four or more) use code set C, anything else code set B (printable ASCII).
/// </summary>
public static class Code128
{
    /// <summary>Bar / space widths of the 107 symbols (values 0-102, Start A/B/C = 103-105, Stop = 106).</summary>
    private static readonly string[] Patterns =
    [
        "212222", "222122", "222221", "121223", "121322", "131222", "122213", "122312", "132212", "221213",
        "221312", "231212", "112232", "122132", "122231", "113222", "123122", "123221", "223211", "221132",
        "221231", "213212", "223112", "312131", "311222", "321122", "321221", "312212", "322112", "322211",
        "212123", "212321", "232121", "111323", "131123", "131321", "112313", "132113", "132311", "211313",
        "231113", "231311", "112133", "112331", "132131", "113123", "113321", "133121", "313121", "211331",
        "231131", "213113", "213311", "213131", "311123", "311321", "331121", "312113", "312311", "332111",
        "314111", "221411", "431111", "111224", "111422", "121124", "121421", "141122", "141221", "112214",
        "112412", "122114", "122411", "142112", "142211", "241211", "221114", "413111", "241112", "134111",
        "111242", "121142", "121241", "114212", "124112", "124211", "411212", "421112", "421211", "212141",
        "214121", "412121", "111143", "111341", "131141", "114113", "114311", "411113", "411311", "113141",
        "114131", "311141", "411131", "211412", "211214", "211232", "2331112"
    ];

    private const int StartB = 104, StartC = 105, Stop = 106;

    /// <summary>The symbol values of <paramref name="text"/> (start, data, checksum, stop); null when it cannot be encoded.</summary>
    public static IReadOnlyList<int>? Encode(string text)
    {
        if (string.IsNullOrEmpty(text))
            return null;
        var values = new List<int>();
        if (text.Length >= 4 && text.Length % 2 == 0 && text.All(char.IsAsciiDigit))
        {
            values.Add(StartC);
            for (var i = 0; i < text.Length; i += 2)
                values.Add((text[i] - '0') * 10 + (text[i + 1] - '0'));
        }
        else
        {
            if (text.Any(c => c < 32 || c > 126))
                return null;
            values.Add(StartB);
            values.AddRange(text.Select(c => c - 32));
        }
        var sum = values[0];
        for (var i = 1; i < values.Count; i++)
            sum += values[i] * i;
        values.Add(sum % 103);
        values.Add(Stop);
        return values;
    }

    /// <summary>
    /// The barcode as an SVG that fills its box (quiet zone of ten modules each side); null when the text cannot be encoded.
    /// </summary>
    public static string? Svg(string text)
    {
        var values = Encode(text);
        if (values is null)
            return null;
        const int quiet = 10;
        var bars = new StringBuilder();
        var x = quiet;
        foreach (var v in values)
        {
            var pattern = Patterns[v];
            for (var i = 0; i < pattern.Length; i++)
            {
                var w = pattern[i] - '0';
                if (i % 2 == 0)   // bars at even positions, spaces at odd ones
                    bars.Append(CultureInfo.InvariantCulture, $"M{x} 0h{w}v1h-{w}z");
                x += w;
            }
        }
        var width = x + quiet;
        return $"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 {width} 1\" preserveAspectRatio=\"none\" class=\"barcode-svg\" role=\"img\" aria-label=\"Barcode {System.Net.WebUtility.HtmlEncode(text)}\"><path d=\"{bars}\" fill=\"#000\"/></svg>";
    }
}
