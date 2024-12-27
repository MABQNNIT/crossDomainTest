//using Star.Foundation.Framework.CodeListEnums;

//namespace Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

//public class ProfileDataBuilder
//{
//    private readonly List<User> _users = new();
//    private readonly DbHelper _dbHelper;

//    public ProfileDataBuilder(string connectionString)
//    {
//        _dbHelper = new DbHelper(connectionString);
//    }

//    public ProfileDataBuilder AddWebServiceUser(string userName, Action<IWebServiceUserBuilder> action)
//    {
//        UserBuilder userBuilder = new UserBuilder(userName);
//        userBuilder.AsOrganisationCertificate(true);
//        action.Invoke(userBuilder);
//        User user = userBuilder.Build();
//        _users.Add(user);
//        return this;
//    }

//    public ProfileDataBuilder AddWebServiceUser(string userName, OrganisationTypeCodeList organisationType, string organisationCode, Action<IUserBuilder>? action = null)
//    {
//        UserBuilder userBuilder = new UserBuilder(userName);
//        userBuilder.WithWebServiceRole(organisationType);
//        userBuilder.WithAllowedOrganisation(organisationType, organisationCode);
//        userBuilder.AsOrganisationCertificate(true);
//        action?.Invoke(userBuilder);
//        User user = userBuilder.Build();
//        _users.Add(user);
//        return this;
//    }

//    public ProfileDataBuilder AddUser(string userName, Action<IUserBuilder> action)
//    {
//        UserBuilder userBuilder = new UserBuilder(userName);
//        action(userBuilder);
//        User user = userBuilder.Build();
//        _users.Add(user);
//        return this;
//    }

//    public async Task Build()
//    {
//        // Indsæt dummyrække i Organisation og Company
//        int organisationId = await _dbHelper.Insert("Organisation", new { Name = "STAR" }, "Id");
//        int companyId = await _dbHelper.Insert("Company", new { Name = "STAR", Cvr = "00000000" }, "Id");

//        // Indsæt roller og organisationer
//        var roles = await InsertRoles();
//        IDictionary<OrganisationTypeCodeList, int> organisationTypes = await InsertOrganisationTypes();
//        var organisationTypeRoles = await InsertOrganisationTypeRoles(roles, organisationTypes);

//        // Indsæt brugere
//        foreach (User user in _users)
//        {
//            int userId = await InsertUser(user, organisationId, companyId);

//            await InsertUserWebService(userId);

//            foreach (OrganisationTypeRole organisationTypeRole in user.OrganisationTypeRoles)
//            {
//                await InsertUserOrganisationTypeRole(userId, organisationTypeRole.Role, organisationTypeRole.OrganisationType, organisationTypeRoles);
//            }

//            foreach (AllowedOrganisation allowedOrganisation in user.AllowedOrganisations)
//            {
//                await InsertAllowedOrganisation(user.UserName, allowedOrganisation);
//            }
//        }
//    }

//    private Task InsertAllowedOrganisation(string userName, AllowedOrganisation allowedOrganisation)
//    {
//        return _dbHelper.Insert("tblProfileDataInt", new
//        {
//            UserName = userName,
//            ProfileName = allowedOrganisation.OrganisationLookupKey,
//            ProfileValue = allowedOrganisation.OrganisationCode
//        });
//    }

//    private async Task<IDictionary<OrganisationTypeRole, int>> InsertOrganisationTypeRoles(IDictionary<string, int> roles, IDictionary<OrganisationTypeCodeList, int> organisationTypes)
//    {
//        IDictionary<OrganisationTypeRole, int> map = new Dictionary<OrganisationTypeRole, int>();

