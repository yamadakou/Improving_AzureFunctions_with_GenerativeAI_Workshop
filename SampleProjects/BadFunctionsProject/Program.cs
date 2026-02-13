using BadFunctionsProject.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// 最小限のブートストラップでホストを構築し、Function 本体から副作用のある依存性を切り離す構成とする。

var host = new HostBuilder()
	.ConfigureFunctionsWorkerDefaults()
	.ConfigureServices(services =>
	{
		services.AddSingleton(TimeProvider.System);
		services.AddSingleton<IOrderValidator, OrderValidator>();
		services.AddSingleton<IOrderProcessor, OrderProcessor>();
	})
	.Build();

host.Run();
