using Aplicacao.DTO.Ganho;
using AutoMapper;
using Dominio.Entidades;

namespace Aplicacao.Mapeamento
{
    public class GanhoMapeamento : Profile
    {
        public GanhoMapeamento() {
            CreateMap<CriarGanhoDTO, Ganho>();
            CreateMap<AtualizarGanhoDTO, Ganho>()
                .ForMember(destino => destino.Id, opt => opt.Ignore());
            CreateMap<Ganho, VisualizarGanhoDTO>();
        }
    }
}
