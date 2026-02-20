using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Guc_Uni_System.Models; // Ensure this matches your namespace
using System.IO;

namespace Guc_Uni_System.Pages
{
    public class ResetDatabaseModel : PageModel
    {
        private readonly UniversityHrManagementSystemContext _context;

        public ResetDatabaseModel(UniversityHrManagementSystemContext context)
        {
            _context = context;
        }

        public IActionResult OnGet(string secretKey)
        {
            // 1. Guard clause: Reject unauthorized visitors
            if (secretKey != "GucAdminReset123")
            {
                return Unauthorized();
            }

            // 2. Locate and read your SQL file
            var sqlFilePath = Path.Combine(Directory.GetCurrentDirectory(), "seed_data.sql");
            var sql = System.IO.File.ReadAllText(sqlFilePath);

            // Add this safety check!
            if (string.IsNullOrWhiteSpace(sql))
            {
                return Content("SYSTEM ERROR: The seed_data.sql file is empty or could not be read.");
            }

            // 3. Execute the wipe and re-seed against Somee
            _context.Database.ExecuteSqlRaw(sql);

            return Content("Database successfully reset to default state!");
        }
    }
}