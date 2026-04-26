using Toarnbeike.State.DomainModels.Markers;

namespace Toarnbeike.State.Results;

// Deze extensions moeten in de data layer terecht komen:
// de repository wordt verantwoordelijk voor de verwerking van de domain events; daar leeft de UnitOfWork ook.
// Door terug te converteren naar Result<T> blijft de rest van de pipeline overeind.
// Daarmee zorgt het er impliciet ook nog voor dat het aanroepen van de repository afgedwongen wordt.
public static class DomainResultRepositoryExtensions
{
    extension<T>(DomainResult<T> domainResult) where T : IAggregateMarker
    {
        //public Result<T> Add(IRepository<T> repository) { }
        //public Result<T> Replace(IRepository<T> repository) { }
        //public Result<T> Remove(IRepository<T> repository) { }
    }
}