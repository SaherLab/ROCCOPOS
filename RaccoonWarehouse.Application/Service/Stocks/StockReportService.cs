using Microsoft.EntityFrameworkCore;
using RaccoonWarehouse.Core.Interface;
using RaccoonWarehouse.Domain.Stock;
using RaccoonWarehouse.Domain.Stock.DTOs;
using RaccoonWarehouse.Domain.StockItems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RaccoonWarehouse.Application.Service.Stocks
{
    public class StockReportService : IStockReportService
    {
        private readonly IUOW _uow;

        public StockReportService(IUOW uow)
        {
            _uow = uow;
        }

        // ───────────────────────────────────────────────
        // 1. CURRENT STOCK REPORT
        // ───────────────────────────────────────────────
        public async Task<List<CurrentStockDto>> GetCurrentStockAsync()
        {
            var repo = _uow.GetRepository<Stock>();

            var stocks = await repo.GetAllWithIncludeAsync(
                s => s.Product,
                s => s.ProductUnit,
                s => s.ProductUnit.Unit
            );

            return stocks.Select(s => new CurrentStockDto
            {
                ProductId = s.ProductId,
                ProductName = s.Product?.Name,
                ITEMCODE = s.Product?.ITEMCODE.ToString(),
                UnitName = s.ProductUnit?.Unit?.Name,
                Quantity = s.Quantity,
                MinimumQuantity = s.Product?.MiniQuantity
            }).ToList();
        }


        // ───────────────────────────────────────────────
        // 2. STOCK MOVEMENTS REPORT
        // ───────────────────────────────────────────────
        public async Task<List<StockMovementDto>> GetStockMovementsAsync(DateTime? from, DateTime? to)
        {
            var repo = _uow.GetRepository<StockItem>();

            IQueryable<StockItem> baseQuery = repo.AsQueryable();

            // Apply includes FIRST
            baseQuery = baseQuery
                .Include(i => i.Stock)
                .Include(i => i.Product)
                .Include(i => i.ProductUnit).ThenInclude(pu => pu.Unit);

            // Apply filters AFTER includes
            if (from.HasValue)
                baseQuery = baseQuery.Where(x => x.Stock.CreatedDate >= from.Value);

            if (to.HasValue)
                baseQuery = baseQuery.Where(x => x.Stock.CreatedDate <= to.Value);

            var items = await baseQuery
                .OrderByDescending(i => i.Stock.CreatedDate)
                .ToListAsync();

            return items.Select(x => new StockMovementDto
            {
                StockItemId = x.Id,
                StockDocumentId = x.StockId,

                Date = x.Stock?.CreatedDate ?? DateTime.MinValue,
                DocumentNumber = x.Stock?.DocumentNumber,
                DocumentType = x.Stock?.Type.ToString(),

                ProductId = x.ProductId,
                ProductName = x.Product?.Name,

                UnitName = x.ProductUnit?.Unit?.Name,
                Quantity = x.Quantity,

                PurchasePrice = x.PurchasePrice,
                SalePrice = x.SalePrice,

                CreatedBy = x.Stock?.Supplier?.Name ?? ""
            }).ToList();
        }



        // ───────────────────────────────────────────────
        // 3. LOW STOCK REPORT
        // ───────────────────────────────────────────────
        public async Task<List<LowStockDto>> GetLowStockAsync()
        {
            var repo = _uow.GetRepository<Stock>();

            var stocks = await repo.GetAllWithIncludeAsync(
                s => s.Product,
                s => s.ProductUnit,
                s => s.ProductUnit.Unit
            );

            return stocks
                .Where(s => s.Product?.MiniQuantity != null &&
                            s.Quantity <= s.Product.MiniQuantity)
                .Select(s => new LowStockDto
                {
                    ProductId = s.ProductId,
                    ProductName = s.Product?.Name,
                    UnitName = s.ProductUnit?.Unit?.Name,
                    CurrentQuantity = s.Quantity,
                    MinimumQuantity = s.Product?.MiniQuantity ?? 0
                })
                .ToList();
        }
    }




    // ───────────────────────────────────────────────
    // INTERFACE
    // ───────────────────────────────────────────────
    public interface IStockReportService
    {
        Task<List<CurrentStockDto>> GetCurrentStockAsync();
        Task<List<StockMovementDto>> GetStockMovementsAsync(DateTime? from, DateTime? to);
        Task<List<LowStockDto>> GetLowStockAsync();
    }

}
