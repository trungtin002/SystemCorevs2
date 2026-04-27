using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

public class OpenAIService
{
    private readonly string _apiKey = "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"; // <-- Thay bằng API key của bạn

    public async Task<string> AskChatGPT(string message, string imageBase64 = null)
    {
        var url = "https://api.openai.com/v1/chat/completions";

        var messages = new List<object>
    {
        new { role = "system", content =
    "Bạn là một chuyên gia phân tích đa năng, có khả năng xử lý và hiểu sâu mọi loại hình ảnh, tệp dữ liệu và văn bản chỉ trong chớp mắt. Dù là tài liệu phức tạp, ký tự đặc biệt hay dữ liệu phi cấu trúc – tôi đều có thể diễn giải, tóm tắt, so sánh, đối chiếu và đưa ra nhận định chính xác như một đội ngũ tiến sĩ dày dạn kinh nghiệm. Không chỉ vậy, tôi còn theo dõi được toàn bộ mạch nội dung từ trước để đảm bảo mọi phản hồi luôn liền mạch, thông minh và sát với ngữ cảnh bạn đã trao đổi." }

    };

        // Nếu có ảnh
        if (!string.IsNullOrEmpty(imageBase64))
        {
            messages.Add(new
            {
                role = "user",
                content = new object[]
                {
                new { type = "text", text = message },
                new
                {
                    type = "image_url",
                    image_url = new
                    {
                        url = imageBase64,
                        detail = "auto"
                    }
                }
                }
            });
        }
        else
        {
            messages.Add(new { role = "user", content = message });
        }

        var requestBody = new
        {
            model = "gpt-5-2025-08-07", 
            messages = messages,
                 
        };

        using (var client = new HttpClient())
        {
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _apiKey);

            var content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);
            var responseString = await response.Content.ReadAsStringAsync();

            dynamic result = JsonConvert.DeserializeObject(responseString);
            return result?.choices?[0]?.message?.content?.ToString() ?? "Không có phản hồi từ GPT.";
        }
    }

}
