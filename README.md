# POE Part 3
 README.md — Contract Monthly Claim System
Contract Monthly Claim System

A C# ASP.NET MVC web application designed to automate the submission, verification, approval, and processing of monthly claims submitted by contract lecturers. This system improves accuracy, reduces manual work, and streamlines administrative workflows across Lecturer, Coordinator/Manager, and HR roles.

 Project Overview

The Contract Monthly Claim System forms part of a Practical Occupational Evaluation (POE) focused on automation and workflow enhancement. The system enables lecturers to submit claims for hours worked, while Programme Coordinators, Academic Managers, and HR staff process these claims efficiently through automated workflows.

Key Features
 Lecturer View

Submit monthly claims for hours worked.

Auto-calculation of total payment (Hours × Hourly Rate).

Client-side validation to ensure correct inputs.

View history of submitted claims (Pending, Approved, Rejected).

 Programme Coordinator & Academic Manager View

View all pending claims submitted by lecturers.

Review and verify claim information.

Approve or reject claims.

Automated workflow ensures:

Claims are NOT deleted when approved/rejected.

Claim status updates only.

Data remains available for future reporting.

 HR View

Manage lecturer information (edit/update personal details).

View all approved claims for payroll processing.

Generate summary reports such as:

Payment summaries

Approved claims lists

Secure access through role-based authentication.

🛠 Technology Stack
Area	Technology
Frontend	HTML, CSS, Bootstrap, jQuery
Backend	C# ASP.NET Core MVC
Database	SQL Server + Entity Framework Core
Auth System	ASP.NET Identity (Roles: Lecturer, Coordinator, Manager, HR)
Reporting	LINQ, EF Queries
Version Control	Git & GitHub
System Workflow

Lecturer submits claim
→ Auto-calculated payment → Status: Pending

Coordinator reviews

Approves or Rejects

Status updates accordingly

Manager reviews

Final approval stage

Claim stays in database

HR processes payment

Retrieves approved claims

Generates reports

Updates lecturer information if needed
