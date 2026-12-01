using Infra.Interfaces.Repositorios;
using Infra.Repositorios;

namespace PersonalFinance_API.InjecaoDependencia;

public static class RepositorioDependencia
{
    public static IServiceCollection ConfigurarRepositorios(this IServiceCollection servicos)
    {
        servicos.AddScoped<IConfiguracaoRepositorio, ConfiguracaoRepositorio>();
        servicos.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
        servicos.AddScoped<IGanhoRepositorio, GanhoRepositorio>();
        servicos.AddScoped<IGanhoRecorrenteRepositorio, GanhoRecorrenteRepositorio>();
        servicos.AddScoped<IGastoRepositorio, GastoRepositorio>();
        servicos.AddScoped<IGastoRecorrenteRepositorio, GastoRecorrenteRepositorio>();
        servicos.AddScoped<IGrupoRepositorio, GrupoRepositorio>();

        return servicos;
    }
}