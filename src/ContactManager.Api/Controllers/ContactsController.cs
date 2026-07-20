using ContactManager.Application.Abstractions;
using ContactManager.Application.Contacts.DTOs;
using ContactManager.Application.Contacts.Requests;
using Microsoft.AspNetCore.Mvc;

namespace ContactManager.Api.Controllers;

[ApiController]
[Route("api/contacts")]
public sealed class ContactsController(IContactService contactService)
    : ControllerBase
{
    /// <summary>
    /// Cria um novo contato ativo.
    /// </summary>
    /// <remarks>
    /// O contato deve possuir pelo menos 18 anos e a data de nascimento
    /// não pode ser maior que a data atual.
    /// A idade é calculada em tempo de execução e não é armazenada no banco.
    /// </remarks>
    /// <param name="request">Dados do novo contato.</param>
    /// <param name="cancellationToken">
    /// Token para cancelamento da requisição.
    /// </param>
    /// <returns>O contato criado.</returns>
    [HttpPost]
    [ProducesResponseType<ContactResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ContactResponse>> Create(
        CreateContactRequest request,
        CancellationToken cancellationToken)
    {
        var contact = await contactService.CreateAsync(
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = contact.Id },
            contact);
    }

    /// <summary>
    /// Lista todos os contatos ativos.
    /// </summary>
    /// <remarks>
    /// Contatos inativos não são incluídos na listagem.
    /// </remarks>
    /// <param name="cancellationToken">
    /// Token para cancelamento da requisição.
    /// </param>
    /// <returns>Os contatos ativos ordenados pelo nome.</returns>
    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<ContactResponse>>(
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<ContactResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var contacts = await contactService.GetAllAsync(
            cancellationToken);

        return Ok(contacts);
    }

    /// <summary>
    /// Retorna os detalhes de um contato ativo.
    /// </summary>
    /// <remarks>
    /// Caso o contato não exista ou esteja inativo, será retornado 404.
    /// </remarks>
    /// <param name="id">Identificador do contato.</param>
    /// <param name="cancellationToken">
    /// Token para cancelamento da requisição.
    /// </param>
    /// <returns>Os dados do contato.</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<ContactResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContactResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var contact = await contactService.GetByIdAsync(
            id,
            cancellationToken);

        return Ok(contact);
    }

    /// <summary>
    /// Atualiza os dados de um contato ativo.
    /// </summary>
    /// <remarks>
    /// Esta é uma atualização completa dos dados editáveis.
    /// Nome, data de nascimento e sexo devem ser enviados.
    /// Contatos inativos não podem ser editados.
    /// </remarks>
    /// <param name="id">Identificador do contato.</param>
    /// <param name="request">Novos dados do contato.</param>
    /// <param name="cancellationToken">
    /// Token para cancelamento da requisição.
    /// </param>
    /// <returns>O contato atualizado.</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType<ContactResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContactResponse>> Update(
        Guid id,
        UpdateContactRequest request,
        CancellationToken cancellationToken)
    {
        var contact = await contactService.UpdateAsync(
            id,
            request,
            cancellationToken);

        return Ok(contact);
    }

    /// <summary>
    /// Ativa um contato existente.
    /// </summary>
    /// <remarks>
    /// Após a ativação, o contato volta a ficar disponível para
    /// listagem, visualização e edição.
    /// </remarks>
    /// <param name="id">Identificador do contato.</param>
    /// <param name="cancellationToken">
    /// Token para cancelamento da requisição.
    /// </param>
    [HttpPatch("{id:guid}/activate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Activate(
        Guid id,
        CancellationToken cancellationToken)
    {
        await contactService.ActivateAsync(
            id,
            cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Desativa um contato ativo sem excluí-lo.
    /// </summary>
    /// <remarks>
    /// O contato permanece armazenado no banco, mas não fica disponível
    /// para listagem, visualização ou edição.
    /// </remarks>
    /// <param name="id">Identificador do contato.</param>
    /// <param name="cancellationToken">
    /// Token para cancelamento da requisição.
    /// </param>
    [HttpPatch("{id:guid}/deactivate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(
        Guid id,
        CancellationToken cancellationToken)
    {
        await contactService.DeactivateAsync(
            id,
            cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Exclui definitivamente um contato.
    /// </summary>
    /// <remarks>
    /// Diferentemente da desativação, esta operação remove fisicamente
    /// o registro do banco de dados.
    /// </remarks>
    /// <param name="id">Identificador do contato.</param>
    /// <param name="cancellationToken">
    /// Token para cancelamento da requisição.
    /// </param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        await contactService.DeleteAsync(
            id,
            cancellationToken);

        return NoContent();
    }
}
