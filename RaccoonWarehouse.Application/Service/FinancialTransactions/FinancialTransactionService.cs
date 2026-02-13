using AutoMapper;
using RaccoonWarehouse.Application.Service.Generic;
using RaccoonWarehouse.Core.Interface;
using RaccoonWarehouse.Data;
using RaccoonWarehouse.Domain.FinancialTransactions;
using RaccoonWarehouse.Domain.FinancialTransactions.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RaccoonWarehouse.Application.Service.FinancialTransactions
{
    public class FinancialTransactionService : GenericService<FinancialTransaction, FinancialTransactionWriteDto, FinancialTransactionReadDto>,
                                                      IFinancialTransactionService
    {
        private readonly IUOW _uow;
        private readonly IMapper _mapper;

        public FinancialTransactionService(ApplicationDbContext context, IUOW uow, IMapper mapper) : base(context, uow, mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

    }
    public interface IFinancialTransactionService : IGenericService<FinancialTransaction, FinancialTransactionWriteDto, FinancialTransactionReadDto>
    {
    }
}
