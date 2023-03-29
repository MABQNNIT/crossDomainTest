using System;

namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    public class BatchJobFailedException : Exception
    {
        public BatchJobFailedException(string? message) : base(message)
        {
        }
    }
}