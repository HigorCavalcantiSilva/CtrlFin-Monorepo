using Aplicacao.DTO.Gasto;
using AutoMapper;
using Dominio.Entidades;

namespace Aplicacao.Mapeamento
{
    public class GastoMapeamento : Profile
    {
        public GastoMapeamento() {
            CreateMap<CriarGastoDTO, Gasto>()
                .ForMember(destino => destino.Pago, opt => opt.MapFrom(origem => origem.Recebido))
                .ForMember(destino => destino.TotalParcelas, opt => opt.MapFrom(origem =>
                    origem.QuantidadeParcelas > 1 ? origem.QuantidadeParcelas : (int?)null))
                .ForMember(destino => destino.AtualParcela, opt => opt.MapFrom(origem =>
                    origem.QuantidadeParcelas > 1 ? 1 : (int?)null));
            CreateMap<AtualizarGastoDTO, Gasto>()
                .ForMember(destino => destino.Id, opt => opt.Ignore())
                .ForMember(destino => destino.Pago, opt => opt.MapFrom(origem => origem.Recebido));
            CreateMap<Gasto, VisualizarGastoDTO>()
                .ForMember(destino => destino.Recebido, opt => opt.MapFrom(origem => origem.Pago))
                .ForMember(destino => destino.QuantidadeParcelas, opt => opt.MapFrom(origem => origem.TotalParcelas ?? 1));
            CreateMap<Gasto, Gasto>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
        }
    }
}
