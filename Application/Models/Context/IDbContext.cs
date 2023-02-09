using System.Data;

namespace Application.Models.Context;

public interface IDbContext
{
    public IDbConnection CreateConnection();
}