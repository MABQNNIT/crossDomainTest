using Star.CrossDomainTest.Infrastructure.Ui;
using Star.CrossDomainTest.Infrastructure.UiTest.MitIdSimulator.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.UiTest.MitIdSimulator
{
    public class MitIdSimulatorTestContext : UiTestContextBase
    {
        public MitIdSimulatorTestContext(UiTestArguments arguments) : base(arguments)
        {
        }

        public async Task<CreateIdentityPage> GotoCreateIdentify()
        {
            CreateIdentityPage fe = new CreateIdentityPage(Arguments);
            await fe.Goto();
            return fe;
        }
    }
}
