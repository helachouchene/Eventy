using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Eventy.Data;
using Eventy.Models;
using Microsoft.AspNetCore.Identity;


namespace Eventy.Controllers
{
    public class ClientsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var usersWithRoles = await (from user in _context.Users
                                        join userRole in _context.UserRoles on user.Id equals userRole.UserId
                                        join role in _context.Roles on userRole.RoleId equals role.Id
                                        select new ClientViewModel
                                        {
                                            Email = user.UserName,
                                            Role = role.Name
                                        }).ToListAsync();

            return View(usersWithRoles);
        }
    }

    public class ClientViewModel
    {
        public string Email { get; set; }
        public string Role { get; set; }
    }
}
