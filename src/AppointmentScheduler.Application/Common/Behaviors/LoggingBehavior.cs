using MediatR;
using Microsoft.Extensions.Logging;

namespace AppointmentScheduler.Application.Common.Behaviors;

public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger; // A logger instance that is injected via dependency injection. This allows us to log information about the request handling process, such as when a request starts and finishes processing. By using a generic logger with the type parameters of the behavior, we can have more specific log messages that include the request and response types, making it easier to trace and debug issues in our application. The ILogger interface is part of Microsoft's logging framework, which provides a standardized way to log messages across different logging providers (e.g., console, file, etc.).

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)  //ILogger<LoggingBehavior<TRequest, TResponse>> is a generic logger that is specific to this behavior class. By using the generic type parameters, we can have more detailed log messages that include the request and response types, which can be very helpful for debugging and tracing the flow of requests through our application. The logger is injected via dependency injection, allowing us to easily swap out logging implementations or configure logging settings without changing the behavior code itself.
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name; // Get the name of the request type (e.g., "BookAppointmentCommand") to include in the log messages for better traceability and debugging.
        _logger.LogInformation("Handling {RequestName}", requestName); // Log the start of request handling, including the name of the request type for better traceability in the logs. This helps us understand which requests are being processed and can be useful for debugging and monitoring the application.

        var response = await next(); // Call the next delegate/middleware in the pipeline, which will eventually call the actual request handler. This allows us to run code before and after the main handler executes. In this case, we log before calling next() and after it returns, giving us insight into the entire request handling process.

        _logger.LogInformation("Handled {RequestName}", requestName); // Log the completion of request handling, including the name of the request type for better traceability in the logs. This helps us understand when requests have finished processing and can be useful for debugging and monitoring the application.
        return response; // Return the response from the next delegate/handler in the pipeline. This allows the response to be passed back up through the pipeline and eventually returned to the caller of the request.
    }
}


// When you call: await _mediator.Send(new BookAppointmentCommand(...));

// TIMELINE:
// ==================================================================

// 1. BEFORE ANY BEHAVIOR RUNS
//    (No logs yet)

// 2. LoggingBehavior.Handle() starts
//    → Logs: "Handling BookAppointmentCommand"
//    → Calls await next()

// 3. ValidationBehavior.Handle() runs (if registered)
//    → Validates command
//    → Calls await next()

// 4. TransactionBehavior.Handle() runs (if registered)
//    → Begins database transaction
//    → Calls await next()

// 5. YOUR ACTUAL HANDLER runs
//    → BookAppointmentCommandHandler.Handle()
//    → Saves to database
//    → Returns AppointmentDto

// 6. TransactionBehavior resumes
//    → Commits transaction
//    → Returns response to next()

// 7. ValidationBehavior resumes
//    → Returns response to next()

// 8. LoggingBehavior resumes
//    → Logs: "Handled BookAppointmentCommand"
//    → Returns response to MediatR

// 9. MediatR returns response to your controller