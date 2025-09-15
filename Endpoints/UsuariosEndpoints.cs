using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Usuario.Domain.Dto.Request;
using Usuario.Domain.Service.Interface;

namespace Usuario.Endpoints;

public static class UsuariosEndpoints
{
    public static void UsuariosEndpointsMap(this IEndpointRouteBuilder app)
    {
        const string baseRoute = "api/v1/usuarios";

        app.MapPost(baseRoute, RegistrarUsuario)
            .WithName("Registrar Pontuação")
            .WithTags("Usuario")
            .Produces(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest);

        app.MapGet($"{baseRoute}", GetUsuarios)
            .WithName("Get Usuario")
            .WithTags("Usuario")
            .Produces(StatusCodes.Status200OK);

        app.MapPut($"{baseRoute}/{{id}}", UpdateUsuario)
            .WithName("Update Usuario")
            .WithTags("Usuario")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        app.MapDelete($"{baseRoute}/{{id}}", DeleteUsuario)
            .WithName("Delete Usuario")
            .WithTags("Usuario")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> RegistrarUsuario(
        [FromBody] CadastrarUsuarioRequest request,
        [FromServices] IUsuarioService service,
        [FromServices] IValidator<CadastrarUsuarioRequest> validator,
        CancellationToken cancellationToken)
    {
        var validacao = await validator.ValidateAsync(request, cancellationToken);

        if (!validacao.IsValid)
        {
            var errors = string.Join(" | ", validacao.Errors.Select(e => e.ErrorMessage));
            return Results.BadRequest(errors);
        }

        var result = service.PostUsuario(request);

        if (!result)
            return Results.BadRequest(result.Exception!.Message);

        return Results.Ok();
    }
    
    private static async Task<IResult> GetUsuarios(
        [FromServices] IUsuarioService service,
        CancellationToken cancellationToken)
    {
        var usuarios = service.GetUsuario();
        return Results.Ok(usuarios.Value);
    }

    private static async Task<IResult> UpdateUsuario(
        [FromRoute] int id,
        [FromBody] AtualizarUsuarioRequest request,
        [FromServices] IUsuarioService service,
        [FromServices] IValidator<AtualizarUsuarioRequest> validator,
        CancellationToken cancellationToken)
    {
        var validacao = await validator.ValidateAsync(request, cancellationToken);

        if (!validacao.IsValid)
        {
            var errors = string.Join(" | ", validacao.Errors.Select(e => e.ErrorMessage));
            return Results.BadRequest(errors);
        }

        var result = service.UpdateUsuario(request, id);

        if (!result)
            return Results.BadRequest(result.Exception!.Message);

        return Results.Ok();
    }

    private static async Task<IResult> DeleteUsuario(
        [FromRoute] int id,
        [FromServices] IUsuarioService service,
        CancellationToken cancellationToken)
    {
        var result = service.RemoverUsuario(id);

        if (!result)
            return Results.BadRequest(result.Exception!.Message);

        return Results.Ok();
    }
}
