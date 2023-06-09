using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.Tests.EksterneData.EventPublishing
{
	public abstract class EventPublishingTestBase
	{
		protected static IContainerEnvironmentBuilder CreateEnvironment(bool withJobSearch)
		{
			IContainerEnvironmentBuilderStep factory = ContainerEnvironmentBuilderFactory.Create()
				.WithProfileData()
				.WithStagingDwh()
				.WithRabbitMq();

			if (withJobSearch)
			{
				factory = factory.WithJobSearchDb()
					.WithJobSearchWebApi()
					.WithJobSearchEventReceiver();
			}

			return factory.Build();
		}
	}
}