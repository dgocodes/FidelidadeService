using FidelidadeService.Domain.Entities;
using FidelidadeService.Domain.Interfaces.Services;
using FidelidadeService.Service.Validators;
using FidelidadeService.Service.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace FidelidadeService.Web.Controllers
{
    public class LojaController : Controller
    {
        private readonly ILojaService _lojaService;

        public LojaController(ILojaService lojaService)
        {
            _lojaService = lojaService;
        }

        // GET: Loja
        public ActionResult Index()
        {
            return View(_lojaService.Get());
        }        

        // GET: Loja/Edit/5
        public ActionResult Edit(Guid id)
        {
            var loja = _lojaService.Get(id);

            if(loja is null)
            {
                return NotFound();
            }

            var viewModelLoja = new LojaViewModel()
            {
                Id = loja.Id,
                Chave = loja.Chave,
                CodigoLoja = loja.CodigoLoja
            };

            return View(viewModelLoja);
        }

        // POST: Loja/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(LojaViewModel viewModelLoja)
        {
            try
            {
                var loja = new Loja(viewModelLoja.Id, viewModelLoja.Chave, viewModelLoja.CodigoLoja);

                _lojaService.Update<LojaValidator>(loja);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}