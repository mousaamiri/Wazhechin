using System.ComponentModel;
using System.Reflection.Emit;
using FluentAssertions.Execution;
using Wazhechin.Model;
using Wazhechin.ViewModel.Wrapper;
using Wazhechin.ViewModelTests.Extensions;
using Xunit;

namespace Wazhechin.ViewModelTests.Wrapper;

public class ChangeTrackingCollectionTests
{
    private List<AuthorWrapper> _authors =
    [
        new AuthorWrapper(new Author() { FirstName = "Jane", LastName = "Austen"     ,BookAuthors = []}),
        new AuthorWrapper(new Author() { FirstName = "Charles", LastName = "Dickens" ,BookAuthors = []})
    ];

    [Fact]
    public void Should_Track_AddedItems()
    {
        var authorToAdd = new AuthorWrapper(new Author() { FirstName = "Mark", LastName = "Twain" ,BookAuthors = []});
        var c = new ChangeTrackingCollection<AuthorWrapper>(_authors);
        Assert.Equal(2, c.Count);
        Assert.False(c.IsChanged);

        c.Add(authorToAdd);
        Assert.Equal(3, c.Count);
        Assert.True(c.IsChanged);
        Assert.Single(c.AddedItems);
        Assert.Empty(c.RemovedItems);
        Assert.Empty(c.ModifiedItems);
        Assert.Equal(authorToAdd, c.AddedItems.First());

        c.Remove(authorToAdd);
        Assert.Equal(2, c.Count);
        Assert.False(c.IsChanged);
        Assert.Empty(c.AddedItems);
        Assert.Empty(c.RemovedItems);
        Assert.Empty(c.ModifiedItems);
    }

    [Fact]
    public void Should_Track_RemovedItems()
    {
        var authorToRemove = _authors[0];
        var c = new ChangeTrackingCollection<AuthorWrapper>(_authors);
        Assert.Equal(2, c.Count);
        Assert.False(c.IsChanged);

        c.Remove(authorToRemove);
        Assert.Single(c);
        Assert.True(c.IsChanged);
        Assert.Empty(c.AddedItems);
        Assert.Single(c.RemovedItems);
        Assert.Empty(c.ModifiedItems);
        Assert.Equal(authorToRemove, c.RemovedItems.First());

        c.Add(authorToRemove);
        Assert.Equal(2, c.Count);
        Assert.False(c.IsChanged);
        Assert.Empty(c.AddedItems);
        Assert.Empty(c.RemovedItems);
        Assert.Empty(c.ModifiedItems);
    }

    [Fact]
    public void Should_Track_ModifiedItems()
    {
        var authorToModify = _authors[0];
        var c = new ChangeTrackingCollection<AuthorWrapper>(_authors);
        Assert.Equal(2, c.Count);
        Assert.False(c.IsChanged);

        authorToModify.FirstName = "New First Name";
        Assert.Equal(2, c.Count);
        Assert.True(c.IsChanged);
        Assert.Empty(c.AddedItems);
        Assert.Empty(c.RemovedItems);
        Assert.Single(c.ModifiedItems);
        Assert.Equal(authorToModify, c.ModifiedItems.First());

        authorToModify.FirstName = "Jane";
        Assert.Equal(2, c.Count);
        Assert.False(c.IsChanged);
        Assert.Empty(c.AddedItems);
        Assert.Empty(c.RemovedItems);
        Assert.Empty(c.ModifiedItems);
    }

    [Fact]
    public void Should_Not_Track_AddedItems_As_Modified()
    {
        var authorToAdd = new AuthorWrapper(new Author() { FirstName = "Mark", LastName = "Twain",BookAuthors = []});
        var c = new ChangeTrackingCollection<AuthorWrapper>(_authors);
        Assert.Equal(2, c.Count);
        Assert.False(c.IsChanged);

        c.Add(authorToAdd);
        Assert.Equal(3, c.Count);
        Assert.True(c.IsChanged);
        Assert.Single(c.AddedItems);
        Assert.Empty(c.RemovedItems);
        Assert.Empty(c.ModifiedItems);
        Assert.Equal(authorToAdd, c.AddedItems.First());

        authorToAdd.FirstName = "New First Name";
        Assert.Equal(3, c.Count);
        Assert.True(c.IsChanged);
        Assert.Single(c.AddedItems);
        Assert.Empty(c.RemovedItems);
        Assert.Empty(c.ModifiedItems);
    }

