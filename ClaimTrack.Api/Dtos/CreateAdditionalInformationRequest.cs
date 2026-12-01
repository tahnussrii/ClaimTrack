
namespace ClaimTrack.Api.DTOs
{
    public class CreateAdditionalInformationRequest
    {
        public int ClaimId { get; set; }

        public int RequestedByOfficerId { get; set; }

        public string RequestMessage { get; set; } = string.Empty;
    }
}
