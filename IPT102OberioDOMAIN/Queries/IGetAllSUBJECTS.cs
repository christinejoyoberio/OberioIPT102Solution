using IPT102DapperDomain.Models;

namespace IPT102DapperDomain.Queries;

public interface IGetSUBJECTSByCode
{
    Task<SUBJECTSModel?> ExecuteAsync(string subjectname);
}
