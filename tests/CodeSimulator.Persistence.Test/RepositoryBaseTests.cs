using CodeSimulator.Persistence.Test.Utils;
using CodeSimulator.Repository;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace CodeSimulator.Persistence.Test;

[TestClass]
public class RepositoryBaseTests
{
    private TestDbContext _ctx = null!;
    private RepositoryBase<TestEntity> _repo = null!;

    [TestInitialize]
    public void Init()
    {
        _ctx = DbContextBuilder.Build();
        _repo = new RepositoryBase<TestEntity>(_ctx);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _ctx.Database.EnsureDeleted();
        _ctx.Dispose();
    }

    [TestMethod]
    public void Add_Should_Persist_Entity()
    {
        var e = new TestEntity { Name = "foo" };
        _repo.Create(e);
        _repo.SaveChanges();

        using var other = DbContextBuilder.Build();
        other.TestEntities.Should().ContainSingle()
            .Which.Name.Should().Be("foo");
    }

    [TestMethod]
    public void GetAll_When_NoFilter_Returns_All()
    {
        _ctx.Add(new TestEntity { Name = "a" });
        _ctx.Add(new TestEntity { Name = "b" });
        _ctx.SaveChanges();

        var list = _repo.GetAll();
        list.Select(x => x.Name).Should().BeEquivalentTo("a", "b");
    }

    [TestMethod]
    public void Exists_Should_Work_With_Predicate()
    {
        _ctx.Add(new TestEntity { Name = "X" });
        _ctx.SaveChanges();

        _repo.Exists(e => e.Name == "X").Should().BeTrue();
        _repo.Exists(e => e.Name == "Y").Should().BeFalse();
    }

    [TestMethod]
    public void GetById_Should_Return_Correct_Entity()
    {
        var e = new TestEntity { Name = "hello" };
        _ctx.Add(e);
        _ctx.SaveChanges();

        var found = _repo.GetById(e.Id);
        found.Should().NotBeNull();
        found.Name.Should().Be("hello");
    }

    [TestMethod]
    public void Update_Should_Modify_Entity()
    {
        var original = new TestEntity { Name = "old" };
        _ctx.Add(original);
        _ctx.SaveChanges();

        var tracked = _repo.GetById(original.Id);

        _ctx.Entry(tracked).State = EntityState.Detached;

        var updated = tracked with { Name = "new" };

        _repo.Update(updated);
        _repo.SaveChanges();

        using var other = DbContextBuilder.Build();
        other.TestEntities.First().Name.Should().Be("new");
    }

    [TestMethod]
    public void Delete_Should_Remove_Entity()
    {
        var e = new TestEntity { Name = "toDelete" };
        _ctx.Add(e);
        _ctx.SaveChanges();

        _repo.Delete(e);
        _repo.SaveChanges();

        using var other = DbContextBuilder.Build();
        other.TestEntities.Should().BeEmpty();
    }
}
