using ClientManagementAPI.CQRS.Commands;
using ClientManagementAPI.CQRS.Queries;
using ClientManagementAPI.DTO.ClientDTO;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ClientManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientsControllerCQRS : ControllerBase
    {
        private readonly ISender _sender;

        public ClientsControllerCQRS(ISender sender)
        {
            _sender = sender;
        }

        // GET: api/clients
        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var clients = await _sender.Send(
                new GetAllClientsQuery(),
                cancellationToken);

            return Ok(clients);
        }

        // GET: api/clients/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(
            int id,
            CancellationToken cancellationToken)
        {
            var client = await _sender.Send(
                new GetClientByIdQuery { Id = id },
                cancellationToken);

            if (client == null)
                return NotFound();

            return Ok(client);
        }

        // POST: api/clients
        [HttpPost]
        public async Task<IActionResult> Create(
            ClientCreateDto dto,
            CancellationToken cancellationToken)
        {
            var command = new CreateClientCommand
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Phone = dto.Phone
            };

            var clientId = await _sender.Send(
                command,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = clientId },
                new { id = clientId });
        }

        // PUT: api/clients/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            ClientUpdateDto dto,
            CancellationToken cancellationToken)
        {
            var command = new UpdateClientCommand
            {
                Id = id,
                FullName = dto.FullName,
                Email = dto.Email,
                Phone = dto.Phone
            };

            await _sender.Send(
                command,
                cancellationToken);

            return NoContent();
        }

        // DELETE: api/clients/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            await _sender.Send(
                new DeleteClientCommand { Id = id },
                cancellationToken);

            return NoContent();
        }
    }
}

