using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Shop.Application.Common.Behaviors;

public sealed class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
	where TRequest : notnull
{
	private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _log;
	public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> log) => _log = log;

	public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
	{
		var name = typeof(TRequest).Name;
		var sw = Stopwatch.StartNew();
		_log.LogInformation("Handling {RequestName}", name);

		try
		{
			var response = await next();
			sw.Stop();
			_log.LogInformation("Handled {RequestName} in {Elapsed} ms", name, sw.ElapsedMilliseconds);
			return response;
		}
		catch (Exception ex)
		{
			sw.Stop();
			_log.LogError(ex, "Error handling {RequestName} after {Elapsed} ms", name, sw.ElapsedMilliseconds);
			throw;
		}
	}
}
