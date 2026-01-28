using IPT102DapperDomain.Models;

namespace IPT102DapperDomain.Commands;

public interface ICreateSUBJECTS
{
    Task<bool> ExecuteAsync(SUBJECTSModel model);
}
