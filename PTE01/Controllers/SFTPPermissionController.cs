//using Renci.SshNet;
using ShopOnline1.Areas.Admin.Controllers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PTE01.Controllers
{
    public class SFTPPermissionController : BaseController
    {
        //
        // GET: /Test/

        public ActionResult Index(string source)
        {
            return View();
        }
    }
}
