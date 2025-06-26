namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.AdvanvedSearchBuilder;

public interface IContactGroupSelector
{
    SearchOptionsBuilder IngenKontaktgruppe();
    SearchOptionsBuilder AsDagpengeModtager();
    SearchOptionsBuilder AsKontanthjaelpsmodtager();
}