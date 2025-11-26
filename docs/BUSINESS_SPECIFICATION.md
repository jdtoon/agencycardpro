# Business Specification: White-Label Travel Rate Management System

## 1. Core Application Overview
The foundation of this product is a specialized B2B web application designed to streamline the complex process of managing hotel contracts and distributing rates. It serves as the "Operating System" for a travel agency's contracting department.

### A. The Rate Card Engine
The heart of the system is a dynamic grid interface that replaces static Excel spreadsheets.
*   **Dynamic Grid Builder:** Users create Rate Cards linked to specific Hotels and Suppliers. The interface allows for rapid data entry across complex date ranges (Seasons) and multiple room types.
*   **Flexible Pricing Models:** Supports "Flat Rates" (same price daily) and "Weekend/Weekday" splits to accommodate leisure travel patterns.
*   **Meal Plan Integration:** Rates can be defined with specific meal plans (e.g., Bed & Breakfast, Half Board) applied globally or per season.

### B. Automated PDF Generation
The system solves the time-consuming task of formatting quotes.
*   **One-Click Export:** Instantly transforms the raw data grid into a polished, branded PDF document ready for distribution to clients.
*   **Currency Conversion:** Automatically converts input rates (e.g., Supplier cost in SAR) to selling rates (e.g., Client price in USD) using defined exchange rates and markup rules.

### C. Master Data Management
A structured database ensures consistency across all quotes.
*   **Inventory:** Centralized management of Hotels, Suppliers, and Destinations.
*   **Currencies:** Real-time management of exchange rates, profit margins (markups), and rounding rules.

### D. User Roles
*   **Owners:** Full administrative control over master data and system settings.
*   **Agents:** Focused access for creating rate cards and generating quotes without altering core system data.

---

## 2. Product Vision
To create a standalone, installable web application that empowers travel agencies to digitize their hotel contracts, manage complex inventory pricing, and generate professional, branded PDF rate sheets. This product replaces error-prone Excel spreadsheets with a structured, easy-to-use database.

**Target Audience:** Small to Medium Travel Agencies (B2B) who manage direct contracts with hotels.
**Deployment Model:** Single-tenant, self-hosted (or managed hosting per client), SQLite database.

## 3. Core Value Proposition
*   **Brand Identity:** The system appears fully owned by the agency.
*   **Speed:** Generate complex multi-season, multi-currency quotes in seconds.
*   **Accuracy:** Centralized rate management prevents pricing errors common in manual spreadsheets.
*   **Flexibility:** Adaptable to any destination, season, or room configuration.

## 4. Feature Generalization Requirements
The current system is tailored for Religious Tourism (Umrah). The following transformations are required to make it a generic commercial product.

### A. Agency Identity & Branding (White-Labeling)
*   **Concept:** The application must not reference "TTW". It must reflect the client's brand.
*   **Requirements:**
    *   **Agency Profile Settings:** A new configuration screen where the admin can input:
        *   Agency Name.
        *   Agency Logo (Upload).
        *   Physical Address & Contact Info.
        *   Legal Disclaimer / Footer Text for PDFs.
        *   Primary Brand Color (for UI accents and PDF headers).
    *   **Dynamic Login Screen:** The login page should display the Agency Name/Logo, not the software vendor's branding.

### B. Universal Inventory Management
*   **Concept:** Remove hardcoded references to specific cities or room configurations.
*   **Requirements:**
    *   **Destinations:** Rename "Cities" to "Destinations". Allow users to create any destination (e.g., "Paris", "London", "Maldives") with custom cover images.
    *   **Flexible Room Types:**
        *   Current: Likely fixed to Quad/Triple/Double.
        *   New: User-definable Room Types (e.g., "Standard", "Deluxe Sea View", "Family Suite").
        *   Ordering: Allow users to define the sort order of rooms on the PDF (e.g., Single first, or Suite first).
    *   **Custom Meal Plans:**
        *   Current: Hardcoded Enums.
        *   New: A "Meal Plans" master list (e.g., RO, BB, HB, AI, UAI) that the user can manage.

### C. Generic Seasonality (The "Rate Card" Engine)
*   **Concept:** Travel rates are driven by dates. The system must support any seasonal structure.
*   **Requirements:**
    *   **Custom Seasons:** Users can define named date ranges (e.g., "Winter 2025", "High Season", "Christmas Peak").
    *   **Rate Logic:**
        *   Support "Flat Rate" (Same price every day).
        *   Support "Weekend/Weekday" splits (Essential for leisure travel).
        *   Support "Blackout Dates" (Stop sell).

### D. The "Quote Engine" (PDF Templating)
*   **Concept:** Every agency has a different style for their rate sheets. One size does not fit all.
*   **Requirements:**
    *   **Template Library:** The system should ship with 3-4 standard layouts:
        *   *Grid View:* (Dates on Left, Rooms on Top) - Best for long contracts.
        *   *List View:* (Room types listed sequentially) - Best for short quotes.
        *   *Compact View:* Minimalist design for quick reference.
    *   **Visual Template Editor:**
        *   Allow the user to toggle columns (e.g., "Show Meal Plan?", "Show Currency?").
        *   Allow the user to customize the header/footer content using placeholders (e.g., `{{CurrentDate}}`, `{{AgentName}}`).
    *   **Multi-Currency Output:**
        *   Input rates in Contract Currency (e.g., EUR).
        *   Output rates in Selling Currency (e.g., USD) with auto-conversion based on stored exchange rates.

## 5. User Roles & Permissions
*   **Admin (Agency Owner):**
    *   Full access to System Settings (Branding, Templates).
    *   Manage Master Data (Destinations, Hotels, Users).
    *   View all Rate Cards.
*   **Agent (Staff):**
    *   Create and Edit Rate Cards.
    *   Generate PDFs.
    *   *Restriction:* Cannot delete Master Data or change Agency Branding.

## 6. Commercial & Licensing (Business Logic)
*   **License Key System:** Implement a simple license check on startup.
    *   The app should check a license key against a central validation server (or a signed offline key).
    *   *Enforcement:* If unlicensed, the PDF output contains a "TRIAL VERSION" watermark.
*   **Deployment Strategy:**
    *   Docker Image provided to the client.
    *   Simple `docker-compose.yml` setup.
    *   Database file (`app.db`) is mounted as a volume for easy backup.

## 7. Success Metrics
*   **Onboarding Time:** A new agency should be able to set up their branding and generate their first PDF within 15 minutes.
*   **Template Flexibility:** The PDF engine must satisfy 90% of standard agency layout requirements without code changes.
