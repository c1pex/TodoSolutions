using System.Linq;
using Todo.Core;
using Xunit;

namespace Todo.Core.Tests
{
    public class TodoListTests
    {
        [Fact]
        public void Add_IncreasesCount()
        {
            var list = new TodoList(); // ыоивоы
            list.Add(" task ");
            Assert.Equal(1, list.Count);
            Assert.Equal("task", list.Items.First().Title);
        }

        [Fact]
        public void Remove_ById_Works()
        {
            var list = new TodoList();
            var item = list.Add("a");
            Assert.True(list.Remove(item.Id));
            Assert.Equal(0, list.Count);
        }

        [Fact]
        public void Remove_UnknownId_ReturnsFalse()
        {
            var list = new TodoList();
            list.Add("a");
            Assert.False(list.Remove(Guid.NewGuid()));
            Assert.Equal(1, list.Count);
        }

        [Fact]
        public void Find_ReturnsMatches()
        {
            var list = new TodoList();
            list.Add("Buy milk");
            list.Add("Read book");
            var found = list.Find("buy").ToList();
            Assert.Single(found);
            Assert.Equal("Buy milk", found[0].Title);
        }

        [Fact]
        public void MarkDone_And_MarkUndone_ToggleIsDone()
        {
            var item = new TodoItem("Practice CI/CD");
            Assert.False(item.IsDone);

            item.MarkDone();
            Assert.True(item.IsDone);

            item.MarkUndone();
            Assert.False(item.IsDone);
        }

        [Fact]
        public void Rename_UpdatesTitleTrimmed()
        {
            var item = new TodoItem("Old");
            item.Rename("  New Title  ");
            Assert.Equal("New Title", item.Title);
        }

        [Fact]
        public void Rename_EmptyTitle_ThrowsArgumentException()
        {
            var item = new TodoItem("Valid");
            Assert.Throws<ArgumentException>(() => item.Rename("   "));
        }

        [Fact]
        public void Add_NullTitle_ThrowsArgumentNullException()
        {
            var list = new TodoList();
            Assert.Throws<ArgumentNullException>(() => list.Add(null!));
        }

        [Fact]
        public void Add_WhitespaceTitle_ThrowsArgumentException()
        {
            var list = new TodoList();
            Assert.Throws<ArgumentException>(() => list.Add("   "));
        }
    }
}
