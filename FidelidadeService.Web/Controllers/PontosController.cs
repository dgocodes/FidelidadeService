using FidelidadeService.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace FidelidadeService.Web.Controllers
{
    public class PontosController : Controller
    {
        private readonly ISaldoService _saldoService;

        public PontosController(ISaldoService saldoService)
        {
            _saldoService = saldoService;
        }

        // GET: Pontos
        public ActionResult Index()
        {
            return View(_saldoService.Get());
        }
    }
}