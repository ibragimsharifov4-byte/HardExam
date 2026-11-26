using Application.Responses;
using Application.DTOs;
using Domain.Filters;

namespace Application.Interfaces;

public interface IPositionService
{
    Task<ApiResponse<List<GetPositionDto>>> GetPositions(PositionFilter filter);
    Task<ApiResponse<GetPositionByIdDto>> GetPositionById(int id);
    Task<ApiResponse<bool>> AddPosition(CreatePositionDto positionDto);
}
