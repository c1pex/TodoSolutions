using System;
using System.IO;
using Todo.Core;
using Xunit;

namespace Todo.Core.Tests
{
    public class TodoListPersistenceTests
    {
        private static string CreateTempFilePath() =>
            Path.Combine(Path.GetTempPath(), $"todo-tests-{Guid.NewGuid():N}.json");

        [Fact]
        public void Save_And_Load_PreservesItemsAndState()
        {
            var path = CreateTempFilePath();
            try
            {
                var source = new TodoList();
                var first = source.Add("Write unit tests");
                var second = source.Add("Publish NuGet package");
                second.MarkDone();

                source.Save(path);

                Assert.True(File.Exists(path));//jkmm

                var target = new TodoList();
                target.Load(path);

                Assert.Equal(2, target.Count);
                Assert.Equal(first.Id, target.Items[0].Id);
                Assert.Equal("Write unit tests", target.Items[0].Title);
                Assert.False(target.Items[0].IsDone);

                Assert.Equal(second.Id, target.Items[1].Id);
                Assert.Equal("Publish NuGet package", target.Items[1].Title);
                Assert.True(target.Items[1].IsDone);
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }

        [Fact]
        public void Load_ReplacesExistingItems()
        {
            var path = CreateTempFilePath();
            try
            {
                var source = new TodoList();
                source.Add("Saved task");
                source.Save(path);

                var target = new TodoList();
                target.Add("Old task 1");
                target.Add("Old task 2");

                target.Load(path);

                Assert.Equal(1, target.Count);
                Assert.Equal("Saved task", target.Items[0].Title);
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }

        [Fact]
        public void Save_And_Load_EmptyList_Works()
        {
            var path = CreateTempFilePath();
            try
            {
                var source = new TodoList();
                source.Save(path);

                var target = new TodoList();
                target.Add("Temporary");
                target.Load(path);

                Assert.Equal(0, target.Count);
                Assert.Empty(target.Items);
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }

        [Fact]
        public void Load_MissingFile_ThrowsFileNotFoundException()
        {
            var path = CreateTempFilePath();
            var list = new TodoList();

            Assert.Throws<FileNotFoundException>(() => list.Load(path));
        }

        [Fact]
        public void Save_EmptyPath_ThrowsArgumentException()
        {
            var list = new TodoList();
            Assert.Throws<ArgumentException>(() => list.Save("   "));
        }

        [Fact]
        public void Load_EmptyPath_ThrowsArgumentException()
        {
            var list = new TodoList();
            Assert.Throws<ArgumentException>(() => list.Load("   "));
        }
    }
}
