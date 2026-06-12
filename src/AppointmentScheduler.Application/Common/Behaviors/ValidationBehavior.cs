using FluentValidation;
using MediatR;
using ValidationException = AppointmentScheduler.Application.Common.Exceptions.ValidationException;

namespace AppointmentScheduler.Application.Common.Behaviors;

public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (!_validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);
        var results = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));
        var failures = results.SelectMany(r => r.Errors).Where(f => f != null).ToList();

        if (failures.Count != 0)
            throw new ValidationException(failures);

        return await next();
    }
}


// ValidationBehavior<TRequest, TResponse> A generic class that works with ANY request/response type. It is a MediatR pipeline behavior that performs validation on incoming requests using FluentValidation. It checks if there are any validators for the request type, and if so, it executes them. If any validation failures occur, it throws a custom ValidationException containing the details of the failures. If validation passes, it proceeds to the next behavior or handler in the pipeline.
// IPipelineBehavior<TRequest, TResponse>	The MediatR interface that makes this a pipeline step. It allows us to run code before and after the main request handler executes. In this case, we run validation before the handler, and if validation fails, we prevent the handler from executing at all.
// IEnumerable<IValidator<TRequest>> _validators	A collection of validators for the specific request type. These are injected via dependency injection and are automatically discovered by FluentValidation. What this does in this context: DI container gives you ALL validators that exist for this specific request type.
// Handle method	The core of the behavior. It checks for validators, runs them, collects any validation failures, and either throws an exception or continues to the next step in the pipeline. This method is called for every request that goes through MediatR, making it a central place to enforce validation across the entire application.
//where TRequest : notnull	The request type cannot be null, ensuring that we always have a valid request object to validate.
//if (!_validators.Any()) return await next();  What this means: If there are no validators registered for this request type, just go to the handler immediately. Why? Not every command needs validation. This is an optimization.


//new ValidationContext<TRequest>(request)	Wraps the request in a context FluentValidation understands
// _validators.Select(v => v.ValidateAsync(...))	Runs each validator ASYNC and collects the results
//Task.WhenAll(...)	Runs ALL validators in PARALLEL (not one after another)

//var failures = results.SelectMany(r => r.Errors).Where(f => f != null).ToList();	Flattens the list of validation results into a single list of failures, filtering out any null errors (in case some validators return null for no errors)

// results = [
//   ValidationResult { Errors = [error1, error2] },
//   ValidationResult { Errors = [error3] },
//   ValidationResult { Errors = [] }
// ]

// SelectMany flattens all errors into one list:
// failures = [error1, error2, error3]

// Where(f => f != null) filters out any null errors
// ToList() creates a list


//if (failures.Count != 0) throw new ValidationException(failures); 
  // return await next();

// If failures exist: Stop the pipeline! Throw exception (never reaches handler)
// If no failures: await next() calls the next pipeline behavior or your actual handler