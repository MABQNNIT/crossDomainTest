using Star.Borgerindsats.ClientApi.V2.Plan;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    public partial class PlanV2Facade : ServiceFacadeBase<PlanClient>
    {
        public async Task<Guid> CreatePlan(Action<CreatePlanRequestDtoWrapper>? action = null)
        {
            Guid planversionIdentifier = Guid.NewGuid();
            CreatePlanRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreatePlanInPlanV2Facade();
            action?.Invoke(input);
            CreatePlanRequestDto body = input.Build();

            return await CreatePlan(planversionIdentifier, body);
        }
    }
}

