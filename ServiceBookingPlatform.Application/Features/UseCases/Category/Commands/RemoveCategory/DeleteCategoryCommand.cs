using MediatR;

namespace ServiceBookingPlatform.Application.Features.UseCases.Category.Commands.RemoveCategory
{
    public record DeleteCategoryCommand(int Id) : IRequest<bool>;

}
