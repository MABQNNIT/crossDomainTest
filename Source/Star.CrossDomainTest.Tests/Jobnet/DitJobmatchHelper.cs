using Star.JobSearch.CodeLists;

namespace Star.CrossDomainTest.Tests.Jobnet
{
    internal static class DitJobmatchHelper
    {
        internal static IEnumerable<JobConditionTypeCodeList[]> GetValidCombinations()
        {
            //groupWeeklyWorkingHours
            yield return new JobConditionTypeCodeList[]
            {
                JobConditionTypeCodeList.Fuldtid,
                JobConditionTypeCodeList.Deltid,
            };
            //groupEmploymentStart
            yield return new JobConditionTypeCodeList[]
            {
                JobConditionTypeCodeList.HurtigstMuligt,
                JobConditionTypeCodeList.EfterAftale,
            };
            //groupEmploymentType
            yield return new JobConditionTypeCodeList[]
            {
                JobConditionTypeCodeList.FastJob,
                JobConditionTypeCodeList.MidlertidigtJob,
            };
            //groupEmploymentConditions
            yield return new JobConditionTypeCodeList[]
            {
                JobConditionTypeCodeList.AlmindeligeVilkaar,
                JobConditionTypeCodeList.Efterloen,
                JobConditionTypeCodeList.FoertidspensionPaaSaerligeVilkaar
            };
        }
    }
}
