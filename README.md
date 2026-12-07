## Project Brief: DispatchLedger (B2B Fleet & Shipment Reconciliation Portal)

### Problem Statement

Regional logistics brokers and mid-sized distributors coordinate dozens of multi-stop shipments each week across contract carriers. Today, dispatchers track shipments in spreadsheets while billing teams manually match carrier invoices against delivery proofs and agreed rate cards. Discrepancies in fuel surcharges, detention/halting fees, and partial deliveries slip through until month-end, delaying settlements and creating disputes.

We need a pure .NET web application—**DispatchLedger**—that lets dispatchers manage shipments and delivery exceptions while giving finance/operations leads a single auditable ledger to approve carrier payouts and resolve rate disputes.

---

### Core Roles & Permissions

* **Dispatcher:** Creates shipments, assigns carriers, logs transit milestones and delivery exceptions, and uploads proof-of-delivery (POD) notes/records.
* **Finance Reviewer:** Reviews completed shipments against rate rules, flags or resolves billing discrepancies, and approves/holds carrier payout batches.
* **Admin:** Manages rate cards, carrier profiles, user roles, and views system audit logs.

---

### Required Features

#### 1. Rate Cards & Pricing Rules

* Define rate cards per carrier and route/zone (base rate, per-km or per-ton rate, free waiting hours, and detention charge per extra hour).
* Version or keep effective dates so changing a rate card doesn't silently rewrite historical shipments already locked for billing.
* Calculate an **Estimated Carrier Payout** automatically when a shipment is created or updated.

#### 2. Shipment Lifecycle & Exception Tracking

* Create shipments with origin, destination, cargo weight/volume, scheduled pickup/delivery dates, assigned carrier, and reference number.
* Move shipments through clear statuses: `Draft` -> `Assigned` -> `InTransit` -> `Delivered` -> `ReadyForBilling` -> `Settled` (plus `Disputed` / `Cancelled` where valid).
* Record **Delivery Exceptions** (e.g., `Delayed`, `DamagedCargo`, `ShortDelivery`, `Detention`) with timestamps, extra cost impact, and resolution notes.

#### 3. Reconciliation & Payout Approval

* Generate a **Payout Summary** per shipment comparing *Estimated Payout* vs. *Claimed Carrier Amount* + *Approved Exception Adjustments*.
* Highlight variances above a configurable threshold (for example, greater than 5% or greater than a fixed amount) as requiring review.
* Support **Finance Reviewer** actions: `Approve`, `RequestAdjustment`, or `Hold`, stamping who acted and when.

#### 4. Audit Trail & Reporting

* Log key state transitions, rate changes, and payout approvals/holds in an immutable-style audit log (actor, action, timestamp, entity ID, summary).
* Provide a dashboard/summary view with filters (date range, carrier, status, variance-only) showing total active shipments, disputed count, pending payout value, and top carriers by variance.

---

### Technical Expectations (Pure .NET)

* **Framework:** .NET (ASP.NET Core MVC, Razor Pages, or Blazor Server/Web App—your choice, as long as it's cohesive and pure .NET).
* **Data Access:** Entity Framework Core with a relational database (SQL Server / LocalDB or SQLite for easy local setup) and proper migrations + seed data.
* **Architecture & Quality:** Clean separation of domain logic/pricing calculation from UI/controllers, input validation, error handling, and unit tests for pricing/reconciliation rules.
* **Deliverable Format:** A working repository/solution with a `README` explaining how to run migrations, seed sample data, log in as each role, and test a full shipment-to-payout flow.
