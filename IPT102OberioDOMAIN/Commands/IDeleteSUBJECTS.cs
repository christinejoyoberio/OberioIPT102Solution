using IPT102DapperDomain.Models;

namespace IPT102DapperDomain.Commands;

public interface IDeleteSUBJECTS
{
    Task<bool> ExecuteAsync(SUBJECTSModel model);
}
