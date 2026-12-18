using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Common;
using BookStore.Domain.Entities;

namespace BookStore.Application.Features.Chat
{
    public class BotLink
    {
        public string Kind { get; set; }      // "book" -> ViewBook.aspx?id=, "grade" -> BookLists.aspx?id=
        public long Id { get; set; }
        public string Title { get; set; }
        public string Note { get; set; }      // "13.000đ" / "13 cuốn, 173.500đ"
    }

    public class BotReply
    {
        public string Text { get; set; }
        public List<BotLink> Links { get; set; } = new List<BotLink>();

        /// <summary>Goi y nut "Gap nhan vien" (khi bot khong chac).</summary>
        public bool SuggestStaff { get; set; }
    }

    /// <summary>
    /// Chatbot Cu Bong (R21): tra loi theo tu khoa (khong goi AI, khong can khoa API, khong ton phi).
    /// Hieu: chao hoi, lop N, gia, giao hang, thanh toan, doi tra, lien he, gap nhan vien;
    /// con lai thi tim sach theo cac tu trong cau hoi va tra link.
    /// </summary>
    public class ChatBotUseCases : UseCaseBase
    {
        public const int MaxQuestion = 300;
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");
        private static readonly Regex Grade = new Regex(@"\blop\s*(\d{1,2})\b", RegexOptions.Compiled);
        private static readonly HashSet<string> StopWords = new HashSet<string>(
            ("cho minh hoi shop oi a ạ co khong ko k ban sach cuon quyen gia bao nhieu tien mua can tim muon xin vay nhe " +
             "la gi nao the thi va voi cua em anh chi ban toi minh oi con hang tap bo").Split(' '));

        // Loi chao / cam on / xac nhan: xu ly TRUOC khi tim sach ("hi" khong duoc khop "Hinh hoc")
        private static readonly HashSet<string> GreetWords = new HashSet<string>("chao hi hello helo hey alo xin".Split(' '));
        private static readonly HashSet<string> ThankWords = new HashSet<string>("cam on thank thanks tks cmon".Split(' '));
        private static readonly HashSet<string> AckWords = new HashSet<string>("ok oke okay vang da uh um u duoc roi".Split(' '));
        // Tu xung ho / dem: co hay khong cung khong doi y cau
        private static readonly HashSet<string> Filler = new HashSet<string>(
            ("shop oi a ad ban nhe nha nhieu em anh chi co bac buoi sang trua chieu toi cu bong cubong minh moi nguoi " +
             "ca nha rat ne").Split(' '));

        public ChatBotUseCases(IUnitOfWorkFactory uowFactory) : base(uowFactory) { }

        public BotReply Ask(string question)
        {
            var q = TextSearch.Normalize(TextSearch.Clean(question));
            if (q.Length > MaxQuestion) q = q.Substring(0, MaxQuestion);
            if (q.Length == 0) return new BotReply { Text = "Bạn hỏi Cú Bông điều gì nè? Ví dụ: “sách lớp 6 bao nhiêu tiền”, “giao hàng mấy ngày”." };

            var tokens = q.Split(' ');
            bool greet = tokens.Any(GreetWords.Contains);
            bool thank = tokens.Any(ThankWords.Contains) && (Has(q, "cam on") || tokens.Any(t => t.StartsWith("thank") || t == "tks" || t == "cmon"));
            // Bo loi chao / cam on -> phan con lai la cau hoi; bo them tu dem de xem con y gi khong
            var rest = tokens.Where(t => !GreetWords.Contains(t) && !(thank && ThankWords.Contains(t))).ToList();
            var core = rest.Where(t => !Filler.Contains(t)).ToList();

            if (core.Count == 0 || core.All(AckWords.Contains))
            {
                if (greet)
                    return new BotReply { Text = "Chào bạn! Bạn cần Cú Bông giúp gì ạ? Bạn có thể hỏi sách theo lớp, giá trọn bộ, giao hàng hoặc thanh toán." };
                if (thank)
                    return new BotReply { Text = "Không có chi ạ! Bạn cần gì thêm cứ hỏi Cú Bông nhé." };
                return new BotReply { Text = "Dạ vâng ạ! Bạn cần Cú Bông giúp gì thêm không?" };
            }

            var reply = Answer(string.Join(" ", rest));
            if (greet) reply.Text = "Chào bạn! " + reply.Text;
            return reply;
        }

