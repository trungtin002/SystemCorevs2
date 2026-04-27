using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Mvc;

public class ChatController : Controller
{
    private readonly OpenAIService _openAI = new OpenAIService();

    public ActionResult Index()
    {
        return View();
    }

    public class ChatRequest
    {
        public string UserMessage { get; set; }
        public string ImageBase64 { get; set; }
    }

    [System.Web.Mvc.HttpPost]
    public async Task<JsonResult> Ask([FromBody] ChatRequest request)
    {
        var reply = await _openAI.AskChatGPT(request.UserMessage, request.ImageBase64);
        return Json(new { reply });
    }
}
