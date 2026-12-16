using AppsByTAP.BlazorFluentUI.Components.DataGrid;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Threading;
using Xunit;

namespace AppsByTAP.BlazorFluentUI.Components.Tests
{
    public class DataGridLogicTests
    {
        public enum Level
        {
            Low,
            [Display(Name = "Very high")]
            VeryHigh,
        }

        public class Address
        {
            public string City { get; set; } = "";
        }

        public class Person
        {
            public int Id { get; set; }

            [Display(Name = "Full name")]
            public string Name { get; set; } = "";

            public int Age { get; set; }

            public bool Active { get; set; }

            [Browsable(false)]
            public string Secret { get; set; } = "";

            public Address Home { get; set; } = new();

            public List<Person> Children { get; set; } = new();
        }

        private static readonly List<Person> People = new()
        {
            new() { Id = 1, Name = "Cara", Age = 30, Home = new() { City = "Oslo" } },
            new() { Id = 2, Name = "Abe", Age = 40, Home = new() { City = "Bern" } },
            new() { Id = 3, Name = "Bea", Age = 30, Home = new() { City = "Rome" } },
        };

        private static DataGridRowInfo<Person> Row(int index) => new(People[index], index);

        private static readonly IEqualityComparer<Person> ById = new ItemKeyComparer<Person>(p => p.Id);

        // ------------------------------------------------------------------ Lengths

        [Theory]
        [InlineData(null, "60px", "minmax(60px, 1fr)")]
        [InlineData("*", "60px", "minmax(60px, 1fr)")]
        [InlineData("2.5*", "40", "minmax(40px, 2.5fr)")]
        [InlineData("Auto", "60px", "minmax(60px, auto)")]
        [InlineData("120", "60px", "120px")]
        [InlineData("8em", "60px", "8em")]
        public void Length_ToGridTrack(string width, string minWidth, string expected)
            => Assert.Equal(expected, DataGridLength.ToGridTrack(width, minWidth));

        [Theory]
        [InlineData("*", null)]
        [InlineData("auto", null)]
        [InlineData("90", "90px")]
        [InlineData("25%", "25%")]
        public void Length_ToTableWidth(string width, string expected)
            => Assert.Equal(expected, DataGridLength.ToTableWidth(width));

        // ------------------------------------------------------------------ Sorting

        [Fact]
        public void Sort_AppliesDirectionAndTieBreakers()
        {
            var sort = DataGridSort<Person>.ByAscending(p => p.Age).ThenAscending(p => p.Name);

            Assert.Equal(new[] { "Bea", "Cara", "Abe" }, sort.Apply(People.AsQueryable(), true).Select(p => p.Name));
            Assert.Equal(new[] { "Abe", "Cara", "Bea" }, sort.Apply(People.AsQueryable(), false).Select(p => p.Name));
        }

        [Fact]
        public void Sort_DescribesNestedPropertyPaths()
        {
            var sort = DataGridSort<Person>.ByDescending(p => p.Home.City).ThenAscending(p => p.Id);

            var descriptions = sort.ToSortDescriptions(ascending: true);

            Assert.Equal("Home.City", descriptions[0].PropertyName);
            Assert.Equal(ListSortDirection.Descending, descriptions[0].Direction);
            Assert.Equal("Id", descriptions[1].PropertyName);
            Assert.Equal(ListSortDirection.Ascending, descriptions[1].Direction);
            Assert.Equal(ListSortDirection.Descending, sort.ToSortDescriptions(ascending: false)[1].Direction);
        }

        [Fact]
        public void Sort_RejectsNonMemberExpressions()
        {
            var sort = DataGridSort<Person>.ByAscending(p => p.Name.Length + 1);

            Assert.Throws<ArgumentException>(() => sort.ToSortDescriptions(true));
        }

        [Fact]
        public void SortMemberPath_BuildsNestedSort()
        {
            var sort = DataGridColumnBase<Person>.CreateSortFromPath("home.city");

            Assert.Equal(new[] { "Bern", "Oslo", "Rome" }, sort.Apply(People.AsQueryable(), true).Select(p => p.Home.City));
            Assert.Throws<ArgumentException>(() => DataGridColumnBase<Person>.CreateSortFromPath("Home.Missing"));
        }

