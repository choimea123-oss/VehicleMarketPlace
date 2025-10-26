# Admin User Guide

This guide explains what an Admin can do, step-by-step instructions, and limitations.

## Permissions

- Full access to Admin pages.
- Verify/Reject Owners.
- Manage commissions per Company.
- View Audit Logs.
- View and manage Commissions; mark as paid.
- View reports and system health.

## Login

- Navigate to `/Account/Login`.
- Enter Admin credentials and submit.
- Session will store `UserType=Admin`.

## Dashboard

- Navigate to `/Admin/Dashboard` to view KPIs and revenue stats.

## Verify Owners

- Go to `/Admin/PendingOwners`.
- Approve or Reject pending Owner accounts.
- Approved Owners become `Active` and `IsVerified = true`.

## Manage Owners

- Go to `/Admin/ManageOwners` to see all Owners.

## Manage Customers

- Go to `/Admin/ManageCustomers` to see all Customers.

## Manage Commissions

- Navigate to `/Admin/ManageCommissions`.
- Update commission percentage per company via form.
- Mark a commission as paid; timestamp is stored.
- `CommissionHistory` shows paid commissions.

## Audit Logs

- Navigate to `/Admin/AuditLogs`.
- Filter by date range and user type.

## Reports

- Navigate to `/Admin/Reports` (if enabled) for high-level reports.

## System Health

- Navigate to `/Admin/Health`.
- Shows database connectivity, pending migrations, and table counts.

## Limitations

- Admin cannot create sales or edit owner inventory.
- Admin cannot log in as other users.

## Tips

- Keep the connection string in `appsettings.json` up to date.
- Owner–Company is 1:1; do not attempt to create multiple owners per company.
