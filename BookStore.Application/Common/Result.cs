namespace BookStore.Application.Common
{
    /// <summary>
    /// Ket qua cua Use Case ghi du lieu: thanh cong, hoac that bai kem thong bao cho nguoi dung.
    /// Trang .aspx / API chi can kiem tra IsSuccess, khong can bat ngoai le.
    /// </summary>
    public class Result
    {
        public bool IsSuccess { get; }
        public string Error { get; }

        /// <summary>That bai vi khong co doi tuong (sach / don ...) - API tra 404 thay vi 400.</summary>
        public bool IsNotFound { get; }

        protected Result(bool isSuccess, string error, bool isNotFound = false)
        {
            IsSuccess = isSuccess;
            Error = error;
            IsNotFound = isNotFound;
        }

        public static Result Ok() => new Result(true, null);
        public static Result Fail(string error) => new Result(false, error);
        public static Result NotFound(string error) => new Result(false, error, true);
        public static Result<T> Ok<T>(T value) => new Result<T>(true, value, null);
        public static Result<T> Fail<T>(string error) => new Result<T>(false, default(T), error);
        public static Result<T> NotFound<T>(string error) => new Result<T>(false, default(T), error, true);

        /// <summary>Doi Result&lt;T&gt; that bai sang Result (giu co NotFound).</summary>
        public Result WithoutValue() => IsSuccess ? Ok() : new Result(false, Error, IsNotFound);
    }

    /// <summary>Ket qua co kem gia tri (vd. ma don hang vua tao).</summary>
    public class Result<T> : Result
    {
        public T Value { get; }

        internal Result(bool isSuccess, T value, string error, bool isNotFound = false) : base(isSuccess, error, isNotFound)
        {
            Value = value;
        }
    }

    /// <summary>
    /// Tang Infrastructure nem loi nay khi ghi trung khoa chinh (sinh ma Max + 1 cung luc).
    /// UseCaseBase.RunWithRetry bat loi nay de thu lai.
    /// </summary>
    public class DuplicateKeyException : System.Exception
    {
        public DuplicateKeyException(System.Exception inner) : base("Trùng khóa chính.", inner) { }
    }

    /// <summary>
    /// Dong vua doc da bi nguoi khac sua truoc khi luu (vd. 2 nguoi cung mua cuon sach cuoi).
    /// RunWithRetry doc lai du lieu moi va thu lai, nen luat ton kho duoc kiem tra lai dung.
    /// </summary>
    public class ConcurrencyConflictException : System.Exception
    {
        public ConcurrencyConflictException(System.Exception inner) : base("Dữ liệu vừa bị thay đổi.", inner) { }
    }
}
