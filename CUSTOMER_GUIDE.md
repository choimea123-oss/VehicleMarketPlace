# Customer User Guide

This guide explains what a Customer can do in the site and the main flows.

## Permissions

- Register and log in
- Browse companies and vehicles
- Use search with filters (name/chassis/engine)
- View vehicle details and owner contact info
- Add to cart and checkout

## Registration & Login

- Register: `/Account/RegisterCustomer`
  - Password policy: min 6 chars, include a number and a special character.
- Login: `/Account/Login`

## Browsing and Search

- Companies: `/Customer/Index`
- Browse all vehicles: `/Customer/BrowseAll`
- Search: `/Customer/Search?query=...&by=name|chassis|engine`
  - Filters and sorting for price, fuel, transmission.

## Vehicle Details

- `/Customer/VehicleDetails/{id}` shows:
  - Vehicle specs, images, price
  - Owner and company info
  - Available add-ons

## Cart and Checkout

- Add a vehicle to cart from the details page.
- Proceed to checkout; choose add-ons; complete order.
- Success page confirms the purchase; receipts are owner-side only.

## Limitations

- Cannot access Owner or Admin pages.
- Cannot see hidden units or units marked not visible.

## Tips

- Use filters to narrow results (price ranges, fuel, transmission).
- Contact owner for test drive/inspection via details page.
