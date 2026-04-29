using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AIStatement.Api.Models.DSL;

public class ReportDSL
{
    public string DataSource { get; set; } = string.Empty;
    public List<ColumnDefinition> Columns { get; set; } = new();
    public List<JoinDefinition> Joins { get; set; } = new();
    public List<string> GroupBy { get; set; } = new();
    public List<AggregationDefinition> Aggregations { get; set; } = new();
    public List<FilterGroup> Filter { get; set; } = new();
    public List<SortDefinition> OrderBy { get; set; } = new();
    public int Limit { get; set; } = 100;
    public int Offset { get; set; } = 0;
    public string Reasoning { get; set; } = string.Empty;
}

public class JoinDefinition
{
    public string TableName { get; set; } = string.Empty;
    public string Alias { get; set; } = string.Empty;
    public string JoinType { get; set; } = "Left"; // Left, Inner, Right
    public string On { get; set; } = string.Empty;
}

public class AggregationDefinition
{
    public string Field { get; set; } = string.Empty;
    public string Function { get; set; } = "SUM"; // SUM, COUNT, AVG, MIN, MAX
    public string Alias { get; set; } = string.Empty;
}


public class ColumnDefinition
{
    public string Field { get; set; } = string.Empty;
    public string Alias { get; set; } = string.Empty;
}

public class FilterGroup
{
    public string Logic { get; set; } = "and";
    public List<FilterCondition> Conditions { get; set; } = new();
    public List<FilterGroup> Groups { get; set; } = new();
}

public class FilterCondition
{
    public string Field { get; set; } = string.Empty;
    public string Operator { get; set; } = "=";
    public object? Value { get; set; }
}

public class SortDefinition
{
    public string Field { get; set; } = string.Empty;
    public string Direction { get; set; } = "asc";
}
