using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Storage.Business.Abstractions.Equipment;
using Storage.Equipment.Dtos;

namespace Storage.Equipment
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class EquipmentController : ControllerBase
    {
        private readonly IEquipmentService _equipmentService;

        public EquipmentController(IEquipmentService equipmentService)
        {
            _equipmentService = equipmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var models = await _equipmentService.GetAllAsync();
            var dtos = models.ToDtoList();
            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var model = await _equipmentService.GetByIdAsync(id);
            if (model == null)
                return NotFound();

            var dto = model.ToDto();
            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EquipmentDto dto)
        {
            try
            {
                var model = EquipmentMapper.ToModel(dto);
                var created = await _equipmentService.CreateAsync(model);
                var createdDto = EquipmentMapper.ToDto(created);
                return CreatedAtAction(nameof(GetById), new { id = createdDto.Id }, createdDto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] EquipmentDto dto)
        {
            try
            {
                var model = EquipmentMapper.ToModel(dto);
                var updated = await _equipmentService.UpdateAsync(model);
                var updatedDto = EquipmentMapper.ToDto(updated);
                return Ok(updatedDto);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _equipmentService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}