using Star.Foundation.Framework.CodeListEnums;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public class ProfileDataBuilder
{
    private readonly List<User> _users = new List<User>();
    private readonly DbHelper _dbHelper;

    public ProfileDataBuilder(string connectionString)
    {
        _dbHelper = new DbHelper(connectionString);
    }

    public ProfileDataBuilder AddWebServiceUser(string userName, Action<IWebServiceUserBuilder> action)
    {
        UserBuilder userBuilder = new UserBuilder(userName);
        userBuilder.AsOrganisationCertificate(true);
        action.Invoke(userBuilder);
        User user = userBuilder.Build();
        _users.Add(user);
        return this;
    }

    public ProfileDataBuilder AddWebServiceUser(string userName, OrganisationTypeCodeList organisationType, string organisationCode, Action<IUserBuilder>? action = null)
    {
        UserBuilder userBuilder = new UserBuilder(userName);
        userBuilder.WithWebServiceRole(organisationType);
        userBuilder.WithAllowedOrganisation(organisationType, organisationCode);
        userBuilder.AsOrganisationCertificate(true);
        action?.Invoke(userBuilder);
        User user = userBuilder.Build();
        _users.Add(user);
        return this;
    }

    public ProfileDataBuilder AddUser(string userName, Action<IUserBuilder> action)
    {
        UserBuilder userBuilder = new UserBuilder(userName);
        action(userBuilder);
        User user = userBuilder.Build();
        _users.Add(user);
        return this;
    }

    public async Task Build()
    {
        // Indsæt dummyrække i Organisation og Company
        int organisationId = await _dbHelper.Insert("Organisation", new { Name = "STAR" }, "Id");
        int companyId = await _dbHelper.Insert("Company", new { Name = "STAR", Cvr = "00000000" }, "Id");

        // Indsæt roller og organisationer
        var roles = await InsertRoles();
        IDictionary<OrganisationTypeCodeList, int> organisationTypes = await InsertOrganisationTypes();
        var organisationTypeRoles = await InsertOrganisationTypeRoles(roles, organisationTypes);

        // Indsæt brugere
        foreach (User user in _users)
        {
            int userId = await InsertUser(user, organisationId, companyId);

            await InsertUserWebService(userId);

            foreach (OrganisationTypeRole organisationTypeRole in user.OrganisationTypeRoles)
            {
                await InsertUserOrganisationTypeRole(userId, organisationTypeRole.Role, organisationTypeRole.OrganisationType, organisationTypeRoles);
            }

            foreach (AllowedOrganisation allowedOrganisation in user.AllowedOrganisations)
            {
                await InsertAllowedOrganisation(user.UserName, allowedOrganisation);
            }
        }
    }

    private async Task InsertAllowedOrganisation(string userName, AllowedOrganisation allowedOrganisation)
    {
        await _dbHelper.Insert("tblProfileDataInt", new
        {
            UserName = userName,
            ProfileName = allowedOrganisation.OrganisationLookupKey,
            ProfileValue = allowedOrganisation.OrganisationCode
        });
    }

    private async Task<IDictionary<OrganisationTypeRole, int>> InsertOrganisationTypeRoles(IDictionary<string, int> roles, IDictionary<OrganisationTypeCodeList, int> organisationTypes)
    {
        IDictionary<OrganisationTypeRole, int> map = new Dictionary<OrganisationTypeRole, int>();

        OrganisationTypeRole[] input =
        {
            new OrganisationTypeRole("LBA", OrganisationTypeCodeList.AKasse),
            new OrganisationTypeRole("Sagsbehandler", OrganisationTypeCodeList.AKasse),
            new OrganisationTypeRole("Webservices", OrganisationTypeCodeList.AKasse),
            new OrganisationTypeRole("LSS", OrganisationTypeCodeList.AKasse),
            new OrganisationTypeRole("Jobannonce", OrganisationTypeCodeList.AKasse),
            new OrganisationTypeRole("LBA", OrganisationTypeCodeList.AndenAktoer),
            new OrganisationTypeRole("Sagsbehandler", OrganisationTypeCodeList.AndenAktoer),
            new OrganisationTypeRole("Webservices", OrganisationTypeCodeList.AndenAktoer),
            new OrganisationTypeRole("CBA", OrganisationTypeCodeList.STAR ),
            new OrganisationTypeRole("Jobnet kvitteringstekstredigering", OrganisationTypeCodeList.STAR),
            new OrganisationTypeRole("Jobnet Ret systemdata", OrganisationTypeCodeList.STAR),
            new OrganisationTypeRole("Nyhedsredaktør", OrganisationTypeCodeList.STAR),
            new OrganisationTypeRole("Webservices", OrganisationTypeCodeList.STAR),
            new OrganisationTypeRole("Interne værktøjer", OrganisationTypeCodeList.STAR),
            new OrganisationTypeRole("LSS", OrganisationTypeCodeList.STAR),
            new OrganisationTypeRole("Skatteoplysninger fra GUL", OrganisationTypeCodeList.STAR),
            new OrganisationTypeRole("Skatteoplysninger fra eIndkomst: Lufthavnstilsyn", OrganisationTypeCodeList.STAR),
            new OrganisationTypeRole("WSRM og WSRM køopsætning", OrganisationTypeCodeList.STAR),
            new OrganisationTypeRole("Skatteoplysninger fra eIndkomst: Sagsbehandling", OrganisationTypeCodeList.STAR),
            new OrganisationTypeRole("PerformanceMonitor", OrganisationTypeCodeList.STAR),
            new OrganisationTypeRole("Revi", OrganisationTypeCodeList.STAR),
            new OrganisationTypeRole("ReviAdmin", OrganisationTypeCodeList.STAR),
            new OrganisationTypeRole("ESCO-STAR Administrator", OrganisationTypeCodeList.STAR),
            new OrganisationTypeRole("RabbitMqAdmin", OrganisationTypeCodeList.STAR),
            new OrganisationTypeRole("BorgerBookingTestAdmin", OrganisationTypeCodeList.STAR),
            new OrganisationTypeRole("Jobannonce", OrganisationTypeCodeList.STAR),
            new OrganisationTypeRole("WebhooksTestAdmin", OrganisationTypeCodeList.STAR),
            new OrganisationTypeRole("WebServiceBeskedAdmin", OrganisationTypeCodeList.STAR),
            new OrganisationTypeRole("WebServiceBeskedBruger", OrganisationTypeCodeList.STAR),
            new OrganisationTypeRole("Webservices", OrganisationTypeCodeList.Driftsselskab ),
            new OrganisationTypeRole("LBA", OrganisationTypeCodeList.Kommune),
            new OrganisationTypeRole("Sagsbehandler", OrganisationTypeCodeList.Kommune),
            new OrganisationTypeRole("Webservices", OrganisationTypeCodeList.Kommune),
            new OrganisationTypeRole("Revi", OrganisationTypeCodeList.Kommune),
            new OrganisationTypeRole("ReviApprover", OrganisationTypeCodeList.Kommune),
            new OrganisationTypeRole("LBA", OrganisationTypeCodeList.JobCenter),
            new OrganisationTypeRole("Sagsbehandler", OrganisationTypeCodeList.JobCenter),
            new OrganisationTypeRole("Webservices", OrganisationTypeCodeList.JobCenter),
            new OrganisationTypeRole("LSS", OrganisationTypeCodeList.JobCenter),
            new OrganisationTypeRole("Jobannonce", OrganisationTypeCodeList.JobCenter),
            new OrganisationTypeRole("Webservices", OrganisationTypeCodeList.Beskaeftigelsesregion),
            new OrganisationTypeRole("Webservices", OrganisationTypeCodeList.ProductionRegion),
            new OrganisationTypeRole("Webservices", OrganisationTypeCodeList.Uddannelsesinstitution),
            new OrganisationTypeRole("Webservices", OrganisationTypeCodeList.Samarbejdspartner),
            new OrganisationTypeRole("Webservices", OrganisationTypeCodeList.Sygehusregion),
            new OrganisationTypeRole("Webservices", OrganisationTypeCodeList.Kriminalforsorgen),
            new OrganisationTypeRole("Webservices", OrganisationTypeCodeList.StyrelsenForITOgLaering),
            new OrganisationTypeRole("Webservices", OrganisationTypeCodeList.UddannelsesOgForskningsstyrelsen),
            new OrganisationTypeRole("Webservices", OrganisationTypeCodeList.Fagforbund),
            new OrganisationTypeRole("Webservices", OrganisationTypeCodeList.UdbetalingDanmarkUDK),
            new OrganisationTypeRole("Webservices", OrganisationTypeCodeList.UdlaendingeOgIntegrationsministeriet),
            new OrganisationTypeRole("Webservices", OrganisationTypeCodeList.PrivatJobbankEllerVikarbureau),
            new OrganisationTypeRole("Webservices", OrganisationTypeCodeList.ArbejdsgivernesUddannelsesbidrag),
            new OrganisationTypeRole("Revi", OrganisationTypeCodeList.Revisor),
            new OrganisationTypeRole("ReviApprover", OrganisationTypeCodeList.Revisor),
            new OrganisationTypeRole("Revi", OrganisationTypeCodeList.Ministerie),
            new OrganisationTypeRole("ReviAdmin", OrganisationTypeCodeList.Ministerie),
            new OrganisationTypeRole("Webservices", OrganisationTypeCodeList.Virksomhed),
            new OrganisationTypeRole("Jobannonce-KunLaesning", OrganisationTypeCodeList.Virksomhed),
            new OrganisationTypeRole("Jobannonce-Medarbejder", OrganisationTypeCodeList.Virksomhed),
            new OrganisationTypeRole("Jobannonce-Portal", OrganisationTypeCodeList.Virksomhed),
            new OrganisationTypeRole("Webservices", OrganisationTypeCodeList.Klientsystem),
            new OrganisationTypeRole("LSS", OrganisationTypeCodeList.Klientsystem),
            new OrganisationTypeRole("WebServiceBeskedBruger", OrganisationTypeCodeList.Klientsystem)
        };

        foreach (OrganisationTypeRole item in input)
        {
            int organisationTypeId = organisationTypes[item.OrganisationType];
            int roleId = roles[item.Role];

            int id = await _dbHelper.Insert("OrganisationTypeRole", new { RoleId = roleId, OrganisationTypeId = organisationTypeId }, "Id");
            map.Add(new OrganisationTypeRole(item.Role, item.OrganisationType), id);
        }

        return map;
    }

    private async Task InsertUserOrganisationTypeRole(int userId, string role, OrganisationTypeCodeList organisationType, IDictionary<OrganisationTypeRole, int> organisationTypeRoles)
    {
        int organisationTypeRoleId = organisationTypeRoles[new OrganisationTypeRole(role, organisationType)];
        await _dbHelper.Insert("UserOrganisationTypeRole", new { OrganisationTypeRoleId = organisationTypeRoleId, UserId = userId }, "Id");
    }

    private async Task<IDictionary<string, int>> InsertRoles()
    {
        string[] roles =
        {
            "BorgerBookingTestAdmin",
            "CBA",
            "ESCO-STAR Administrator",
            "Interne værktøjer",
            "Jobannonce",
            "Jobannonce-KunLaesning",
            "Jobannonce-Medarbejder",
            "Jobannonce-Portal",
            "Jobnet kvitteringstekstredigering",
            "Jobnet Ret systemdata",
            "LBA",
            "LSS",
            "Nyhedsredaktør",
            "PerformanceMonitor",
            "RabbitMqAdmin",
            "Revi",
            "ReviAdmin",
            "ReviApprover",
            "Sagsbehandler",
            "Skatteoplysninger fra eIndkomst: Lufthavnstilsyn",
            "Skatteoplysninger fra eIndkomst: Sagsbehandling",
            "Skatteoplysninger fra GUL",
            "WebhooksTestAdmin",
            "WebServiceBeskedAdmin",
            "WebServiceBeskedBruger",
            "Webservices",
            "WSRM og WSRM køopsætning"
        };

        IDictionary<string, int> map = new Dictionary<string, int>();

        foreach (var role in roles)
        {
            int id = await _dbHelper.Insert("Role", new { Name = role }, "Id");
            map[role] = id;
        }

        return map;
    }

    private async Task<int> InsertUser(User user, int organisationId, int companyId)
    {
        return await _dbHelper.Insert("User", new
        {
            OrganisationId = organisationId,
            CompanyId = companyId,
            UserName = user.UserName,
            SamAccountName = string.Empty,
            DisplayName = user.DisplayName,
            Email = user.Email,
            IsDisabled = user.IsDisabled,
            CreatedDateTime = DateTime.Now,
            LastModifiedDateTime = DateTime.Now,
            IsInternal = user.IsInternal,
            NewUserName = user.NewUserName,
            IsOrganisationCertificate = user.IsOrganisationCertificate,
        }, "Id");
    }

    private async Task InsertUserWebService(int userId)
    {
        await _dbHelper.Insert("UserWebService", new
        {
            UserId = userId,
            //,WebserviceId
            //,WebserviceMethodId]
            DenyAccess = false,
            CreatedDateTime = DateTime.Now,
            UpdatedDateTime = DateTime.Now,
            ActiveOrganisationTypeIdentifier = 5,
            ActiveOrganisationCode = "1",
            UserFullName = "",
            RequestUserTypeIdentifier = "",
            UserIdentifier = "",
            UserEmail = "",
            UserOrganisationTypeIdentifier = 5,
            UserOrganisationCode = "1",
            RegistrationDateTime = DateTime.Now
        });
    }

    private async Task<IDictionary<OrganisationTypeCodeList, int>> InsertOrganisationTypes()
    {
        Organisation[] input =
        {
            new Organisation("AKasse", OrganisationTypeCodeList.AKasse),
            new Organisation("Kommuner_Udgaaet", OrganisationTypeCodeList.Kommuner_Udgaaet),
            new Organisation("AndenAktoer", OrganisationTypeCodeList.AndenAktoer),
            new Organisation("STAR", OrganisationTypeCodeList.STAR),
            new Organisation("Driftsselskab", OrganisationTypeCodeList.Driftsselskab),
            new Organisation("Kommune", OrganisationTypeCodeList.Kommune),
            new Organisation("JobCenter", OrganisationTypeCodeList.JobCenter),
            new Organisation("Beskaeftigelsesregion", OrganisationTypeCodeList.Beskaeftigelsesregion),
            new Organisation("ProductionRegion", OrganisationTypeCodeList.ProductionRegion),
            new Organisation("Uddannelsesinstitution", OrganisationTypeCodeList.Uddannelsesinstitution),
            new Organisation("Samarbejdspartner", OrganisationTypeCodeList.Samarbejdspartner),
            new Organisation("Sygehusregion", OrganisationTypeCodeList.Sygehusregion),
            new Organisation("Kriminalforsorgen", OrganisationTypeCodeList.Kriminalforsorgen),
            new Organisation("StyrelsenForITOgLaering", OrganisationTypeCodeList.StyrelsenForITOgLaering),
            new Organisation("UddannelsesOgForskningsstyrelsen", OrganisationTypeCodeList.UddannelsesOgForskningsstyrelsen),
            new Organisation("Fagforbund", OrganisationTypeCodeList.Fagforbund),
            new Organisation("UdbetalingDanmarkUDK", OrganisationTypeCodeList.UdbetalingDanmarkUDK),
            new Organisation("UdlaendingeOgIntegrationsministeriet", OrganisationTypeCodeList.UdlaendingeOgIntegrationsministeriet),
            new Organisation("PrivatJobbankEllerVikarbureau", OrganisationTypeCodeList.PrivatJobbankEllerVikarbureau),
            new Organisation("ArbejdsgivernesUddannelsesbidrag", OrganisationTypeCodeList.ArbejdsgivernesUddannelsesbidrag),
            new Organisation("Revisor", OrganisationTypeCodeList.Revisor),
            new Organisation("Ministerie", OrganisationTypeCodeList.Ministerie),
            new Organisation("Virksomhed", OrganisationTypeCodeList.Virksomhed),
            new Organisation("Klientsystem", OrganisationTypeCodeList.Klientsystem)
        };

        IDictionary<OrganisationTypeCodeList, int> map = new Dictionary<OrganisationTypeCodeList, int>();

        foreach (var organisationType in input)
        {
            int id = await _dbHelper.Insert("OrganisationType", new { Name = organisationType.Name, TypeId = organisationType.Type }, "Id");
            map[organisationType.Type] = id;
        }

        return map;
    }

    public interface IWebServiceUserBuilder : IUserBuilder
    {
        IWebServiceUserBuilder WithStarApplication(StarApplication starApplication, params StarApplication[] additionalStarApplications);
        IWebServiceUserBuilder WithOrganisation(OrganisationTypeCodeList organisationType, string organisationCode, params string[] additionalOrganisationCodes);
    }

    public interface IUserBuilder
    {
        IUserBuilder AsInternal(bool isInternal);
        IUserBuilder AsOrganisationCertificate(bool isOrganisationCertificate);
        IUserBuilder WithAllowedOrganisation(OrganisationTypeCodeList organisationType, string organisationCode);
        IUserBuilder WithDisplayName(string displayName);
        IUserBuilder WithNewUserName(string newUserName);
        IUserBuilder WithOrganisationTypeRole(string role, OrganisationTypeCodeList organisationType);
        IUserBuilder WithWebServiceRole(OrganisationTypeCodeList organisationType);
    }

    private class UserBuilder : IUserBuilder, IWebServiceUserBuilder
    {
        private string _userName = "";
        private string _newUserName = "";
        private string _displayName = "John Doe";
        private bool _isOrganisationCertificate = false;
        private bool _isDisabled = false;
        private string _email = "test@star.dk";
        private bool _isInternal = false;
        private readonly List<OrganisationTypeRole> _organisationTypeRoles = new List<OrganisationTypeRole>();
        private readonly List<AllowedOrganisation> _allowedOrganisations = new List<AllowedOrganisation>();

        public UserBuilder(string userName)
        {
            _userName = userName;
            _newUserName = userName;
        }

        public IWebServiceUserBuilder WithStarApplication(StarApplication starApplication, params StarApplication[] additionalStarApplications)
        {
            return WithOrganisation(OrganisationTypeCodeList.STAR, ((int)starApplication).ToString(), additionalStarApplications.Select(x => ((int)x).ToString()).ToArray());


            //WithWebServiceRole(OrganisationTypeCodeList.STAR);
            //WithAllowedOrganisation(OrganisationTypeCodeList.STAR, ((int)starApplication).ToString());

            //foreach (StarApplication additionalStarApplication in additionalStarApplications)
            //{
            //    WithAllowedOrganisation(OrganisationTypeCodeList.STAR, ((int)additionalStarApplication).ToString());
            //}

            //return this;
        }

        public IWebServiceUserBuilder WithOrganisation(OrganisationTypeCodeList organisationType, string organisationCode, params string[] additionalOrganisationCodes)
        {
            WithWebServiceRole(organisationType);
            WithAllowedOrganisation(organisationType, organisationCode);

            foreach (string additionalOrganisationCode in additionalOrganisationCodes)
            {
                WithAllowedOrganisation(organisationType, additionalOrganisationCode);
            }

            return this;
        }

        public IUserBuilder WithAllowedOrganisation(OrganisationTypeCodeList organisationType, string organisationCode)
        {
            string organisationLookupKey = ResolveOrganisationTypeLookupKey(organisationType);
            _allowedOrganisations.Add(new AllowedOrganisation(organisationLookupKey, organisationCode));
            return this;
        }

        private string ResolveOrganisationTypeLookupKey(OrganisationTypeCodeList organisationType)
        {
            switch (organisationType)
            {
                case OrganisationTypeCodeList.JobCenter: return "jobcenter";
                case OrganisationTypeCodeList.AKasse: return "akasse";
                case OrganisationTypeCodeList.Kommune: return "nykomnr";
                case OrganisationTypeCodeList.STAR: return "star";
                case OrganisationTypeCodeList.Klientsystem: return "Klientsystem";
                default: throw new NotSupportedException($"OrganisationType {organisationType} not supported yet");
            }
        }

        public IUserBuilder WithDisplayName(string displayName)
        {
            _displayName = displayName;
            return this;
        }

        public IUserBuilder WithNewUserName(string newUserName)
        {
            _newUserName = newUserName;
            return this;
        }

        public IUserBuilder AsOrganisationCertificate(bool isOrganisationCertificate)
        {
            _isOrganisationCertificate = isOrganisationCertificate;
            return this;
        }

        public IUserBuilder AsInternal(bool isInternal)
        {
            _isInternal = isInternal;
            return this;
        }

        public IUserBuilder WithWebServiceRole(OrganisationTypeCodeList organisationType)
        {
            return WithOrganisationTypeRole("Webservices", organisationType);
        }

        public IUserBuilder WithOrganisationTypeRole(string role, OrganisationTypeCodeList organisationType)
        {
            _organisationTypeRoles.Add(new OrganisationTypeRole(role, organisationType));
            return this;
        }

        public User Build()
        {
            return new User(_userName, _newUserName, _email, _displayName, _isOrganisationCertificate, _isInternal, _isDisabled, _organisationTypeRoles, _allowedOrganisations);
        }
    }

    private record AllowedOrganisation(string OrganisationLookupKey, string OrganisationCode);

    private record OrganisationTypeRole(string Role, OrganisationTypeCodeList OrganisationType);

    private record Organisation(string Name, OrganisationTypeCodeList Type);

    private record User(string UserName, string NewUserName, string Email, string DisplayName, bool IsOrganisationCertificate, bool IsInternal, bool IsDisabled, IEnumerable<OrganisationTypeRole> OrganisationTypeRoles, IEnumerable<AllowedOrganisation> AllowedOrganisations);
}