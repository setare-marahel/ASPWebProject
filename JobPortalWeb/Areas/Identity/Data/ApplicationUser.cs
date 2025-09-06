using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JobPortalWeb.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;

namespace JobPortalWeb.Areas.Identity.Data;


public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }

    public bool? IsEmployer { get; set; }
    public bool? IsSeeker { get; set; }



    
    public ICollection<Job>? PostedJobs { get; set; }

    
    public ICollection<Application>? Applications { get; set; }

    public DateTime? registerTokenExpireTime { get; set; }
}

