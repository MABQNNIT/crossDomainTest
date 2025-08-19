using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZstdSharp.Unsafe;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext.Helpers;
public class UrlMapper
{
    private readonly string _baseUri;

    public UrlMapper(UiTestArguments args)
    {
        _baseUri = args.BaseUri.ToString().TrimEnd('/');
    }

    public string CvSearchPage => $"{_baseUri}/cv/cv-soegning";

    public string CreateJobAdPage => $"{_baseUri}/jobannoncer/opret/arbejdsstedet";

    public string  CreateJobOrderPage => $"{_baseUri}/jobordrer/opret";
}
