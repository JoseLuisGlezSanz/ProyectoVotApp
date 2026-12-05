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
    [Route("api/Votantes")]
    public class VotantesController : ControllerBase
    {
        private readonly VotAppDbContext _db;
        // Crear el constructor
        public VotantesController(VotAppDbContext db)
        {
            _db = db;
        }

        // Mostrar todos los votantes
        [HttpGet] // http://localhost:5220/api/Votantes
        public async Task<ActionResult<List<Votantes>>> GetVotantes()
        {
            return await _db.Votantes.ToListAsync();
        }

        // Mostrar Votantes con su Lista Nominal
        [HttpGet("VotantesConListaNominal")] // http://localhost:5220/api/Votantes/VotantesConListaNominal
        public async Task<ActionResult<List<Votantes>>> GetVotantesConListaNominal()
        {
            return await _db
                .Votantes.AsNoTracking()
                .Include(x => x.FkidListaNominalNavigation)
                .ToListAsync();
        }

        // Mostrar Votante por Clave de Elector
        [HttpGet("VotantePorClaveElector")] // http://localhost:5220/api/Votantes/VotantePorClaveElector?claveElector=XXXX
        public async Task<ActionResult<Votantes>> GetVotantePorClaveElector(string claveElector)
        {
            if (string.IsNullOrWhiteSpace(claveElector))
                return BadRequest("La clave de elector no puede estar vacía.");

            var votante = await _db.Votantes.AsNoTracking().FirstOrDefaultAsync(v => v.ClaveElector == claveElector);
            if (votante is null)
                return NotFound($"No se encontró un votante con la clave de elector: {claveElector}.");

            return votante;
        }

        // Mostrar Votante por Correo
        [HttpGet("VotantePorCorreo")] // http://localhost:5220/api/Votantes/VotantePorCorreo?correo=ejemplo@correo.com
        public async Task<ActionResult<Votantes>> GetVotantePorCorreo(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo))
                return BadRequest("El correo no puede estar vacío.");

            var votante = await _db.Votantes.AsNoTracking().FirstOrDefaultAsync(v => v.Correo == correo);
            if (votante is null)
                return NotFound($"No se encontró un votante con el correo: {correo}.");

            return votante;
        }

        // Crear Votante
        [HttpPost] // http://localhost:5220/api/Votantes
        public async Task<ActionResult<Votantes>> Crear(Votantes votante)
        {
            // 1. Validar que la Clave de Elector no esté vacía ni repetida
            if (string.IsNullOrWhiteSpace(votante.ClaveElector))
                return BadRequest("La clave de elector es obligatoria.");

            if (await _db.Votantes.AnyAsync(v => v.ClaveElector == votante.ClaveElector))
                return Conflict("Ya existe un votante registrado con esa clave de elector.");

            // 2. Validar que el Correo no esté repetido
            if (await _db.Votantes.AnyAsync(v => v.Correo == votante.Correo))
                return Conflict("Ya existe un votante registrado con ese correo.");

            // 3. Validar que exista la Lista Nominal asignada (Llave foránea)
            bool existeLista = await _db.ListasNominales.AnyAsync(l => l.IdListaNominal == votante.FkidListaNominal);
            if (!existeLista)
                return BadRequest($"No existe una lista nominal con el Id: {votante.FkidListaNominal}.");

            await _db.Votantes.AddAsync(votante);
            await _db.SaveChangesAsync();

            return CreatedAtAction("GetVotantes", new { claveElector = votante.ClaveElector }, votante);
        }

        // Actualizar un Votante
        [HttpPut] // http://localhost:5220/api/Votantes?claveElector=XXXX
        public async Task<IActionResult> Actualizar(string claveElector, Votantes votante)
        {
            if (claveElector != votante.ClaveElector)
                return BadRequest("La información no coincide.");

            if (!await _db.Votantes.AnyAsync(v => v.ClaveElector == claveElector))
                return NotFound();

            if (!await _db.ListasNominales.AnyAsync(l => l.IdListaNominal == votante.FkidListaNominal))
                return BadRequest($"No existe una lista nominal con el Id: {votante.FkidListaNominal}.");

            var votanteActual = await _db.Votantes.AsNoTracking().FirstOrDefaultAsync(v => v.ClaveElector == claveElector);
            if (votanteActual is null)
                return NotFound();

            if (votanteActual.EstatusVotacion && votanteActual.FkidListaNominal != votante.FkidListaNominal)
                return BadRequest("No se puede cambiar de lista nominal a un votante que ya emitió su voto.");

            _db.Entry(votante).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // Eliminar un Votante
        [HttpDelete] // http://localhost:5220/api/Votantes?claveElector=XXX
        public async Task<IActionResult> Eliminar(string claveElector)
        {
            var votante = await _db.Votantes.FindAsync(claveElector);
            if (votante is null)
                return NotFound();

            // Impedir eliminación si ya emitió su voto
            if (votante.EstatusVotacion)
                return BadRequest("No se puede eliminar el votante porque ya emitió su voto.");

            _db.Votantes.Remove(votante);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // Inicio de sesión del votante
        [HttpPost("Login")] //http://localhost:5220/api/Votantes
        public async Task<IActionResult> Login(LoginVotantesDTO datos)
        {
            // 1. Validar que los campos no estén vacíos
            if (string.IsNullOrWhiteSpace(datos.ClaveElector) ||
                string.IsNullOrWhiteSpace(datos.Contraseña))
            {
                return BadRequest("La clave de elector y la contraseña son obligatorias.");
            }

            // 2. Buscar al votante por su clave de elector
            var votante = await _db.Votantes
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.ClaveElector == datos.ClaveElector);

            // 3. Verificar que el votante exista
            if (votante == null)
            {
                return Unauthorized("Clave de elector o contraseña incorrectas.");
            }

            // 4. Verificar que la credencial esté vigente
            if (!votante.EstadoCredencial)
            {
                return Unauthorized("La credencial del votante no está vigente.");
            }

            // 5. Comparar la contraseña
            if (votante.Contraseña != datos.Contraseña)
            {
                return Unauthorized("Clave de elector o contraseña incorrectas.");
            }

            // 6. Devolver información del votante
            return Ok(new
            {
                mensaje = "Inicio de sesión exitoso.",
                claveElector = votante.ClaveElector,
                nombre = votante.Nombre,
                apellidos = votante.Apellidos,
                correo = votante.Correo,
                estatusVotacion = votante.EstatusVotacion
            });
        }
    }
}