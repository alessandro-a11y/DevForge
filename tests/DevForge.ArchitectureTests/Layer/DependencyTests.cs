using NetArchTest.Rules;
using Xunit;

namespace DevForge.ArchitectureTests;

public class LayerDependencyTests
{
    private const string SharedKernel = "DevForge.SharedKernel";
    private const string Domain = "DevForge.Domain";
    private const string Application = "DevForge.Application";
    private const string Infrastructure = "DevForge.Infrastructure";
    private const string Api = "DevForge.Api";

    [Fact]
    public void SharedKernel_Should_Not_DependOn_AnyOtherLayer()
    {
        var result = Types.InAssembly(typeof(SharedKernel.AssemblyMarker).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(Domain, Application, Infrastructure, Api)
            .GetResult();

        Assert.True(result.IsSuccessful, Failures(result));
    }

    [Fact]
    public void Domain_Should_Not_DependOn_Application_Infrastructure_Or_Api()
    {
        var result = Types.InAssembly(typeof(Domain.AssemblyMarker).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(Application, Infrastructure, Api)
            .GetResult();

        Assert.True(result.IsSuccessful, Failures(result));
    }

    [Fact]
    public void Application_Should_Not_DependOn_Infrastructure_Or_Api()
    {
        var result = Types.InAssembly(typeof(Application.AssemblyMarker).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(Infrastructure, Api)
            .GetResult();

        Assert.True(result.IsSuccessful, Failures(result));
    }

    [Fact]
    public void Infrastructure_Should_Not_DependOn_Api()
    {
        var result = Types.InAssembly(typeof(Infrastructure.AssemblyMarker).Assembly)
            .ShouldNot()
            .HaveDependencyOn(Api)
            .GetResult();

        Assert.True(result.IsSuccessful, Failures(result));
    }

    private static string Failures(NetArchTest.Rules.TestResult result) =>
        result.FailingTypeNames is null
            ? "Unknown failure"
            : string.Join(", ", result.FailingTypeNames);
}