//        OrganisationTypeRole[] input =
//        {
//            new("LBA", OrganisationTypeCodeList.AKasse),
//            new("Sagsbehandler", OrganisationTypeCodeList.AKasse),
//            new("Webservices", OrganisationTypeCodeList.AKasse),
//            new("LSS", OrganisationTypeCodeList.AKasse),
//            new("Jobannonce", OrganisationTypeCodeList.AKasse),
//            new("LBA", OrganisationTypeCodeList.AndenAktoer),
//            new("Sagsbehandler", OrganisationTypeCodeList.AndenAktoer),
//            new("Webservices", OrganisationTypeCodeList.AndenAktoer),
//            new("CBA", OrganisationTypeCodeList.STAR),
//            new("Jobnet kvitteringstekstredigering", OrganisationTypeCodeList.STAR),
//            new("Jobnet Ret systemdata", OrganisationTypeCodeList.STAR),
//            new("Nyhedsredaktør", OrganisationTypeCodeList.STAR),
//            new("Webservices", OrganisationTypeCodeList.STAR),
//            new("Interne værktøjer", OrganisationTypeCodeList.STAR),
//            new("LSS", OrganisationTypeCodeList.STAR),
//            new("Skatteoplysninger fra GUL", OrganisationTypeCodeList.STAR),
//            new("Skatteoplysninger fra eIndkomst: Lufthavnstilsyn", OrganisationTypeCodeList.STAR),
//            new("WSRM og WSRM køopsætning", OrganisationTypeCodeList.STAR),
//            new("Skatteoplysninger fra eIndkomst: Sagsbehandling", OrganisationTypeCodeList.STAR),
//            new("PerformanceMonitor", OrganisationTypeCodeList.STAR),
//            new("Revi", OrganisationTypeCodeList.STAR),
//            new("ReviAdmin", OrganisationTypeCodeList.STAR),
//            new("ESCO-STAR Administrator", OrganisationTypeCodeList.STAR),
//            new("RabbitMqAdmin", OrganisationTypeCodeList.STAR),
//            new("BorgerBookingTestAdmin", OrganisationTypeCodeList.STAR),
//            new("Jobannonce", OrganisationTypeCodeList.STAR),
//            new("WebhooksTestAdmin", OrganisationTypeCodeList.STAR),
//            new("WebServiceBeskedAdmin", OrganisationTypeCodeList.STAR),
//            new("WebServiceBeskedBruger", OrganisationTypeCodeList.STAR),
//            new("Webservices", OrganisationTypeCodeList.Driftsselskab),
//            new("LBA", OrganisationTypeCodeList.Kommune),
//            new("Sagsbehandler", OrganisationTypeCodeList.Kommune),
//            new("Webservices", OrganisationTypeCodeList.Kommune),
//            new("Revi", OrganisationTypeCodeList.Kommune),
//            new("ReviApprover", OrganisationTypeCodeList.Kommune),
//            new("LBA", OrganisationTypeCodeList.JobCenter),
//            new("Sagsbehandler", OrganisationTypeCodeList.JobCenter),
//            new("Webservices", OrganisationTypeCodeList.JobCenter),
//            new("LSS", OrganisationTypeCodeList.JobCenter),
//            new("Jobannonce", OrganisationTypeCodeList.JobCenter),
//            new("Webservices", OrganisationTypeCodeList.Beskaeftigelsesregion),
//            new("Webservices", OrganisationTypeCodeList.ProductionRegion),
//            new("Webservices", OrganisationTypeCodeList.Uddannelsesinstitution),
//            new("Webservices", OrganisationTypeCodeList.Samarbejdspartner),
//            new("Webservices", OrganisationTypeCodeList.Sygehusregion),
//            new("Webservices", OrganisationTypeCodeList.Kriminalforsorgen),
//            new("Webservices", OrganisationTypeCodeList.StyrelsenForITOgLaering),
//            new("Webservices", OrganisationTypeCodeList.UddannelsesOgForskningsstyrelsen),
//            new("Webservices", OrganisationTypeCodeList.Fagforbund),
//            new("Webservices", OrganisationTypeCodeList.UdbetalingDanmarkUDK),
//            new("Webservices", OrganisationTypeCodeList.UdlaendingeOgIntegrationsministeriet),
//            new("Webservices", OrganisationTypeCodeList.PrivatJobbankEllerVikarbureau),
//            new("Webservices", OrganisationTypeCodeList.ArbejdsgivernesUddannelsesbidrag),
//            new("Revi", OrganisationTypeCodeList.Revisor),
//            new("ReviApprover", OrganisationTypeCodeList.Revisor),
//            new("Revi", OrganisationTypeCodeList.Ministerie),
//            new("ReviAdmin", OrganisationTypeCodeList.Ministerie),
//            new("Webservices", OrganisationTypeCodeList.Virksomhed),
//            new("Jobannonce-KunLaesning", OrganisationTypeCodeList.Virksomhed),
//            new("Jobannonce-Medarbejder", OrganisationTypeCodeList.Virksomhed),
//            new("Jobannonce-Portal", OrganisationTypeCodeList.Virksomhed),
//            new("Webservices", OrganisationTypeCodeList.Klientsystem),
//            new("LSS", OrganisationTypeCodeList.Klientsystem),
//            new("WebServiceBeskedBruger", OrganisationTypeCodeList.Klientsystem)
//        };