        private BotReply Answer(string q)
        {
            if (Has(q, "nhan vien", "tu van vien", "gap nguoi", "nguoi that", "admin"))
                return new BotReply { Text = "Bạn bấm “Gặp nhân viên” bên dưới để chat với cửa hàng nhé (cần đăng nhập).", SuggestStaff = true };

            return Query(uow =>
            {
                var categories = uow.Categories.GetAll();
                var m = Grade.Match(q);
                if (m.Success) return GradeReply(uow, categories, int.Parse(m.Groups[1].Value), q);

                if (Has(q, "giao hang", "ship", "van chuyen", "bao lau", "may ngay", "phi giao"))
                    return new BotReply { Text = "Cửa hàng giao tận nhà trong 2 – 3 ngày, miễn phí giao hàng. Đơn được xác nhận qua điện thoại trước khi giao." };
                if (Has(q, "thanh toan", "tra tien", "vnpay", "cod", "chuyen khoan", "the atm", "visa"))
                    return new BotReply { Text = "Bạn chọn trả tiền khi nhận hàng (COD) hoặc thanh toán online qua VNPay (thẻ ATM, Visa/Master, QR ngân hàng) ở bước đặt hàng." };
                if (Has(q, "doi tra", "doi sach", "tra hang", "hoan tien", "loi sach", "rach"))
                    return new BotReply { Text = "Sách bị lỗi in hoặc rách khi nhận, bạn nhắn nhân viên kèm mã đơn để được đổi mới nhé.", SuggestStaff = true };
                if (Has(q, "dia chi", "lien he", "so dien thoai", "hotline", "o dau", "cua hang"))
                    return new BotReply { Text = "Nhà Sách SGK ở Cao Lãnh, Đồng Tháp. Điện thoại 0900 000 001, email admin@sgk.vn." };
                if (Has(q, "huy don", "theo doi don", "don hang", "kiem tra don"))
                    return new BotReply { Text = "Bạn vào menu tài khoản → “Đơn hàng của tôi” để xem tiến trình. Đơn còn “Chờ xác nhận” thì tự hủy được." };

                var words = SearchWords(q);
                bool askPrice = Has(q, "gia", "bao nhieu", "tien");

                // Chi toan tu 2 chu cai ("ok", "hi"...) thi khong tim: de khop bua theo dau tu.
                // Van tim duoc "vat li", "lich su" vi co tu dai hon di kem.
                if (words.Any(w => w.Length > 2 || w.All(char.IsDigit)))
                {
                    var found = uow.Books.FindOnSale(new BookQuery { Keyword = string.Join(" ", words), Sort = BookSort.Popular, Take = 3 });
                    if (found.Total > 0)
                        return new BotReply
                        {
                            Text = "Cú Bông tìm được " + found.Total + " cuốn" + (found.Total > 3 ? ", đây là 3 cuốn được xem nhiều nhất" : "") + ":",
                            Links = found.Items.Select(b => new BotLink { Kind = "book", Id = b.Id, Title = b.Title, Note = Money(b.Price.Amount) + (b.IsInStock ? "" : ", hết hàng") }).ToList()
                        };
                }

                if (askPrice)
                {
                    var all = uow.Books.GetOnSale();
                    return new BotReply { Text = "Sách giáo khoa ở cửa hàng có giá từ " + Money(all.Min(b => b.Price.Amount)) + " đến " + Money(all.Max(b => b.Price.Amount))
                                               + "/cuốn. Bạn hỏi “giá sách lớp 6” để Cú Bông tính trọn bộ nhé!" };
                }
                return new BotReply
                {
                    Text = "Cú Bông chưa hiểu câu này. Bạn thử hỏi “sách lớp 3”, “giá Toán 6”, “giao hàng mấy ngày”, hoặc gặp nhân viên nhé.",
                    SuggestStaff = true
                };
            });
        }

        private static BotReply GradeReply(IUnitOfWork uow, IReadOnlyList<Category> categories, int grade, string q)
        {
            var cat = categories.FirstOrDefault(c => !c.IsLevel && !c.IsHidden && TextSearch.Normalize(c.Name) == "lop " + grade);
            if (cat == null) return new BotReply { Text = "Cửa hàng có sách giáo khoa từ lớp 1 đến lớp 12. Bạn hỏi lại lớp khác nhé!" };
            var books = uow.Books.FindOnSale(new BookQuery { CategoryIds = new[] { cat.Id }, Take = int.MaxValue }).Items;
            decimal total = books.Sum(b => b.Price.Amount);
            var setLink = new BotLink { Kind = "grade", Id = cat.Id, Title = "Trọn bộ " + cat.Name, Note = books.Count + " cuốn, " + Money(total) };

            // "sach tieng anh lop 12": con tu khac ngoai "lop 12" -> tim mon do trong lop truoc
            var words = SearchWords(Grade.Replace(q, " "));
            if (words.Count > 0)
            {
                var hits = uow.Books.FindOnSale(new BookQuery { CategoryIds = new[] { cat.Id }, Keyword = string.Join(" ", words), Take = 3 });
                if (hits.Total > 0)
                {
                    var links = hits.Items.Select(b => new BotLink { Kind = "book", Id = b.Id, Title = b.Title, Note = Money(b.Price.Amount) + (b.IsInStock ? "" : ", hết hàng") }).ToList();
                    links.Add(setLink);
                    return new BotReply { Text = "Cú Bông tìm thấy trong " + cat.Name + ":", Links = links };
                }
            }
            return new BotReply
            {
                Text = cat.Name + " có " + books.Count + " cuốn, mua trọn bộ " + Money(total) + ". Bạn bấm vào để xem và thêm cả bộ vào giỏ:",
                Links = new List<BotLink> { setLink }
            };
        }

        /// <summary>
        /// Cac tu dung de tim sach: bo tu dem / xung ho, giu so ("toan 6") va giu "anh" trong "tieng anh".
        /// </summary>
        private static List<string> SearchWords(string q)
        {
            var tokens = q.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var words = new List<string>();
            for (int i = 0; i < tokens.Length; i++)
            {
                var w = tokens[i];
                bool subject = w == "anh" && i > 0 && tokens[i - 1] == "tieng";
                if (subject || ((w.Length > 1 || w.All(char.IsDigit)) && !StopWords.Contains(w) && !Filler.Contains(w)))
                    words.Add(w);
            }
            return words;
        }

        private static bool Has(string q, params string[] keys) => keys.Any(k => (" " + q + " ").Contains(" " + k + " ") || (k.Contains(" ") && q.Contains(k)));
        private static string Money(decimal v) => v.ToString("#,0", Vi) + "đ";
    }
}
