using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models
{
	public class AppUser : IdentityUser
	{
        [Required, MaxLength(50)]
        public string LastName { get; set; }

        [Required, MaxLength(50)]
		public string FirstName { get; set; }

	}
}
