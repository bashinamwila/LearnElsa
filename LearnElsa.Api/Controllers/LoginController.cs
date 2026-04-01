using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using LearnElsa.DalSqlite;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Collections.Generic;
using LearnElsa.BusinessLibrary;
using Csla;
using Elsa.Common.Multitenancy;
using Elsa.Tenants;
using Elsa.Identity.Contracts;
using Elsa.Identity.Entities;

namespace LearnElsa.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly IDataPortal<LearnElsa.BusinessLibrary.User> _userPortal;
        private readonly ITenantStore _tenantStore;
        private readonly IAccessTokenIssuer _accessTokenIssuer;

        public LoginController(IDataPortal<LearnElsa.BusinessLibrary.User> userPortal, ITenantStore tenantStore, IAccessTokenIssuer accessTokenIssuer)
        {
            _userPortal = userPortal;
            _tenantStore = tenantStore;
            _accessTokenIssuer = accessTokenIssuer;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            // Use CSLA Business Object for authentication
            var userEntity = await _userPortal.FetchAsync(request.UserName, request.Password);

            if (string.IsNullOrEmpty(userEntity.UserId))
                return Unauthorized("Invalid username or password.");

            // 1. Pattern: Ensure Tenant exists in Elsa's ITenantStore
            var elsaTenant = await _tenantStore.FindAsync(userEntity.TenantId);
            if (elsaTenant == null)
            {
                await _tenantStore.AddAsync(new Tenant 
                { 
                    Id = userEntity.TenantId, 
                    Name = userEntity.OrganisationName 
                });
            }

            // 2. Map to Elsa User and Issue Token using Elsa's Issuer
            var elsaUser = new Elsa.Identity.Entities.User
            {
                Id = userEntity.UserId,
                Name = userEntity.UserName,
                TenantId = userEntity.TenantId
            };

            var tokens = await _accessTokenIssuer.IssueTokensAsync(elsaUser);

            return Ok(new { Token = tokens.AccessToken });
        }
    }

    public class LoginRequest
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
