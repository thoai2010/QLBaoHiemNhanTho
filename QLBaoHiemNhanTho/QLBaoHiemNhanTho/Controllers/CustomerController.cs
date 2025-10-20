using QLBaoHiemNhanTho.Models;
using MongoDB.Driver;
using System.Linq;
using System.Web.Mvc;

namespace QLBaoHiemNhanTho.Controllers
{
    public class CustomerController : Controller
    {
        private readonly MongoDbContext _context = new MongoDbContext();

        public ActionResult Index()
        {
            var list = _context.Customers.Find(FilterDefinition<Customer>.Empty).ToList();
            return View(list);
        }
    }
}
