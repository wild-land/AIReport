using AIStatement.Api.Models.DSL;
using System.Data;
using System.Threading.Tasks;

namespace AIStatement.Api.Services.DSL
{
    public interface IDSLParser
    {
        Task<DataTable> ExecuteDSLAsync(ReportDSL dsl);
    }
}