//        foreach (OrganisationTypeRole item in input)
//        {
//            int organisationTypeId = organisationTypes[item.OrganisationType];
//            int roleId = roles[item.Role];

//            int id = await _dbHelper.Insert("OrganisationTypeRole", new { RoleId = roleId, OrganisationTypeId = organisationTypeId }, "Id");
//            map.Add(new OrganisationTypeRole(item.Role, item.OrganisationType), id);
//        }

//        return map;
//    }

//    private async Task InsertUserOrganisationTypeRole(int userId, string role, OrganisationTypeCodeList organisationType, IDictionary<OrganisationTypeRole, int> organisationTypeRoles)
//    {
//        int organisationTypeRoleId = organisationTypeRoles[new OrganisationTypeRole(role, organisationType)];
//        await _dbHelper.Insert("UserOrganisationTypeRole", new { OrganisationTypeRoleId = organisationTypeRoleId, UserId = userId }, "Id");
//    }

//    private async Task<IDictionary<string, int>> InsertRoles()
//    {
//        string[] roles =
//        {
//            "BorgerBookingTestAdmin",
//            "CBA",
//            "ESCO-STAR Administrator",
//            "Interne værktøjer",
//            "Jobannonce",
//            "Jobannonce-KunLaesning",
//            "Jobannonce-Medarbejder",
//            "Jobannonce-Portal",
//            "Jobnet kvitteringstekstredigering",
//            "Jobnet Ret systemdata",
//            "LBA",
//            "LSS",
//            "Nyhedsredaktør",
//            "PerformanceMonitor",
//            "RabbitMqAdmin",
//            "Revi",
//            "ReviAdmin",
//            "ReviApprover",
//            "Sagsbehandler",
//            "Skatteoplysninger fra eIndkomst: Lufthavnstilsyn",
//            "Skatteoplysninger fra eIndkomst: Sagsbehandling",
//            "Skatteoplysninger fra GUL",
//            "WebhooksTestAdmin",
//            "WebServiceBeskedAdmin",
//            "WebServiceBeskedBruger",
//            "Webservices",
//            "WSRM og WSRM køopsætning"
//        };

//        IDictionary<string, int> map = new Dictionary<string, int>();

//        foreach (var role in roles)
//        {
//            int id = await _dbHelper.Insert("Role", new { Name = role }, "Id");
//            map[role] = id;
//        }

//        return map;
//    }

//    private Task<int> InsertUser(User user, int organisationId, int companyId)
//    {
//        return _dbHelper.Insert("User", new
//        {
//            OrganisationId = organisationId,
//            CompanyId = companyId,
//            UserName = user.UserName,
//            SamAccountName = string.Empty,
//            DisplayName = user.DisplayName,
//            Email = user.Email,
//            IsDisabled = user.IsDisabled,
//            CreatedDateTime = DateTime.Now,
//            LastModifiedDateTime = DateTime.Now,
//            IsInternal = user.IsInternal,
//            NewUserName = user.NewUserName,
//            IsOrganisationCertificate = user.IsOrganisationCertificate,
//        }, "Id");
//    }

//    private Task InsertUserWebService(int userId)
//    {
//        return _dbHelper.Insert("UserWebService", new
//        {
//            UserId = userId,
//            //,WebserviceId
//            //,WebserviceMethodId]
//            DenyAccess = false,
//            CreatedDateTime = DateTime.Now,
//            UpdatedDateTime = DateTime.Now,
//            ActiveOrganisationTypeIdentifier = 5,
//            ActiveOrganisationCode = "1",
//            UserFullName = "",
//            RequestUserTypeIdentifier = "",
//            UserIdentifier = "",
//            UserEmail = "",
//            UserOrganisationTypeIdentifier = 5,
//            UserOrganisationCode = "1",
//            RegistrationDateTime = DateTime.Now
//        });
//    }

