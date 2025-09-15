using OperationResult;
using Usuario.Domain.Dto.Request;
using Usuario.Domain.Dto.Response;

namespace Usuario.Domain.Service.Interface;

public interface IUsuarioService
{
    Result PostUsuario(CadastrarUsuarioRequest request);
    Result<List<UsuarioResponse>> GetUsuario();
    Result UpdateUsuario(AtualizarUsuarioRequest request, int id);
    Result RemoverUsuario(int id);
}
