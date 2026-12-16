// Adapted from Microsoft Fluent UI Blazor's IAsyncQueryExecutor (MIT License,
// Copyright (c) Microsoft Corporation). See THIRD-PARTY-NOTICES.md.

#nullable enable

using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.DataGrid
{
    /// <summary>
    /// Lets a <c>DataGrid</c> run an <see cref="IQueryable{T}"/> <c>ItemsSource</c> asynchronously, for example with
    /// Entity Framework Core's <c>CountAsync</c> and <c>ToArrayAsync</c>. Register implementations in dependency injection;
    /// the grid uses the first one whose <see cref="IsSupported{T}"/> returns true, and runs the query synchronously otherwise.
    /// </summary>
    public interface IDataGridAsyncQueryExecutor
    {
        /// <summary>True when this executor can run <paramref name="queryable"/>.</summary>
        bool IsSupported<T>(IQueryable<T> queryable);

        /// <summary>Counts the items of <paramref name="queryable"/>.</summary>
        Task<int> CountAsync<T>(IQueryable<T> queryable, CancellationToken cancellationToken = default);

        /// <summary>Materializes <paramref name="queryable"/>.</summary>
        Task<T[]> ToArrayAsync<T>(IQueryable<T> queryable, CancellationToken cancellationToken = default);
    }
}
