using SmokingCessation.Domain.DTOs.SmokingProfileDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Commands.SmokingProfile
{
    public class CreateSmokingProfileCommand : IRequest<SmokingProfileResponse>
    {
        public CreateSmokingProfile CreateSmokingDto {  get; set; }
        public Guid UserId { get; set; }
        public CreateSmokingProfileCommand(CreateSmokingProfile model, Guid userId) 
        {
            UserId = userId;
            CreateSmokingDto = model ?? throw new ArgumentNullException(nameof(model));
        }
    }
}
