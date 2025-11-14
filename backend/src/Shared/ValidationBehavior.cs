using FluentValidation;
using MediatR;

namespace AttendanceReport.Backend.Shared;

/// <summary>
/// MediatR pipeline behavior that validates requests using FluentValidation.
/// This ensures all commands and queries are validated before processing.
/// Returns validation failures as Result<T> instead of throwing exceptions.
/// </summary>
public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken))
        );

        var failures = validationResults
            .Where(r => r.Errors.Count != 0)
            .SelectMany(r => r.Errors)
            .ToList();

        if (failures.Count != 0)
        {
            // Group errors by property name
            var errorsByProperty = failures
                .GroupBy(f => f.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(f => f.ErrorMessage).ToArray()
                );

            // Return a failure result instead of throwing
            // We need to handle the generic Result<T> type dynamically
            var resultType = typeof(TResponse);
            
            // Check if TResponse is a Result<T>
            if (resultType.IsGenericType && resultType.GetGenericTypeDefinition().Name.Contains("Result"))
            {
                var dataType = resultType.GetGenericArguments()[0];
                var failureMethod = typeof(Result<>)
                    .MakeGenericType(dataType)
                    .GetMethod(nameof(Result<object>.ValidationFailed));
                
                if (failureMethod != null)
                {
                    var failureResult = failureMethod.Invoke(null, [errorsByProperty]);
                    return (TResponse)(object)failureResult!;
                }
            }

            throw new ValidationException(failures);
        }

        return await next();
    }
}
