using FluentValidation.Results; // ValidationFailure is a class from FluentValidation that represents a single validation error, including the property name and error message. We use it to construct our ValidationException with detailed information about what went wrong during validation.

namespace AppointmentScheduler.Application.Common.Exceptions;

public class ValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }  // A dictionary where the key is the name of the property that failed validation, and the value is an array of error messages associated with that property. This allows us to return structured validation errors in API responses, making it easier for clients to understand what went wrong.

// The constructor takes a collection of ValidationFailure objects, groups them by property name, and constructs the Errors dictionary. This way, if multiple validation rules fail for the same property, we can return all error messages for that property together.
    public ValidationException(IEnumerable<ValidationFailure> failures)
        : base("One or more validation failures have occurred.")
    {
        // Group the validation failures by property name and create the Errors dictionary
        Errors = failures
            .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
            .ToDictionary(g => g.Key, g => g.ToArray());
    }
}


//This is a custom exception specifically designed to handle validation errors from FluentValidation and format them in a way that's useful for API responses.
