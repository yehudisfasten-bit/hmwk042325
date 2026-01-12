using System.Diagnostics;
using hmwk042325.data;
using hmwk042325.web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hmwk042325.web.Controllers
{
    public class HomeController : Controller
    {
        private string _connectionString = @"Data Source=.\sqlexpress;Initial Catalog=Posts;Integrated Security=true;TrustServerCertificate=yes;";
        public IActionResult Index()
        {
            var repo = new AdRepo(_connectionString);
            var vm = new IndexViewModel();
            vm.ads = repo.GetAds();
            vm.Person = repo.GetByEmail(User.Identity.Name);
            return View(vm);
        }
        [Authorize]
        public IActionResult NewAd()
        {
            var repo = new AdRepo(_connectionString);
            var person = repo.GetByEmail(User.Identity.Name);
            var pvm = new PersonViewModel
            {
                Person = person
            };
            return View(pvm);
        }
        [HttpPost]
        public IActionResult NewAd(Ad ad)
        {
            var repo = new AdRepo(_connectionString);
            repo.NewAd(ad);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Delete(int adId)
        {
            var repo = new AdRepo(_connectionString);
            repo.DeleteAd(adId);
            return RedirectToAction("Index");
        }
        [Authorize]
        public IActionResult MyAccount()
        {
            var repo = new AdRepo(_connectionString);
            var person = repo.GetByEmail(User.Identity.Name);
            var vm = new AccountViewModel();
            vm.ads = repo.GetAdsForAccount(person.Id);
            vm.Person = person;
            return View(vm);
        }
    }
}
