using SwaggerCRUD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace SwaggerCRUD.Controllers
{
    public class AccountController : Controller
    {
        public ActionResult Login()
        {
            return View();
        }


        //[HttpPost]
        //public async Task<ActionResult> Login(Login model)
        //{
        //    using (HttpClient client = new HttpClient())
        //    {
        //        client.BaseAddress =
        //          new Uri("https://localhost:44312/");


        //        var response = await client.PostAsJsonAsync(
        //            "api/auth/login",
        //            model);


        //        var result = await response.Content
        //                     .ReadAsAsync<LoginResponse>();


        //        Session["Token"] = result.token;

        //        return RedirectToAction("Index", "Home");
        //    }
        //}

        [HttpPost]
        public async Task<ActionResult> Login(Login model)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:44312/");


                var response = await client.PostAsJsonAsync(
                    "api/auth/login",
                    model);


                if (response.IsSuccessStatusCode)
                {   
                    var result = await response.Content
                                 .ReadAsAsync<LoginResponse>();        

                    Session["Token"] = result.token;

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ViewBag.Message = "Invalid Username or Password";
                    return View(model);
                }
            }
        }
    }
}