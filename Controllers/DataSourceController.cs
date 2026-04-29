using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AIStatement.Api.Models.Api;
using AIStatement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AIStatement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DataSourceController : ControllerBase
    {
        private readonly IDataSourceService _dataSourceService;

        public DataSourceController(IDataSourceService dataSourceService)
        {
            _dataSourceService = dataSourceService;
        }

        /// <summary>
        /// 获取所有数据源
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<DataSourceDto>>> GetAll()
        {
            var list = await _dataSourceService.GetAllAsync();
            return Ok(list);
        }

        /// <summary>
        /// 根据ID获取数据源
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<DataSourceDto>> GetById(long id)
        {
            var dto = await _dataSourceService.GetByIdAsync(id);
            if (dto == null) return NotFound();
            return Ok(dto);
        }

        /// <summary>
        /// 创建数据源
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<DataSourceDto>> Create([FromBody] DataSourceCreateRequest request)
        {
            var dto = await _dataSourceService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }

        /// <summary>
        /// 更新数据源
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<DataSourceDto>> Update(long id, [FromBody] DataSourceUpdateRequest request)
        {
            var dto = await _dataSourceService.UpdateAsync(id, request);
            if (dto == null) return NotFound();
            return Ok(dto);
        }

        /// <summary>
        /// 删除数据源
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(long id)
        {
            var success = await _dataSourceService.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }

        /// <summary>
        /// 测试数据源连接
        /// </summary>
        [HttpPost("test-connection")]
        public async Task<ActionResult> TestConnection([FromBody] TestConnectionRequest request)
        {
            var (success, message) = await _dataSourceService.TestConnectionAsync(request);
            return Ok(new { success, message });
        }

        /// <summary>
        /// 从远程数据源拉取表列表
        /// </summary>
        [HttpGet("{id}/tables")]
        public async Task<ActionResult<List<TableInfoDto>>> FetchTables(long id)
        {
            try
            {
                var tables = await _dataSourceService.FetchTablesAsync(id);
                return Ok(tables);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// 保存选中的表
        /// </summary>
        [HttpPost("{id}/tables/save")]
        public async Task<ActionResult> SaveTables(long id, [FromBody] SaveTablesRequest request)
        {
            try
            {
                await _dataSourceService.SaveSelectedTablesAsync(id, request.TableNames);
                return Ok(new { message = "保存成功" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// 获取已选中的表
        /// </summary>
        [HttpGet("{id}/selected-tables")]
        public async Task<ActionResult<List<SelectedTableDto>>> GetSelectedTables(long id)
        {
            var tables = await _dataSourceService.GetSelectedTablesAsync(id);
            return Ok(tables);
        }

        /// <summary>
        /// 获取表的字段列表
        /// </summary>
        [HttpGet("table/{tableId}/columns")]
        public async Task<ActionResult<List<ColumnInfoDto>>> GetTableColumns(long tableId)
        {
            var columns = await _dataSourceService.GetTableColumnsAsync(tableId);
            return Ok(columns);
        }

        /// <summary>
        /// 更新字段描述
        /// </summary>
        [HttpPut("column/{columnId}")]
        public async Task<ActionResult> UpdateColumnDescription(long columnId, [FromBody] UpdateColumnDescriptionRequest request)
        {
            await _dataSourceService.UpdateColumnDescriptionAsync(columnId, request.UserDescription);
            return Ok(new { message = "更新成功" });
        }
    }
}
