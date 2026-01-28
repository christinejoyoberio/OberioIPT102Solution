using Dapper;
using IPT102OberioREPOSITORY.Interfaces;
using IPT102DapperDomain.Models;
using IPT102DapperDomain.Queries;
using IPT102Framework.Extensions;
using IPT102OberioREPOSITORY.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IPT102DapperFramework.Queries;

public class GetSUBJECTSByCode : IGetSUBJECTSByCode
{
    private readonly string _connectionName = "DefaultConnection";
    private readonly string _storeProcedureName;
    private readonly IRepository _repository;

    public GetSUBJECTSByCode(IRepository repository)
    {
        _storeProcedureName = "[dbo].[GetSUBJECTSByCode]";
        _repository = repository;
    }

    public async Task<SUBJECTSModel?> ExecuteAsync(string subjectsname)
    {
        var parameters = subjectsname.ToDynamicParameters("subjectname");
        var data = await _repository.GetDataAsync<SUBJECTSModel>(_connectionName, _storeProcedureName, parameters);

        return data.FirstOrDefault();
    }
}
