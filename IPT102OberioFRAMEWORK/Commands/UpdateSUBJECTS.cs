using IPT102OberioREPOSITORY.Interfaces;
using IPT102DapperDomain.Commands;
using IPT102DapperDomain.Models;
using IPT102DapperFramework.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IPT102DapperFramework.Commands;

public class UpdateSUBJECTS : IUpdateSUBJECTS
{
    private readonly string _connectionName = "DefaultConnection";
    private readonly string _storedProcedureName;
    private readonly IRepository _repository;

    public UpdateSUBJECTS(IRepository repository)
    {
        _storedProcedureName = "[dbo].[UpdateSUBJECTS]";
        _repository = repository;
    }

    public async Task<bool> ExecuteAsync(SUBJECTSModel model)
    {
        var O = model.ToSUBJECTSDynamicParameters();
        return await _repository.SaveDataAsync(_connectionName, _storedProcedureName, O);
    }
}