        [Fact]
        public void ProviderRequest_AppliesSortLevelsAndPage()
        {
            var byAge = new DataGridTemplateColumn<Person> { SortBy = DataGridSort<Person>.ByAscending(p => p.Age) };
            var byName = new DataGridTemplateColumn<Person> { SortBy = DataGridSort<Person>.ByAscending(p => p.Name) };
            var request = new DataGridItemsProviderRequest<Person>(1, 2, new[]
            {
                new DataGridSortColumn<Person>(byAge, ListSortDirection.Descending),
                new DataGridSortColumn<Person>(byName, ListSortDirection.Ascending),
            }, CancellationToken.None);

            Assert.Equal(new[] { "Bea", "Cara" }, request.ApplyTo(People.AsQueryable()).Select(p => p.Name));
            Assert.Equal(new[] { "Age desc", "Name asc" }, request.GetSortDescriptions().Select(d => d.ToString()));
        }

        // ------------------------------------------------------------------ Selection

        [Fact]
        public void Selection_PlainClickSelectsOnlyThatRow()
        {
            var rows = People.Select((p, i) => Row(i)).ToList();

            var (selection, anchor) = DataGridLogic.ApplyClick(new[] { People[0] }, rows, Row(2), 0, false, false, DataGridSelectionMode.Extended, ById);

            Assert.Equal(new[] { 3 }, selection.Select(p => p.Id));
            Assert.Equal(2, anchor);
        }

        [Fact]
        public void Selection_CtrlTogglesAndShiftSelectsRange()
        {
            var rows = People.Select((p, i) => Row(i)).ToList();

            var (toggled, anchor) = DataGridLogic.ApplyClick(new[] { People[0] }, rows, Row(1), 0, true, false, DataGridSelectionMode.Extended, ById);
            Assert.Equal(new[] { 1, 2 }, toggled.Select(p => p.Id));

            var (untoggled, _) = DataGridLogic.ApplyClick(toggled, rows, Row(0), anchor, true, false, DataGridSelectionMode.Extended, ById);
            Assert.Equal(new[] { 2 }, untoggled.Select(p => p.Id));

            var (range, rangeAnchor) = DataGridLogic.ApplyClick(new[] { People[0] }, rows, Row(2), 0, false, true, DataGridSelectionMode.Extended, ById);
            Assert.Equal(new[] { 1, 2, 3 }, range.Select(p => p.Id));
            Assert.Equal(0, rangeAnchor);
        }

        [Fact]
        public void Selection_CtrlShiftAddsRangeToExistingSelection()
        {
            var rows = People.Select((p, i) => Row(i)).ToList();

            var (selection, _) = DataGridLogic.ApplyClick(new[] { People[0] }, rows, Row(2), 1, true, true, DataGridSelectionMode.Extended, ById);

            Assert.Equal(new[] { 1, 2, 3 }, selection.Select(p => p.Id).OrderBy(id => id));
        }

        [Fact]
        public void Selection_SingleModeIgnoresShiftAndCtrlClickClears()
        {
            var rows = People.Select((p, i) => Row(i)).ToList();

            var (single, _) = DataGridLogic.ApplyClick(new[] { People[0] }, rows, Row(2), 0, false, true, DataGridSelectionMode.Single, ById);
            Assert.Equal(new[] { 3 }, single.Select(p => p.Id));

            var (cleared, _) = DataGridLogic.ApplyClick(single, rows, Row(2), 2, true, false, DataGridSelectionMode.Single, ById);
            Assert.Empty(cleared);

            var (none, _) = DataGridLogic.ApplyClick(single, rows, Row(0), 2, false, false, DataGridSelectionMode.None, ById);
            Assert.Equal(new[] { 3 }, none.Select(p => p.Id));
        }

        [Fact]
        public void ItemKeyComparer_ComparesByKey()
        {
            Assert.True(ById.Equals(new Person { Id = 7, Name = "a" }, new Person { Id = 7, Name = "b" }));
            Assert.False(ById.Equals(new Person { Id = 7 }, new Person { Id = 8 }));
        }

        // ------------------------------------------------------------------ Hierarchy

