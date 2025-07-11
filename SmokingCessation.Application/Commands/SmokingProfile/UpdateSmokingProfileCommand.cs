using SmokingCessation.Domain.DTOs.SmokingProfileDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Commands.SmokingProfile
{
    public class UpdateSmokingProfileCommand : IRequest<SmokingProfileResponse>
    {
        public UpdateSmokingProfile Command { get; set; }
        public Guid UserId { get; set; }
        public Guid SmokinProfileId { get; set; }
        public UpdateSmokingProfileCommand(UpdateSmokingProfile command, Guid userId, Guid smokinProfileId)
        {
            Command = command ?? throw new ArgumentNullException(nameof(command));
            UserId = userId;
            SmokinProfileId = smokinProfileId;
        }
    }
}
