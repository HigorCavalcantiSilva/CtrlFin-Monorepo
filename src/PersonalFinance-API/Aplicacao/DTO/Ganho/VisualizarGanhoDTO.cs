namespace Aplicacao.DTO.Ganho
{
    public class VisualizarGanhoDTO : GanhoDTO
    {
        public int Id { get; set; }
        public bool Ativo { get; set; }
        public int? GanhoRecorrenteId { get; set; }
    }
}
