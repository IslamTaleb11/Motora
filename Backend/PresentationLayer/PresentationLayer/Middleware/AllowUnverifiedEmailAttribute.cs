namespace PresentationLayer.Middleware;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public sealed class AllowUnverifiedEmailAttribute : Attribute
{
}
