using FastEndpoints;

namespace QuickTest;

public class TestEndpoint : EndpointWithoutRequest
{
	public override void Configure()
	{
		Get("Test");
		AllowAnonymous();
	}

	public override async Task HandleAsync(CancellationToken ct)
	{
		var service = Resolve<IDisposableService>();

		var x = await service.IsThisDisposed();

		await Send.OkAsync(x, cancellation: ct);
	}
}


public class DisposableService : IDisposable, IDisposableService
{
	private bool _disposed = false;

	public async Task<bool> IsThisDisposed()
	{
		await Task.Delay(2);
		return _disposed;
	}

	public void Dispose()
	{
		_disposed = true;
	}
}

