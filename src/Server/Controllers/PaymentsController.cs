using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using Stripe.Checkout;
using System.Collections.Generic;

namespace Hooop.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        public PaymentsController()
        {
            StripeConfiguration.ApiKey = "sk_test_51K6firDse8PdKXQ64nBflBurec0H8weXLLqPrvtbVVGENlERIv10la2Q8nSqK9FBT1e75LQEgnw01nVQX8ZNR2tw00sHhrNhyY";
        }

        [HttpGet("product")]
        public IActionResult Products()
        {
            StripeConfiguration.ApiKey = "sk_test_51K6firDse8PdKXQ64nBflBurec0H8weXLLqPrvtbVVGENlERIv10la2Q8nSqK9FBT1e75LQEgnw01nVQX8ZNR2tw00sHhrNhyY";

            var options = new ProductListOptions
        {
            Limit = 3,
        };
        var service = new ProductService();
        StripeList<Product> products = service.List(
          options
        );
            return Ok(products);
        }


        [HttpPost("create-checkout-session")]
        public ActionResult CreateCheckoutSession()
        {
            var options = new SessionCreateOptions
            {
                LineItems = new List<SessionLineItemOptions>
        {
          new SessionLineItemOptions
          {
            PriceData = new SessionLineItemPriceDataOptions
            {
              UnitAmount = 2000,
              Currency = "eur",
              ProductData = new SessionLineItemPriceDataProductDataOptions
              {
                Name = "T-shirt",
              },

            },
            Quantity = 1,
          },
        },
                Mode = "payment",
                SuccessUrl = "https://localhost:5001/order-succes",
                CancelUrl = "https://localhost:5001/kunstwerkOnlinePublicatie",
            };

            var service = new SessionService();
            Session session = service.Create(options);

            Response.Headers.Add("Location", session.Url);
            return new StatusCodeResult(303);
        }
    }
}