//    private async Task<IDictionary<OrganisationTypeCodeList, int>> InsertOrganisationTypes()
//    {
//        Organisation[] input =
//        {
//            new Organisation("AKasse", OrganisationTypeCodeList.AKasse),
//            new Organisation("Kommuner_Udgaaet", OrganisationTypeCodeList.Kommuner_Udgaaet),
//            new Organisation("AndenAktoer", OrganisationTypeCodeList.AndenAktoer),
//            new Organisation("STAR", OrganisationTypeCodeList.STAR),
//            new Organisation("Driftsselskab", OrganisationTypeCodeList.Driftsselskab),
//            new Organisation("Kommune", OrganisationTypeCodeList.Kommune),
//            new Organisation("JobCenter", OrganisationTypeCodeList.JobCenter),
//            new Organisation("Beskaeftigelsesregion", OrganisationTypeCodeList.Beskaeftigelsesregion),
//            new Organisation("ProductionRegion", OrganisationTypeCodeList.ProductionRegion),
//            new Organisation("Uddannelsesinstitution", OrganisationTypeCodeList.Uddannelsesinstitution),
//            new Organisation("Samarbejdspartner", OrganisationTypeCodeList.Samarbejdspartner),
//            new Organisation("Sygehusregion", OrganisationTypeCodeList.Sygehusregion),
//            new Organisation("Kriminalforsorgen", OrganisationTypeCodeList.Kriminalforsorgen),
//            new Organisation("StyrelsenForITOgLaering", OrganisationTypeCodeList.StyrelsenForITOgLaering),
//            new Organisation("UddannelsesOgForskningsstyrelsen", OrganisationTypeCodeList.UddannelsesOgForskningsstyrelsen),
//            new Organisation("Fagforbund", OrganisationTypeCodeList.Fagforbund),
//            new Organisation("UdbetalingDanmarkUDK", OrganisationTypeCodeList.UdbetalingDanmarkUDK),
//            new Organisation("UdlaendingeOgIntegrationsministeriet", OrganisationTypeCodeList.UdlaendingeOgIntegrationsministeriet),
//            new Organisation("PrivatJobbankEllerVikarbureau", OrganisationTypeCodeList.PrivatJobbankEllerVikarbureau),
//            new Organisation("ArbejdsgivernesUddannelsesbidrag", OrganisationTypeCodeList.ArbejdsgivernesUddannelsesbidrag),
//            new Organisation("Revisor", OrganisationTypeCodeList.Revisor),
//            new Organisation("Ministerie", OrganisationTypeCodeList.Ministerie),
//            new Organisation("Virksomhed", OrganisationTypeCodeList.Virksomhed),
//            new Organisation("Klientsystem", OrganisationTypeCodeList.Klientsystem)
//        };

//        IDictionary<OrganisationTypeCodeList, int> map = new Dictionary<OrganisationTypeCodeList, int>();

//        foreach (var organisationType in input)
//        {
//            int id = await _dbHelper.Insert("OrganisationType", new { Name = organisationType.Name, TypeId = organisationType.Type }, "Id");
//            map[organisationType.Type] = id;
//        }

//        return map;
//    }

//    public interface IWebServiceUserBuilder : IUserBuilder
//    {
//        IWebServiceUserBuilder WithStarApplication(StarApplication starApplication, params StarApplication[] additionalStarApplications);
//        IWebServiceUserBuilder WithOrganisation(OrganisationTypeCodeList organisationType, string organisationCode, params string[] additionalOrganisationCodes);
//    }

//    public interface IUserBuilder
//    {
//        IUserBuilder AsInternal(bool isInternal);
//        IUserBuilder AsOrganisationCertificate(bool isOrganisationCertificate);
//        IUserBuilder WithAllowedOrganisation(OrganisationTypeCodeList organisationType, string organisationCode);
//        IUserBuilder WithDisplayName(string displayName);
//        IUserBuilder WithNewUserName(string newUserName);
//        IUserBuilder WithOrganisationTypeRole(string role, OrganisationTypeCodeList organisationType);
//        IUserBuilder WithWebServiceRole(OrganisationTypeCodeList organisationType);
//    }

//    private class UserBuilder : IUserBuilder, IWebServiceUserBuilder
//    {
//        private string _userName = "";
//        private string _newUserName = "";
//        private string _displayName = "John Doe";
//        private bool _isOrganisationCertificate = false;
//        private bool _isDisabled = false;
//        private string _email = "test@star.dk";
//        private bool _isInternal = false;
//        private readonly List<OrganisationTypeRole> _organisationTypeRoles = new List<OrganisationTypeRole>();
//        private readonly List<AllowedOrganisation> _allowedOrganisations = new List<AllowedOrganisation>();

