using Microsoft.AspNetCore.Mvc;
using MosqueWebApp.Models;

namespace MosqueWebApp.Controllers
{
    public class EmailHistoryController : Controller
    {
        private readonly EmailService _emailService;

        public EmailHistoryController(EmailService emailService)
        {
            _emailService = emailService;
        }

        // GET: EmailHistory
        public IActionResult Index()
        {
            var history = _emailService.GetEmailHistory();
            return View(history);
        }
    }
}