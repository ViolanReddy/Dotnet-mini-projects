using Microsoft.AspNetCore.Mvc;
using TVDeliverySystem.Models;

namespace TVDeliverySystem.Controllers
{
    public class DeliveryController : Controller
    {   
        //Display the delivery form
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        //Process submitted delivery information
        [HttpPost]
        public IActionResult Index(TVDelivery model)
        {   
            //check is submitted info is valid
            if(!ModelState.IsValid)
            {
                return View(model);
            }

            model.DeliveryFee = model.Kilometers * 10;

            model.TotalAmount = model.TVPrice + model.DeliveryFee;

            return View(model);
        }
    }
}