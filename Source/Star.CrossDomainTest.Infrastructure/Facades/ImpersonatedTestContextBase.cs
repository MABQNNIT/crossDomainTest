using Star.CrossDomainTest.Infrastructure.Helpers;
using System;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Facades
{
    public abstract class ImpersonatedTestContextBase<TFacades> : IImpersonatedTestContext where TFacades : IFacades
    {
        private readonly TFacades _facades;

        protected ImpersonatedTestContextBase(TFacades facades)
        {
            _facades = facades;
        }

        public async Task<T> Call<T>(Func<TFacades, Task<T>> body)
        {
            return await body(_facades);
        }

        public async Task Call(Func<TFacades, Task> body)
        {
            await body(_facades);
        }

        public async Task ExpectErrorCode(int expectedErrorCode, Func<TFacades, Task> body)
        {
            try
            {
                await body(_facades);
                AssertFail($"Expected ErrorCode {expectedErrorCode} but no exception was thrown");
                return;
            }
            catch (Star.JobSearch.ClientApi.V1.Joboenske.StarWebApiException<Star.JobSearch.ClientApi.V1.Joboenske.ErrorDetails> ex)
            {
                if (ex.Result.ErrorCode != expectedErrorCode)
                {
                    AssertFail($"Expected ErrorCode {expectedErrorCode} but caught {ex.StatusCode} instead");
                }
            }
            catch (Exception ex)
            {
                AssertFail($"Expected ErrorCode {expectedErrorCode} but caught the following exception instead: {ex.ToString()}");
            }
        }

        private void AssertFail(string message) => throw new Exception(message);
    }
}