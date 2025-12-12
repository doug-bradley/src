using System.Security.Claims;
using Duende.IdentityModel;
using IdentityServerAspNetIdentity.Data;
using IdentityServerAspNetIdentity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace IdentityServerAspNetIdentity;

public class SeedData
{
    public static void EnsureSeedData(WebApplication app)
    {
    using var scope = app.Services.GetRequiredService<IServiceScopeFactory>().CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    //context.Database.EnsureDeleted();
    //context.Database.Migrate();

    var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var alice = userMgr.FindByNameAsync("alice").Result;
    if (alice == null)
    {
      alice = new ApplicationUser
      {
        // ----------------------------
        // IdentityUser base properties
        // ----------------------------
        UserName = "alice",
        Email = "Alice.Smith@example.com",
        EmailConfirmed = true,
        PhoneNumber = "555-482-9910",
        PhoneNumberConfirmed = true,

        // ----------------------------
        // Profile / Identity
        // ----------------------------
        DisplayName = "Alice Smith",
        Department = "Finance",
        JobTitle = "Senior Procurement Analyst",
        BusinessUnit = "Corporate",
        Region = "US-West",

        // ----------------------------
        // Procurement Authorization
        // ----------------------------
        ApprovalLimit = 10000m,              // Alice can approve up to $10k
        ManagerId = "7b3a99c3-4c64-4909-99a1-f34c72b1dfc5",
        IsFinance = true,
        IsProcurementAdmin = false,          // Not global admin
        CanEditLedger = true,
        CanEditCustomFields = true,

        // ----------------------------
        // Access Control (lists stored as strings)
        // ----------------------------
        AllowedCostCenterIds = "1001,2004,3100",
        AllowedDeliveryLocationIds = "HQ-PHX,Warehouse-Tempe",
        AllowedRequestTypes = "PurchaseGoods,PurchaseServices,ExpenseMeal,TravelAccommodation",

        // ----------------------------
        // Preferences / Defaults
        // ----------------------------
        DefaultCurrency = "USD",
        DefaultTaxRateId = "TAX_STD",
        Locale = "en-US",
        Theme = "light",

        // ----------------------------
        // Tenant / Feature Flags
        // ----------------------------
        TenantId = 71,
        TenantFeatures = "Travel,Capex,AIExtraction,InvoiceAutomation",

        // ----------------------------
        // AI / Automation
        // ----------------------------
        AiReviewEnabled = true,
        AiConfidenceThreshold = 80,
        AiVendorSuggestionEnabled = true,

        // ----------------------------
        // Optional: Session / UX
        // ----------------------------
        SessionId = "a686b039-5e8d-4417-9e51-2c4d252b918f"
      };

      var result = userMgr.CreateAsync(alice, "Pass123$").Result;
      if (!result.Succeeded)
      {
        throw new Exception(result.Errors.First().Description);
      }

      result = userMgr.AddClaimsAsync(alice, new Claim[]{
                            new Claim(JwtClaimTypes.Name, "Alice Smith"),
                            new Claim(JwtClaimTypes.GivenName, "Alice"),
                            new Claim(JwtClaimTypes.FamilyName, "Smith"),
                            new Claim(JwtClaimTypes.WebSite, "http://alice.example.com"),
                        }).Result;
      if (!result.Succeeded)
      {
        throw new Exception(result.Errors.First().Description);
      }
      Log.Debug("alice created");
    }
    else
    {
      Log.Debug("alice already exists");
    }

    var bob = userMgr.FindByNameAsync("bob").Result;
    if (bob == null)
    {
      bob = new ApplicationUser
      {
        UserName = "bob",
        Email = "BobSmith@example.com",
        EmailConfirmed = true
      };
      var result = userMgr.CreateAsync(bob, "Pass123$").Result;
      if (!result.Succeeded)
      {
        throw new Exception(result.Errors.First().Description);
      }

      result = userMgr.AddClaimsAsync(bob, new Claim[]
{
    // ------------------------------------------
    // Standard Identity / OpenID Connect Claims
    // ------------------------------------------
    new Claim(JwtClaimTypes.Name, "Bob Smith"),
    new Claim(JwtClaimTypes.GivenName, "Bob"),
    new Claim(JwtClaimTypes.FamilyName, "Smith"),
    new Claim(JwtClaimTypes.WebSite, "http://bob.example.com"),
    new Claim("location", "somewhere"),

    // ------------------------------------------
    // Procurement Profile Data
    // ------------------------------------------
    new Claim("display_name", bob.DisplayName ?? "Bob Smith"),
    new Claim("department", bob.Department ?? "Engineering"),
    new Claim("job_title", bob.JobTitle ?? "Software Engineer"),
    new Claim("business_unit", bob.BusinessUnit ?? "R&D"),
    new Claim("region", bob.Region ?? "US-West"),

    // ------------------------------------------
    // Authorization & Finance
    // ------------------------------------------
    new Claim("approval_limit", bob.ApprovalLimit?.ToString() ?? "0"),
    new Claim("manager_id", bob.ManagerId ?? ""),
    new Claim("is_finance", bob.IsFinance.ToString()),
    new Claim("is_procurement_admin", bob.IsProcurementAdmin.ToString()),
    new Claim("can_edit_ledger", bob.CanEditLedger.ToString()),
    new Claim("can_edit_custom_fields", bob.CanEditCustomFields.ToString()),

    // ------------------------------------------
    // Access Control Lists (string-based arrays)
    // ------------------------------------------
    new Claim("allowed_cost_centers", bob.AllowedCostCenterIds ?? ""),
    new Claim("allowed_delivery_locations", bob.AllowedDeliveryLocationIds ?? ""),
    new Claim("allowed_request_types", bob.AllowedRequestTypes ?? ""),

    // ------------------------------------------
    // Preferences
    // ------------------------------------------
    new Claim("default_currency", bob.DefaultCurrency ?? "USD"),
    new Claim("default_tax_rate_id", bob.DefaultTaxRateId ?? "TAX_STD"),
    new Claim("locale", bob.Locale ?? "en-US"),
    new Claim("theme", bob.Theme ?? "dark"),

    // ------------------------------------------
    // Tenant / Feature Flags
    // ------------------------------------------
    new Claim("tenant_id", bob.TenantId.ToString()),
    new Claim("tenant_features", bob.TenantFeatures ?? ""),

    // ------------------------------------------
    // AI / Automation
    // ------------------------------------------
    new Claim("ai_review_enabled", bob.AiReviewEnabled.ToString()),
    new Claim("ai_confidence_threshold", bob.AiConfidenceThreshold.ToString()),
    new Claim("ai_vendor_suggestion_enabled", bob.AiVendorSuggestionEnabled.ToString()),

    // ------------------------------------------
    // Session / UX
    // ------------------------------------------
    new Claim("session_id", bob.SessionId ?? "")
}).Result;

      if (!result.Succeeded)
      {
        throw new Exception(result.Errors.First().Description);
      }
      Log.Debug("bob created");
    }
    else
    {
      Log.Debug("bob already exists");
    }
  }
}
