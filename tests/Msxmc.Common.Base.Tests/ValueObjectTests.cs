namespace Msxmc.Common.Base.Tests;

public class ValueObjectTests
{
    /// <summary>
    /// Test user model. Two users are equal if their names are the same.
    /// </summary>
    /// <param name="name">Name.</param>
    /// <param name="age">Age.</param>
    private class User(string name, int age) : ValueObject
    {
        public string Name { get; } = name;
        public int Age { get; } = age;

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Name;
        }
    }

    [Fact]
    public void Equals_SameFields_ReturnsTrue()
    {
        var user1 = new User("John", 13);
        var user2 = new User("John", 13);

        Assert.Equal(user1, user2);
        Assert.True(user1 == user2);
        Assert.False(user1 != user2);
    }

    [Fact]
    public void Equals_DifferentFields_ReturnsFalse()
    {
        var user1 = new User("Andrew", 15);
        var user2 = new User("John", 13);

        Assert.NotEqual(user1, user2);
        Assert.False(user1 == user2);
        Assert.True(user1 != user2);
    }

    [Fact]
    public void Equals_SameNamesDifferentAges_ReturnsTrue()
    {
        var user1 = new User("John", 13);
        var user2 = new User("John", 15);

        Assert.Equal(user1, user2);
        Assert.True(user1 == user2);
        Assert.False(user1 != user2);
    }

    [Fact]
    public void Equals_SameAgesDifferentNames_ReturnsFalse()
    {
        var user1 = new User("Andrew", 13);
        var user2 = new User("John", 13);

        Assert.NotEqual(user1, user2);
        Assert.False(user1 == user2);
        Assert.True(user1 != user2);
    }
}
