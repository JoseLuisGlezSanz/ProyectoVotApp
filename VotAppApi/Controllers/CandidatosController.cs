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
    [Route("api/Candidatos")]
    public class CandidatosController : ControllerBase
    {
        private readonly VotAppDbContext _db;

        // Crear el constructor
        public CandidatosController(VotAppDbContext db)
        {
            _db = db;
        }

        // Mostrar todos los candidatos
        [HttpGet] // http://localhost:5220/api/Candidatos
        public async Task<ActionResult<List<Candidatos>>> GetCandidatos()
        {
            return await _db.Candidatos.ToListAsync();
        }

        // Mostrar Candidatos con sus Votos
        [HttpGet("CandidatosConVotos")] // http://localhost:5220/api/Candidatos/CandidatosConVotos
        public async Task<ActionResult<List<Candidatos>>> GetCandidatosConVotos()
        {
            return await _db
                .Candidatos.AsNoTracking()
                .Include(x => x.Votos)
                .ToListAsync();
        }

        // Mostrar Candidato por Id
        [HttpGet("CandidatoPorId")] // http://localhost:5220/api/Candidatos/CandidatoPorId?id=1
        public async Task<ActionResult<Candidatos>> GetCandidatoPorId(int id)
        {
            if (id <= 0)
                return BadRequest("El Id del candidato debe ser mayor a 0.");

            var candidato = await _db.Candidatos.AsNoTracking().FirstOrDefaultAsync(c => c.IdCandidato == id);
            if (candidato is null)
                return NotFound($"No se encontró un candidato con el Id: {id}.");

            return candidato;
        }

        // Mostrar Candidato por Nombre
        [HttpGet("CandidatoPorNombre")] // http://localhost:5220/api/Candidatos/CandidatoPorNombre?nombre=Juan
        public async Task<ActionResult<Candidatos>> GetCandidatoPorNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return BadRequest("El nombre del candidato no puede estar vacío.");

            var candidato = await _db.Candidatos.AsNoTracking().FirstOrDefaultAsync(c => c.NombreCandidato == nombre);
            if (candidato is null)
                return NotFound($"No se encontró un candidato con el nombre: {nombre}.");

            return candidato;
        }

        // Resultados generales: Conteo de votos por candidato (ordenados de mayor a menor)
        [HttpGet("Resultados")] // http://localhost:5220/api/Candidatos/Resultados
        public async Task<IActionResult> GetResultados()
        {
            int totalVotosGeneral = await _db.Votos.CountAsync();

            var resultados = await _db.Candidatos
                .AsNoTracking()
                .Select(c => new
                {
                    c.IdCandidato,
                    c.NombreCandidato,
                    c.PartidoCoalicion,
                    TotalVotos = c.Votos.Count(),
                    Porcentaje = totalVotosGeneral > 0
                        ? Math.Round((double)c.Votos.Count() * 100 / totalVotosGeneral, 2)
                        : 0
                })
                .OrderByDescending(r => r.TotalVotos)
                .ToListAsync();

            return Ok(new
            {
                TotalVotosEmitidos = totalVotosGeneral,
                Candidatos = resultados
            });
        }

        // Resultados por Estado / Lista Nominal
        [HttpGet("ResultadosPorEstado")] // http://localhost:5220/api/Candidatos/ResultadosPorEstado?idListaNominal=1
        public async Task<IActionResult> GetResultadosPorEstado(byte idListaNominal)
        {
            var listaNominal = await _db.ListasNominales.AsNoTracking()
                .FirstOrDefaultAsync(l => l.IdListaNominal == idListaNominal);

            if (listaNominal is null)
                return NotFound($"No existe una lista nominal con el Id: {idListaNominal}.");

            int totalVotosEstado = await _db.Votos.CountAsync(v => v.FkidListaNominal == idListaNominal);

            var resultados = await _db.Candidatos
                .AsNoTracking()
                .Select(c => new
                {
                    c.IdCandidato,
                    c.NombreCandidato,
                    c.PartidoCoalicion,
                    TotalVotos = c.Votos.Count(v => v.FkidListaNominal == idListaNominal),
                    Porcentaje = totalVotosEstado > 0
                        ? Math.Round((double)c.Votos.Count(v => v.FkidListaNominal == idListaNominal) * 100 / totalVotosEstado, 2)
                        : 0
                })
                .OrderByDescending(r => r.TotalVotos)
                .ToListAsync();

            return Ok(new
            {
                Estado = listaNominal.NombreEstado,
                TotalVotosEmitidos = totalVotosEstado,
                Candidatos = resultados
            });
        }

        // Crear Candidato
        [HttpPost] // http://localhost:5220/api/Candidatos
        public async Task<ActionResult<Candidatos>> Crear(Candidatos candidato)
        {
            if (string.IsNullOrWhiteSpace(candidato.NombreCandidato))
                return BadRequest("El nombre del candidato es obligatorio.");

            if (await _db.Candidatos.AnyAsync(c => c.NombreCandidato == candidato.NombreCandidato))
                return Conflict("Ya existe un candidato registrado con ese nombre.");

            await _db.Candidatos.AddAsync(candidato);
            await _db.SaveChangesAsync();

            return CreatedAtAction("GetCandidatos", new { id = candidato.IdCandidato }, candidato);
        }

        // Actualizar un Candidato
        [HttpPut] // http://localhost:5220/api/Candidatos?id=1
        public async Task<IActionResult> Actualizar(int id, Candidatos candidato)
        {
            if (id != candidato.IdCandidato)
                return BadRequest("La información no coincide.");

            if (!await _db.Candidatos.AnyAsync(c => c.IdCandidato == id))
                return NotFound();

            _db.Entry(candidato).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // Eliminar un Candidato
        [HttpDelete] // http://localhost:5220/api/Candidatos?id=1
        public async Task<IActionResult> Eliminar(int id)
        {
            var candidato = await _db.Candidatos.FindAsync(id);
            if (candidato is null)
                return NotFound();

            // Evitar borrar un candidato si ya recibió votos
            bool tieneVotos = await _db.Votos.AnyAsync(v => v.FkidCandidato == id);
            if (tieneVotos)
                return BadRequest("No se puede eliminar el candidato porque ya tiene votos registrados.");

            _db.Candidatos.Remove(candidato);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}