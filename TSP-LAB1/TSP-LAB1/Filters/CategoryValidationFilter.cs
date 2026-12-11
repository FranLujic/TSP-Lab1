using System.ComponentModel.DataAnnotations;
using TSP_LAB1.DTOs;
using TSP_LAB1.Exceptions;

namespace TSP_LAB1.Filters;

public sealed class CategoryValidationFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var request = context.Arguments
            .OfType<CreateCategoryRequest>()
            .FirstOrDefault();

        if (request is not null)
        {
            var validationResults = new List<ValidationResult>();

            var isValid = Validator.TryValidateObject(
                request,
                new ValidationContext(request),
                validationResults,
                validateAllProperties: true);

            if (!isValid)
            {
                var errors = validationResults
                    .SelectMany(result => result.MemberNames
                        .DefaultIfEmpty("body")
                        .Select(member => new
                        {
                            Member = member,
                            Error = result.ErrorMessage
                                ?? "Invalid value."
                        }))
                    .GroupBy(x => x.Member)
                    .ToDictionary(
                        group => group.Key,
                        group => group.Select(x => x.Error).ToArray());

                throw new RequestValidationException(errors);
            }
        }

        return await next(context);
    }
}