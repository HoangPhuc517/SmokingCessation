using SmokingCessation.Domain.DTOs.AccountDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Queries.Account
{
    public class GetNumberShipNameQuery : IRequest<UserCustomTamDTO>
    {
        public GetNumberShipNameQuery()
        {
        }
    }
}
