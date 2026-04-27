using Model.ERP;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PTE01.Controllers
{
    public class ERPController : Controller
    {
        //
        // GET: /ERP/

        public ActionResult Index()
        {
            return View();
        }
        public ActionResult ERP00( )
        {
            return View();
        }
    }
}
