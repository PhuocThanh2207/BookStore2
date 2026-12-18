<%@ Application Language="C#" %>

<script runat="server">

    void Application_Start(object sender, EventArgs e)
    {
        // Bien Application: dung chung moi nguoi dung (Chuong 7) - dem luot truy cap / nguoi online
        Application["SoLuotTruyCap"] = 0;
        Application["SoNguoiOnline"] = 0;

        // Clean Architecture: noi Port <-> Adapter, tao Use Case (1 lan khi web khoi dong)
        CompositionRoot.Build();

        // REST API (Web API 2): route /api/...
        System.Web.Http.GlobalConfiguration.Configure(WebApiConfig.Register);
    }

    // Web API mac dinh khong dung Session; bat lai cho /api de biet ai dang dang nhap va gio hang
    void Application_PostAuthorizeRequest(object sender, EventArgs e)
    {
        if (Request.AppRelativeCurrentExecutionFilePath.StartsWith("~/api", StringComparison.OrdinalIgnoreCase))
            Context.SetSessionStateBehavior(System.Web.SessionState.SessionStateBehavior.Required);
    }

    // Nguoi dung go ky tu nhu "<b>" vao o tim kiem / bieu mau: ASP.NET chan (chong XSS).
    // Thay trang loi vang bang thong bao than thien roi quay ve trang truoc (hoac trang chu).
    void Application_Error(object sender, EventArgs e)
    {
        if (!(Server.GetLastError() is HttpRequestValidationException)) return;
        Server.ClearError();
        Flash.Set("Nội dung bạn nhập có ký tự không được phép (như < hoặc >). Bạn bỏ các ký tự đó rồi thử lại nhé.");
        string back = Request.HttpMethod == "POST" ? Request.Url.AbsolutePath : VirtualPathUtility.ToAbsolute("~/");
        Response.Redirect(back, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    void Session_Start(object sender, EventArgs e)
    {
        Application.Lock();
        Application["SoLuotTruyCap"] = (int)Application["SoLuotTruyCap"] + 1;
        Application["SoNguoiOnline"] = (int)Application["SoNguoiOnline"] + 1;
        Application.UnLock();
    }

    void Session_End(object sender, EventArgs e)
    {
        Application.Lock();
        int online = (int)Application["SoNguoiOnline"] - 1;
        Application["SoNguoiOnline"] = online < 0 ? 0 : online;
        Application.UnLock();
    }

</script>
