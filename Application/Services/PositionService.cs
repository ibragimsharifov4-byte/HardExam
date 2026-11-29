using Application.Interfaces;
using Application.Responses;
using Application.DTOs;
using Domain.Models;
using Infrastructure.Interfaces;
using System.Net;
using Domain.Filters;

namespace Application.Services;

public class PositionService(IPositionRepository positionRepository) : IPositionService
{
    private IPositionRepository _positionRepository = positionRepository;

    public async Task<ApiResponse<bool>> AddPosition(CreatePositionDto positionDto)
    {
        if (positionDto.MaxSalary < positionDto.MinSalary)
            return new ApiResponse<bool>(HttpStatusCode.BadRequest, "MaxSalary cannot be less than MinSalary", false);

        if ((await _positionRepository.GetPositions(new PositionFilter { PageSize = int.MaxValue })).Items.Any(p => string.Equals(p.Title, positionDto.Title, StringComparison.OrdinalIgnoreCase)))
            return new ApiResponse<bool>(HttpStatusCode.Conflict, "Position with this title already exists", false);

        var position = new Position
        {
            Title = positionDto.Title,
            MinSalery = positionDto.MinSalary,
            MaxSalery = positionDto.MaxSalary
        };

        var res = await _positionRepository.AddPosition(position);
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Position added successfully", true)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Failed to add position", false);
    }

    public async Task<ApiResponse<GetPositionByIdDto>> GetPositionById(int id)
    {
        var res = await _positionRepository.GetPositionById(id);
        if (res == null)
            return new ApiResponse<GetPositionByIdDto>(HttpStatusCode.NotFound, "Position not found", null!);

        var positionDto = new GetPositionByIdDto
        {
            Id = res.Id,
            Title = res.Title,
            MinSalary = res.MinSalery,
            MaxSalary = res.MaxSalery
        };
        return new ApiResponse<GetPositionByIdDto>(HttpStatusCode.OK, "Position retrieved successfully", positionDto);
    }

    public async Task<PageResponse<List<GetPositionDto>>> GetPositions(PositionFilter filter)
    {
        filter.PageNumber = filter.PageNumber < 1 ? 1 : filter.PageNumber;
        filter.PageSize = filter.PageSize < 1 ? 10 : filter.PageSize;
        filter.PageSize = filter.PageSize > 100 ? 100 : filter.PageSize;

        var (items, totalRecords) = await _positionRepository.GetPositions(filter);
        var positions = new List<GetPositionDto>();
        foreach (var position in items)
        {
            positions.Add(new GetPositionDto
            {
                Id = position.Id,
                Title = position.Title,
                MinSalary = position.MinSalery,
                MaxSalary = position.MaxSalery
            });
        }
        return new PageResponse<List<GetPositionDto>>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Positions retrieved successfully",
            Data = positions,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling((double)totalRecords / filter.PageSize)
        };
    }
}
