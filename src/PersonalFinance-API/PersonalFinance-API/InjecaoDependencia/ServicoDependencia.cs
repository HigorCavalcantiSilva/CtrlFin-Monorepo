using Aplicacao.Interfaces.Servicos;
using Aplicacao.Servicos;
using Dominio.Entidades;
using Microsoft.AspNetCore.Identity;

namespace PersonalFinance_API.InjecaoDependencia
{
    public static class ServicoDependencia
    {
        public static IServiceCollection ConfigurarServicos(this IServiceCollection servicos)
        {
            servicos.AddAutoMapper(cfg =>
            {
                cfg.AddMaps(
                    typeof(ConfiguracaoServico).Assembly,
                    typeof(GanhoServico).Assembly,
                    typeof(GanhoRecorrenteServico).Assembly,
                    typeof(GastoServico).Assembly,
                    typeof(GastoRecorrenteServico).Assembly,
                    typeof(GrupoServico).Assembly,
                    typeof(ParcelamentoServico).Assembly,
                    typeof(ProjecaoFinanceiraServico).Assembly
                );
            });

            servicos.AddScoped<IConfiguracaoServico, ConfiguracaoServico>();
            servicos.AddScoped<IAutenticacaoServico, AutenticacaoServico>();
            servicos.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
            servicos.AddScoped<IGanhoServico, GanhoServico>();
            servicos.AddScoped<IGanhoRecorrenteServico, GanhoRecorrenteServico>();
            servicos.AddScoped<IGastoServico, GastoServico>();
            servicos.AddScoped<IGastoRecorrenteServico, GastoRecorrenteServico>();
            servicos.AddScoped<IGrupoServico, GrupoServico>();
            servicos.AddScoped<IParcelamentoServico, ParcelamentoServico>();
            servicos.AddScoped<IProjecaoFinanceiraServico, ProjecaoFinanceiraServico>();

            return servicos;
        }
    }
}