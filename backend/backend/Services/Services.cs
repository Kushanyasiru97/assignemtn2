using backend.Data;
using static backend.Models.Model;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{

    public interface ILocationService
    {
        Task<List<LocationDetail>> GetAllLocationsAsync();
    }

    public class LocationService : ILocationService
    {
        private readonly AppDbContext _db;

        public LocationService(AppDbContext db) => _db = db;

        public async Task<List<LocationDetail>> GetAllLocationsAsync()
            => await _db.Location_Details.OrderBy(l => l.Location_Name).ToListAsync();
    }

    public interface IPurchaseBillService
    {
        Task<PurchaseBillItem> AddItemAsync(PurchaseBillItemRequest request);
        Task<List<PurchaseBillItem>> GetAllItemsAsync();
        Task<PurchaseBillSummary> GetSummaryAsync();
        decimal CalculateTotalCost(decimal standardCost, int qty, decimal discountPct);
        decimal CalculateTotalSelling(decimal standardPrice, int qty);
    }

    public class PurchaseBillService : IPurchaseBillService
    {
        private readonly AppDbContext _db;

        public PurchaseBillService(AppDbContext db) => _db = db;

        public decimal CalculateTotalCost(decimal standardCost, int qty, decimal discountPct)
        {
            var gross = standardCost * qty;
            var discount = gross * (discountPct / 100m);
            return gross - discount;
        }

        public decimal CalculateTotalSelling(decimal standardPrice, int qty)
            => standardPrice * qty;

        public async Task<PurchaseBillItem> AddItemAsync(PurchaseBillItemRequest req)
        {
            var margin = req.StandardCost > 0
                ? ((req.StandardPrice - req.StandardCost) / req.StandardCost) * 100m
                : 0m;

            var item = new PurchaseBillItem
            {
                Item = req.Item,
                Batch = req.Batch,
                StandardCost = req.StandardCost,
                StandardPrice = req.StandardPrice,
                Margin = Math.Round(margin, 2),
                Qty = req.Qty,
                FreeQty = req.FreeQty,
                Discount = req.Discount,
                TotalCost = CalculateTotalCost(req.StandardCost, req.Qty, req.Discount),
                TotalSelling = CalculateTotalSelling(req.StandardPrice, req.Qty),
                CreatedAt = DateTime.UtcNow
            };

            _db.PurchaseBillItems.Add(item);
            object value = await _db.SaveChangesAsync();
            return item;
        }

        public async Task<List<PurchaseBillItem>> GetAllItemsAsync()
            => await _db.PurchaseBillItems.OrderByDescending(i => i.CreatedAt).ToListAsync();

        public async Task<PurchaseBillSummary> GetSummaryAsync()
        {
            var items = await _db.PurchaseBillItems.ToListAsync();
            var grossTotal = items.Sum(i => i.StandardCost * i.Qty);
            var itemDiscount = items.Sum(i => (i.StandardCost * i.Qty) - i.TotalCost);
            var totalBeforeTax = grossTotal - itemDiscount;

            return new PurchaseBillSummary
            {
                TotalItems = items.Count,
                TotalQuantity = items.Sum(i => i.Qty),
                GrossTotal = grossTotal,
                ItemDiscount = itemDiscount,
                TotalDiscounts = itemDiscount,
                TotalBeforeTax = totalBeforeTax,
                NetTotal = totalBeforeTax
            };
        }
    }
}
