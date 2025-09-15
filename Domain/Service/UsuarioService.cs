using Usuario.Domain.Dto;
using Usuario.Domain.Dto.Request;
using Usuario.Domain.Dto.Response;
using Usuario.Domain.Model;
using Usuario.Domain.Service.Interface;
using Usuario.Infra.Data;
using AutoMapper;
using OperationResult;

namespace Usuario.Domain.Service;

public class UsuarioService(Repository _repo, IMapper _mapper) : IUsuarioService
{
    public Result PostUsuario(CadastrarUsuarioRequest request)
    {
        var cpfexistente = _repo.GetAll<UsuarioEntidade>()
                                .Where(u => u.Cpf == request.Cpf)
                                .Any();
        if (cpfexistente)
            return Result.Error(new Exception("CPF já cadastrado no sistema."));

        var usuario = _mapper.Map<UsuarioEntidade>(request);

        _repo.Add(usuario);

        return Result.Success();
    }

    public Result<List<UsuarioResponse>> GetUsuario()
    {
        var usuarios = _repo.GetAll<UsuarioEntidade>()
                            .Take(10)
                            .Select(u => new UsuarioResponse
                            {
                                
                                Cpf = u.Cpf,
                                DataNascimento = u.DataNascimento,
                                Email = u.Email,
                                Id = u.Id,
                                Nacionalidade = u.Nacionalidade,
                                Naturalidade = u.Naturalidade,
                                Nome = u.Nome,
                                Sexo = u.Sexo,
                                DataCadastro = DateTime.Now,
                            })
                            .ToList();

        return Result.Success(usuarios);
    }

    public Result UpdateUsuario(AtualizarUsuarioRequest request, int id)
    {
        var usuarioExistente = _repo.GetAll<UsuarioEntidade>()
                                .Where(u => u.Id == id)
                                .FirstOrDefault();
        if (usuarioExistente == null)
            return Result.Error(new Exception("Usuario não encontrado no sistema."));

        var usuario = _mapper.Map<UsuarioEntidade>(request);
        usuario.Id = id;
        usuarioExistente.DataAtualizacao = DateTime.Now;

        _repo.Update(usuario);

        return Result.Success();
    }

    public Result RemoverUsuario(int id)
    {
        var usuarioExistente = _repo.GetById<UsuarioEntidade>(id);

        if (usuarioExistente is null)
            return Result.Error(new Exception("Usuario não encontrado no sistema."));

        _repo.Remove<UsuarioEntidade>(id);

        return Result.Success();
    }


}
