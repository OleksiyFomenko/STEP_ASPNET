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
            var query = new GetAllClientsQuery();
            
            var result = await _sender.Send(
           query,
           cancellationToken
       );

            return Ok(result);
        }

        // GET: api/clients/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(
    int id,
    CancellationToken cancellationToken)
        {
            var query = new GetClientByIdQuery(id);

            var result = await _sender.Send(
                query,
                cancellationToken
            );

            return Ok(result);
        }


        // POST: api/clients
        [HttpPost]
        public async Task<IActionResult> Create(
    ClientCreateDto dto,
    CancellationToken cancellationToken)
        {
            var command = new CreateClientCommand(
                dto.FullName,
                dto.Email,
                dto.Phone
            );

            var result = await _sender.Send(
                command,
                cancellationToken
            );

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                result
            );
        }


        // PUT: api/clients/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            ClientUpdateDto dto,
            CancellationToken cancellationToken)
        {
            var command = new UpdateClientCommand(
                id,
                dto.FullName,
                dto.Email,
                dto.Phone);


            var result = await _sender.Send(
                command,
                cancellationToken
            );

            return Ok(result);
        }

        // DELETE: api/clients/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            var command = new DeleteClientCommand(id);
            await _sender.Send(
                command,
                cancellationToken);

            return NoContent();
        }
    }
}

