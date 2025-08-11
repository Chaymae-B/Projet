using Microsoft.AspNetCore.Mvc;
using MosqueWebApp.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MosqueWebApp.Controllers
{
    public class BesoinMaterielController : Controller
    {
        private readonly EmailService _emailService;
        private static List<BesoinMaterielViewModel> _besoins = new List<BesoinMaterielViewModel>();

        // Injection de dépendance pour EmailService
        public BesoinMaterielController(EmailService emailService)
        {
            _emailService = emailService;
        }

        // GET: BesoinMateriel
        public IActionResult Index()
        {
            return View(_besoins);
        }

        // GET: BesoinMateriel/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: BesoinMateriel/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BesoinMaterielViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Ajouter à la liste (simulation de sauvegarde en base de données)
                    _besoins.Add(model);

                    // NOUVEAU : Envoi automatique d'email de confirmation
                    try
                    {
                        var emailParameters = new Dictionary<string, string>
                        {
                            {"RequestType", model.TypeEquipement},
                            {"Quantity", model.Quantite.ToString()},
                            {"Description", model.Description},
                            {"ContactEmail", model.ContactEmail},
                            {"SubmissionDate", DateTime.Now.ToString("dd/MM/yyyy HH:mm")}
                        };

                        // Email au demandeur
                        await _emailService.SendTemplateEmailAsync(
                            model.ContactEmail,
                            EmailTemplate.MaterialRequest,
                            emailParameters
                        );

                        // Email à l'administrateur (optionnel)
                        await _emailService.SendTemplateEmailAsync(
                            "admin@mosque.com", // Email de l'administrateur
                            EmailTemplate.MaterialRequest,
                            emailParameters
                        );

                        ViewBag.Message = "Material request submitted successfully!";
                        ViewBag.Details = "Confirmation emails have been sent to you and the administration.";
                    }
                    catch (Exception ex)
                    {
                        ViewBag.Message = "Material request submitted successfully!";
                        ViewBag.Details = "However, the confirmation emails could not be sent. Error: " + ex.Message;
                    }

                    ModelState.Clear();
                    return View(new BesoinMaterielViewModel());
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "Submission failed: " + ex.Message;
                }
            }

            return View(model);
        }

        // GET: BesoinMateriel/Details/5
        public IActionResult Details(int id)
        {
            if (id < 0 || id >= _besoins.Count)
            {
                return NotFound();
            }

            return View(_besoins[id]);
        }

        // GET: BesoinMateriel/Delete/5
        public IActionResult Delete(int id)
        {
            if (id < 0 || id >= _besoins.Count)
            {
                return NotFound();
            }

            return View(_besoins[id]);
        }

        // POST: BesoinMateriel/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (id >= 0 && id < _besoins.Count)
            {
                _besoins.RemoveAt(id);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}