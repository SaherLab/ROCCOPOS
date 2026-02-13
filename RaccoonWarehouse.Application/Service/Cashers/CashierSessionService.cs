using AutoMapper;
using RaccoonWarehouse.Application.Service.Generic;
using RaccoonWarehouse.Core.Interface;
using RaccoonWarehouse.Data;
using RaccoonWarehouse.Domain.Cashiers;
using RaccoonWarehouse.Domain.Cashiers.DTOs;
using RaccoonWarehouse.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RaccoonWarehouse.Application.Service.Cashers
{ 
    public class CashierSessionService : GenericService<CashierSession, CashierSessionWriteDto, CashierSessionReadDto>, ICashierSessionService
    {
        private readonly IUOW _uow;
        private readonly IMapper _mapper;
        public CashierSessionService(ApplicationDbContext context, IUOW uow, IMapper mapper) : base(context, uow, mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<CashierSessionReadDto> OpenSessionAsync(int cashierId)
        {
            var session = new CashierSession
            {
                CashierId = cashierId,
                OpenedAt = DateTime.Now,
                Status = SessionStatus.Open,
                StatrBalance = 0
            };

            await _uow.CashierSessions.AddAsync(session);
            await _uow.CommitAsync();

            return _mapper.Map<CashierSessionReadDto>(session);
        }
        public async Task CloseSessionAsync(int sessionId, decimal endingBalance)
        {
            var session = await _uow.CashierSessions.GetByIdAsync(sessionId);

            session.ClosedAt = DateTime.Now;
            session.EndingBalance = endingBalance;
            session.Status = SessionStatus.Closed;

            await _uow.CommitAsync();
        }




    }
    public interface ICashierSessionService:IGenericService<CashierSession, CashierSessionWriteDto, CashierSessionReadDto>
    {

    }
}