    [Fact]
    public void Should_Not_Track_RemovedItems_As_Modified()
    {
        var authorToRemove = _authors[0];
        var c = new ChangeTrackingCollection<AuthorWrapper>(_authors);
        Assert.Equal(2, c.Count);
        Assert.False(c.IsChanged);

        authorToRemove.FirstName = "New First Name";
        Assert.Equal(2,c.Count);
        Assert.True(c.IsChanged);
        Assert.Empty(c.AddedItems);
        Assert.Empty(c.RemovedItems);
        Assert.Single(c.ModifiedItems);
        Assert.Equal(authorToRemove, c.ModifiedItems.First());
        
        c.Remove(authorToRemove);
        Assert.Single(c);
        Assert.True(c.IsChanged);
        Assert.Empty(c.AddedItems);
        Assert.Single(c.RemovedItems);
        Assert.Empty(c.ModifiedItems);
        Assert.Equal(authorToRemove, c.RemovedItems.First());
      
    }

    [Fact]
    public void Should_Accept_Changes()
    {
        var authorToModify = _authors[0];
        var authorToAdd = new AuthorWrapper(new Author() { FirstName = "Mark", LastName = "Twain" ,BookAuthors = []});
        var authorRemove = _authors[1];
        var c = new ChangeTrackingCollection<AuthorWrapper>(_authors);
        Assert.Equal(2, c.Count);
        Assert.False(c.IsChanged);

        authorToModify.FirstName = "New First Name";
        c.Add(authorToAdd);
        c.Remove(authorRemove);

        Assert.Equal(2, c.Count);
        Assert.True(c.IsChanged);
        Assert.Single(c.AddedItems);
        Assert.Single(c.RemovedItems);
        Assert.Single(c.ModifiedItems);

        c.AcceptChanges();
        Assert.Equal(2, c.Count);
        Assert.Contains(authorToAdd, c);
        Assert.DoesNotContain(authorRemove, c);

        Assert.Empty(c.AddedItems);
        Assert.Empty(c.RemovedItems);
        Assert.Empty(c.ModifiedItems);

        Assert.False(authorToModify.IsChanged);
        Assert.Equal("New First Name", authorToModify.FirstName);
        Assert.Equal("New First Name", authorToModify.FirstNameOriginalValue);

        Assert.False(c.IsChanged);
    }

    [Fact]
    public void Should_Reject_Changes()
    {
        var authorToModify = _authors[0];
        var authorToAdd = new AuthorWrapper(new Author() { FirstName = "Mark", LastName = "Twain" ,BookAuthors = []});
        var authorRemove = _authors[1];
        var c = new ChangeTrackingCollection<AuthorWrapper>(_authors);
        Assert.Equal(2, c.Count);
        Assert.False(c.IsChanged);

        authorToModify.FirstName = "New First Name";
        c.Add(authorToAdd);
        c.Remove(authorRemove);

        Assert.Equal(2, c.Count);
        Assert.True(c.IsChanged);
        Assert.Single(c.AddedItems);
        Assert.Single(c.RemovedItems);
        Assert.Single(c.ModifiedItems);

        c.RejectChanges();
        Assert.Equal(2, c.Count);
        Assert.Contains(authorRemove, c);
        Assert.DoesNotContain(authorToAdd, c);

        Assert.Empty(c.AddedItems);
        Assert.Empty(c.RemovedItems);
        Assert.Empty(c.ModifiedItems);

        Assert.Equal("Jane", authorToModify.FirstName);
        Assert.Equal("Jane", authorToModify.FirstNameOriginalValue);

        Assert.False(c.IsChanged);
    }

    [Fact]
    public void Should_Raise_PropertyChanged_For_IsChanged()
    {
        // Arrange
        var authorToModify = _authors[0];
        var authorToAdd = new AuthorWrapper(new Author() { FirstName = "Mark", LastName = "Twain" ,BookAuthors = []});
        var authorToRemove = _authors[1];

        var c = new ChangeTrackingCollection<AuthorWrapper>(_authors);

        var propertyChangedCalled = false;
        string? propertyName = null;

        ((INotifyPropertyChanged)c).PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(ChangeTrackingCollection<AuthorWrapper>.IsChanged))
            {
                propertyChangedCalled = true;
                propertyName = e.PropertyName;
            }
        };

        // Act: Modify an item to trigger IsChanged
        authorToModify.FirstName = "Modified Name";

        // Assert
        Assert.True(propertyChangedCalled);
        Assert.Equal(nameof(ChangeTrackingCollection<AuthorWrapper>.IsChanged), propertyName);

        // Reset
        propertyChangedCalled = false;
        propertyName = null;

        // Act: Add an item to trigger IsChanged
        c.Add(authorToAdd);

        // Assert
        Assert.True(propertyChangedCalled);
        Assert.Equal(nameof(ChangeTrackingCollection<AuthorWrapper>.IsChanged), propertyName);

        // Reset
        propertyChangedCalled = false;
        propertyName = null;

        // Act: Remove an item to trigger IsChanged
        c.Remove(authorToRemove);

        // Assert
        Assert.True(propertyChangedCalled);
        Assert.Equal(nameof(ChangeTrackingCollection<AuthorWrapper>.IsChanged), propertyName);
    }

}