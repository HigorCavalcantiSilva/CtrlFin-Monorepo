namespace PersonalFinance_API.InjecaoDependencia
{
    public static class SwaggerDependencia
    {
        public static IServiceCollection ConfigurarSwagger(this IServiceCollection servicos)
        {
            servicos.AddEndpointsApiExplorer();
            servicos.AddSwaggerGen();

            return servicos;
        }
    }
}
