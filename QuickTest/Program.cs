using FastEndpoints;
using QuickTest;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddScoped<IDisposableService, DisposableService>();

builder.Services.AddFastEndpoints();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseFastEndpoints(x =>
{
	x.Endpoints.GlobalResponseModifier = async (ctx, _) =>
	{
		var service = ctx.Resolve<IDisposableService>();
		var isDisposed = await service.IsThisDisposed();

		JsonSerializer.Serialize(ctx.Response.Body, isDisposed);
	};
});

app.Run();