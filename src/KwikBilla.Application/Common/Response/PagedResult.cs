namespace KwikBilla.Application.Common.Response
{
    public record PagedResult<T>(List<T> Items, int Page, bool HasNext);
}