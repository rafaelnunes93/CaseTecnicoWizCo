using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Exporter;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System.Diagnostics.CodeAnalysis;
using Wiz.Domain.PedidoAggregate;
using Wiz.Domain.SeedWork;
using Wiz.Infra.Data;
using WizCo.Application.Pedidos.Services;
using WizCo.Infra.Data.Repositories;

namespace Wiz.Infra.CrossCutting.IoC
{
    [ExcludeFromCodeCoverage]
    public static class NativeInjector
    {
        public static void AddLocalHttpClients(this IServiceCollection services, IConfiguration configuration)
        {
        }

        public static void AddLocalServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<INotification, Notification>();

            services.AddMemoryCache();

            #region Repositories
            services.AddScoped<IPedidoRepository, PedidoRepository>();
            #endregion

            #region Services
            services.AddScoped<IPedidosService, PedidosService>();
            #endregion
        }

        public static IServiceCollection AddObservability(this IServiceCollection services, IConfiguration configuration)
        {
            var serviceConfig = configuration.GetSection("DistributedTracing");
            var jaegerConfig = serviceConfig.GetSection("Jaeger");
            var serviceName = jaegerConfig.GetValue<string>("ServiceName") ?? "WizCo";

            services.AddOpenTelemetry()
                .WithTracing(tracing => tracing
                    .SetResourceBuilder(ResourceBuilder.CreateDefault()
                        .AddService(serviceName: serviceName, serviceVersion: "1.0.0"))
                    .AddAspNetCoreInstrumentation()
                    .AddEntityFrameworkCoreInstrumentation(options =>
                    {
                        options.SetDbStatementForText = true;
                        options.SetDbStatementForStoredProcedure = true;
                    })
                    .AddOtlpExporter(options =>
                    {
                        var endpoint = jaegerConfig.GetValue<string>("Endpoint");
                        if (!string.IsNullOrEmpty(endpoint))
                        {
                            if (!endpoint.EndsWith("/v1/traces", StringComparison.OrdinalIgnoreCase))
                                endpoint = endpoint.TrimEnd('/') + "/v1/traces";

                            options.Endpoint = new Uri(endpoint);
                            options.Protocol = OtlpExportProtocol.HttpProtobuf;
                        }
                        else
                        {
                            var host = jaegerConfig.GetValue<string>("Host");
                            var port = jaegerConfig.GetValue<int?>("Port");
                            if (!string.IsNullOrEmpty(host) && port.HasValue)
                            {
                                options.Endpoint = new Uri($"http://{host}:{port}/v1/traces");
                                options.Protocol = OtlpExportProtocol.HttpProtobuf;
                            }
                        }
                    }));

            return services;
        }
    }
}