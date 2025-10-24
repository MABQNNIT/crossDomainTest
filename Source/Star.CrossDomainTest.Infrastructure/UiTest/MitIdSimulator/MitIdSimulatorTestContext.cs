using Star.CrossDomainTest.Infrastructure.Ui;
using Star.CrossDomainTest.Infrastructure.UiTest.MitIdSimulator.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.UiTest.MitIdSimulator
{
    public class MitIdSimulatorTestContext : UiTestContextBase
    {
        public MitIdSimulatorTestContext(UiTestArguments arguments) : base(arguments)
        {
        }

        public async Task<MitIdSimulatorHomePage> GotoHomePage()
        {
            MitIdSimulatorHomePage fe = new MitIdSimulatorHomePage(Arguments);
            await fe.Goto();
            return fe;
        }
    }
}
