using Star.AuthAccessEngine.CodeLists;
using Star.Foundation.Framework.Codelists;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    public static class AuthAccessHelper
    {
        public static string GenerateSubjectSerialNumber() => Guid.NewGuid().ToString("D");

        public static int GetUnknownOrganisationType() => 999;

        public static string GetUnknownOrganisationCode() => "99999";

        public static string GetOrganisationCodeForDFDG() => Convert.ToString((int)StarApplication.DFDG, CultureInfo.InvariantCulture);

        public static string GetOrganisationCodeForTaxonomy() => Convert.ToString((int)StarApplication.Taxonomy, CultureInfo.InvariantCulture);

        public static string GetOrganisationCodeForIAM() => Convert.ToString((int)StarApplication.IAM, CultureInfo.InvariantCulture);

        public static string GetOrganisationCodeForJobcenterFrederiksberg() => "14700";

        public static string GetOrganisationCodeForJobcenterBallerup() => "15100";

        public static string GetOrganisationCodeForJobcenterGentofte() => "15700";

        public static string GetOrganisationCodeForFOA() => "17";

        public static string GetUnknownIdentityProvider() => "UnknownIdentityProvider";

        public static string GetNameFor(IdentityTypeCodeList identityType)
        {
            CodeListItem codeListItem = identityType.GetCodeListItem();

            return codeListItem.Name;
        }

        public static string GetNameFor(DomainCodeList domain)
        {
            CodeListItem codeListItem = domain.GetCodeListItem();

            return codeListItem.Name;
        }

        public static string GetNameFor(ApplicationCodeList application)
        {
            CodeListItem codeListItem = application.GetCodeListItem();

            return codeListItem.Name;
        }

        public static string GetNameFor(AccessScopeCodeList accessScope)
        {
            CodeListItem codeListItem = accessScope.GetCodeListItem();

            return codeListItem.Name;
        }

        public static string GetNameFor(BusinessRoleCodeList businessRole)
        {
            CodeListItem codeListItem = businessRole.GetCodeListItem();

            return codeListItem.Name;
        }
    }
}
