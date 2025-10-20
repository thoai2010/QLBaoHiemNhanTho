using MongoDB.Driver;
using QLBaoHiemNhanTho.Models;
using System.Linq;
using System.Web.Mvc;

namespace QLBaoHiemNhanTho.Controllers
{
    public class HomeController : Controller
    {
        private readonly MongoDbContext _db = new MongoDbContext();

        public ActionResult Index()
        {
            var featured = _db.Customers.Find(FilterDefinition<Customer>.Empty).Limit(6).ToList();
            return View(featured);
        }

        public ActionResult About()
        {
            return View();
        }

        public ActionResult Contact()
        {
            return View();
        }
    }
}
