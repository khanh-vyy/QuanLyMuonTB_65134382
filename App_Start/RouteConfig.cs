using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace QuanLyMuonTB_65134382
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new
                {
                    // Tên Controller phải bỏ chữ "Controller" ở cuối
                    controller = "Account_65134382",
                    action = "Login",
                    id = UrlParameter.Optional
                }
            );
        }
    }
}
