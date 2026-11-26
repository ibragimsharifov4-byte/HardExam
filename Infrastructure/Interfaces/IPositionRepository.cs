using Domain.Filters;
using Domain.Models;

namespace Infrastructure.Interfaces;

public interface IPositionRepository
{
    Task<List<Position>> GetPositions(PositionFilter filter);
    Task<Position?> GetPositionById(int id);
    Task<bool> AddPosition(Position position);
}