// Adapted from Microsoft Fluent UI Blazor's GridSort (MIT License,
// Copyright (c) Microsoft Corporation). See THIRD-PARTY-NOTICES.md.

#nullable enable

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;

namespace AppsByTAP.BlazorFluentUI.Components.DataGrid
{
    /// <summary>
    /// Describes how to sort a column's rows. Build one with <see cref="ByAscending{TValue}(Expression{Func{TItem, TValue}})"/>
    /// or <see cref="ByDescending{TValue}(Expression{Func{TItem, TValue}})"/> and chain <c>Then…</c> calls for tie-breakers.
    /// When the user sorts the column descending, every clause is reversed.
    /// </summary>
    /// <typeparam name="TItem">The type of data represented by each row.</typeparam>
    public sealed class DataGridSort<TItem>
    {
        private const string ExpressionNotRepresentableMessage = "The supplied expression can't be represented as a property name for sorting. Only simple member expressions, such as @(x => x.SomeProperty), can be converted to property names.";

        private readonly Func<IQueryable<TItem>, bool, IOrderedQueryable<TItem>> _first;
        private readonly Func<IOrderedQueryable<TItem>, bool, IOrderedQueryable<TItem>> _firstAsThen;
        private readonly (LambdaExpression Expression, bool Ascending) _firstExpression;
        private readonly List<Func<IOrderedQueryable<TItem>, bool, IOrderedQueryable<TItem>>> _then = new();
        private readonly List<(LambdaExpression Expression, bool Ascending)> _thenExpressions = new();

        private DataGridSort(
            Func<IQueryable<TItem>, bool, IOrderedQueryable<TItem>> first,
            Func<IOrderedQueryable<TItem>, bool, IOrderedQueryable<TItem>> firstAsThen,
            (LambdaExpression, bool) firstExpression)
        {
            _first = first;
            _firstAsThen = firstAsThen;
            _firstExpression = firstExpression;
        }

        /// <summary>Sorts by <paramref name="expression"/>, ascending when the column is sorted ascending.</summary>
        public static DataGridSort<TItem> ByAscending<TValue>(Expression<Func<TItem, TValue>> expression)
            => new((q, asc) => asc ? q.OrderBy(expression) : q.OrderByDescending(expression),
                   (q, asc) => asc ? q.ThenBy(expression) : q.ThenByDescending(expression),
                   (expression, true));

        /// <summary>Sorts by <paramref name="expression"/> using <paramref name="comparer"/>.</summary>
        public static DataGridSort<TItem> ByAscending<TValue>(Expression<Func<TItem, TValue>> expression, IComparer<TValue> comparer)
            => new((q, asc) => asc ? q.OrderBy(expression, comparer) : q.OrderByDescending(expression, comparer),
                   (q, asc) => asc ? q.ThenBy(expression, comparer) : q.ThenByDescending(expression, comparer),
                   (expression, true));

        /// <summary>Sorts by <paramref name="expression"/>, descending when the column is sorted ascending.</summary>
        public static DataGridSort<TItem> ByDescending<TValue>(Expression<Func<TItem, TValue>> expression)
            => new((q, asc) => asc ? q.OrderByDescending(expression) : q.OrderBy(expression),
                   (q, asc) => asc ? q.ThenByDescending(expression) : q.ThenBy(expression),
                   (expression, false));

        /// <summary>Sorts by <paramref name="expression"/> descending, using <paramref name="comparer"/>.</summary>
        public static DataGridSort<TItem> ByDescending<TValue>(Expression<Func<TItem, TValue>> expression, IComparer<TValue> comparer)
            => new((q, asc) => asc ? q.OrderByDescending(expression, comparer) : q.OrderBy(expression, comparer),
                   (q, asc) => asc ? q.ThenByDescending(expression, comparer) : q.ThenBy(expression, comparer),
                   (expression, false));

