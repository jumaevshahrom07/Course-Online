namespace Application.Common;

public abstract class PagedRequest
{
    public int Page { get; set; } = 1;
    public int _pageSize = 10;

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > 100 ? 100 : value;
    }
}