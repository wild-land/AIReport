using System;
using System.Collections.Generic;
using AIStatement.Api.Models.DSL;
using SqlSugar;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace AIStatement.Api.Services.DSL
{
    public class DSLParser : IDSLParser
    {
        private readonly ISqlSugarClient _db;

        public DSLParser(ISqlSugarClient db)
        {
            _db = db;
        }

        public async Task<DataTable> ExecuteDSLAsync(ReportDSL dsl)
        {
            var query = _db.Queryable<dynamic>().AS(dsl.DataSource, "t0");

            var allFields = new List<string>();
            if (dsl.Columns != null) allFields.AddRange(dsl.Columns.Select(c => CleanFieldName(c.Field)));
            if (dsl.Filter != null) 
            {
                foreach (var f in dsl.Filter) AddFilterFields(f, allFields);
            }
            if (dsl.OrderBy != null) allFields.AddRange(dsl.OrderBy.Select(s => CleanFieldName(s.Field)));
            if (dsl.GroupBy != null) allFields.AddRange(dsl.GroupBy.Select(g => CleanFieldName(g)));
            if (dsl.Aggregations != null) allFields.AddRange(dsl.Aggregations.Select(a => CleanFieldName(a.Field)));

            var navigationPaths = allFields
                .Where(f => f.Contains('.'))
                .Select(f => string.Join(".", f.Split('.').SkipLast(1)))
                .Distinct()
                .OrderBy(p => p.Length)
                .ToList();
            
            var aliasMap = new Dictionary<string, string>();
            
            if (dsl.Joins != null && dsl.Joins.Any())
            {
                foreach (var join in dsl.Joins)
                {
                    JoinType joinType;
                    if (!Enum.TryParse<JoinType>(join.JoinType, true, out joinType))
                    {
                        joinType = JoinType.Left;
                    }

                    query.AddJoinInfo(join.TableName as string, join.Alias, join.On, joinType);

                    // Allow referring by TableName or Alias
                    if (!string.IsNullOrEmpty(join.TableName)) aliasMap[join.TableName] = join.Alias;
                    if (!string.IsNullOrEmpty(join.Alias)) aliasMap[join.Alias] = join.Alias;
                }
            }

            // 处理选择 (Select)
            var finalSelectStrings = new List<string>();
            var selectedFieldSignatures = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // 普通字段
            if (dsl.Columns != null && dsl.Columns.Any())
            {
                foreach (var col in dsl.Columns)
                {
                    string fieldName = GetAliasedFieldName(col.Field, aliasMap, "t0");
                    string selectStr = fieldName;
                    if (!string.IsNullOrEmpty(col.Alias)) selectStr += $" AS {col.Alias}";
                    finalSelectStrings.Add(selectStr);
                    selectedFieldSignatures.Add(col.Field);
                }
            }
            
            // 自动注入 GroupBy 字段 (如果未显式选择)
            if (dsl.GroupBy != null && dsl.GroupBy.Any())
            {
                foreach (var g in dsl.GroupBy)
                {
                    // 检查原始字段定义是否已被选择 (例如 "CreateTime:month")
                    if (!selectedFieldSignatures.Contains(g))
                    {
                        string fieldName = GetAliasedFieldName(g, aliasMap, "t0");
                        // 生成默认别名: "CreateTime:month" -> "CreateTime_month"
                        string alias = g.Replace(".", "_").Replace(":", "_");
                        
                        finalSelectStrings.Add($"{fieldName} AS {alias}");
                        selectedFieldSignatures.Add(g);
                    }
                }
            }

            // 聚合字段
            if (dsl.Aggregations != null && dsl.Aggregations.Any())
            {
                foreach (var agg in dsl.Aggregations)
                {
                    string cleanField = CleanFieldName(agg.Field);
                    string fieldName = GetAliasedFieldName(agg.Field, aliasMap, "t0");
                    string func = agg.Function?.ToUpper() ?? "SUM";
                    string alias = string.IsNullOrEmpty(agg.Alias) ? $"{func}_{cleanField.Replace('.', '_')}" : agg.Alias;
                    
                    finalSelectStrings.Add($"{func}({fieldName}) AS {alias}");
                }
            }

            // 构建 Select SQL
            if (finalSelectStrings.Any())
            {
                query.Select(string.Join(", ", finalSelectStrings));
            }
            
             // 过滤 (Filter)
            var parameters = new List<SugarParameter>();

            if (dsl.Filter != null && dsl.Filter.Any())
            {
                var whereParts = new List<string>();
                foreach(var group in dsl.Filter)
                {
                    string whereSql = BuildFilterSql(group, parameters, "t0", aliasMap);
                    if (!string.IsNullOrEmpty(whereSql))
                    {
                        whereParts.Add($"({whereSql})");
                    }
                }

                if (whereParts.Any())
                {
                    query.Where(string.Join(" AND ", whereParts));
                    query.AddParameters(parameters);
                }
            }

            // 分组 (GroupBy)
            if (dsl.GroupBy != null && dsl.GroupBy.Any())
            {
                var groupList = new List<string>();
                foreach (var g in dsl.GroupBy)
                {
                    // Pass raw 'g' to handle date formats like 'CreateTime:month'
                    groupList.Add(GetAliasedFieldName(g, aliasMap, "t0"));
                }
                query.GroupBy(string.Join(", ", groupList));
            }

            // 排序 (OrderBy)
            if (dsl.OrderBy != null && dsl.OrderBy.Any())
            {
                // 收集所有聚合字段的别名，用于判断 OrderBy 是否引用聚合结果
                var aggregationAliases = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                if (dsl.Aggregations != null)
                {
                    foreach (var agg in dsl.Aggregations)
                    {
                        if (!string.IsNullOrEmpty(agg.Alias))
                            aggregationAliases.Add(agg.Alias);
                    }
                }

                foreach (var sort in dsl.OrderBy)
                {
                    string field;
                    // 如果是聚合别名，直接使用别名（不加表前缀）
                    if (aggregationAliases.Contains(sort.Field))
                    {
                        field = sort.Field;
                    }
                    else
                    {
                        field = GetAliasedFieldName(sort.Field, aliasMap, "t0");
                    }
                    
                    if (sort.Direction?.ToLower() == "desc")
                        query.OrderBy($"{field} DESC");
                    else
                        query.OrderBy($"{field} ASC");
                }
            }

            // 分页
            if (dsl.Limit > 0)
            {
                query.Skip(dsl.Offset).Take(dsl.Limit);
            }

            return await query.ToDataTableAsync();
        }

        private string CleanFieldName(string field)
        {
            int idx = field.IndexOf(':');
            return idx > 0 ? field.Substring(0, idx) : field;
        }

        private string GetAliasedFieldName(string field, Dictionary<string, string> aliasMap, string mainAlias)
        {
            string format = "";
            string rawField = field;
            if (field.Contains(':'))
            {
                var parts = field.Split(':');
                rawField = parts[0];
                format = parts.Length > 1 ? parts[1].ToLower() : "";
            }

            if (rawField == "*") return "*";

            string sqlField = $"{mainAlias}.{rawField}";
            if (rawField.Contains('.'))
            {
                var parts = rawField.Split('.');
                var path = string.Join(".", parts.SkipLast(1));
                if (aliasMap.TryGetValue(path, out var alias))
                {
                    sqlField = $"{alias}.{parts.Last()}";
                }
                else
                {
                    sqlField = rawField;
                }
            }

            // Apply Date Formats
            switch (format)
            {
                case "year":
                    return $"YEAR({sqlField})";
                case "month":
                    // MySQL: DATE_FORMAT(date, '%Y-%m')
                    return $"DATE_FORMAT({sqlField}, '%Y-%m')";
                case "day":
                    return $"DATE_FORMAT({sqlField}, '%Y-%m-%d')";
                case "hour":
                    return $"DATE_FORMAT({sqlField}, '%Y-%m-%d %H:00:00')";
                default:
                    return sqlField;
            }
        }

        private DataTable ConvertListToDataTable(List<dynamic> list)
        {
            var dt = new DataTable();
            if (list == null || !list.Any()) return dt;

            var first = list.First() as IDictionary<string, object>;
            if (first == null) return dt;

            foreach (var key in first.Keys)
            {
                var val = first[key];
                dt.Columns.Add(key, val?.GetType() ?? typeof(string));
            }

            foreach (var item in list)
            {
                var dict = item as IDictionary<string, object>;
                if (dict == null) continue;

                var row = dt.NewRow();
                foreach (var key in dict.Keys)
                {
                    row[key] = dict[key] ?? DBNull.Value;
                }
                dt.Rows.Add(row);
            }

            return dt;
        }

        private void AddFilterFields(FilterGroup group, List<string> fields)
        {
            fields.AddRange(group.Conditions.Select(c => c.Field));
            foreach (var sub in group.Groups) AddFilterFields(sub, fields);
        }

        private string BuildFilterSql(FilterGroup group, List<SugarParameter> parameters, string mainAlias, Dictionary<string, string> aliasMap)
        {
            var parts = new List<string>();

            foreach (var cond in group.Conditions)
            {
                string paramName = $"p{parameters.Count}";
                string op = cond.Operator ?? "=";
                string fieldSql = GetAliasedFieldName(cond.Field, aliasMap, mainAlias);

                if (op.ToLower() == "like")
                {
                    parts.Add($"{fieldSql} LIKE @{paramName}");
                    parameters.Add(new SugarParameter($"@{paramName}", $"%{GetValue(cond.Value)}%"));
                }
                else if (op.ToLower() == "is null" || op.ToLower() == "is not null")
                {
                    parts.Add($"{fieldSql} {op}");
                }
                else
                {
                    parts.Add($"{fieldSql} {op} @{paramName}");
                    parameters.Add(new SugarParameter($"@{paramName}", GetValue(cond.Value)));
                }
            }

            foreach (var subGroup in group.Groups)
            {
                string subSql = BuildFilterSql(subGroup, parameters, mainAlias, aliasMap);
                if (!string.IsNullOrEmpty(subSql))
                {
                    parts.Add($"({subSql})");
                }
            }

            if (!parts.Any()) return string.Empty;

            string logic = group.Logic?.ToLower() == "or" ? " OR " : " AND ";
            return string.Join(logic, parts);
        }

        private object? GetValue(object? val)
        {
            if (val is System.Text.Json.JsonElement jsonElement)
            {
                switch (jsonElement.ValueKind)
                {
                    case System.Text.Json.JsonValueKind.String:
                        return jsonElement.GetString();
                    case System.Text.Json.JsonValueKind.Number:
                        if (jsonElement.TryGetInt64(out long l)) return l;
                        if (jsonElement.TryGetDouble(out double d)) return d;
                        return 0;
                    case System.Text.Json.JsonValueKind.True:
                        return true;
                    case System.Text.Json.JsonValueKind.False:
                        return false;
                    case System.Text.Json.JsonValueKind.Null:
                        return null;
                    default:
                        return jsonElement.ToString();
                }
            }
            return val;
        }
    }
}