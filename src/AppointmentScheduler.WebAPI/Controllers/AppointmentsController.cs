using AppointmentScheduler.Application.Appointments.Commands.BookAppointment;
using AppointmentScheduler.Application.Appointments.Commands.CancelAppointment;
using AppointmentScheduler.Application.Appointments.Queries.GetAvailableSlots;
using AppointmentScheduler.Application.Appointments.Queries.GetMyAppointments;
using AppointmentScheduler.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentScheduler.WebAPI.Controllers;

[ApiController] // The [ApiController] attribute is applied to the AppointmentsController class to indicate that it is an API controller in an ASP.NET Core application. This attribute provides several benefits, such as automatic model validation, binding source inference, and improved error responses. It helps streamline the development of RESTful APIs by reducing boilerplate code and ensuring consistent behavior across API endpoints.
[Route("api/[controller]")] // The [Route("api/[controller]")] attribute defines the base route for the AppointmentsController class. The [controller] token is a placeholder that will be replaced with the name of the controller (in this case, "Appointments") when generating the route. This means that all action methods within this controller will have their routes prefixed with "api/appointments", making it easier to organize and access the API endpoints related to appointments in a consistent manner.
[Authorize] // The [Authorize] attribute is applied to the AppointmentsController class to enforce authentication and authorization for all action methods within the controller. This means that only authenticated users with valid credentials can access the endpoints defined in this controller. If a user is not authenticated or does not have the required permissions, they will receive a 401 Unauthorized or 403 Forbidden response, depending on the situation. This attribute helps secure the API by restricting access to sensitive operations related to appointments, ensuring that only authorized users can perform actions such as booking, canceling, or viewing appointments.
public class AppointmentsController : ControllerBase   // The AppointmentsController class is an API controller that handles HTTP requests related to appointments in the AppointmentScheduler application. It inherits from ControllerBase, which provides the basic functionality for handling HTTP requests and responses in ASP.NET Core. The controller uses MediatR to send commands and queries to the application layer, allowing it to delegate the actual business logic to the appropriate handlers. This separation of concerns helps maintain a clean architecture and makes it easier to manage and test the application's functionality related to appointments.
{
    private readonly IMediator _mediator;

