using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Core.Application.Dtos
{
    public class PagedList<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int PageSize { get; set; } = 20;
        public int CurrentPage { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;



        public static async Task<PagedList<T>> ToPagedListAsync(IQueryable<T> source, int pageSize, int currentPage, int totalCount)
        {
            pageSize = pageSize < 1 ? 20 : pageSize;
            currentPage = currentPage < 1 ? 1 : currentPage;

            var pagedList = new PagedList<T>
            {
                Items = await source.Skip((currentPage - 1) * pageSize).Take(pageSize).ToListAsync(),
                PageSize = pageSize,
                CurrentPage = currentPage,
                TotalCount = totalCount,
                TotalPages = totalCount == 0 ? 0 : (int)Math.Ceiling((double)totalCount / pageSize)
            };
            return pagedList;
        }


        public static PagedList<T> ToPagedList(IEnumerable<T> source, int pageSize, int currentPage, int totalCount)
        {
            pageSize = pageSize < 1 ? 20 : pageSize;
            currentPage = currentPage < 1 ? 1 : currentPage;

            return new PagedList<T>
            {
                Items = source.ToList(),
                PageSize = pageSize,
                CurrentPage = currentPage,
                TotalCount = totalCount,
                TotalPages = totalCount == 0 ? 0 : (int)Math.Ceiling((double)totalCount / pageSize)
            };
        }
    }
}
