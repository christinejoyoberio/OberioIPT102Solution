using IPT102DapperDomain.Models;

namespace IPT102DapperDomain.Commands;

public interface IUpdateSUBJECTS
{
    Task<bool> ExecuteAsync(SUBJECTSModel model);
}
