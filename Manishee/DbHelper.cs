using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Manishee
{
    public class DropdownItem
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public override string ToString() => Name;
    }

    public static class DbHelper
    {
        private static readonly string ConnectionString =
            @"Server=.;Database=Manishee00017;User Id=sa;Password=focus@123;Encrypt=False;";

        public static async Task<DataTable> SearchMasterAsync(string tableName, string filterText, int topRows = 50)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                await conn.OpenAsync();

                // Using LIKE parameterization for fast non-blocking lookup
                string query = $@"
                    SELECT TOP (@TopRows) fmasterid, fname 
                    FROM {tableName} WITH (NOLOCK)
                    WHERE (@Filter = '' OR fname LIKE '%' + @Filter + '%')
                    ORDER BY fname ASC";

                //string query = "select TOP (@TopRows) mid,Name from flview_productmaster where (GrpChk=0) and (mid in(0) or Name LIKE '%' +@Filter+ '%') and Status in('Active') ORDER BY name ASC ";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TopRows", topRows);
                    cmd.Parameters.AddWithValue("@Filter", filterText ?? string.Empty);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        dt.Load(reader);
                    }
                }
            }
            return dt;
        }
    }
}