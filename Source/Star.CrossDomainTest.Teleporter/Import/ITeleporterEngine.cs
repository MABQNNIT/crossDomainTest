using Star.CrossDomainTest.Teleporter.DomainModel;

namespace Star.CrossDomainTest.Teleporter.Import
{
    public interface ITeleporterEngine
    {
        Task TeleportAsync(Snapshot snapshop);
    }
}