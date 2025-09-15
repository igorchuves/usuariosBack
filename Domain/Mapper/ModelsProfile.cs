using AutoMapper;
using Usuario.Domain.Dto.Request;
using Usuario.Domain.Model;

namespace Stuo.SuperApp.Expenses.WebApi.Mapper
{
    public class ModelsProfile : Profile
    {
        public ModelsProfile()
        {
            CreateMap<CadastrarUsuarioRequest, UsuarioEntidade>();
            CreateMap<AtualizarUsuarioRequest, UsuarioEntidade>();
        }
    }
}
