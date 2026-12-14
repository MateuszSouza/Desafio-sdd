using EncurtadorLinks.Api.Aplicacao.Abstracoes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace EncurtadorLinks.Testes.Integracao;

public sealed class AplicacaoWebFabrica : WebApplicationFactory<Program>
{
    public Func<Uri, bool> VerificadorUrlResposta { get; set; } = _ => true;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureServices(servicos =>
        {
            var descritores = servicos.Where(s => s.ServiceType == typeof(IVerificadorUrl)).ToList();
            foreach (var descritor in descritores)
                servicos.Remove(descritor);

            servicos.AddSingleton<IVerificadorUrl>(new VerificadorUrlDelegado(uri => VerificadorUrlResposta(uri)));
        });
    }

    private sealed class VerificadorUrlDelegado : IVerificadorUrl
    {
        private readonly Func<Uri, bool> _verificar;

        public VerificadorUrlDelegado(Func<Uri, bool> verificar)
        {
            _verificar = verificar;
        }

        public Task<bool> UrlFuncionaAsync(Uri uri, CancellationToken cancellationToken = default) =>
            Task.FromResult(_verificar(uri));
    }
}
