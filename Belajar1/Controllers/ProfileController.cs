using System.Web.Mvc;

namespace Belajar1.Controllers
{
    [Authorize] // Pastikan hanya user yang sudah login bisa akses
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        // GET: /Profile
        public ActionResult Index()
        {
            // Ambil username dari session login
            string username = Session["Username"]?.ToString();

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            // Cari user di database
            var user = db.Users.FirstOrDefault(u => u.Username == username);

            if (user == null)
                return RedirectToAction("Login", "Account");

            return View(user);
        }
    }
}
