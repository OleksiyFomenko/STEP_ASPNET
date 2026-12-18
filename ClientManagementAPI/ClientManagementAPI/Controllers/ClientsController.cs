using ClientManagementAPI.Data;
using ClientManagementAPI.DTO.ClientDTO;
using ClientManagementAPI.Exceptions;
using ClientManagementAPI.Filters;
using ClientManagementAPI.Model;
using ClientManagementAPI.Services;
using ClientManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClientManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly IClientsService _service;
        private readonly ILogger<ClientsController> _logger;

        public ClientsController(
            IClientsService service,
            ILogger<ClientsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet("{id}")]
        //[Authorize(Policy = "ReadClients")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation(
            "GET request received for client {ClientId}",
            id
            );
            var client = await _service.GetByIdAsync(id);

            if (client == null)
                return NotFound();

            return Ok(client);
        }

        [HttpGet]
        [Authorize(Policy = "ReadClients")]
        public async Task<IActionResult> GetAll()
        {
            var clients = await _service.GetAllAsync();

            return Ok(clients);
        }

        [HttpPost]
        [Authorize(Policy = "ManageClients")]
        public async Task<IActionResult> Create(ClientCreateDto dto)
        {
            var client = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = client.Id },
                client
            );
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "ManageClients")]
        public async Task<IActionResult> UpdateClient(
    int id,
    ClientUpdateDto dto)
        {
            var result = await _service.UpdateAsync(id, dto);

            if (result.Id == null)
            {
                return NotFound();
            }

            return NoContent();
        }


        [HttpDelete("{id}")]
        [Authorize(Policy = "DeleteClients")]
        public async Task<IActionResult> Delete(int id)
        { 
            // можна зробити або так, або перехоплювач помилок 
            try
            {
                await _service.DeleteAsync(id);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
        }

    }
}