using PaStudy.Core.Helpers.Exceptions;
using PaStudy.Core.Helpers.FilterObjects;

namespace PavStudy.API.Extensions;

public class PageRequestFilter : IEndpointFilter
{
    public ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        foreach (var request in context.Arguments.OfType<BaseFilterRequest>())
        {
            if (request.PageNumber < 1)
                throw new BadRequestException("Номер сторінки починається з 1.");
            if (request.PageSize is < 1 or > BaseFilterRequest.MaxPageSize)
                throw new BadRequestException($"Розмір сторінки має бути від 1 до {BaseFilterRequest.MaxPageSize}.");
        }

        return next(context);
    }
}
