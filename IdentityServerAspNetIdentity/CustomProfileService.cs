using Duende.IdentityServer.AspNetIdentity;
using Duende.IdentityServer.Models;
using IdentityServerAspNetIdentity.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace IdentityServerAspNetIdentity
{
  public class CustomProfileService : ProfileService<ApplicationUser>
  {
    public CustomProfileService(UserManager<ApplicationUser> userManager, IUserClaimsPrincipalFactory<ApplicationUser> claimsFactory) : base(userManager, claimsFactory)
    {
    }

    protected override async Task GetProfileDataAsync(ProfileDataRequestContext context, ApplicationUser user)
    {
      var principal = await GetUserClaimsAsync(user);
      var id = (ClaimsIdentity)principal.Identity;


      //
      // ------------------------------
      // Procurement Profile Claims
      // ------------------------------
      //
      id.AddClaim(new Claim("display_name", user.DisplayName ?? ""));
      id.AddClaim(new Claim("department", user.Department ?? ""));
      id.AddClaim(new Claim("job_title", user.JobTitle ?? ""));
      id.AddClaim(new Claim("business_unit", user.BusinessUnit ?? ""));
      id.AddClaim(new Claim("region", user.Region ?? ""));

      //
      // ------------------------------
      // Authorization & Finance
      // ------------------------------
      //
      id.AddClaim(new Claim("approval_limit", user.ApprovalLimit?.ToString() ?? "0"));
      id.AddClaim(new Claim("manager_id", user.ManagerId ?? ""));
      id.AddClaim(new Claim("is_finance", user.IsFinance.ToString()));
      id.AddClaim(new Claim("is_procurement_admin", user.IsProcurementAdmin.ToString()));
      id.AddClaim(new Claim("can_edit_ledger", user.CanEditLedger.ToString()));
      id.AddClaim(new Claim("can_edit_custom_fields", user.CanEditCustomFields.ToString()));

      //
      // ------------------------------
      // Access Control Lists
      // (stored as comma-separated strings)
      // ------------------------------
      //
      id.AddClaim(new Claim("allowed_cost_centers", user.AllowedCostCenterIds ?? ""));
      id.AddClaim(new Claim("allowed_delivery_locations", user.AllowedDeliveryLocationIds ?? ""));
      id.AddClaim(new Claim("allowed_request_types", user.AllowedRequestTypes ?? ""));

      //
      // ------------------------------
      // User Preferences / Defaults
      // ------------------------------
      //
      id.AddClaim(new Claim("default_currency", user.DefaultCurrency ?? ""));
      id.AddClaim(new Claim("default_tax_rate_id", user.DefaultTaxRateId ?? ""));
      id.AddClaim(new Claim("locale", user.Locale ?? ""));
      id.AddClaim(new Claim("theme", user.Theme ?? ""));

      //
      // ------------------------------
      // Multi-Tenant Configuration
      // ------------------------------
      //
      id.AddClaim(new Claim("tenant_id", user.TenantId.ToString()));
      id.AddClaim(new Claim("tenant_features", user.TenantFeatures ?? ""));

      //
      // ------------------------------
      // AI / Automation Claims
      // ------------------------------
      //
      id.AddClaim(new Claim("ai_review_enabled", user.AiReviewEnabled.ToString()));
      id.AddClaim(new Claim("ai_confidence_threshold", user.AiConfidenceThreshold.ToString()));
      id.AddClaim(new Claim("ai_vendor_suggestion_enabled", user.AiVendorSuggestionEnabled.ToString()));

      //
      // ------------------------------
      // Session / UX Context
      // ------------------------------
      //
      id.AddClaim(new Claim("session_id", user.SessionId ?? ""));

      //
      // Hand the claims back to IdentityServer
      //
      context.AddRequestedClaims(principal.Claims);
    }

  }
}
