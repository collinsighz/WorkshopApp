using Xunit;
using workshops;

namespace WorkshopApp.Tests;

public class RegistrationTests
{
    [Fact]
    public void ConstructorToStoresTheDetails()
    {
        Registration r=new Registration("Sam",20,"Web Patterns",true);

        Assert.Equal("Sam",r.name);
        Assert.Equal(20,r.age);
        Assert.Equal("Web Patterns",r.workshop);
        Assert.True(r.laptop);
    }
}
