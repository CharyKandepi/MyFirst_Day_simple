using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace MyFirst.Controllers
{
    public class ProjectController : Controller
    {
        //public string Name()
        //{
        //    return "Ramu";
        //}
        public ViewResult Name()
        {
            return View();
        
        }



    }
}
