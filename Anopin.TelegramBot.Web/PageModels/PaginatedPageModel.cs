using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Anopin.TelegramBot.Web.PageModels;

public abstract class PaginatedPageModel<T> : PageModel
{
    public PaginationModel Pagination { get; set; } = default!;

    public int PageSize { get; set; } = 10;

    [BindProperty(SupportsGet = true)] public int PageNumber { get; set; } = 1;

    protected IEnumerable<T> GetPaginatedItems(IQueryable<T> source, int pageNumber)
    {
        var totalCount = source.Count();
        var totalPages = (int) Math.Ceiling(totalCount / (double) PageSize);
        Pagination = new PaginationModel()
        {
            TotalPages = totalPages,
            CurrentPage = pageNumber
        };


        return source
            .Skip((pageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToList();
    }
}

public class PaginationModel
{
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
}