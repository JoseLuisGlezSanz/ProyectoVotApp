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
    [Route("api/Administradores")]
    public class AdministradoresController : ControllerBase
    {
        private readonly VotAppDbContext _db;

        // Crear el constructor
        public AdministradoresController(VotAppDbContext db)
        {
            _db = db;
        }

        // Mostrar todos los administradores
        [HttpGet] // http://localhost:5220/api/Administradores
        public async Task<ActionResult<List<Administradores>>> GetAdministradores()
        {
            return await _db.Administradores.ToListAsync();
        }

        // Mostrar Administrador por Id
        [HttpGet("AdministradorPorId")] // http://localhost:5220/api/Administradores/AdministradorPorId?id=1
        public async Task<ActionResult<Administradores>> GetAdministradorPorId(int id)
        {
            if (id <= 0)
                return BadRequest("El Id del administrador debe ser mayor a 0.");

            var administrador = await _db.Administradores.AsNoTracking().FirstOrDefaultAsync(a => a.IdAdministrador == id);
            if (administrador is null)
                return NotFound($"No se encontró un administrador con el Id: {id}.");

            return administrador;
        }

        // Mostrar Administrador por nombre 
        [HttpGet("AdministradorPorNombre")] // http://localhost:5220/api/Administradores/AdministradorPorNombre?nombre=Juan
        public async Task<ActionResult<Administradores>> GetAdministradorPorNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return BadRequest("El nombre del administrador no puede estar vacío.");

            var administrador = await _db.Administradores.AsNoTracking().FirstOrDefaultAsync(a => a.Nombre == nombre);
            if (administrador is null)
                return NotFound($"No se encontró un administrador con el nombre: {nombre}.");

            return administrador;
        }

        // Crear Administrador
        [HttpPost] // http://localhost:5220/api/Administradores
        public async Task<ActionResult<Administradores>> Crear(Administradores administrador)
        {
            // Validar que exista la Lista Nominal a la que se quiere asignar (Llave foránea)
            bool existeLista = await _db.ListasNominales.AnyAsync(l => l.IdListaNominal == administrador.FkidListaNominal);
            if (!existeLista)
                return BadRequest($"No existe una lista nominal con el Id: {administrador.FkidListaNominal}.");

            // Validar duplicados por Correo
            if (await _db.Administradores.AnyAsync(a => a.Correo == administrador.Correo))
                return Conflict("Ya existe un administrador registrado con ese correo.");

            await _db.Administradores.AddAsync(administrador);
            await _db.SaveChangesAsync();

            return CreatedAtAction("GetAdministradores", new { id = administrador.IdAdministrador }, administrador);
        }

        // Actualizar un Administrador
        [HttpPut] // http://localhost:5220/api/Administradores?id=1
        public async Task<IActionResult> Actualizar(int id, Administradores administrador)
        {
            if (id != administrador.IdAdministrador)
                return BadRequest("La información no coincide.");

            if (!await _db.Administradores.AnyAsync(a => a.IdAdministrador == id))
                return NotFound();

            // Validar que la nueva Lista Nominal exista antes de actualizar
            if (!await _db.ListasNominales.AnyAsync(l => l.IdListaNominal == administrador.FkidListaNominal))
                return BadRequest($"No existe una lista nominal con el Id: {administrador.FkidListaNominal}.");

            _db.Entry(administrador).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // Eliminar un Administrador
        [HttpDelete] // http://localhost:5220/api/Administradores?id=1
        public async Task<IActionResult> Eliminar(int id)
        {
            var administrador = await _db.Administradores.FindAsync(id);
            if (administrador is null)
                return NotFound();

            _db.Administradores.Remove(administrador);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // Inicio de sesión del administrador
        [HttpPost("Login")] // http://localhost:5220/api/Administradores/Login
        public async Task<IActionResult> Login(LoginAdministradoresDTO datos)
        {
            // 1. Validar que los campos no estén vacíos
            if (string.IsNullOrWhiteSpace(datos.Correo) ||
                string.IsNullOrWhiteSpace(datos.Contraseña))
            {
                return BadRequest("El correo y la contraseña son obligatorios.");
            }

            // 2. Buscar al administrador por su correo
            var administrador = await _db.Administradores
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Correo == datos.Correo);

            // 3. Verificar que el administrador exista
            if (administrador == null)
            {
                return Unauthorized("Correo o contraseña incorrectos.");
            }

            // 4. Comparar la contraseña
            if (administrador.Contraseña != datos.Contraseña)
            {
                return Unauthorized("Correo o contraseña incorrectos.");
            }

            // 5. Devolver información del administrador
            return Ok(new
            {
                mensaje = "Inicio de sesión exitoso.",
                idAdministrador = administrador.IdAdministrador,
                nombre = administrador.Nombre,
                apellidos = administrador.Apellidos,
                correo = administrador.Correo,
                fkIdListaNominal = administrador.FkidListaNominal
            });
        }
    }
}