using ConsumeProducDetails.Models;
using Microsoft.AspNetCore.Mvc;

namespace ConsumeProducDetails.Controllers
{
    public class ProductDetailsController : Controller
    {
        private readonly HttpClient _httpClient;

        public ProductDetailsController(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://localhost:7287");
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var data = await _httpClient.GetFromJsonAsync<List<ConsumeProducDetails.Models.MyProducts>>("/api/ProductDetails");

            return View(data);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(MyProducts products)
        {
            var data = await _httpClient.PostAsJsonAsync("/api/ProductDetails", products);
            if (data == null)
            {
                return RedirectToAction("index");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var data = await _httpClient.GetFromJsonAsync<MyProducts>($"/api/ProductDetails/{id}");

            return View(data);
           
        }
        [HttpPost]
        public async Task<IActionResult> Edit(MyProducts produsts)
        {
            var data = await _httpClient.PutAsJsonAsync("/api/ProductDetails", produsts.Id);
            if (data.IsSuccessStatusCode)
            {
                return RedirectToAction("index");
            }
            return View();


            
        }

    }
}
