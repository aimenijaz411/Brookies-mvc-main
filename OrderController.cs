using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Brookies.Models;
using Brookies.Models.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Brookies.Hubs;       
using Microsoft.AspNetCore.Authorization;

namespace Brookies.Controllers
{
    //[Authorize(Roles = "Admin")]
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IOrderRepository _orderRepository;
        //signalR
        private readonly IHubContext<NotificationHub> _hubContext; 

        public OrderController(IOrderRepository orderRepository, IHubContext<NotificationHub> hubContext)
        {
            _orderRepository = orderRepository;
            _hubContext = hubContext;
        }

        public IActionResult Checkout()
        {
            var cartItemsJson = HttpContext.Session.GetString("CartItems");
            List<CartItem> cartItems = string.IsNullOrEmpty(cartItemsJson)
                ? new List<CartItem>()
                : JsonConvert.DeserializeObject<List<CartItem>>(cartItemsJson);

            decimal totalAmount = cartItems.Sum(item => item.Price * item.Quantity);
            ViewData["TotalAmount"] = totalAmount;

            return View(cartItems);
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(string customerName, string customerPhone)
        {
            var cartItemsJson = HttpContext.Session.GetString("CartItems");
            var cartItems = string.IsNullOrEmpty(cartItemsJson)
                ? new List<CartItem>()
                : JsonConvert.DeserializeObject<List<CartItem>>(cartItemsJson);

            decimal totalAmount = cartItems.Sum(item => item.Price * item.Quantity);

            var order = new Order
            {
                CustomerName = customerName,
                CustomerPhone = customerPhone,
                TotalAmount = totalAmount,
                CartItems = cartItems.Select(item => new CartItem
                {
                    ProductID = item.ProductID,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    Price = item.Price
                }).ToList()
            };
            _orderRepository.AddOrder(order);

            await _hubContext.Clients.All.SendAsync("ReceiveNotification", new
            {
                order.OrderID,
                order.CustomerName,
                order.CustomerPhone,
                order.TotalAmount
            });

            HttpContext.Session.Remove("CartItems");

            return RedirectToAction("OrderConfirmation", new { orderId = order.OrderID });
        }



        public IActionResult OrderConfirmation(int orderId)
        {
            var order = _orderRepository.GetOrderById(orderId);
            if (order == null)
                return NotFound();

            return View(order);
        }
    }
}
