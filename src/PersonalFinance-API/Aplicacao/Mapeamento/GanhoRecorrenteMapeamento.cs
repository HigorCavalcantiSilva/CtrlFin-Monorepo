using Aplicacao.DTO.GanhoRecorrente;
using AutoMapper;
using Dominio.Entidades;

namespace Aplicacao.Mapeamento
{
    public class GanhoRecorrenteMapeamento : Profile
    {
        public GanhoRecorrenteMapeamento() {
            CreateMap<CriarGanhoRecorrenteDTO, GanhoRecorrente>();
            CreateMap<AtualizarGanhoRecorrenteDTO, GanhoRecorrente>()
                .ForMember(destino => destino.Id, opt => opt.Ignore());
            CreateMap<GanhoRecorrente, VisualizarGanhoRecorrenteDTO>();
        }
    }
}
