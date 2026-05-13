using System.Web;
using System.Web.Mvc;

namespace QuanLyMuonTB_65134382
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