    public AppointmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Get available time slots for a service on a specific date</summary>  //This XML documentation comment provides a brief description of the GetAvailableSlots action method in the AppointmentsController class. We see this discription when we hover over the method name in an IDE or when generating API documentation using tools like Swagger. It helps developers understand the purpose of the method and its expected behavior, making it easier to work with the API and integrate it into other applications.
    [HttpGet("available-slots")] 
    [AllowAnonymous] // The [AllowAnonymous] attribute is applied to the GetAvailableSlots action method to allow unauthenticated users to access this specific endpoint. This means that anyone, regardless of whether they are logged in or not, can retrieve available time slots for a service on a specific date. By allowing anonymous access, the application can provide potential customers with information about available appointment times without requiring them to create an account or log in, which can help improve user experience and encourage new users to engage with the service.
    [ProducesResponseType(StatusCodes.Status200OK)] // The [ProducesResponseType(StatusCodes.Status200OK)] attribute indicates that the GetAvailableSlots action method can return a successful HTTP response with a status code of 200 OK. This attribute is used for API documentation purposes, allowing tools like Swagger to generate accurate documentation for the endpoint. It helps developers understand the expected response status codes and their meanings when interacting with the API, making it easier to handle responses and implement error handling in client applications.
    [ProducesResponseType(StatusCodes.Status404NotFound)] // The [ProducesResponseType(StatusCodes.Status404NotFound)] attribute indicates that the GetAvailableSlots action method can return an HTTP response with a status code of 404 Not Found. This attribute is used for API documentation purposes, allowing tools like Swagger to generate accurate documentation for the endpoint. It helps developers understand the expected response status codes and their meanings when interacting with the API, making it easier to handle responses and implement error handling in client applications.
    public async Task<IActionResult> GetAvailableSlots(
        // The GetAvailableSlots action method retrieves available time slots for a specific service on a given date. It accepts the serviceId and date as query parameters, along with a CancellationToken to support request cancellation. The method uses MediatR to send a GetAvailableSlotsQuery to the application layer, which handles the business logic for fetching available slots. The result is returned as an HTTP 200 OK response if successful, or a 404 Not Found response if the service or date is invalid. This endpoint allows users to view available appointment times without requiring authentication, making it accessible to potential customers.
        // The [FromQuery] attribute is applied to the serviceId and date parameters to indicate that their values should be bound from the query string of the HTTP request. This means that when a client makes a GET request to the GetAvailableSlots endpoint, they can provide the serviceId and date as query parameters in the URL (e.g., /api/appointments/available-slots?serviceId=123&date=2024-06-15). The ASP.NET Core model binding system will automatically extract these values from the query string and pass them to the action method, allowing it to process the request and return the appropriate response.
        // The CancellationToken parameter is used to support request cancellation in the GetAvailableSlots action method. It allows the client to cancel the request if it takes too long or if the user navigates away from the page before the request completes. By passing the CancellationToken to the MediatR Send method, we can propagate the cancellation request to the underlying query handler, which can then stop processing and return early if the token is canceled. This helps improve application performance and responsiveness by freeing up resources when a request is no longer needed.
        // The IActionResult return type is used in the GetAvailableSlots action method to represent the result of an HTTP request. It allows the method to return different types of responses, such as 200 OK with data, 404 Not Found, or other status codes as needed. By using IActionResult, we can provide flexibility in handling various outcomes of the request and ensure that the appropriate HTTP response is sent back to the client based on the result of the operation. 
        [FromQuery] Guid serviceId,
        [FromQuery] DateOnly date,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAvailableSlotsQuery(serviceId, date), cancellationToken);
        return Ok(result);
    }

    /// <summary>Get my appointments (Customer sees their bookings, Provider sees their schedule)</summary>
    [HttpGet("my")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyAppointments(
        [FromQuery] AppointmentStatus? status,
        [FromQuery] bool upcomingOnly = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetMyAppointmentsQuery(status, upcomingOnly), cancellationToken);
        return Ok(result);
    }

    /// <summary>Book an appointment (Customer only)</summary>
    [HttpPost]
    [Authorize(Roles = "Customer")] // The [Authorize(Roles = "Customer")] attribute is applied to the Book action method to restrict access to this endpoint only to users who have the "Customer" role. This means that only authenticated users with the "Customer" role can book an appointment using this endpoint. If a user without the required role attempts to access this endpoint, they will receive a 403 Forbidden response. This attribute helps ensure that only authorized customers can perform the booking operation, while preventing providers or other unauthorized users from accessing this functionality. The Roles property of the [authorize] attribute allows us to specify which roles are allowed to access the endpoint, providing a simple way to implement role-based access control in the application.
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Book([FromBody] BookAppointmentCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetMyAppointments), new { id = result.Id }, result);
        // The Book action method allows customers to book an appointment by sending a BookAppointmentCommand in the request body. It uses MediatR to send the command to the application layer, which handles the business logic for booking an appointment. If the booking is successful, it returns a 201 Created response with the location of the newly created appointment resource. If there are validation errors or conflicts (e.g., time slot already booked), it returns appropriate error responses such as 400 Bad Request or 409 Conflict. This endpoint is secured with role-based authorization, ensuring that only users with the "Customer" role can access it.
        // nameof(GetMyAppointments), new { id = result.Id }, result - The CreatedAtAction method is used in the Book action method to return a 201 Created response when a new appointment is successfully booked. The first parameter, nameof(GetMyAppointments), specifies the name of the action method that can be used to retrieve the newly created appointment resource. The second parameter, new { id = result.Id }, provides the route values needed to generate the URL for the GetMyAppointments endpoint, allowing clients to easily access the details of the newly created appointment. The third parameter, result, is the content of the response body, which typically contains information about the newly created appointment, such as its ID, date, time, and other relevant details. This approach follows RESTful API design principles by providing a clear way for clients to access newly created resources and understand how to interact with them.
    }

    /// <summary>Cancel an appointment</summary>
    [HttpPatch("{id:guid}/cancel")] // The [HttpPatch("{id:guid}/cancel")] attribute defines the route for the Cancel action method in the AppointmentsController class. It specifies that this action will handle HTTP PATCH requests to the URL pattern "api/appointments/{id}/cancel", where {id} is a placeholder for a GUID representing the appointment ID. This route allows clients to send a request to cancel a specific appointment by providing its unique identifier in the URL, making it clear and intuitive for users to understand how to perform the cancellation operation. for example, a client can send a PATCH request to /api/appointments/123e4567-e89b-12d3-a456-426614174000/cancel to cancel the appointment with the specified ID.
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] CancelRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new CancelAppointmentCommand(id, request.Reason), cancellationToken);
        return NoContent();
    }
}

public record CancelRequest(string? Reason); // The CancelRequest record is a simple data transfer object (DTO) that represents the request body for the Cancel action method in the AppointmentsController class. It contains a single property, Reason, which is an optional string that allows clients to provide a reason for canceling the appointment. By using a record type, we can easily define an immutable data structure that can be used to bind the incoming JSON payload from the HTTP request body when a client sends a cancellation request. This approach helps keep the code clean and concise while providing a clear way to capture additional information related to the cancellation operation.
