# Owner User Guide

This guide explains what an Owner can do in the site and how to use each feature.

## Permissions

- Manage your company’s vehicles (Units)
- Manage Add-ons and Discount Rules
- View Sales, Payments, Outstanding Commissions
- Generate and print Receipts (owner side only)
- View Sales and Stock Reports (print/CSV)
- View Notifications and Profile

## Login

- Go to `/Account/Login`.
- Use your Owner email and password.
- Note: Only `Active` and `IsVerified` Owners can log in.

## Dashboard

- `/Owner/Dashboard` shows:
  - Total Units, Active Units
  - Total Sales and Revenue
  - Pending Commissions
  - Recent Units

## Manage Vehicles

- `/Owner/ManageUnits` – View and edit your vehicles.
- Add Vehicle: `/Owner/AddUnit`
  - Fill details, set Discount Percentage if any (Final Price auto-computed).
  - Upload up to 10 images.
- Hide/Unhide/Delete existing vehicles.

## Add-ons and Discount Rules

- Add-ons: `/AddOns` – Create and manage additional items.
- Discount Rules: `/Owner/DiscountRules` – Only Percentage rules are applicable at checkout.

## Sales and Payments

- Payments: `/Owner/Payments` – View payments tied to your sales.
- Outstanding Commissions: `/Owner/OutstandingPayments` – See commissions not yet paid to the company.

## Receipts

- `/Owner/Receipts` – Create/preview receipts per sale.
- Print thermal receipt via `/Owner/PrintReceipt`.

## Reports

- Sales Reports: `/Owner/SalesReports` – Daily/Weekly/Monthly/Yearly; print and export CSV.
- Stock Report: `/Owner/StockReport` – Summary buckets and full table; export CSV; printable view.

## Notifications

- `/Owner/Notifications` – List notifications, mark as read/all read.

## Profile

- `/Account/Profile` – Update your personal info and change password.

## Limitations

- Cannot access Admin-only pages.
- Cannot create multiple owners for the same company (1:1 enforced).
- Checkout receipts are not generated on the Customer side.

## Tips

- Ensure images are clear and under size limits.
- Use `VisibleToCustomers` to control public visibility of units.
