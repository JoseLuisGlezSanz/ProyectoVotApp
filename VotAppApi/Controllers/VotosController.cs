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
    [Route("api/Votos")]
    public class VotosController : ControllerBase
    {
        private readonly VotAppDbContext _db;

        // Crear el constructor
        public VotosController(VotAppDbContext db)
        {
            _db = db;
        }

        // Mostrar todos los votos
        [HttpGet] // http://localhost:5220/api/Votos
        public async Task<ActionResult<List<Votos>>> GetVotos()
        {
            return await _db.Votos.ToListAsync();
        }

        // Mostrar Votos con Candidato y Lista Nominal
        [HttpGet("VotosConDetalles")] // http://localhost:5220/api/Votos/VotosConDetalles
        public async Task<ActionResult<List<Votos>>> GetVotosConDetalles()
        {
            return await _db
                .Votos.AsNoTracking()
                .Include(x => x.FkidCandidatoNavigation)
                .Include(x => x.FkidListaNominalNavigation)
                .ToListAsync();
        }

        // Mostrar Votos por Lista Nominal (Estado)
        [HttpGet("VotosPorListaNominal")] // http://localhost:5220/api/Votos/VotosPorListaNominal?idListaNominal=1
        public async Task<ActionResult<List<Votos>>> GetVotosPorListaNominal(byte idListaNominal)
        {
            if (idListaNominal < 1 || idListaNominal > 32)
                return BadRequest("El Id de la lista nominal debe estar entre 1 y 32.");

            return await _db
                .Votos.AsNoTracking()
                .Where(v => v.FkidListaNominal == idListaNominal)
                .ToListAsync();
        }

        // Mostrar Voto por Id
        [HttpGet("VotoPorId")] // http://localhost:5220/api/Votos/VotoPorId?id=1
        public async Task<ActionResult<Votos>> GetVotoPorId(long id)
        {
            if (id <= 0)
                return BadRequest("El Id del voto debe ser mayor a 0.");

            var voto = await _db.Votos.AsNoTracking().FirstOrDefaultAsync(v => v.IdVoto == id);
            if (voto is null)
                return NotFound($"No se encontró un voto con el Id: {id}.");

            return voto;
        }

        // Crear Voto directo 
        [HttpPost] // http://localhost:5220/api/Votos
        public async Task<ActionResult<Votos>> Crear(Votos voto)
        {
            var listaNominal = await _db.ListasNominales.FindAsync(voto.FkidListaNominal);
            if (listaNominal is null)
                return BadRequest($"No existe una lista nominal con el Id: {voto.FkidListaNominal}.");

            if (!listaNominal.Activa)
                return BadRequest("La lista nominal indicada no está activa para recibir votos.");

            if (!await _db.Candidatos.AnyAsync(c => c.IdCandidato == voto.FkidCandidato))
                return BadRequest($"No existe un candidato con el Id: {voto.FkidCandidato}.");

            // Si no se envía fecha, asignar la actual del servidor
            if (voto.FechaHoraEmision == default)
                voto.FechaHoraEmision = DateTime.Now;

            await _db.Votos.AddAsync(voto);
            await _db.SaveChangesAsync();

            return CreatedAtAction("GetVotos", new { id = voto.IdVoto }, voto);
        }

        // Emitir Voto validando al Votante
        [HttpPost("EmitirVoto")] // http://localhost:5220/api/Votos/EmitirVoto?claveElector=GNSNJL04122230H300
        public async Task<ActionResult<Votos>> EmitirVoto(string claveElector, Votos voto)
        {
            if (string.IsNullOrWhiteSpace(claveElector))
                return BadRequest("La clave de elector es obligatoria.");

            var votante = await _db.Votantes.FindAsync(claveElector);
            if (votante is null)
                return NotFound("No se encontró un votante con esa clave de elector.");

            if (!votante.EstadoCredencial)
                return BadRequest("La credencial del votante no está vigente.");

            if (votante.EstatusVotacion)
                return Conflict("Este votante ya emitió su voto anteriormente.");

            var listaNominal = await _db.ListasNominales.FindAsync(votante.FkidListaNominal);
            if (listaNominal is null || !listaNominal.Activa)
                return BadRequest("La lista nominal del votante no está activa.");

            if (!await _db.Candidatos.AnyAsync(c => c.IdCandidato == voto.FkidCandidato))
                return BadRequest($"No existe un candidato con el Id: {voto.FkidCandidato}.");

            // Asegurar que el voto se registre en la lista nominal del votante y con la hora actual
            voto.FkidListaNominal = votante.FkidListaNominal;
            voto.FechaHoraEmision = DateTime.Now;

            // Marcar que el votante ya votó y guardar ambos cambios juntos
            votante.EstatusVotacion = true;
            await _db.Votos.AddAsync(voto);
            await _db.SaveChangesAsync();

            return CreatedAtAction("GetVotos", new { id = voto.IdVoto }, voto);
        }

        // Nota: Por integridad electoral, los votos no se deben editar ni eliminar una vez emitidos.
        // Si necesitas métodos Put o Delete para pruebas escolares, avísame y los agregamos.
    }
}