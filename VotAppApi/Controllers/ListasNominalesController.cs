using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using VotAppApi.Models;
using Microsoft.EntityFrameworkCore;

namespace VotAppApi.Controllers
{
    [ApiController]
    [Route("api/ListasNominales")]
    public class ListasNominalesController : ControllerBase
    {
        private readonly VotAppDbContext _db;

        // Crear el constructor
        public ListasNominalesController(VotAppDbContext db)
        {
            _db = db;
        }

        // Mostrar todas las listas nominales
        [HttpGet] // http://localhost:5220/api/ListasNominales
        public async Task<ActionResult<List<ListasNominales>>> GetListasNominales()
        {
            return await _db.ListasNominales.ToListAsync();
        }

        // Mostrar Listas Nominales con Votos
        [HttpGet("ListasNominalesConVotos")] // http://localhost:5220/api/ListasNominales/ListasNominalesConVotos
        public async Task<ActionResult<List<ListasNominales>>> GetListasNominalesConVotos()
        {
            return await _db
                .ListasNominales.AsNoTracking()
                .Include(x => x.Votos)
                .ToListAsync();
        }

        // Mostrar Listas Nominales con Votantes
        [HttpGet("ListasNominalesConVotantes")] // http://localhost:5220/api/ListasNominales/ListasNominalesConVotantes
        public async Task<ActionResult<List<ListasNominales>>> GetListasNominalesConVotantes()
        {
            return await _db
                .ListasNominales.AsNoTracking()
                .Include(x => x.Votantes)
                .ToListAsync();
        }

        // Mostrar Listas Nominales con Administradores
        [HttpGet("ListasNominalesConAdministradores")] // http://localhost:5220/api/ListasNominales/ListasNominalesConAdministradores
        public async Task<ActionResult<List<ListasNominales>>> GetListasNominalesConAdministradores()
        {
            return await _db
                .ListasNominales.AsNoTracking()
                .Include(x => x.Administradores)
                .ToListAsync();
        }

        // Mostrar Lista Nominal por Id
        [HttpGet("ListaNominalPorId")] // http://localhost:5220/api/ListasNominales/ListaNominalPorId?id=1
        public async Task<ActionResult<ListasNominales>> GetListaNominalPorId(int id)
        {
            if (id <= 0 || id > byte.MaxValue)
                return BadRequest("El Id de la carrera debe estar entre 1 y 32.");

            var listaNominal = await _db.ListasNominales.AsNoTracking().FirstOrDefaultAsync(c => c.IdListaNominal == id);
            if (listaNominal is null)
                return NotFound($"No se encontró una lista nominal con el Id: {id}.");
            return listaNominal;
        }

        // Mostrar Lista Nominal por nombre
        [HttpGet("ListaNominalPorNombre")] // http://localhost:5220/api/ListasNominales/ListaNominalPorNombre?nombre=Aguas Calientes
        public async Task<ActionResult<ListasNominales>> GetListaNominalPorNombre(string nombre)
        {
            if (nombre is null)
                return BadRequest("El nombre de la lista no existe.");

            var listaNominal = await _db.ListasNominales.AsNoTracking().FirstOrDefaultAsync(c => c.NombreEstado == nombre);
            if (listaNominal is null)
                return NotFound($"No se encontró una lista nominal con el nombre: {nombre}.");

            return listaNominal;
        }

        // Crear Lista Nominal
        [HttpPost] // http://localhost:5220/api/ListasNominales
        public async Task<ActionResult<ListasNominales>> Crear(ListasNominales listaNominal)
        {
            if (listaNominal.IdListaNominal < 1 || listaNominal.IdListaNominal > 32)
                return BadRequest("El IdListaNominal debe estar entre 1 y 32.");

            if (await _db.ListasNominales.AnyAsync(c => c.IdListaNominal == listaNominal.IdListaNominal))
                return Conflict("Ya existe una lista nominal con ese ID.");

            if (await _db.ListasNominales.AnyAsync(c => c.NombreEstado == listaNominal.NombreEstado))
                return BadRequest("Ya existe el nombre de estado indicado.");

            await _db.ListasNominales.AddAsync(listaNominal);
            await _db.SaveChangesAsync();
            //return Ok();
            return CreatedAtAction("GetListasNominales", new { id = listaNominal.IdListaNominal }, listaNominal);
        }

        // Actualizar una Lista Nominal
        [HttpPut] // http://localhost:5220/api/ListasNominales?id=1
        public async Task<IActionResult> Actualizar(int id, ListasNominales listaNominal)
        {
            if (id != listaNominal.IdListaNominal)
                return BadRequest("La información no coincide.");

            if (!await _db.ListasNominales.AnyAsync(c => c.IdListaNominal == id))
                return NotFound(); // regresa un 404

            _db.Entry(listaNominal).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // Eliminar una Lista Nominal
        [HttpDelete] // http://localhost:5220/api/ListasNominales?id=1
        public async Task<IActionResult> Eliminar(byte id)
        {
            var listaNominal = await _db.ListasNominales.FindAsync(id);
            if (listaNominal is null)
                return NotFound();

            bool tieneAdministradores = await _db.Administradores.AnyAsync(a => a.FkidListaNominal == id);
            if (tieneAdministradores)
                return BadRequest("No se puede eliminar la lista nominal porque tiene administradores asignados.");

            bool tieneVotantes = await _db.Votantes.AnyAsync(a => a.FkidListaNominal == id);
            if (tieneVotantes)
                return BadRequest("No se puede eliminar la lista nominal porque tiene votantes asignados.");

            bool tieneVotos = await _db.Votos.AnyAsync(a => a.FkidListaNominal == id);
            if (tieneVotos)
                return BadRequest("No se puede eliminar la lista nominal porque tiene votos asignados.");

            _db.ListasNominales.Remove(listaNominal);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}