using Star.CrossDomainTest.Common.Teleporter.DomainModel;

namespace Star.CrossDomainTest.Common.Teleporter.Import
{
    public interface ITeleporterEngine
    {
        Task TeleportAsync(Snapshot snapshop);
    }
}