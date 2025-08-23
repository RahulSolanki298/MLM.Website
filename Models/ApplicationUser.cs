using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "Please enter your first name.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Please enter your middle name.")]
        public string? MiddleName { get; set; }

        [Required(ErrorMessage = "Please enter your last name.")]
        public string LastName { get; set; }

        public string AadharCard { get; set; }

        public string PanCard { get; set; }

        public string MobileNo { get; set; }

        public string Gender { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string txtPassword { get; set; }

        public bool IsCustomer { get; set; }

        public bool IsActive { get; set; }

        public bool IsActiveInTeam { get; set; }

        public bool IsDelete { get; set; }

        public string SponsorId {  get; set; }

        public string SponsorName {  get; set; }

        public string ReferalCodeBy {  get; set; }

        [NotMapped]
        public string Role { get; set; }
    }
}
