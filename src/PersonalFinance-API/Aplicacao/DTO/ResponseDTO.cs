namespace Aplicacao.DTO
{
    public class ResponseDTO<T>
    {
        public int Codigo { get; set; }
        public string Mensagem { get; set; } = string.Empty;
        public T? Dados { get; set; }

        public ResponseDTO() { }

        public ResponseDTO(int codigo, string mensagem, T? dados = default)
        {
            Codigo = codigo;
            Mensagem = mensagem;
            Dados = dados;
        }

        public ResponseDTO(int codigo, T? dados = default)
        {
            Codigo = codigo;
            Dados = dados;
        }
    }
}
