using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TodoApp.Application.ViewModels;

namespace TodoApp.Application.Services;

public class AIService : IAIService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _apiBaseUrl;
    private readonly ILogger<AIService> _logger;

    public AIService(IConfiguration configuration, ILogger<AIService> logger)
    {
        _logger = logger;
        _apiKey = configuration["OpenAI:ApiKey"] ?? throw new InvalidOperationException("OpenAI:ApiKey is not configured");
        _apiBaseUrl = configuration["OpenAI:ApiBaseUrl"] ?? "https://api.openai.com/v1";
        
        // Tạo HttpClient không set BaseAddress, sẽ dùng absolute URL
        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "TodoApp/1.0");
        
        _logger.LogInformation("AIService initialized with BaseUrl: {BaseUrl}", _apiBaseUrl);
    }

    public async Task<GenerateTaskResponse> GenerateTaskDescriptionAsync(GenerateTaskRequest request, CancellationToken cancellationToken = default)
    {
        var prompt = $@"Bạn là một AI assistant giúp tạo task trong hệ thống quản lý công việc. 
Dựa trên mô tả của người dùng: ""{request.UserInput}""

Hãy phân tích và tạo ra:
1. Title: Tiêu đề ngắn gọn, rõ ràng (tối đa 50 ký tự)
2. Description: Mô tả chi tiết công việc cần làm
3. Priority: Mức độ ưu tiên (1 = Thấp, 2 = Trung bình, 3 = Cao, 4 = Khẩn cấp)
4. DueDate: Ngày hạn hoàn thành (nếu có thể suy luận từ mô tả, format: yyyy-MM-dd)
5. Tags: Các tags liên quan, phân cách bằng dấu phẩy

Trả về dưới dạng JSON với format:
{{
    ""title"": ""..."",
    ""description"": ""..."",
    ""priority"": 2,
    ""dueDate"": ""2024-12-31"",
    ""tags"": ""tag1, tag2""
}}";

        var response = await CallOpenAIAsync(prompt, cancellationToken);
        
        try
        {
            var jsonResponse = ExtractJsonFromResponse(response);
            var result = JsonSerializer.Deserialize<GenerateTaskResponse>(jsonResponse, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (result == null)
            {
                throw new InvalidOperationException("Failed to parse AI response");
            }

            return result;
        }
        catch
        {
            // Fallback: Tạo response đơn giản từ user input
            return new GenerateTaskResponse(
                Title: request.UserInput.Length > 50 ? request.UserInput.Substring(0, 50) : request.UserInput,
                Description: response,
                Priority: 2,
                DueDate: null,
                Tags: null
            );
        }
    }

    public async Task<List<TaskSuggestion>> GetTaskSuggestionsAsync(int userId, CancellationToken cancellationToken = default)
    {
        var prompt = $@"Bạn là AI assistant giúp đề xuất các task cho người dùng.
Dựa trên lịch sử công việc và patterns thông thường, hãy đề xuất 3-5 task có thể hữu ích.

Trả về dưới dạng JSON array:
[
    {{
        ""title"": ""..."",
        ""description"": ""..."",
        ""priority"": 2,
        ""suggestedDueDate"": ""2024-12-31"",
        ""reason"": ""Lý do đề xuất""
    }}
]";

        var response = await CallOpenAIAsync(prompt, cancellationToken);
        
        try
        {
            var jsonResponse = ExtractJsonFromResponse(response);
            var suggestions = JsonSerializer.Deserialize<List<TaskSuggestion>>(jsonResponse, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return suggestions ?? new List<TaskSuggestion>();
        }
        catch
        {
            // Fallback suggestions
            return new List<TaskSuggestion>
            {
                new TaskSuggestion(
                    "Review và cập nhật tài liệu dự án",
                    "Kiểm tra và cập nhật các tài liệu liên quan đến dự án hiện tại",
                    2,
                    DateTime.Now.AddDays(7),
                    "Đề xuất dựa trên pattern công việc thông thường"
                )
            };
        }
    }

    public async Task<ChatResponse> ChatAsync(ChatRequest request, CancellationToken cancellationToken = default)
    {
        var systemPrompt = @"Bạn là AI assistant thông minh cho hệ thống quản lý công việc TodoApp. 
Bạn giúp người dùng:
- Trả lời câu hỏi về tasks, projects, và các tính năng của ứng dụng
- Đưa ra lời khuyên về quản lý thời gian và công việc
- Hướng dẫn sử dụng các tính năng
- Phân tích và đưa ra insights về công việc

Hãy trả lời một cách thân thiện, ngắn gọn và hữu ích bằng tiếng Việt.";

        var userMessage = request.Message;

        var messages = new[]
        {
            new { role = "system", content = systemPrompt },
            new { role = "user", content = userMessage }
        };

        var requestBody = new
        {
            model = "gpt-3.5-turbo",
            messages = messages,
            temperature = 0.7,
            max_tokens = 500
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Sử dụng absolute URL hoàn toàn
        var requestUrl = $"{_apiBaseUrl.TrimEnd('/')}/chat/completions";
        _logger.LogInformation("Calling OpenAI API: {Url}", requestUrl);
        
        var httpResponse = await _httpClient.PostAsync(requestUrl, content, cancellationToken);
        
        if (!httpResponse.IsSuccessStatusCode)
        {
            var errorContent = await httpResponse.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("OpenAI API error: {StatusCode} - {Error}", httpResponse.StatusCode, errorContent);
            throw new HttpRequestException($"OpenAI API error: {httpResponse.StatusCode} - {errorContent}");
        }

        var responseJson = await httpResponse.Content.ReadAsStringAsync(cancellationToken);
        var responseObj = JsonSerializer.Deserialize<JsonElement>(responseJson);

        var aiResponse = responseObj
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? "Xin lỗi, tôi không thể trả lời câu hỏi này.";

        return new ChatResponse(aiResponse, DateTime.Now);
    }

    public async Task<ProjectInsights> AnalyzeProjectAsync(int projectId, CancellationToken cancellationToken = default)
    {
        var prompt = $@"Phân tích dự án với ID {projectId} và đưa ra:
1. Tóm tắt tình trạng dự án
2. Các khuyến nghị cải thiện
3. Metrics quan trọng

Trả về JSON:
{{
    ""summary"": ""..."",
    ""recommendations"": [""..."", ""...""],
    ""metrics"": {{""key"": ""value""}}
}}";

        var response = await CallOpenAIAsync(prompt, cancellationToken);
        
        try
        {
            var jsonResponse = ExtractJsonFromResponse(response);
            var insights = JsonSerializer.Deserialize<ProjectInsights>(jsonResponse, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return insights ?? new ProjectInsights(
                "Không thể phân tích dự án",
                new List<string> { "Vui lòng thử lại sau" },
                new Dictionary<string, object>()
            );
        }
        catch
        {
            return new ProjectInsights(
                "Phân tích dự án",
                new List<string> { "Cần thêm dữ liệu để phân tích chi tiết" },
                new Dictionary<string, object>()
            );
        }
    }

    private async Task<string> CallOpenAIAsync(string prompt, CancellationToken cancellationToken)
    {
        var requestBody = new
        {
            model = "gpt-3.5-turbo",
            messages = new[]
            {
                new { role = "user", content = prompt }
            },
            temperature = 0.7,
            max_tokens = 1000
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Sử dụng absolute URL hoàn toàn
        var requestUrl = $"{_apiBaseUrl.TrimEnd('/')}/chat/completions";
        _logger.LogInformation("Calling OpenAI API: {Url}", requestUrl);
        
        var response = await _httpClient.PostAsync(requestUrl, content, cancellationToken);
        
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("OpenAI API error: {StatusCode} - {Error}", response.StatusCode, errorContent);
            throw new HttpRequestException($"OpenAI API error: {response.StatusCode} - {errorContent}");
        }

        var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
        var responseObj = JsonSerializer.Deserialize<JsonElement>(responseJson);

        return responseObj
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? string.Empty;
    }

    private string ExtractJsonFromResponse(string response)
    {
        // Tìm JSON trong response (có thể có markdown code blocks)
        var jsonStart = response.IndexOf('{');
        var jsonEnd = response.LastIndexOf('}');
        
        if (jsonStart >= 0 && jsonEnd > jsonStart)
        {
            return response.Substring(jsonStart, jsonEnd - jsonStart + 1);
        }

        // Nếu không tìm thấy, thử tìm trong code blocks
        var codeBlockStart = response.IndexOf("```json");
        if (codeBlockStart >= 0)
        {
            var start = response.IndexOf('{', codeBlockStart);
            var end = response.LastIndexOf('}');
            if (start >= 0 && end > start)
            {
                return response.Substring(start, end - start + 1);
            }
        }

        return response;
    }
}

