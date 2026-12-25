using Microsoft.AspNetCore.Mvc;
using ModuleService.Models;
using OpenAI.Chat;

namespace ModuleService.Controllers
{
    [ApiController]
    [Route("api/chat")]
    public class ChatController : ControllerBase
    {
        private readonly string _model;

        public ChatController(IConfiguration configuration)
        {
            _model = configuration["Groq:Model"] ?? string.Empty;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendMessage(PromptRequest request, [FromServices] ChatClient chatClient)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Prompt))
            {
                return BadRequest("Le prompt ne peut pas être vide.");
            }

            try
            {
                ChatMessage[] messages =
                {
                    new SystemChatMessage("Tu es un assistant technique précis et concis."),
                    new UserChatMessage(request.Prompt)
                };

                ChatCompletion completion = await chatClient.CompleteChatAsync(
                    messages,
                    new ChatCompletionOptions
                    {
                        MaxOutputTokenCount = 512,
                        Temperature = 0.7f
                    },
                    CancellationToken.None);

                return Ok(new { Model = _model, Response = completion.Content[0].Text });
            }
            catch (Exception ex)
            {
                return StatusCode(502, new { error = ex.Message });
            }
        }
    }
}
