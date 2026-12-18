using System.Net;
using System.Web.Http;

public class ChatBody
{
    public string Content { get; set; }
}

public class AskBody
{
    public string Question { get; set; }
}

/// <summary>
/// Chatbot Cu Bong (R21) - cong khai:  POST api/chatbot/ask { question }
/// Chat voi nhan vien (R20) - khach da dang nhap:
///   GET  api/chat/messages?after=  (tin moi hon after; trang hoi lai moi 3 giay)
///   GET  api/chat/unread           (so tin nhan vien chua doc)
///   POST api/chat/messages { content }
/// LUU Y: App_Code bien dich bang C# 5.
/// </summary>
[RoutePrefix("api")]
public class ChatController : ApiControllerBase
{
    [HttpPost, Route("chatbot/ask")]
    public IHttpActionResult Ask([FromBody] AskBody body)
    {
        return Ok(CompositionRoot.ChatBot.Ask(body == null ? null : body.Question));
    }

    [HttpGet, Route("chat/messages"), RequireCustomer]
    public IHttpActionResult Messages(long after = 0)
    {
        return FromResult(CompositionRoot.Chat.MyMessages(after));
    }

    [HttpGet, Route("chat/unread"), RequireCustomer]
    public IHttpActionResult Unread()
    {
        return Ok(new { unread = CompositionRoot.Chat.MyUnread() });
    }

    [HttpPost, Route("chat/messages"), RequireCustomer]
    public IHttpActionResult Send([FromBody] ChatBody body)
    {
        return FromResult(CompositionRoot.Chat.Send(body == null ? null : body.Content));
    }
}

/// <summary>
/// Chat phia quan tri (R20, muc 9 spec) - chi quan tri vien:
///   GET  api/admin/chat/threads             (danh sach + so tin chua doc)
///   GET  api/admin/chat/{username}?after=   (tin cua 1 khach)
///   POST api/admin/chat/{username} { content }
/// </summary>
[RoutePrefix("api/admin/chat"), RequireAdmin("chat")]
public class AdminChatController : ApiControllerBase
{
    [HttpGet, Route("threads")]
    public IHttpActionResult Threads()
    {
        return FromResult(CompositionRoot.Chat.Threads());
    }

    [HttpGet, Route("{username}")]
    public IHttpActionResult Thread(string username, long after = 0)
    {
        return FromResult(CompositionRoot.Chat.CustomerThread(username, after));
    }

    [HttpPost, Route("{username}")]
    public IHttpActionResult Reply(string username, [FromBody] ChatBody body)
    {
        return FromResult(CompositionRoot.Chat.Reply(username, body == null ? null : body.Content));
    }
}
