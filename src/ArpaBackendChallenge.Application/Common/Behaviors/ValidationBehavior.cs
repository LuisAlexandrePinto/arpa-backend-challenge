using FluentValidation;
using MediatR;

namespace ArpaBackendChallenge.Application.Common.Behaviors;

// MediatR pipeline behavior that automatically runs all FluentValidation validators before executing a handler.
public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators) : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (!validators.Any())
        {
            return await next();
        }
        // Run all registered validators for the incoming command or query in parallel.
        var context = new ValidationContext<TRequest>(request);
        var validationResults = await Task.WhenAll(validators.Select(v => v.ValidateAsync(context, cancellationToken)));
        var failures = validationResults.SelectMany(x => x.Errors)
                                        .Where(y => y is not null)
                                        .ToList();
        // Abort execution and let the global exception middleware return HTTP 400 Bad Request.
        if(failures.Count != 0)
        {
            throw new ValidationException(failures);
        }
        return await next();
    }
}