//        public UserBuilder(string userName)
//        {
//            _userName = userName;
//            _newUserName = userName;
//        }

//        public IWebServiceUserBuilder WithStarApplication(StarApplication starApplication, params StarApplication[] additionalStarApplications)
//        {
//            return WithOrganisation(OrganisationTypeCodeList.STAR, ((int)starApplication).ToString(), additionalStarApplications.Select(x => ((int)x).ToString()).ToArray());


//            //WithWebServiceRole(OrganisationTypeCodeList.STAR);
//            //WithAllowedOrganisation(OrganisationTypeCodeList.STAR, ((int)starApplication).ToString());

//            //foreach (StarApplication additionalStarApplication in additionalStarApplications)
//            //{
//            //    WithAllowedOrganisation(OrganisationTypeCodeList.STAR, ((int)additionalStarApplication).ToString());
//            //}

//            //return this;
//        }

//        public IWebServiceUserBuilder WithOrganisation(OrganisationTypeCodeList organisationType, string organisationCode, params string[] additionalOrganisationCodes)
//        {
//            WithWebServiceRole(organisationType);
//            WithAllowedOrganisation(organisationType, organisationCode);

//            foreach (string additionalOrganisationCode in additionalOrganisationCodes)
//            {
//                WithAllowedOrganisation(organisationType, additionalOrganisationCode);
//            }

//            return this;
//        }

//        public IUserBuilder WithAllowedOrganisation(OrganisationTypeCodeList organisationType, string organisationCode)
//        {
//            string organisationLookupKey = ResolveOrganisationTypeLookupKey(organisationType);
//            _allowedOrganisations.Add(new AllowedOrganisation(organisationLookupKey, organisationCode));
//            return this;
//        }

//        private string ResolveOrganisationTypeLookupKey(OrganisationTypeCodeList organisationType)
//        {
//            switch (organisationType)
//            {
//                case OrganisationTypeCodeList.JobCenter: return "jobcenter";
//                case OrganisationTypeCodeList.AKasse: return "akasse";
//                case OrganisationTypeCodeList.Kommune: return "nykomnr";
//                case OrganisationTypeCodeList.STAR: return "star";
//                case OrganisationTypeCodeList.Klientsystem: return "Klientsystem";
//                default: throw new NotSupportedException($"OrganisationType {organisationType} not supported yet");
//            }
//        }

//        public IUserBuilder WithDisplayName(string displayName)
//        {
//            _displayName = displayName;
//            return this;
//        }

//        public IUserBuilder WithNewUserName(string newUserName)
//        {
//            _newUserName = newUserName;
//            return this;
//        }

//        public IUserBuilder AsOrganisationCertificate(bool isOrganisationCertificate)
//        {
//            _isOrganisationCertificate = isOrganisationCertificate;
//            return this;
//        }

//        public IUserBuilder AsInternal(bool isInternal)
//        {
//            _isInternal = isInternal;
//            return this;
//        }

//        public IUserBuilder WithWebServiceRole(OrganisationTypeCodeList organisationType)
//        {
//            return WithOrganisationTypeRole("Webservices", organisationType);
//        }

//        public IUserBuilder WithOrganisationTypeRole(string role, OrganisationTypeCodeList organisationType)
//        {
//            _organisationTypeRoles.Add(new OrganisationTypeRole(role, organisationType));
//            return this;
//        }

//        public User Build()
//        {
//            return new User(_userName, _newUserName, _email, _displayName, _isOrganisationCertificate, _isInternal, _isDisabled, _organisationTypeRoles, _allowedOrganisations);
//        }
//    }

//    private record AllowedOrganisation(string OrganisationLookupKey, string OrganisationCode);

//    private record OrganisationTypeRole(string Role, OrganisationTypeCodeList OrganisationType);

//    private record Organisation(string Name, OrganisationTypeCodeList Type);

//    private record User(string UserName, string NewUserName, string Email, string DisplayName, bool IsOrganisationCertificate, bool IsInternal, bool IsDisabled, IEnumerable<OrganisationTypeRole> OrganisationTypeRoles, IEnumerable<AllowedOrganisation> AllowedOrganisations);
//}