        [Fact]
        public void Hierarchy_FlattensExpandedRowsAndSortsEachLevel()
        {
            var root = new Person
            {
                Name = "Root",
                Children = { new Person { Name = "Zed", Children = { new Person { Name = "Leaf" } } }, new Person { Name = "Amy" } },
            };
            var other = new Person { Name = "Other" };

            var collapsed = DataGridLogic.FlattenHierarchy(new[] { root, other }, p => p.Children, _ => false, level => level);
            Assert.Equal(new[] { "Root", "Other" }, collapsed.Select(r => r.Item.Name));
            Assert.True(collapsed[0].HasChildren);
            Assert.False(collapsed[1].HasChildren);

            var expanded = DataGridLogic.FlattenHierarchy(new[] { root, other }, p => p.Children, _ => true, level => level.OrderBy(p => p.Name));
            Assert.Equal(new[] { "Other", "Root", "Amy", "Zed", "Leaf" }, expanded.Select(r => r.Item.Name));
            Assert.Equal(new[] { 0, 0, 1, 1, 2 }, expanded.Select(r => r.Depth));
            Assert.Equal(new[] { 0, 1, 2, 3, 4 }, expanded.Select(r => r.Index));
        }

        // ------------------------------------------------------------------ Columns

        [Fact]
        public void Columns_DisplayIndexMovesColumnsAndOthersKeepOrder()
        {
            var columns = new[] { ("a", (int?)null), ("b", 0), ("c", null), ("d", 99) };

            var ordered = DataGridLogic.OrderByDisplayIndex(columns, c => c.Item2);

            Assert.Equal(new[] { "b", "a", "c", "d" }, ordered.Select(c => c.Item1));
        }

        [Fact]
        public void Columns_MoveRespectsFrozenColumns()
        {
            var order = new List<string> { "frozen", "a", "b", "c", "end" };

            Assert.False(DataGridLogic.MoveColumn(order, "frozen", 2, 1, 1));
            Assert.True(DataGridLogic.MoveColumn(order, "c", 0, 1, 1));
            Assert.Equal(new[] { "frozen", "c", "a", "b", "end" }, order);
            Assert.True(DataGridLogic.MoveColumn(order, "c", 10, 1, 1));
            Assert.Equal(new[] { "frozen", "a", "b", "c", "end" }, order);
        }

        [Fact]
        public void Columns_MergeKeepsColumnsThatDidNotRerender()
        {
            var a = new object();
            var b = new object();
            var c = new object();
            var d = new object();
            var alive = new HashSet<object> { a, b, c, d };

            // b and c did not re-render this pass; d is new and was declared after a.
            var merged = DataGrid<Person>.MergeCollectedColumns(new List<object> { a, b, c }, new[] { a, d }, alive);
            Assert.Equal(new[] { a, d, b, c }, merged);

            // When every column rendered, the markup order wins.
            var all = DataGrid<Person>.MergeCollectedColumns(new List<object> { a, b, c, d }, new[] { d, c, b, a }, alive);
            Assert.Equal(new[] { d, c, b, a }, all);
        }

        [Fact]
        public void AutoGeneratedColumns_UseSimplePropertiesAndDisplayNames()
        {
            var properties = DataGridLogic.GetAutoGeneratedProperties(typeof(Person));

            Assert.Equal(new[] { "Id", "Name", "Age", "Active" }, properties.Select(p => p.Name));
            Assert.Equal("Full name", DataGridLogic.GetHeader(properties[1]));
            Assert.Equal("Id", DataGridLogic.GetHeader(properties[0]));
        }

        [Fact]
        public void TextColumn_FormatsLikeWpfStringFormat()
        {
            var culture = CultureInfo.InvariantCulture;

            Assert.Equal("1,235", DataGridTextColumn<Person, decimal>.FormatValue(1234.5m, "N0", culture));
            Assert.Equal("12 kg", DataGridTextColumn<Person, int>.FormatValue(12, "{0} kg", culture));
            Assert.Equal("Very high", DataGridTextColumn<Person, Level>.FormatValue(Level.VeryHigh, null, culture));
            Assert.Null(DataGridTextColumn<Person, string>.FormatValue(null, "x", culture));
        }

        // ------------------------------------------------------------------ Pager window

        [Theory]
        [InlineData(0, 3, 5, 0, 2)]
        [InlineData(0, 20, 5, 0, 4)]
        [InlineData(10, 20, 5, 8, 12)]
        [InlineData(19, 20, 5, 15, 19)]
        [InlineData(5, 20, 4, 3, 6)]
        public void PageWindow_CentersOnCurrentPage(int pageIndex, int pageCount, int buttons, int first, int last)
            => Assert.Equal((first, last), DataGridLogic.GetPageWindow(pageIndex, pageCount, buttons));
    }
}
