using System.Web;
using System.Web.Mvc;

namespace Nursing_Homes
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());            
        }
        
    }
}