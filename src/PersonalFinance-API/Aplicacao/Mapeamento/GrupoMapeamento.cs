using Aplicacao.DTO.Grupo;
using AutoMapper;
using Dominio.Entidades;

namespace Aplicacao.Mapeamento
{
    public class GrupoMapeamento : Profile
    {
        public GrupoMapeamento() {
            CreateMap<CriarGrupoDTO, Grupo>();
            CreateMap<AtualizarGrupoDTO, Grupo>()
                .ForMember(destino => destino.Id, opt => opt.Ignore());
            CreateMap<Grupo, VisualizarGrupoDTO>();
        }
    }
}
