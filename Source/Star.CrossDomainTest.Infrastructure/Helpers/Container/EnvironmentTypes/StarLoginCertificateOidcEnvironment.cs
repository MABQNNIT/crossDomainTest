using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes
{
    public record StarLoginCertificateOidcEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database) : IWebApi, IDatabase
    {
        public string ToDockerHttpsEndpoint(string name) => new($"https://{name}");
        public string BaseName() => new("certificatelogin"); 

    }
}
