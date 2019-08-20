using FidelidadeService.CrossCutting.Api.LinxApiService;
using FidelidadeService.CrossCutting.Api.LinxApiService.Entities.Queries;
using FidelidadeService.Domain.Entities;
using FidelidadeService.Domain.Interfaces.Services;
using FidelidadeService.Service.Validators;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FidelidadeService.Web.Controllers
{
    public class PontosApiController : Controller
    {
        private readonly FidelidadeServiceApi _fidelidadeServiceApi;
        private readonly ILojaService _lojaService;
        private readonly ISaldoService _saldoService;

        public PontosApiController(ILojaService lojaService,
                                   ISaldoService saldoService,
                                   FidelidadeServiceApi fidelidadeServiceApi)
        {
            _lojaService = lojaService;
            _saldoService = saldoService;
            _fidelidadeServiceApi = fidelidadeServiceApi;
        }


        // GET: PontosApi
        public ActionResult Index()
        {
            var loja = _lojaService.GetFirst();

            if(loja is null)
            {
                return NotFound();
            }

            var result = _fidelidadeServiceApi.ConsultaPontos(new ParamConsultaFidelizacao(loja.Chave, loja.CodigoLoja, "32231126850"));

            if (!string.IsNullOrEmpty(result.MensagemErro))
            {
                return NotFound(result.MensagemErro);
            }

            var historicoConsultaSaldo = new Saldo(result.NsuCliente, result.SaldoPontos, result.SaldoReais);

            _saldoService.Insert<SaldoValidator>(historicoConsultaSaldo);

            return View(result);
        }

        // GET: PontosApi/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: PontosApi/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: PontosApi/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PontosApi/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: PontosApi/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PontosApi/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: PontosApi/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}