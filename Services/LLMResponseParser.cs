using System;
using System.Text.Json;
using System.Text.RegularExpressions;
using AIStatement.Api.Models.DSL;

namespace AIStatement.Api.Services
{
    /// <summary>
    /// LLM 响应解析器，负责解析 LLM 返回的 DSL JSON 或追问标记
    /// </summary>
    public interface ILLMResponseParser
    {
        LLMParseResult Parse(string llmResponse);
    }

    public class LLMResponseParser : ILLMResponseParser
    {
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        /// <summary>
        /// 解析 LLM 响应
        /// </summary>
        public LLMParseResult Parse(string llmResponse)
        {
            var result = new LLMParseResult();
            
            if (string.IsNullOrWhiteSpace(llmResponse))
            {
                result.Error = "LLM 返回为空";
                return result;
            }

            string content = llmResponse.Trim();

            // 1. 提取图表推荐 [CHART:xxx]
            var chartMatch = Regex.Match(content, @"\[CHART:(\w+(?:-\w+)?)\]");
            if (chartMatch.Success)
            {
                result.RecommendedChart = chartMatch.Groups[1].Value;
                content = content.Replace(chartMatch.Value, "").Trim();
            }

            // 2. 检查是否是追问 [ASK]
            if (content.StartsWith("[ASK]"))
            {
                result.IsAsk = true;
                result.Message = content.Substring(5).Trim();
                return result;
            }

            // 3. 尝试提取 JSON DSL
            // 支持 ```json ... ``` 格式
            var jsonBlockMatch = Regex.Match(content, @"```json\s*([\s\S]*?)\s*```", RegexOptions.IgnoreCase);
            string jsonContent = jsonBlockMatch.Success 
                ? jsonBlockMatch.Groups[1].Value.Trim() 
                : content;

            // 4. 尝试解析 JSON
            try
            {
                // 尝试找到 JSON 对象的起始和结束位置
                int jsonStart = jsonContent.IndexOf('{');
                int jsonEnd = jsonContent.LastIndexOf('}');
                
                if (jsonStart >= 0 && jsonEnd > jsonStart)
                {
                    string pureJson = jsonContent.Substring(jsonStart, jsonEnd - jsonStart + 1);
                    result.DSL = JsonSerializer.Deserialize<ReportDSL>(pureJson, _jsonOptions);
                    
                    if (result.DSL != null && !string.IsNullOrEmpty(result.DSL.DataSource))
                    {
                        result.Success = true;
                        result.Message = "查询成功";
                        return result;
                    }
                }
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"[LLMResponseParser] JSON 解析失败: {ex.Message}");
            }

            // 5. 如果解析失败，当作普通消息处理
            result.Message = content;
            result.Error = "无法解析为有效的 DSL";
            return result;
        }
    }

    /// <summary>
    /// LLM 响应解析结果
    /// </summary>
    public class LLMParseResult
    {
        /// <summary>
        /// 是否解析成功（成功生成 DSL）
        /// </summary>
        public bool Success { get; set; }
        
        /// <summary>
        /// 是否是追问
        /// </summary>
        public bool IsAsk { get; set; }
        
        /// <summary>
        /// 解析出的 DSL 对象
        /// </summary>
        public ReportDSL? DSL { get; set; }
        
        /// <summary>
        /// 消息内容（追问内容或普通回复）
        /// </summary>
        public string Message { get; set; } = "";
        
        /// <summary>
        /// 错误信息
        /// </summary>
        public string? Error { get; set; }
        
        /// <summary>
        /// 推荐的图表类型
        /// </summary>
        public string? RecommendedChart { get; set; }
    }
}
