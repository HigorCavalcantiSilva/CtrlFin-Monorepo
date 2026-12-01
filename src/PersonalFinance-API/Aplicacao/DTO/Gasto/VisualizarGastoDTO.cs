namespace Aplicacao.DTO.Gasto
{
    public class VisualizarGastoDTO : GastoDTO
    {
        public int Id { get; set; }
        public bool Ativo { get; set; }
        public int? GastoParcelaInicialId { get; set; }
        public int? GastoRecorrenteId { get; set; }
        public int? AtualParcela { get; set; }
        public int? TotalParcelas { get; set; }
    }
}
