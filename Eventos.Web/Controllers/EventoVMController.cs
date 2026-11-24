using Eventos.Data.Entidades;
using Eventos.Data.Repositorios;
using Eventos.Web.Autorizacion;
using Eventos.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

public class EventoVMController : Controller
{
    private readonly IEventoRepository _eventoRepository;
    private readonly IAuthorizationService _authorizationService;

    public EventoVMController(
        IEventoRepository eventoRepository,
        IAuthorizationService authorizationService)
    {
        _eventoRepository = eventoRepository;
        _authorizationService = authorizationService;
    }


    // LEER EVENTOS
    [Authorize(Policy = "Eventos.Leer")]
    public ActionResult Index()
    {
        var eventosDb = _eventoRepository.ObtenerEventos();

        List<EventoVM> eventos = eventosDb.Select(e => new EventoVM
        {
            Id = e.Id,
            NombreEvento = e.NombreEvento,
            FechaEvento = e.FechaEvento

        }).ToList();

        return View(eventos);
    }


    // CREAR EVENTO - GET
    [Authorize(Policy = "Eventos.Crear")]
    [HttpGet]
    public ActionResult Create()
    {
        return View();
    }


    // CREAR EVENTO - POST
    [Authorize(Policy = "Eventos.Crear")]
    [HttpPost]
    public ActionResult Create(EventoVM evento)
    {
        var idUsuarioClaim = User.FindFirst("IdUsuario")?.Value;

        if (idUsuarioClaim == null)
        {
            return Forbid();
        }

        int idUsuario = int.Parse(idUsuarioClaim);

        Evento nuevoEvento = new Evento
        {
            NombreEvento = evento.NombreEvento,
            FechaEvento = evento.FechaEvento,
            IdUsuario = idUsuario
        };

        _eventoRepository.AgregarEvento(nuevoEvento);

        return RedirectToAction("Index");
    }


    // VER DETALLE
    [Authorize(Policy = "Eventos.Leer")]
    public ActionResult Details(int id)
    {
        Evento? eventoDb =
            _eventoRepository.ObtenerEventoPorId(id);

        if (eventoDb == null)
        {
            return NotFound();
        }

        EventoVM evento = new EventoVM
        {
            Id = eventoDb.Id,
            NombreEvento = eventoDb.NombreEvento,
            FechaEvento = eventoDb.FechaEvento
        };

        return View(evento);
    }


    // EDITAR EVENTO - GET
    [Authorize(Policy = "Eventos.Editar")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        Evento? eventoDb =
            _eventoRepository.ObtenerEventoPorId(id);

        if (eventoDb == null)
        {
            return NotFound();
        }

        var autorizacion =
            await _authorizationService.AuthorizeAsync(
                User,
                eventoDb,
                new EsPropietarioEventoRequirement());

        if (!autorizacion.Succeeded)
        {
            return Forbid();
        }

        EventoVM evento = new EventoVM
        {
            Id = eventoDb.Id,
            NombreEvento = eventoDb.NombreEvento,
            FechaEvento = eventoDb.FechaEvento
        };

        return View(evento);
    }


    // EDITAR EVENTO - POST
    [Authorize(Policy = "Eventos.Editar")]
    [HttpPost]
    public async Task<IActionResult> Edit(EventoVM evento)
    {
        Evento? eventoDb =
            _eventoRepository.ObtenerEventoPorId(evento.Id);

        if (eventoDb == null)
        {
            return NotFound();
        }

        var autorizacion =
            await _authorizationService.AuthorizeAsync(
                User,
                eventoDb,
                new EsPropietarioEventoRequirement());

        if (!autorizacion.Succeeded)
        {
            return Forbid();
        }

        eventoDb.NombreEvento = evento.NombreEvento;
        eventoDb.FechaEvento = evento.FechaEvento;

        _eventoRepository.ActualizarEvento(eventoDb);

        return RedirectToAction("Index");
    }


    // ELIMINAR EVENTO - GET
    [Authorize(Policy = "Eventos.Eliminar")]
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        Evento? eventoDb =
            _eventoRepository.ObtenerEventoPorId(id);

        if (eventoDb == null)
        {
            return NotFound();
        }

        var autorizacion =
            await _authorizationService.AuthorizeAsync(
                User,
                eventoDb,
                new EsPropietarioEventoRequirement());

        if (!autorizacion.Succeeded)
        {
            return Forbid();
        }

        EventoVM evento = new EventoVM
        {
            Id = eventoDb.Id,
            NombreEvento = eventoDb.NombreEvento,
            FechaEvento = eventoDb.FechaEvento
        };

        return View(evento);
    }


    // ELIMINAR EVENTO - POST
    [Authorize(Policy = "Eventos.Eliminar")]
    [HttpPost]
    public async Task<IActionResult> Delete(EventoVM evento)
    {
        Evento? eventoDb =
            _eventoRepository.ObtenerEventoPorId(evento.Id);

        if (eventoDb == null)
        {
            return NotFound();
        }

        var autorizacion =
            await _authorizationService.AuthorizeAsync(
                User,
                eventoDb,
                new EsPropietarioEventoRequirement());

        if (!autorizacion.Succeeded)
        {
            return Forbid();
        }

        _eventoRepository.BorrarEvento(evento.Id);

        return RedirectToAction("Index");
    }
}