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
        private readonly VotAppDbContext db;

        // Crear el constructor
        public ListasNominalesController(VotAppDbContext db)
        {
            this.db = db;
        }

        // Mostrar todos los Alumnos
        [HttpGet] // http://localhost:5220/api/ListasNominales
        public async Task<ActionResult<List<ListaNominal>>> GetListasNominales()
        {
            return await db.ListaNominal.ToListAsync();
        }
    }
}