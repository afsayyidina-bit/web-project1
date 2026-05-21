using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.Mvc;
using Belajar1.Models;

namespace Belajar1.Controllers
{
    public class UserController : Controller
    {
        string conn = "Server=.\\SQLEXPRESS;Database=Db_Belajar1;Integrated Security=True;Connection Timeout=60;";

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            using (var con = new SqlConnection(conn))
            {
                con.Open();
                var cmd = new SqlCommand("SELECT * FROM Users WHERE Username=@u AND Password=@p", con);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Session["UserId"] = (int)reader["Id"];
                    Session["Username"] = reader["Username"].ToString();
                    Session["FullName"] = reader["FullName"].ToString();
                    Session["Email"] = reader["Email"].ToString();
                    Session["Phone"] = reader["Phone"].ToString();
                    Session["Password"] = reader["Password"].ToString(); // tambah ini

                    return RedirectToAction("Profile");
                }
                else
                {
                    ViewBag.Pesan = "Username atau password salah!";
                    return View();
                }
            }
        }

        public ActionResult Profile()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login");

            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        public ActionResult DataUser()
        {
            var users = new List<User>();
            using (var con = new SqlConnection(conn))
            {
                con.Open();
                var cmd = new SqlCommand("SELECT * FROM Users", con);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    users.Add(new User
                    {
                        Id = (int)reader["Id"],
                        Username = reader["Username"].ToString(),
                        Email = reader["Email"].ToString(),
                        FullName = reader["FullName"].ToString(),
                        Phone = reader["Phone"].ToString()
                    });
                }
            }
            return View(users);
        }

        public ActionResult Register() => View();

        [HttpPost]
        public ActionResult Register(User u)
        {
            using (var con = new SqlConnection(conn))
            {
                con.Open();

                var cekCmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE email = @Email", con);
                cekCmd.Parameters.AddWithValue("@Email", u.Email);
                int jumlah = (int)cekCmd.ExecuteScalar();

                if (jumlah > 0)
                {
                    ViewBag.Pesan = "Email sudah terdaftar!";
                    return View();
                }

                var cmd = new SqlCommand(
                    "INSERT INTO Users (Username, Email, Password, FullName, Phone) VALUES (@u, @e, @p, @f, @ph)", con);
                cmd.Parameters.AddWithValue("@u", u.Username);
                cmd.Parameters.AddWithValue("@e", u.Email);
                cmd.Parameters.AddWithValue("@p", u.Password);
                cmd.Parameters.AddWithValue("@f", u.FullName);
                cmd.Parameters.AddWithValue("@ph", u.Phone);
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Register");
        }
        public ActionResult EditProfile()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login");

            // Kirim data session ke View
            var user = new User
            {
                Id = (int)Session["UserId"],
                Username = Session["Username"].ToString(),
                FullName = Session["FullName"].ToString(),
                Email = Session["Email"].ToString(),
                Phone = Session["Phone"].ToString(),
                Password = Session["Password"].ToString()
            };

            return View(user);
        }

        [HttpPost]
        public ActionResult EditProfile(User u)
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login");

            using (var con = new SqlConnection(conn))
            {
                con.Open();
                var cmd = new SqlCommand(
                    "UPDATE Users SET Username=@u, FullName=@f, Email=@e, Phone=@ph, Password=@p WHERE Id=@id", con);
                cmd.Parameters.AddWithValue("@u", u.Username);
                cmd.Parameters.AddWithValue("@f", u.FullName);
                cmd.Parameters.AddWithValue("@e", u.Email);
                cmd.Parameters.AddWithValue("@ph", u.Phone);
                cmd.Parameters.AddWithValue("@p", u.Password);
                cmd.Parameters.AddWithValue("@id", (int)Session["UserId"]);
                cmd.ExecuteNonQuery();

                // Update session dengan data baru
                Session["Username"] = u.Username;
                Session["FullName"] = u.FullName;
                Session["Email"] = u.Email;
                Session["Phone"] = u.Phone;
                Session["Password"] = u.Password;

                ViewBag.Pesan = "Profil berhasil diupdate!";
            }

            return View(u);
        }
    }
}