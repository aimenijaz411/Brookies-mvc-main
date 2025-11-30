using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Brookies.Models;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using System.Linq;

namespace Brookies.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            var cartItemsJson = HttpContext.Session.GetString("CartItems");
            var cartItems = string.IsNullOrEmpty(cartItemsJson)
                ? new List<CartItem>()
                : JsonConvert.DeserializeObject<List<CartItem>>(cartItemsJson);

            return View(cartItems);
        }

        [HttpGet]
        [HttpGet]
        public IActionResult AddToCart(int productId, string productName, decimal price, string returnUrl)
        {
            var cartItemsJson = HttpContext.Session.GetString("CartItems");
            var cartItems = string.IsNullOrEmpty(cartItemsJson)
                ? new List<CartItem>()
                : JsonConvert.DeserializeObject<List<CartItem>>(cartItemsJson);

            var existingItem = cartItems.Find(item => item.ProductID == productId);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cartItems.Add(new CartItem
                {
                    ProductID = productId,
                    ProductName = productName,
                    Price = price,
                    Quantity = 1
                });
            }

            cartItemsJson = JsonConvert.SerializeObject(cartItems);
            HttpContext.Session.SetString("CartItems", cartItemsJson);

            return string.IsNullOrEmpty(returnUrl) ? RedirectToAction("Index") : Redirect(returnUrl);
        }
        [HttpGet]
        public IActionResult Remove(int id)
        {
            var cartItemsJson = HttpContext.Session.GetString("CartItems");
            var cartItems = string.IsNullOrEmpty(cartItemsJson)
                ? new List<CartItem>()
                : JsonConvert.DeserializeObject<List<CartItem>>(cartItemsJson);

            var itemToRemove = cartItems.FirstOrDefault(item => item.ProductID == id);
            if (itemToRemove != null)
            {
                cartItems.Remove(itemToRemove);
                HttpContext.Session.SetString("CartItems", JsonConvert.SerializeObject(cartItems));
            }

            return RedirectToAction("Index");
        }
    }
}
