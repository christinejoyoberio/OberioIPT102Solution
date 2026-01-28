using IPT102OberioREPOSITORY.Interfaces;
using IPT102DapperDomain.Models;
using IPT102Framework.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IPT102Framework.Queries;

public class GetSUBJECTSById
{
    private readonly string _connectionName;
    private readonly string _storedProcedureName;
    private readonly IRepository _repository;

    public GetSUBJECTSById(IRepository reposository)
    {
        _connectionName = "DefaultConnection";
        _storedProcedureName = "[dbo].[GetSUBJECTSById]";
        _repository = reposository;
    }

    public async Task<SUBJECTSModel?> ExecuteAsync(string id)
    {
        var parameters = id.ToDynamicParameters("Id");
        var result = await _repository.GetDataAsync<SUBJECTSModel>(_connectionName, _storedProcedureName, parameters);

        return result.FirstOrDefault();
    }
}
