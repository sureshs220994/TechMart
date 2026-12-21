using FluentValidation;
using InventoryService.Application.Common.Exceptions;
using InventoryService.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System;

namespace InventoryService.Api
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) => _logger = logger;

        public async ValueTask<bool> TryHandleAsync(HttpContext httpcontext, Exception ex, CancellationToken ct)
        {
            ProblemDetails problem;

            switch (ex)
            {
                case ValidationException ve:
                    var errors = ve.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
                    problem = new ValidationProblemDetails(errors)
                    {
                        Status = StatusCodes.Status400BadRequest,
                        Title = "Validation failed"
                    };
                    break;

                case DomainException de:
                    problem = new ProblemDetails
                    {
                        Status = StatusCodes.Status400BadRequest,
                        Title = "Business rule violated",
                        Detail = de.Message
                    };
                    break;

                case NotFoundException nf:
                    problem = new ProblemDetails
                    {
                        Status = StatusCodes.Status404NotFound,
                        Title = "Resource not found",
                        Detail = nf.Message
                    };
                    break;

                case ConflictException ce:
                    problem = new ProblemDetails
                    {
                        Status = StatusCodes.Status409Conflict,
                        Title = "Conflict",
                        Detail = ce.Message
                    };
                    break;

                default:
                    _logger.LogError(ex, "Unhandled exception");
                    problem = new ProblemDetails
                    {
                        Status = StatusCodes.Status500InternalServerError,
                        Title = "An unexpected error occurred"
                    };
                    break;
            }
            httpcontext.Response.StatusCode = problem.Status!.Value;
            await httpcontext.Response.WriteAsJsonAsync(problem, cancellationToken: ct);
            return true;
        }
    }
}
