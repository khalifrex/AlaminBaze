using System.Text;
using LibraryManagement.Client.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;

namespace LibraryManagement.Client.Controllers
{
    public class BookController : Controller
    {
        Uri baseAddress = new Uri("http://localhost:5038/api");
        private readonly HttpClient _client;

        public BookController()
        {
            _client = new HttpClient();
            _client.BaseAddress = baseAddress;
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<BookViewModel> bookList = new List<BookViewModel>();
            HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "/Book/Get").Result;

            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                bookList = JsonConvert.DeserializeObject<List<BookViewModel>>(data);
            }
            return View(bookList);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Authors = GetAuthorsSelectList();
            ViewBag.Statuses = GetStatusSelectList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(BookViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Authors = GetAuthorsSelectList();
                ViewBag.Statuses = GetStatusSelectList();
                return View(model);
            }

            string data = JsonConvert.SerializeObject(model);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = _client.PostAsync(_client.BaseAddress + "/Book/Post", content).Result;

            if (response.IsSuccessStatusCode)
            {
                TempData["successMessage"] = "Book Created.";
                return RedirectToAction("Index");
            }
            else
            {
                string errorMessage = response.Content.ReadAsStringAsync().Result;
                TempData["errorMessage"] = errorMessage;
                ViewBag.Authors = GetAuthorsSelectList();
                ViewBag.Statuses = GetStatusSelectList();
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            BookViewModel book = new BookViewModel();
            HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "/Book/Get/" + id).Result;

            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                book = JsonConvert.DeserializeObject<BookViewModel>(data);
            }

            ViewBag.Authors = GetAuthorsSelectList();
            ViewBag.Statuses = GetStatusSelectList();
            return View(book);
        }

        [HttpPost]
        public IActionResult Edit(BookViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Authors = GetAuthorsSelectList();
                ViewBag.Statuses = GetStatusSelectList();
                return View(model);
            }

            string data = JsonConvert.SerializeObject(model);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = _client.PutAsync(_client.BaseAddress + "/Book/Put", content).Result;

            if (response.IsSuccessStatusCode)
            {
                TempData["successMessage"] = "Book Updated.";
                return RedirectToAction("Index");
            }
            else
            {
                string errorMessage = response.Content.ReadAsStringAsync().Result;
                TempData["errorMessage"] = errorMessage;
                ViewBag.Authors = GetAuthorsSelectList();
                ViewBag.Statuses = GetStatusSelectList();
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            BookViewModel book = new BookViewModel();
            HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "/Book/Get/" + id).Result;

            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                book = JsonConvert.DeserializeObject<BookViewModel>(data);
            }
            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            HttpResponseMessage response = _client.DeleteAsync(_client.BaseAddress + "/Book/Delete/" + id).Result;

            if (response.IsSuccessStatusCode)
            {
                TempData["successMessage"] = "Book deleted successfully.";
            }
            else
            {
                string errorMessage = response.Content.ReadAsStringAsync().Result;
                TempData["errorMessage"] = errorMessage;
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Search(string searchTerm)
        {
            List<BookViewModel> bookList = new List<BookViewModel>();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "/Book/Search?searchTerm=" + Uri.EscapeDataString(searchTerm)).Result;

                if (response.IsSuccessStatusCode)
                {
                    string data = response.Content.ReadAsStringAsync().Result;
                    bookList = JsonConvert.DeserializeObject<List<BookViewModel>>(data);
                }
            }

            ViewBag.SearchTerm = searchTerm;
            return View("Index", bookList);
        }

        [HttpGet]
        public IActionResult UpdateStatus(int id)
        {
            BookViewModel book = new BookViewModel();
            HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "/Book/Get/" + id).Result;

            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                book = JsonConvert.DeserializeObject<BookViewModel>(data);
            }

            ViewBag.Statuses = GetStatusSelectList();
            return View(book);
        }

        [HttpPost]
        public IActionResult UpdateStatus(int id, string status)
        {
            HttpResponseMessage response = _client.PutAsync(_client.BaseAddress + "/Book/UpdateStatus/" + id + "/" + Uri.EscapeDataString(status), null).Result;

            if (response.IsSuccessStatusCode)
            {
                TempData["successMessage"] = "Book status updated successfully.";
            }
            else
            {
                string errorMessage = response.Content.ReadAsStringAsync().Result;
                TempData["errorMessage"] = errorMessage;
            }

            return RedirectToAction("Index");
        }

        private List<SelectListItem> GetAuthorsSelectList()
        {
            List<AuthorViewModel> authors = new List<AuthorViewModel>();
            HttpResponseMessage response = _client.GetAsync(_client.BaseAddress + "/Author/Get").Result;

            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                authors = JsonConvert.DeserializeObject<List<AuthorViewModel>>(data);
            }

            return authors.Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.AuthorName
            }).ToList();
        }

        private List<SelectListItem> GetStatusSelectList()
        {
            var statuses = new[] { "Active", "Inactive", "Graduated", "Suspended" };
            return statuses.Select(s => new SelectListItem
            {
                Value = s,
                Text = s
            }).ToList();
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
