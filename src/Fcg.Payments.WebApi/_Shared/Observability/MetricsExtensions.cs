using Prometheus;

namespace Fcg.Payments.WebApi._Shared.Observability;

public static class MetricsExtensions
{
    /// <summary>
    /// Latencia e contagem de requisicoes no formato Prometheus. Deve vir antes do <c>UseExceptionHandler</c>, que
    /// limpa o endpoint ao tratar um erro: ele e restaurado aqui para a metrica do erro manter a rota.
    /// </summary>
    public static WebApplication UseRequestMetrics(this WebApplication app)
    {
        app.UseHttpMetrics();
        app.Use(async (context, next) =>
        {
            var endpoint = context.GetEndpoint();
            await next(context);
            context.SetEndpoint(endpoint);
        });

        return app;
    }
}
