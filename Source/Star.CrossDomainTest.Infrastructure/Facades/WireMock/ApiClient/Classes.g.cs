using System;
using System.Collections.Generic;

namespace Star.CrossDomainTest.Infrastructure.Facades.WireMock.ApiClient
{
    public class RequestModel
    {
        public Guid Id { get; set; }
        public RequestDetails Request { get; set; }
        public ResponseDefinition ResponseDefinition { get; set; }
        public ResponseDetails Response { get; set; }
        public bool WasMatched { get; set; }
        public Timing Timing { get; set; }
        public StubMapping StubMapping { get; set; }
    }

    public class RequestDetails
    {
        // Omitted for brevity; add properties for other fields if needed.
        public string Url { get; set; }
        public string Method { get; set; }
        public string Body { get; set; }
    }

    public class ResponseDefinition
    {
        public int Status { get; set; }
        public string BodyFileName { get; set; }
        public Dictionary<string, string> Headers { get; set; }
    }

    public class ResponseDetails
    {
        public int Status { get; set; }
        public Dictionary<string, string> Headers { get; set; }
        public string Body { get; set; }
    }

    public class Timing
    {
        public int AddedDelay { get; set; }
        public int ProcessTime { get; set; }
        public int ResponseSendTime { get; set; }
        public int ServeTime { get; set; }
        public int TotalTime { get; set; }
    }

    public class StubMapping
    {
        public Guid Id { get; set; }
        public RequestDetails Request { get; set; }
        public ResponseDefinition Response { get; set; }
        public Guid Uuid { get; set; }
    }

    public class ApiResponse
    {
        public List<RequestModel> Requests { get; set; }
        public Meta Meta { get; set; }
        public bool RequestJournalDisabled { get; set; }
    }

    public class Meta
    {
        public int Total { get; set; }
    }

}
