namespace ClaimTrack.Api.Models
{
    public class ClaimsOfficer
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Market { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public ICollection<Claim> Claims { get; set; } = new List<Claim>();
    }
}