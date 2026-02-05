using MediatR;
using ServiceBookingPlatform.Application.Common.Pagination;
using ServiceBookingPlatform.Application.Features.UseCases.User.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.User.Queries.GetUserById
{
    public record GetUserByIdQuery(int Id) : IRequest<UserDto>;


    public record GetAllUsersQuery(int PageNumber = 1, int PageSize = 10) : IRequest<PagedResult<UserDto>>;


}
