using Aplicacao.DTO;
using Aplicacao.DTO.GastoRecorrente;
using AutoMapper;
using Dominio.Entidades;

namespace Aplicacao.Mapeamento
{
    public class ConfiguracaoMapeamento : Profile
    {
        public ConfiguracaoMapeamento() {
            CreateMap<Configuracao, ConfiguracaoDTO>()
                .ForMember(dest => dest.PoupancaValorAtual, opt => opt.MapFrom(src => Math.Round(src.PoupancaValorAtual, 2)))
                .ForMember(dest => dest.FgtsValorAtual, opt => opt.MapFrom(src => Math.Round(src.FgtsValorAtual, 2)))
                .ForMember(dest => dest.FgtsPorcentagemSalario, opt => opt.MapFrom(src => Math.Round(src.FgtsPorcentagemSalario, 2)));

            CreateMap<ConfiguracaoDTO, Configuracao>()
                .ForMember(destino => destino.Id, opt => opt.Ignore());
        }
    }
}
