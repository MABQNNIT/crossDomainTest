using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer
{
    public class AltWaitUntil : IWaitUntil
    {
        public const string DefaultUsername = "sa";
        public const string DefaultPassword = "Tes!!t1_23";
        public string password = DefaultPassword;
        public string username = DefaultUsername;
        public string[] _command;
        
        public AltWaitUntil(string password, string username)
        {
            this.password = password;
            this.username = username;
            _command = new string[] { "/opt/mssql-tools/bin/sqlcmd", "-Q", "SELECT 1;", "-U", username, "-P", password };
        }
        public async Task<bool> UntilAsync(IContainer container)
        {
            ExecResult execResult = await container.ExecAsync(_command).ConfigureAwait(false);

            if (0L.Equals(execResult.ExitCode))
            {
                Thread.Sleep(10000);
                return (true);
            }
            else
            {
                return (false);
            }
            //return 0L.Equals(execResult.ExitCode);
        }
    }
}
