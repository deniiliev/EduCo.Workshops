EduCo organizes corporate and private workshops and requires a centralized CRM solution built within Dynamics 365 Customer Engagement.  
All components for this case study are implemented within a single solution named **EduCo Workshop Management**, including Dataverse tables, plugins, JavaScript web resources, and Power Automate automation.

---
# EduCo Workshop Management – Dynamics 365 CE Case Study

This solution implements a workshop management capability for EduCo within Dynamics 365 Customer Engagement.  
It demonstrates correct use of Dataverse architecture, plugin development, client-side validation, and Power Automate automation while maintaining clean structure and extensibility.

---

## 1. Overview

EduCo organizes corporate and private workshops and requires a centralized CRM solution to:

- Manage workshops and their details
- Register participants
- Enforce participant capacity
- Detect nearby workshops
- Send reminder notifications
- Support future scalability and complexity

This solution includes custom Dataverse tables, model-driven forms, JavaScript web resources, plugins, and Power Automate automation.

---

## 2. Solution Components

### Custom Tables

#### Workshop (`educo_workshop`)
- Workshop Name (required)
- Workshop Date
- Max Participants
- Description
- Current Participants (maintained by plugins)
- Nearby Workshops (maintained by plugins)

#### Workshop Registration (`educo_workshopregistration`)
- Contact (lookup to Contact)
- Workshop (lookup to Workshop)
- Registration Date (optional)

This table serves as a **join entity**, enabling a controlled and extensible many-to-many relationship between Workshops and Contacts.

---

## 3. Architecture & Data Model

Using a dedicated Workshop Registration table enables:

- Predictable plugin execution (`Create` / `Delete`)
- Accurate participant counting
- Duplicate registration prevention
- Concurrency-safe validation
- Future extensibility (attendance, role, payment, status, etc.)

### Relationships

- Workshop 1:N Workshop Registrations
- Contact 1:N Workshop Registrations

This provides a clean and scalable N:N implementation.

---

## 4. Client-Side Web Resources

### JavaScript Web Resource

**File:** `educo_Workshop.js`  
**Type:** JavaScript Web Resource  
**Bound To:** Workshop main form

#### Responsibilities
- Validates that the Workshop Date is set in the future
- Provides immediate user feedback
- Uses supported `executionContext.getFormContext()` APIs
- Improves UX without enforcing business-critical rules

#### Design Notes
- Client-side validation enhances usability
- All business rules are enforced server-side via plugins
- Web resource logic is intentionally lightweight

#### Repository Placement
Web resources are included in the solution: **EduCo Workshop Management**

---

## 5. Server-Side Business Logic

### Late-Bound Entity Usage

Plugins in this solution use **late-bound entities** (`Entity`) to interact with Dataverse data.

#### Rationale
- Reduces setup complexity for a case study
- Avoids early-bound regeneration overhead
- Keeps the focus on business logic and plugin behavior
- Aligns with the limited scope and timeframe of the exercise

Late-bound access is handled defensively using:
- Explicit attribute checks
- Logical names
- Clear null handling

#### Note on Early-Bound Classes
In a production-grade or long-term solution, **early-bound classes would be preferred** to provide:
- Compile-time safety
- IntelliSense and refactoring support
- Strongly-typed attribute access
- Reduced runtime errors

The current late-bound approach is an intentional and pragmatic choice for this case study.

---

### Plugin 1 — WorkshopParticipantLimitPlugin

#### Triggers
- `Create` of `educo_workshopregistration` (PreOperation, Synchronous)
- `Delete` of `educo_workshopregistration` (PostOperation, Synchronous)

#### Responsibilities
- Prevent duplicate registrations (Contact + Workshop)
- Enforce participant capacity
- Treat `Max Participants = 0` or `null` as unlimited
- Recalculate and update `Current Participants`

#### Edge Cases Covered
- Duplicate registrations
- Null or zero capacity
- Mandatory lookups
- Server-side enforcement independent of UI behavior

---

### Plugin 2 — NearbyWorkshopsPlugin

#### Triggers
- `Create` of Workshop (PostOperation)
- `Update` of Workshop when `educo_workshopdate` changes (PostOperation)

#### Responsibilities
- Detect workshops within ±7 days
- Populate `Nearby Workshops` field
- Prevent recursion using `context.Depth`

The 7-day window is hardcoded for this case study and can be externalized in a production solution.

---

## 6. Automation & Notifications

### Reminder Notification Flow

A scheduled Power Automate flow sends reminder emails to participants two days before a workshop.

#### Flow Behavior
- Daily recurrence
- Filters workshops occurring in two days
- Retrieves Workshop Registrations
- Sends individual emails per participant

#### Implementation Notes
Due to connection reference limitations in the trial environment:
- Email sending is implemented via a Dataverse-bound action
- Power Automate invokes the action instead of direct Outlook connectors

This approach improves portability and aligns with enterprise deployment practices.

---

## 7. Repository Structure

The repository structure to support future growth into a complex enterprise solution.

/src
├── Plugins
│ ├── Base
│ ├── Core
│ ├── Domain
│ ├── Infrastructure
│ └── Plugins
│
├── WebResources
│ └── JavaScript
│ └── educo_Workshop.js
│
├── PowerAutomate
│ └── ReminderFlow
│ └── flow-definition.json

## 8. Known Platform Behaviors

- Subgrid delete does not auto-refresh UI (server-side plugin behavior)
- Bulk deletes trigger multiple plugin executions
- Max Participants set to 0 or null is treated as unlimited

---

## 9. Testing Instructions

- Create workshops with future dates
- Register participants and observe count updates
- Attempt duplicate and over-capacity registrations
- Delete registrations and confirm recalculation
- Create nearby workshops and verify detection
- Validate reminder emails via scheduled flow

---

## 10. Improvements With More Time

- Introduce early-bound classes
- Dependency injection
- Unit tests with mocked `IOrganizationService`
- Configurable nearby-window
- Async recalculation for heavy operations
- Ribbon customization for controlled deletion
- Consent validation before sending emails

---

## 11. Author Notes

This implementation focuses on clarity, correctness, and adherence to Dynamics 365 CE best practices within realistic time constraints.  
The listed improvement points describe how the solution would evolve into a production-grade implementation.
