using HRIMS.Backend.Data;
using HRIMS.Backend.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace HRIMS.Backend.Services
{
    public interface IAlertService
    {
        Task<IEnumerable<Alert>> GetUnreadAlertsAsync();
        Task CreateAlertAsync(string type, string message);
        Task MarkAsReadAsync(int id);
    }

    public class AlertService : IAlertService
    {
        private readonly AppDbContext _context;

        public AlertService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Alert>> GetUnreadAlertsAsync()
        {
            return await _context.Alerts.Where(a => !a.IsRead).OrderByDescending(a => a.CreatedDate).ToListAsync();
        }

        public async Task CreateAlertAsync(string type, string message)
        {
            _context.Alerts.Add(new Alert { Type = type, Message = message });
            await _context.SaveChangesAsync();
        }

        public async Task MarkAsReadAsync(int id)
        {
            var alert = await _context.Alerts.FindAsync(id);
            if (alert != null)
            {
                alert.IsRead = true;
                await _context.SaveChangesAsync();
            }
        }
    }
}
