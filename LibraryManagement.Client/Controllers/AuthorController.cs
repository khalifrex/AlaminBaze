using System.Text;
using LibraryManagement.Client.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace LibraryManagement.Client.Controllers
{
    public class AuthorController : Controller
    {
        Uri baseAddress = new Uri("http://localhost:5038/api");
        private readonly HttpClient _client;

        public AuthorController()
        {
            _client = new HttpClient();
            _client.BaseAddress = baseAddress;
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<AuthorViewModel> authorList = new List<AuthorViewModel>();
            HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "/Author/Get").Result;

            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                authorList = JsonConvert.DeserializeObject<List<AuthorViewModel>>(data);
            }
            return View(authorList);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(AuthorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string data = JsonConvert.SerializeObject(model);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = _client.PostAsync(_client.BaseAddress + "/Author/Post", content).Result;
            
            if (response.IsSuccessStatusCode)
            {
                TempData["successMessage"] = "Author Created.";
                return RedirectToAction("Index");
            }
            else
            {
                string errorMessage = response.Content.ReadAsStringAsync().Result;
                TempData["errorMessage"] = errorMessage;
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            AuthorViewModel author = new AuthorViewModel();
            HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "/Author/Get/" + id).Result;
            
            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                author = JsonConvert.DeserializeObject<AuthorViewModel>(data);
            }

            return View(author);
        }

        [HttpPost]
        public IActionResult Edit(AuthorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string data = JsonConvert.SerializeObject(model);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = _client.PutAsync(_client.BaseAddress + "/Author/Put", content).Result;

            if (response.IsSuccessStatusCode)
            {
                TempData["successMessage"] = "Author Updated.";
                return RedirectToAction("Index");
            }
            else
            {
                string errorMessage = response.Content.ReadAsStringAsync().Result;
                TempData["errorMessage"] = errorMessage;
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            AuthorViewModel author = new AuthorViewModel();
            HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "/Author/Get/" + id).Result;
            
            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                author = JsonConvert.DeserializeObject<AuthorViewModel>(data);
            }
            return View(author);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            HttpResponseMessage response = _client.DeleteAsync(_client.BaseAddress + "/Author/Delete/" + id).Result;
            
            if (response.IsSuccessStatusCode)
            {
                TempData["successMessage"] = "Author deleted successfully.";
            }
            else
            {
                string errorMessage = response.Content.ReadAsStringAsync().Result;
                TempData["errorMessage"] = errorMessage;
            }
            
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Books(int id)
        {
            List<BookViewModel> bookList = new List<BookViewModel>();
            AuthorViewModel author = new AuthorViewModel();
            
            // Get author details
            HttpResponseMessage authorResponse = _client.GetAsync(_client.BaseAddress + "/Author/Get/" + id).Result;
            if (authorResponse.IsSuccessStatusCode)
            {
                string authorData = authorResponse.Content.ReadAsStringAsync().Result;
                author = JsonConvert.DeserializeObject<AuthorViewModel>(authorData);
            }
            
            // Get books by author
            HttpResponseMessage booksResponse = _client.GetAsync(_client.BaseAddress + "/Author/GetBooks/" + id).Result;
            if (booksResponse.IsSuccessStatusCode)
            {
                string booksData = booksResponse.Content.ReadAsStringAsync().Result;
                bookList = JsonConvert.DeserializeObject<List<BookViewModel>>(booksData);
            }
            
            ViewBag.Author = author;
            return View(bookList);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _client?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
