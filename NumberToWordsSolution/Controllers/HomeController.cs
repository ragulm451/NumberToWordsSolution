using System.Web.Mvc;
using NumberToWordsSolution.Models;
using NumberToWordsSolution.Services;

namespace NumberToWordsSolution.Controllers
{
    public class HomeController : Controller
    {
        private readonly INumberToWordsService _service;

        public HomeController()
        {
            _service = new NumberToWordsService();
        }

        [HttpGet]
        public ActionResult Index()
        {
            return View(new ConversionViewModel());
        }

        [HttpPost]
        public ActionResult Index(decimal Amount)
        {
            var model = new ConversionViewModel();

            model.Amount = Amount;

            model.Result = _service.Convert(Amount);

            return View(model);
        }
    }
}