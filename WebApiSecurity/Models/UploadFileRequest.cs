using Microsoft.AspNetCore.Mvc;

namespace WebApiSecurity.Models
{
    //public class UploadFileRequest : Controller
    //{
    //    public IActionResult Index()
    //    {
    //        return View();
    //    }
    //}

    public class UploadFileRequest
    {
        public string? Description { get; set; }
    }

}
