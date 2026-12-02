public record ApiResult(int Code, string Msg = "", object? Data = null)
{
    public static ApiResult Ok(object? d) => new(200, "success", d);
    public static ApiResult Fail(int c, string m) => new(c,m);
}