        /// <summary>Adds an ascending tie-breaker.</summary>
        public DataGridSort<TItem> ThenAscending<TValue>(Expression<Func<TItem, TValue>> expression)
            => AddThen((q, asc) => asc ? q.ThenBy(expression) : q.ThenByDescending(expression), (expression, true));

        /// <summary>Adds an ascending tie-breaker using <paramref name="comparer"/>.</summary>
        public DataGridSort<TItem> ThenAscending<TValue>(Expression<Func<TItem, TValue>> expression, IComparer<TValue> comparer)
            => AddThen((q, asc) => asc ? q.ThenBy(expression, comparer) : q.ThenByDescending(expression, comparer), (expression, true));

        /// <summary>Adds a descending tie-breaker.</summary>
        public DataGridSort<TItem> ThenDescending<TValue>(Expression<Func<TItem, TValue>> expression)
            => AddThen((q, asc) => asc ? q.ThenByDescending(expression) : q.ThenBy(expression), (expression, false));

        /// <summary>Adds a descending tie-breaker using <paramref name="comparer"/>.</summary>
        public DataGridSort<TItem> ThenDescending<TValue>(Expression<Func<TItem, TValue>> expression, IComparer<TValue> comparer)
            => AddThen((q, asc) => asc ? q.ThenByDescending(expression, comparer) : q.ThenBy(expression, comparer), (expression, false));

        private DataGridSort<TItem> AddThen(Func<IOrderedQueryable<TItem>, bool, IOrderedQueryable<TItem>> clause, (LambdaExpression, bool) expression)
        {
            _then.Add(clause);
            _thenExpressions.Add(expression);
            return this;
        }

        /// <summary>Applies this sort as the primary order of <paramref name="queryable"/>.</summary>
        public IOrderedQueryable<TItem> Apply(IQueryable<TItem> queryable, bool ascending)
            => ApplyThenClauses(_first(queryable, ascending), ascending);

        /// <summary>Applies this sort as a secondary order after an existing one.</summary>
        public IOrderedQueryable<TItem> ApplyThen(IOrderedQueryable<TItem> queryable, bool ascending)
            => ApplyThenClauses(_firstAsThen(queryable, ascending), ascending);

        private IOrderedQueryable<TItem> ApplyThenClauses(IOrderedQueryable<TItem> ordered, bool ascending)
        {
            foreach (var clause in _then)
            {
                ordered = clause(ordered, ascending);
            }

            return ordered;
        }

        /// <summary>
        /// Describes this sort as property paths, such as <c>Address.City</c>, for a server-side query.
        /// Throws when an expression is not a simple member access.
        /// </summary>
        public IReadOnlyList<SortDescription> ToSortDescriptions(bool ascending)
        {
            var result = new List<SortDescription> { ToDescription(_firstExpression, ascending) };
            result.AddRange(_thenExpressions.Select(expression => ToDescription(expression, ascending)));
            return result;
        }

        private static SortDescription ToDescription((LambdaExpression Expression, bool Ascending) clause, bool ascending)
            => new(ToPropertyName(clause.Expression),
                   clause.Ascending == ascending ? ListSortDirection.Ascending : ListSortDirection.Descending);

        internal static string ToPropertyName(LambdaExpression expression)
        {
            var body = expression.Body is UnaryExpression { NodeType: ExpressionType.Convert } convert ? convert.Operand : expression.Body;

            if (body is not MemberExpression member)
            {
                throw new ArgumentException(ExpressionNotRepresentableMessage, nameof(expression));
            }

            var names = new Stack<string>();

            while (member is not null)
            {
                names.Push(member.Member.Name);

                if (member.Expression is ParameterExpression)
                {
                    return string.Join(".", names);
                }

                member = member.Expression as MemberExpression ?? throw new ArgumentException(ExpressionNotRepresentableMessage, nameof(expression));
            }

            throw new ArgumentException(ExpressionNotRepresentableMessage, nameof(expression));
        }
    }
}
