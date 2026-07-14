using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using VerifyChain.Data;
using VerifyChain.Models;
using VerifyChain.Models.Payment;
using VerifyChain.Services.DTO;

namespace VerifyChain.Services
{
    public class KhaltiPaymentService
    {
        private readonly HttpClient _httpClient;
        private readonly AppDbContext _db;
        private readonly string _secretKey;

        public KhaltiPaymentService(HttpClient httpClient, AppDbContext db,IConfiguration configuration){
            _httpClient = httpClient;
            _db = db;
            _secretKey = configuration["PaymentConfig:SecretKey"];
        }

        // ----------------- 1️⃣ Initiate Payment -----------------
        public async Task<KhaltiInitiateResponse?> InitiatePaymentAsync(int userId, decimal amount)
        {
            string orderId = $"ORDER-{Guid.NewGuid()}";

            var request = new HttpRequestMessage(HttpMethod.Post, "https://a.khalti.com/api/v2/epayment/initiate/");
            request.Headers.Add("Authorization", $"Key {_secretKey}");
            var Verifier = _db.Users.Find(userId);
            
            var body = new
            {
                return_url = "https://shushilgautam.github.io/vc.redirect/",
                website_url = "https://shushilgautam.github.io/",
                amount = (int)(amount * 100), // paisa
                purchase_order_id = orderId,
                purchase_order_name = "VerifyChain Ticket",
                customer_info = new
                {
                    name = Verifier.Name,
                    email = Verifier.Email,
                    phone = "9847589887"
                }
            };

            string jsonBody = JsonSerializer.Serialize(body);
            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode) return null;

            var responseJson = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<KhaltiInitiateResponse>(responseJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (result != null)
            {
                // Create pending ticket
                var ticket = new Ticket
                {
                    UserId = userId,
                    Amount = amount,
                    AllowedVerifications = (int)(0.1 * (double)amount),
                    UsedVerifications = 0,
                    Status = "pending",
                    PaymentRefId = result.Pidx,
                    CreatedAt = DateTime.UtcNow
                };

                _db.Ticket.Add(ticket);
                await _db.SaveChangesAsync();
            }

            return result;
        }


        public async Task<Ticket?> VerifyPaymentAsync(string pidx)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "https://a.khalti.com/api/v2/epayment/lookup/");
            request.Headers.Add("Authorization", $"Key {_secretKey}");

            var body = new { pidx };
            string jsonBody = JsonSerializer.Serialize(body);
            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode) return null;

            var responseJson = await response.Content.ReadAsStringAsync();
            var verifyResponse = JsonSerializer.Deserialize<KhaltiVerifyResponse>(responseJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (verifyResponse != null && verifyResponse.status == "Completed")
            {
                // Update pending ticket to paid
                var ticket = await _db.Ticket.FirstOrDefaultAsync(t => t.PaymentRefId == pidx && t.Status == "pending");
                if (ticket != null)
                {
                    ticket.Status = "paid";
                    ticket.PaymentRefId = verifyResponse.transaction_id; 
                    await _db.SaveChangesAsync();
                    return ticket;
                }
            }

            return null;
        }
        
        public async Task<Ticket?> ConsumeTicketAsync(int userId)
        {
            var ticket = await _db.Ticket
                .FirstOrDefaultAsync(t => t.UserId == userId && t.Status == "paid" && t.UsedVerifications < t.AllowedVerifications);

            if (ticket != null)
            {
                ticket.UsedVerifications++;

                if (ticket.UsedVerifications >= ticket.AllowedVerifications)
                    ticket.Status = "expired";

                await _db.SaveChangesAsync();
            }

            return ticket;
        }
    }
    
    
}
