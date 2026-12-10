using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models;
using CleanSyncPro.Backend.Modules.WorkerManagement.DTOs;
using System.Collections.Generic;
using System.Linq;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EquipmentController : ControllerBase
    {
        private readonly AppDbContext _db;
        public EquipmentController(AppDbContext db) => _db = db;

        /// <summary>
        ///     Return the complete list of equipment items for all workers.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EquipmentDto>>> GetAll()
        {
            var equipment = await _db.EquipmentInventories
                .AsNoTracking()
                .Select(e => new EquipmentDto
                {
                    EquipmentId = e.EquipmentId,
                    WorkerId = e.WorkerId,
                    ItemName = e.ItemName
                })
                .ToListAsync();

            return Ok(equipment);
        }

        [HttpGet("{workerId}")]
        public async Task<ActionResult<IEnumerable<EquipmentDto>>> GetByWorker(int workerId)
        {
            var equipment = await _db.EquipmentInventories
                .Where(e => e.WorkerId == workerId)
                .AsNoTracking()
                .Select(e => new EquipmentDto
                {
                    EquipmentId = e.EquipmentId,
                    WorkerId = e.WorkerId,
                    ItemName = e.ItemName
                })
                .ToListAsync();

            return Ok(equipment);
        }

        [HttpPost]
        public async Task<ActionResult<EquipmentDto>> Add([FromBody] EquipmentDto item)
        {
            var entity = new EquipmentInventory
            {
                WorkerId = item.WorkerId,
                ItemName = item.ItemName
            };

            _db.EquipmentInventories.Add(entity);
            await _db.SaveChangesAsync();

            item.EquipmentId = entity.EquipmentId;
            return CreatedAtAction(nameof(GetByWorker), new { workerId = item.WorkerId }, item);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<EquipmentDto>> Update(int id, [FromBody] EquipmentDto item)
        {
            if (id != item.EquipmentId)
            {
                return BadRequest();
            }

            var entity = await _db.EquipmentInventories.FindAsync(id);
            if (entity == null)
            {
                return NotFound();
            }

            entity.ItemName = item.ItemName;
            entity.WorkerId = item.WorkerId;
            await _db.SaveChangesAsync();

            return Ok(new EquipmentDto
            {
                EquipmentId = entity.EquipmentId,
                WorkerId = entity.WorkerId,
                ItemName = entity.ItemName
            });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.EquipmentInventories.FindAsync(id);
            if (entity == null)
            {
                return NotFound();
            }

            _db.EquipmentInventories.Remove(entity);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
