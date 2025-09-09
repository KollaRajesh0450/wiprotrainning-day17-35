namespace A_MicrosoftAspNetCoreIdentityManagement.Models
{
    public classs Profile
    {
        public int ProfileId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FullName { get; set; }
        public string? TagLine { get; set; }
        public string? About { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
            
        public int ProfileBadgeId { get; set; }
            //Navigational Properties
        public virtual ICollection<ProfileBadge>? ProfileBadges { get; set; }

            
        public int ProfileBadgeId { get; set; }
            //Navigational Properties
        public virtual ICollection<ProfileBadge>? ProfileBadges { get; set; }
    

    }
}