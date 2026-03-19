using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace backend.Models
{
    public class Model
    {

        public class LoginRequest
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            public string Password { get; set; } = string.Empty;
        }

        public class LoginResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; } = string.Empty;
            public List<UserLocation>? User_Locations { get; set; }
        }

        public class ExternalApiRequest
        {
            [JsonPropertyName("API_Action")]
            public string API_Action { get; set; } = string.Empty;

            [JsonPropertyName("Device_Id")]
            public string Device_Id { get; set; } = string.Empty;

            [JsonPropertyName("Sync_Time")]
            public string Sync_Time { get; set; } = string.Empty;

            [JsonPropertyName("Company_Code")]
            public string Company_Code { get; set; } = string.Empty;

            [JsonPropertyName("API_Body")]
            public ExternalApiBody API_Body { get; set; } = new();
        }

        public class ExternalApiBody
        {
            [JsonPropertyName("Username")]
            public string Username { get; set; } = string.Empty;

            [JsonPropertyName("Pw")]
            public string Pw { get; set; } = string.Empty;
        }

        public class ExternalApiResponse
        {
            [JsonPropertyName("Status")]
            public string? Status { get; set; }

            [JsonPropertyName("Message")]
            public string? Message { get; set; }

            [JsonPropertyName("User_Locations")]
            public List<UserLocation>? User_Locations { get; set; }
        }

        public class UserLocation
        {
            [JsonPropertyName("Location_Code")]
            public string Location_Code { get; set; } = string.Empty;

            [JsonPropertyName("Location_Name")]
            public string Location_Name { get; set; } = string.Empty;
        }

        public class LocationDetail
        {
            [Key]
            public int Id { get; set; }
            public string Location_Code { get; set; } = string.Empty;
            public string Location_Name { get; set; } = string.Empty;
        }

        public class PurchaseBillItem
        {
            [Key]
            public int Id { get; set; }
            public string Item { get; set; } = string.Empty;
            public string Batch { get; set; } = string.Empty;
            public decimal StandardCost { get; set; }
            public decimal StandardPrice { get; set; }
            public decimal Margin { get; set; }
            public int Qty { get; set; }
            public int FreeQty { get; set; }
            public decimal Discount { get; set; }
            public decimal TotalCost { get; set; }
            public decimal TotalSelling { get; set; }
            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        }

        public class PurchaseBillItemRequest
        {
            [Required]
            public string Item { get; set; } = string.Empty;

            [Required]
            public string Batch { get; set; } = string.Empty;

            [Range(0, double.MaxValue)]
            public decimal StandardCost { get; set; }

            [Range(0, double.MaxValue)]
            public decimal StandardPrice { get; set; }

            public decimal Margin { get; set; }

            [Range(0, int.MaxValue)]
            public int Qty { get; set; }

            public int FreeQty { get; set; }

            [Range(0, 100)]
            public decimal Discount { get; set; }
        }

        public class PurchaseBillSummary
        {
            public int TotalItems { get; set; }
            public int TotalQuantity { get; set; }
            public decimal GrossTotal { get; set; }
            public decimal ItemDiscount { get; set; }
            public decimal TotalDiscounts { get; set; }
            public decimal TotalBeforeTax { get; set; }
            public decimal NetTotal { get; set; }
        }
    }
}

