using AIStatement.Api.Models.Api;
using AIStatement.Api.Models.Entities;

namespace AIStatement.Api.Services
{
    /// <summary>
    /// 数据源服务接口
    /// </summary>
    public interface IDataSourceService
    {
        /// <summary>
        /// 获取所有数据源
        /// </summary>
        Task<List<DataSourceDto>> GetAllAsync();

        /// <summary>
        /// 根据ID获取数据源
        /// </summary>
        Task<DataSourceDto?> GetByIdAsync(long id);

        /// <summary>
        /// 创建数据源
        /// </summary>
        Task<DataSourceDto> CreateAsync(DataSourceCreateRequest request);

        /// <summary>
        /// 更新数据源
        /// </summary>
        Task<DataSourceDto?> UpdateAsync(long id, DataSourceUpdateRequest request);

        /// <summary>
        /// 删除数据源
        /// </summary>
        Task<bool> DeleteAsync(long id);

        /// <summary>
        /// 测试数据源连接
        /// </summary>
        Task<(bool Success, string Message)> TestConnectionAsync(TestConnectionRequest request);

        /// <summary>
        /// 从远程数据源拉取表列表
        /// </summary>
        Task<List<TableInfoDto>> FetchTablesAsync(long dataSourceId);

        /// <summary>
        /// 保存选中的表并同步结构
        /// </summary>
        Task SaveSelectedTablesAsync(long dataSourceId, List<string> tableNames);

        /// <summary>
        /// 获取已选中的表
        /// </summary>
        Task<List<SelectedTableDto>> GetSelectedTablesAsync(long dataSourceId);

        /// <summary>
        /// 获取表的字段列表
        /// </summary>
        Task<List<ColumnInfoDto>> GetTableColumnsAsync(long tableId);

        /// <summary>
        /// 更新字段的用户描述
        /// </summary>
        Task UpdateColumnDescriptionAsync(long columnId, string? description);
    }
}
