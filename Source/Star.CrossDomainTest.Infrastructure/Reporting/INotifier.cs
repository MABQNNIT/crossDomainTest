namespace Star.CrossDomainTest.Infrastructure.Reporting;

public interface INotifier
{
    Task Notify(string markDown);
}