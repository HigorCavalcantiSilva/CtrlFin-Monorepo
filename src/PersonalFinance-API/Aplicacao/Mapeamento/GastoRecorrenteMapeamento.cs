using Aplicacao.DTO.GastoRecorrente;
using AutoMapper;
using Dominio.Entidades;

namespace Aplicacao.Mapeamento
{
    public class GastoRecorrenteMapeamento : Profile
    {
        public GastoRecorrenteMapeamento() {
            CreateMap<CriarGastoRecorrenteDTO, GastoRecorrente>();
            CreateMap<AtualizarGastoRecorrenteDTO, GastoRecorrente>()
                .ForMember(destino => destino.Id, opt => opt.Ignore());
            CreateMap<GastoRecorrente, VisualizarGastoRecorrenteDTO>();
        }
    }
}
