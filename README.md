# Jamela Clinic — Clinic Operations & Healthcare ERP Backend API

**Jamela Clinic** is a backend system built with **ASP.NET Core Web API** to manage clinical operations, scheduling, special offers, and core healthcare ERP workflows—including treasury accounting, expense and deposit tracking, Excel report exports, doctor wallets, company financial summaries, staff and doctor onboarding, and user access logs.

Designed to streamline day-to-day clinic management alongside financial and operational control for clinic administrators, doctors, staff, and partner companies.

---

## Core Modules & Functional Scope

- **Authentication, Users & Access Auditing**
  - Staff and doctor registration, user login, current user lookup, password changes (including admin password resets), and user login audit logs
- **Clinics, Doctors, Doctor-Clinic Assignments & Schedules**
  - Clinic management (create, list, retrieve, update, delete) and doctor-to-clinic assignment management across doctors and clinics
  - Doctor schedule management including daily schedule lookups, schedule creation/retrieval/deletion, and doctor status toggling
- **Appointments & Materials Tracking**
  - Appointment creation, retrieval, updates, cancellation, payment marking, completion, hard deletion, and daily/schedule summaries
  - Appointment statistics, Excel export (`export-excel`), and appointment material management (inspecting details with materials, updating materials, and clearing materials)
- **Special Offers, Offer Orders & Partner Companies**
  - Special offer management (create, list, retrieve, update, delete, status toggling, and offer reports)
  - Special offer bookings with direct conversion from an offer booking into an appointment
  - Offer orders and company financial tracking, including paying remaining balances and viewing company financial summaries alongside company records
- **Treasury, Doctor Wallet & Employee Management**
  - Treasury module (`Treasury`) supporting expense recording, deposits, financial reports, summaries, Excel exports, and expense updates/deletions
  - Doctor wallet (`DoctorWallet`) supporting deposits, withdrawals, transaction/summary reports, and transaction lookups/deletions
  - Employee directory management (`Employees`) covering listing, lookup by user ID, profile updates, and user-based removal

---

## Architecture & Engineering Highlights

- **Operational + ERP Modularity:** Separates clinical scheduling, appointments, and special offers from financial and operational modules (`Treasury`, `DoctorWallet`, `OfferOrders`, `Companies`, `Employees`).
- **Reporting & Data Export Readiness:** Built-in summary/report endpoints and Excel export capabilities for appointments and treasury operations.
- **Financial & Workflow State Handling:** Supports structured financial actions (deposits, withdrawals, expenses, remaining balance payments, status toggles) and appointment lifecycle states.

---

## Live Links & Demo Access

- **System Walkthrough Video:** [Watch Full Demo Video](https://drive.google.com/file/d/12k4adrRmqzEeXBu8D4opayIwBJ9XbVtU/view?usp=drivesdk)
- **Frontend Application:** [https://jamela-clinic-v2.vercel.app/](https://jamela-clinic-v2.vercel.app/)
- **Swagger UI (API Documentation & Testing):** [https://jamelaclinic.runasp.net/swagger/index.html](https://jamelaclinic.runasp.net/swagger/index.html)
- **Demo Admin Credentials:**
  - **Email:** `Admin@JamelaClinic`
  - **Password:** `Admin@123321`

> *Note: These credentials are intended for testing and demonstration purposes on the live environment.*
