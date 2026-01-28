using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IPT102DapperDomain.Commands;
using IPT102DapperDomain.Models;
using IPT102DapperFramework.Extensions;
using IPT102OberioREPOSITORY.Interfaces;

namespace IPT102DapperFramework.Commands;

public class CreateSUBJECTS : ICreateSUBJECTS
{
    private readonly string _connectionName = "DefaultConnection";
    private readonly string _storedProcedureName;
    private readonly IRepository _repository;

    public CreateSUBJECTS(IRepository repository)
    {
        _storedProcedureName = "[dbo].[CreateSUBJECTS]";
        _repository = repository;
    }

    public async Task<bool> ExecuteAsync(SUBJECTSModel model)
    {
        var o = model.ToSUBJECTSDynamicParameters();
        return await _repository.SaveDataAsync(_connectionName, _storedProcedureName, o);
    }
}
