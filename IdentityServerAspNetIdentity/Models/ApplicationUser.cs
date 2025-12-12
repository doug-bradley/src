using Microsoft.AspNetCore.Identity;

namespace IdentityServerAspNetIdentity.Models;

public class ApplicationUser : IdentityUser
{
  // ----------------------------
  //  Profile / Identity
  // ----------------------------
  public string? DisplayName { get; set; }          // e.g., "Doug Murray"
  public string? Department { get; set; }           // e.g., "Engineering"
  public string? JobTitle { get; set; }             // e.g., "Software Architect"
  public string? BusinessUnit { get; set; }         // e.g., "Corporate BU"
  public string? Region { get; set; }               // e.g., "US-West"

  // ----------------------------
  //  Procurement Authorization
  // ----------------------------
  public decimal? ApprovalLimit { get; set; }      // e.g., 5000.00
  public string? ManagerId { get; set; }            // GUID of manager user
  public bool IsFinance { get; set; }              // Can override GL, tax, etc.
  public bool IsProcurementAdmin { get; set; }     // Full procurement admin rights
  public bool CanEditLedger { get; set; }          // GL segment override rights
  public bool CanEditCustomFields { get; set; }    // Capex/Travel custom fields

  // ----------------------------
  //  Access Control (List-like)
  //  Stored as comma-separated values (Identity prefers strings)
  // ----------------------------
  public string? AllowedCostCenterIds { get; set; }     // "1001,2004,3302"
  public string? AllowedDeliveryLocationIds { get; set; } // "HQ,WarehouseA"
  public string? AllowedRequestTypes { get; set; }      // "PurchaseGoods,TravelAccommodation,ExpenseMeal"

  // ----------------------------
  //  Preferences / Defaults
  // ----------------------------
  public string? DefaultCurrency { get; set; }       // "USD"
  public string? DefaultTaxRateId { get; set; }      // "TAX_STD"
  public string? Locale { get; set; }                // "en-US"
  public string? Theme { get; set; }                 // "dark", "light"

  // ----------------------------
  //  Tenant / Feature Flags
  // ----------------------------
  public int TenantId { get; set; }                 // Multi-tenant routing
  public string? TenantFeatures { get; set; }        // "Travel,Capex,AIExtraction"

  // ----------------------------
  //  AI / Automation
  // ----------------------------
  public bool AiReviewEnabled { get; set; }         // Can use AI invoice review
  public int AiConfidenceThreshold { get; set; }    // e.g., 70–95
  public bool AiVendorSuggestionEnabled { get; set; }

  // ----------------------------
  //  Optional: Session / UX
  // ----------------------------
  public string? SessionId { get; set; }             // Last active session
}
