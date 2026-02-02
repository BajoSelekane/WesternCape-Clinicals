using Microsoft.AspNetCore.Identity;

namespace WebApi.Data
{
    public sealed class ApplicationUser : IdentityUser
    {
        public bool EnablePushNotification { get; set; }

    }
}
