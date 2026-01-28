using System.Data;
using Dapper;
using IPT102DapperDomain.Models;

namespace IPT102DapperFramework.Extensions;

public static class SUBJECTSExtension
{
    public static DynamicParameters ToSUBJECTSDynamicParameters(this SUBJECTSModel model)
    {
        var o = new DynamicParameters();

        o.Add("@Id", model.Id, DbType.String, ParameterDirection.Input);
        o.Add("@SubjectName", model.SubjectName, DbType.String, ParameterDirection.Input);
        o.Add("@Department", model.Department, DbType.String, ParameterDirection.Input);
        o.Add("@Units", model.Units, DbType.String, ParameterDirection.Input);
 
        return o;
    }
}
