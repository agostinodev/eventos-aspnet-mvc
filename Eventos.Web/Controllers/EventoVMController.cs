using Eventos.Data.Entidades;
using Eventos.Data.Repositorios;
using Eventos.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

public class EventoVMController : Controller
{
    private readonly IEventoRepository _eventoRepository;

    public EventoVMController(IEventoRepository eventoRepository)
    {
        _eventoRepository = eventoRepository;
    }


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


    [Authorize(Policy = "Eventos.Crear")]
    [HttpGet]
    public ActionResult Create()
    {
        return View();
    }


    [Authorize(Policy = "Eventos.Crear")]
    [HttpPost]
    public ActionResult Create(EventoVM evento)
    {
        Evento nuevoEvento = new Evento
        {
            NombreEvento = evento.NombreEvento,
            FechaEvento = evento.FechaEvento
        };

        _eventoRepository.AgregarEvento(nuevoEvento);

        return RedirectToAction("Index");
    }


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


    [Authorize(Policy = "Eventos.Editar")]
    [HttpGet]
    public ActionResult Edit(int id)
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


    [Authorize(Policy = "Eventos.Editar")]
    [HttpPost]
    public ActionResult Edit(EventoVM evento)
    {
        Evento? eventoDb =
            _eventoRepository.ObtenerEventoPorId(evento.Id);

        if (eventoDb == null)
        {
            return NotFound();
        }

        eventoDb.NombreEvento = evento.NombreEvento;
        eventoDb.FechaEvento = evento.FechaEvento;

        _eventoRepository.ActualizarEvento(eventoDb);

        return RedirectToAction("Index");
    }


    [Authorize(Policy = "Eventos.Eliminar")]
    [HttpGet]
    public ActionResult Delete(int id)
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


    [Authorize(Policy = "Eventos.Eliminar")]
    [HttpPost]
    public ActionResult Delete(EventoVM evento)
    {
        _eventoRepository.BorrarEvento(evento.Id);

        return RedirectToAction("Index");
    }
}