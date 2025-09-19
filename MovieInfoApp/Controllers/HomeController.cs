using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using MovieInfoApp.Models;
using Newtonsoft.Json;

namespace MovieInfoApp.Controllers
{
    public class HomeController : Controller
    {
        private string apiKey = "446a9230"; // Replace with your OMDb API key

        public ActionResult Index()
        {
            return View();
        }

        // Search movies by partial title
        [HttpGet]
        public async Task<ActionResult> SearchMovies(string title)
        {
            if (string.IsNullOrEmpty(title))
                return Json(new { success = false, message = "Title is required" }, JsonRequestBehavior.AllowGet);

            using (HttpClient client = new HttpClient())
            {
                string url = $"https://www.omdbapi.com/?s={title}&apikey=446a9230";
                var response = await client.GetStringAsync(url);
                dynamic data = JsonConvert.DeserializeObject(response);

                if (data.Response == "False")
                    return Json(new { success = false, message = data.Error.ToString() }, JsonRequestBehavior.AllowGet);

                var movies = new List<object>();
                foreach (var item in data.Search)
                {
                    movies.Add(new
                    {
                        Title = item.Title.ToString(),
                        Year = item.Year.ToString(),
                        imdbID = item.imdbID.ToString(),
                        Poster = item.Poster.ToString()
                    });
                }

                return Json(new { success = true, data = movies }, JsonRequestBehavior.AllowGet);
            }
        }

        // Get movie details by IMDb ID
        [HttpGet]
        public async Task<ActionResult> GetMovie(string imdbID)
        {
            if (string.IsNullOrEmpty(imdbID))
                return Json(new { success = false, message = "Movie ID is required" }, JsonRequestBehavior.AllowGet);

            using (HttpClient client = new HttpClient())
            {
                string url = $"https://www.omdbapi.com/?i={imdbID}&apikey=446a9230";
                var response = await client.GetStringAsync(url);
                var movie = JsonConvert.DeserializeObject<Movie>(response);

                if (movie.Title == null)
                    return Json(new { success = false, message = "Movie not found" }, JsonRequestBehavior.AllowGet);

                return Json(new { success = true, data = movie }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
