using System.Collections.Generic;
using System.Web;
using BookStore.Application.Abstractions.Services;
using BookStore.Domain.Entities;

/// <summary>
/// ADAPTER cua ICartStore: gio hang khach vang lai luu trong Session["GioHang"]
/// duoi dang ma sach -> so luong. Dang xuat (Session.Abandon) thi mat - dung y do.
/// LUU Y: App_Code bien dich bang C# 5.
/// </summary>
public class SessionCartStore : ICartStore
{
    private const string Key = "GioHang";

    public Cart Load()
    {
        var session = HttpContext.Current == null ? null : HttpContext.Current.Session;
        var lines = session == null ? null : session[Key] as Dictionary<long, int>;
        return new Cart(lines);
    }

    public void Save(Cart cart)
    {
        var lines = new Dictionary<long, int>();
        foreach (var line in cart.Lines) lines[line.Key] = line.Value;
        HttpContext.Current.Session[Key] = lines;
    }

    public void Clear()
    {
        var session = HttpContext.Current == null ? null : HttpContext.Current.Session;
        if (session != null) session.Remove(Key);
    }
}
