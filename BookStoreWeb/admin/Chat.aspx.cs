using System;

/// <summary>Chat voi khach (R20): so lieu do JavaScript lay qua API admin/chat.</summary>
public partial class AdminChatPage : AdminPage
{
    protected override string RequiredMenuCode { get { return "chat"; } }
    protected void Page_Load(object sender, EventArgs e) { }
}
