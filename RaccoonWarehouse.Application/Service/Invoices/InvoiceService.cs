using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RaccoonWarehouse.Application.Service.Generic;
using RaccoonWarehouse.Core.Common;
using RaccoonWarehouse.Core.Interface;
using RaccoonWarehouse.Data;
using RaccoonWarehouse.Domain.Enums;
using RaccoonWarehouse.Domain.Invoices;
using RaccoonWarehouse.Domain.Invoices.DTOs;
using RaccoonWarehouse.Domain.ProductUnits;
using RaccoonWarehouse.Domain.ProductUnits.DTOs;
using RaccoonWarehouse.Domain.Vouchers.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RaccoonWarehouse.Application.Service.Invoices
{
    public class InvoiceService : GenericService<Invoice, InvoiceWriteDto, VoucherReadDto>, IInvoiceService
    {
        private readonly IUOW _uow;
        private readonly IMapper _mapper;

        //POS Operations
        #region POS Operations
        //POS Invoice Creation
        public async Task<Result<InvoiceWriteDto>> CreatePOSInvoice(InvoiceWriteDto Dto)
        {



            return Result<InvoiceWriteDto>.Ok(null, "Not implemented yet");
        }

        #endregion


        public InvoiceService(ApplicationDbContext context, IUOW uow, IMapper mapper) : base(context, uow, mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }


        public async Task<InvoiceReadDto?> GetFullInvoiceByIdAsync(int id)
        {
            var query = _uow.Invoices.GetAllAsQueryable()
                .Where(i => i.Id == id)
                .Include(i => i.InvoiceLines)
                    .ThenInclude(l => l.Product)
                .Include(i => i.InvoiceLines)
                    .ThenInclude(l => l.ProductUnit)
                        .ThenInclude(u => u.Unit)
                .Include(i => i.User)          // customer
                .Include(i => i.Voucher)       // voucher (optional)
                .AsNoTracking();

            var entity = await query.FirstOrDefaultAsync();
            return _mapper.Map<InvoiceReadDto>(entity);
        }

        public async Task<Result<List<InvoiceReadDto>>> SearchSalesInvoicesAsync(
                    string? invoiceNumber,string? customerName,
                    DateTime? dateFrom,DateTime? dateTo,bool? isSal=null, bool? isPOS = null,
                          InvoiceStatus? status = null)
        {
            try
            {


                var query = _uow.Invoices.GetAllAsQueryable()
                       .Include(i => i.InvoiceLines)
                       .Include(i => i.User)
                       .AsNoTracking();
                if (isSal==true)
                {
                   
                       query= query.Where(i => i.InvoiceType == InvoiceType.Sale);

                }
                else if (isSal != null)
                {
                    query =query.Where(i => i.InvoiceType == InvoiceType.Purchase);
                }
                // ✅ POS filter (optional)
                if (isPOS.HasValue)
                {
                    query = query.Where(i => i.IsPOS == isPOS.Value);
                }

                // ✅ Status filter (optional)
                if (status.HasValue)
                {
                    query = query.Where(i => i.Status == status.Value);
                }



                if (!string.IsNullOrWhiteSpace(invoiceNumber))
                {
                    query = query.Where(i => i.InvoiceNumber == invoiceNumber);
                }

                if (!string.IsNullOrWhiteSpace(customerName))
                {
                    query = query.Where(i => i.User.Name.Contains(customerName));
                }

                if (dateFrom.HasValue)
                {
                    query = query.Where(i => i.CreatedDate >= dateFrom.Value);
                }

                if (dateTo.HasValue)
                {
                    query = query.Where(i => i.CreatedDate <= dateTo.Value);
                }

                var data = await query.ToListAsync();
                var mapped = _mapper.Map<List<InvoiceReadDto>>(data);

                return Result<List<InvoiceReadDto>>.Ok(mapped);
            }
            catch (Exception ex)
            {
                return Result<List<InvoiceReadDto>>.Fail("خطأ أثناء البحث عن الفواتير: " + ex.Message);
            }
        }



        public async Task<Result<List<InvoiceReadDto>>> GetHeldPOSInvoicesAsync()
        {
            try
            {
                var data = await _uow.Invoices
                    .GetAllAsQueryable()
                    .Include(i => i.InvoiceLines)
                        .ThenInclude(l => l.Product)
                    .Include(i => i.User)
                    .Where(i =>
                        i.IsPOS == true &&
                        i.Status == InvoiceStatus.OnHold)
                    .OrderBy(i => i.OpenedAt)
                    .AsNoTracking()
                    .ToListAsync();

                var mapped = _mapper.Map<List<InvoiceReadDto>>(data);
                return Result<List<InvoiceReadDto>>.Ok(mapped);
            }
            catch (Exception ex)
            {
                return Result<List<InvoiceReadDto>>
                    .Fail("خطأ أثناء تحميل الفواتير المعلقة");
            }
        }



    }
    public interface IInvoiceService : IGenericService<Invoice, InvoiceWriteDto, VoucherReadDto>
    {

        Task<Result<List<InvoiceReadDto>>> SearchSalesInvoicesAsync(
          string? invoiceNumber,
          string? customerName,
          DateTime? dateFrom,
          DateTime? dateTo,
          bool? isSal,
          bool? isPOS = null,
          InvoiceStatus? status = null);


        Task<InvoiceReadDto?> GetFullInvoiceByIdAsync(int id);

        Task<Result<List<InvoiceReadDto>>> GetHeldPOSInvoicesAsync();

    }
}
