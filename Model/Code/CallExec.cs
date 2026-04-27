using Model.EF;
using Model.ERP;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;


namespace Model.Code
{
    public class CallExec
    {
        public List< ItemMold > CallStoredMold(string itemProduct,string FromDate, string ToDate)
        {
            //itemProduct = "2123LLO00049, 2123WIN04501, 2124TYT05442";
            DataAccessERP dbe = new DataAccessERP();
            var result = dbe.Database.SqlQuery<ItemMold>(
                "Exec Z_GetManufacturingQty @SiteID, @PoLine, @FromDate, @ToDate",
                new SqlParameter("@SiteID", "PTE"),
                new SqlParameter("@PoLine", itemProduct),
                new SqlParameter("@FromDate", FromDate),
                new SqlParameter("@ToDate", ToDate)
            ).ToList();
            return result;
        }
    }
}
