# 🧮 Vehicle Marketplace System - Calculations Guide

## 📋 Table of Contents
1. [Vehicle Pricing Calculations](#vehicle-pricing-calculations)
2. [Discount Calculations](#discount-calculations)
3. [Commission Calculations](#commission-calculations)
4. [Payment Calculations](#payment-calculations)
5. [Stock Level Classifications](#stock-level-classifications)
6. [Cart Calculations](#cart-calculations)
7. [Receipt Calculations](#receipt-calculations)

---

## 🚗 Vehicle Pricing Calculations

### Base Price Structure
```
Base Price = Original vehicle price set by owner
Final Price = Base Price - Discount Amount
```

### Price Display Logic
```
IF (Discount exists AND Discount > 0) THEN
    Display: ~~₱Base Price~~ ₱Final Price
    Show discount badge
ELSE
    Display: ₱Base Price
END IF
```

---

## 💰 Discount Calculations

### Discount Types
1. **Percentage Discount**
   ```
   Discount Amount = (Base Price × Discount Percentage) ÷ 100
   Final Price = Base Price - Discount Amount
   
   Display Format:
   - Whole numbers: 8% (not 8.0%)
   - Decimals: 8.5% (keeps decimal when needed)
   ```

2. **Loyalty Discount Tiers**
   ```
   Silver:   5% discount
   Gold:     8% discount  
   Platinum: 10% discount
   
   Calculation: Same as percentage discount
   Discount Amount = (Base Price × Tier Rate) ÷ 100
   ```

3. **No Discount**
   ```
   Discount Amount = ₱0.00
   Final Price = Base Price
   ```

### Discount Validation Rules
- **Percentage**: Must be between 0% and 100%
- **Percentage Display**: Remove .0 for whole numbers (8% not 8.0%)
- **Loyalty Tiers**: Fixed rates (5%, 8%, 10%)
- **Minimum Final Price**: ₱1.00 (cannot be zero or negative)

### Examples
```
Example 1 - Percentage Discount:
Base Price: ₱2,100,000
Discount: 8% (displays as "8%" not "8.0%")
Calculation: ₱2,100,000 × 8% = ₱168,000
Final Price: ₱2,100,000 - ₱168,000 = ₱1,932,000

Example 2 - Loyalty Discount (Gold):
Base Price: ₱2,100,000
Discount: Gold (8%)
Calculation: ₱2,100,000 × 8% = ₱168,000
Final Price: ₱2,100,000 - ₱168,000 = ₱1,932,000

Example 3 - Decimal Percentage:
Base Price: ₱2,100,000
Discount: 8.5% (keeps decimal)
Calculation: ₱2,100,000 × 8.5% = ₱178,500
Final Price: ₱2,100,000 - ₱178,500 = ₱1,921,500
```

---

## 📊 Commission Calculations

### Commission Structure
```
Commission Rate = Company-defined percentage (0% - 100%)
Commission Amount = (Final Price × Commission Rate) ÷ 100
Maximum Commission = ₱3,000 (HARD CAP)
```

### Commission Logic
```
Calculated Commission = (Vehicle Final Price × Commission Rate) ÷ 100
IF (Calculated Commission > ₱3,000) THEN
    Actual Commission = ₱3,000
ELSE
    Actual Commission = Calculated Commission
END IF
```

### Commission Examples
```
Example 1 - Under Cap:
Vehicle Price: ₱50,000
Commission Rate: 5%
Calculated: ₱50,000 × 5% = ₱2,500
Final Commission: ₱2,500 (under cap)

Example 2 - Over Cap:
Vehicle Price: ₱80,000
Commission Rate: 5%
Calculated: ₱80,000 × 5% = ₱4,000
Final Commission: ₱3,000 (capped)
```

---

## 💳 Payment Calculations

### Auto Partial Amount
```
Auto Partial Amount = Final Price ÷ 2

Purpose: Suggests 50% payment for partial payments
Display: Green highlighted field with copy button
Updates: Automatically when discount changes

Example:
Base Price: ₱2,100,000
Discount (8%): -₱168,000
Final Price: ₱1,932,000
Auto Partial Amount: ₱966,000 (50% of final)
```

### Payment Fields
1. **Auto Partial Amount** (Read-only)
   ```
   Value = Final Price ÷ 2
   Display: Comma-formatted (₱966,000.00)
   Purpose: Suggested partial payment amount
   Copyable: One-click copy button
   ```

2. **Already Paid** (Read-only)
   ```
   Value = Database PartialPayment value
   Display: Comma-formatted (₱500,000.00)
   Behavior: DOES NOT auto-update during input
   Updates: Only after form submission
   ```

3. **Add Payment Amount** (User Input)
   ```
   Value = User enters new payment
   Display: Comma-formatted on blur
   Calculation: Used for balance calculation
   ```

4. **Balance** (Calculated)
   ```
   Balance = Final Price - (Already Paid + Add Payment)
   Display: Real-time update
   Validation: Cannot be negative
   ```

### Payment Calculation Flow
```
Step 1: Get values
- Final Price (after discount)
- Already Paid (from database @Model.PartialPayment)
- Add Payment (from user input)

Step 2: Calculate
- Auto Partial = Final Price ÷ 2
- New Total Paid = Already Paid + Add Payment
- Balance = Final Price - New Total Paid

Step 3: Update display
- Auto Partial Amount: Shows 50% (updates with discount)
- Already Paid: STAYS as database value (no update)
- Balance: Updates in real-time
- Receipt Preview: Shows future state (with new payment)

Step 4: On form submission
- Server calculates: New Partial = DB Value + Input
- Server updates database
- Page reloads
- Already Paid: NOW shows updated value
```

### Payment Validation
```
IF (Add Payment > Balance) THEN
    Show error: "Payment exceeds balance"
    Disable submit
ELSE IF (Add Payment + Already Paid = Final Price) THEN
    Balance = ₱0.00
    Status = "Full"
    Receipt shows "Paid (Full)"
ELSE IF (Add Payment > 0) THEN
    Balance = Final Price - (Already Paid + Add Payment)
    Status = "Partial"
    Receipt shows "Paid (Partial)"
END IF
```

### Real-time Balance Updates
```
ON Add Payment input change:
    Current DB Paid = @Model.PartialPayment (fixed)
    New Payment = User Input
    Total Will Be = Current DB Paid + New Payment
    New Balance = Final Price - Total Will Be
    
    Update balance display immediately
    Update receipt preview (shows future state)
    Already Paid field STAYS as DB value (no update)
```

---

## 📦 Stock Level Classifications

### Stock Level Thresholds
```
High Stock: Stock Level > 10 units
Moderate Stock: 3 ≤ Stock Level ≤ 10 units
Low Stock: 1 ≤ Stock Level ≤ 2 units
Out of Stock: Stock Level = 0 units
```

### Stock Level Display
```
IF (Stock Level > 10) THEN
    Badge: "High Stock" (Green)
    Color: #28a745
ELSE IF (Stock Level >= 3 AND Stock Level <= 10) THEN
    Badge: "Moderate Stock" (Yellow)
    Color: #ffc107
ELSE IF (Stock Level >= 1 AND Stock Level <= 2) THEN
    Badge: "Low Stock" (Orange)
    Color: #fd7e14
ELSE
    Badge: "Out of Stock" (Red)
    Color: #dc3545
    Disable: Add to Cart button
END IF
```

### Stock Management
```
On Purchase:
    New Stock Level = Current Stock Level - Quantity Purchased

On Transaction Delete:
    Restored Stock Level = Current Stock Level + Quantity Restored
```

---

## 🛒 Cart Calculations

### Cart Item Calculations
```
Unit Price = Vehicle Final Price (after discount)
Subtotal per Item = Unit Price × Quantity
Cart Subtotal = Sum of all Item Subtotals
```

### Add-ons Calculations
```
Add-on Total = Sum of selected add-on prices
Grand Total = Cart Subtotal + Add-on Total
```

### Cart Display Logic
```
FOR each cart item:
    IF (Vehicle has discount) THEN
        Show: ~~₱Original Price~~ ₱Discounted Price
        Display discount badge
    ELSE
        Show: ₱Original Price
    END IF
    
    Item Subtotal = Discounted Price × Quantity
END FOR

Total = Sum of all Item Subtotals + Add-ons
```

---

## 🧾 Receipt Calculations

### Receipt Generation Process
```
1. Calculate Base Amount:
   Base Amount = Vehicle Base Price
   
2. Apply Discount:
   Discount Amount = (Base Amount × Discount %) ÷ 100
   Final Price = Base Amount - Discount Amount

3. Calculate Auto Partial:
   Auto Partial Amount = Final Price ÷ 2
   Display in green with copy button

4. Get Already Paid:
   Already Paid = Database value (@Model.PartialPayment)
   Display as read-only (no auto-update)

5. Calculate Payment:
   Add Payment = User Input Amount
   New Total Paid = Already Paid + Add Payment
   Balance = Final Price - New Total Paid

6. Determine Status:
   IF (Balance = ₱0.00) THEN
       Status = "Paid (Full)"
   ELSE
       Status = "Paid (Partial)"
   END IF

7. Generate Commission:
   Commission = Calculate based on Final Price with ₱3,000 cap
```

### Receipt Edit Page Layout
```
┌─────────────────────────────────────┐
│ PRICING SECTION                     │
├─────────────────────────────────────┤
│ Base Price: ₱2,100,000             │
│ Discount (8%): -₱168,000           │ ← Shows "8%" not "8.0%"
│ Final Price: ₱1,932,000            │
├─────────────────────────────────────┤
│ PAYMENT SECTION                     │
├─────────────────────────────────────┤
│ Auto Partial: ₱966,000 [Copy]      │ ← 50% of final (green)
│ Already Paid: ₱0.00                │ ← DB value (no update)
│ Add Payment: ___________           │ ← User input
│ Balance: ₱1,932,000                │ ← Real-time calc
└─────────────────────────────────────┘
```

### Receipt Validation Rules
```
Partial Payment Validation:
- Add Payment must be ≥ ₱0.00
- New Total (Already Paid + Add Payment) ≤ Final Price
- Cannot make balance negative

Balance Calculation:
- Balance = Final Price - (Already Paid + Add Payment)
- Balance must be ≥ ₱0.00
- If Balance = ₱0.00, status becomes "Paid (Full)"

Already Paid Rules:
- Shows database value only
- DOES NOT update during typing
- DOES NOT update during calculations
- Only updates after form submission
```

### Real-time Receipt Updates
```
ON Add Payment input change:
    // Get static database value
    DB_Paid = @Model.PartialPayment (fixed, never changes)
    
    // Get user input
    New_Payment = Parse input value
    
    // Calculate totals
    Future_Total_Paid = DB_Paid + New_Payment
    New_Balance = Final_Price - Future_Total_Paid
    
    // Update displays (Already Paid STAYS as DB value)
    Auto Partial: Updates if discount changes
    Already Paid: STAYS as DB_Paid (no change)
    Balance: Shows New_Balance
    Receipt Preview: Shows future state (with Future_Total_Paid)
    
    // Validate
    IF (Future_Total_Paid > Final_Price) THEN
        Show error: "Payment exceeds total"
        Disable submit
    ELSE IF (New_Balance = ₱0.00) THEN
        Status = "Paid (Full)"
    ELSE
        Status = "Paid (Partial)"
    END IF
```

### Receipt Preview Behavior
```
The thermal receipt preview shows FUTURE STATE (after submission):

Current State (Form Fields):
- Already Paid: ₱0.00 (database value)
- Add Payment: ₱500,000 (user input)

Future State (Receipt Preview):
- Partial Payment: ₱500,000 (what it will be after submit)
- Balance: ₱1,432,000 (remaining after submit)

This is CORRECT because:
- Form fields = Current state
- Preview = Future state (what receipt will show)
- No conflict between them
```

---

## 🔢 Number Formatting Rules

### Currency Formatting (Amounts)
```
All monetary amounts display with comma separators:

Base Price: ₱2,100,000 (not ₱2100000)
Discount Amount: ₱168,000.00
Final Price: ₱1,932,000.00
Auto Partial: ₱966,000.00
Already Paid: ₱500,000.00
Balance: ₱1,432,000.00

Format Function:
- Whole numbers: formatNumber(value) → "2,100,000"
- With decimals: formatNumberDecimal(value) → "2,100,000.00"
- For display: value.toLocaleString('en-PH', {minimumFractionDigits: 0/2})
```

### Percentage Formatting
```
Percentage inputs remove .0 for whole numbers:

Whole numbers:
- Input: 8    → Display: 8% (not 8.0%)
- Input: 5    → Display: 5% (not 5.0%)
- Input: 10   → Display: 10% (not 10.0%)

With decimals:
- Input: 8.5  → Display: 8.5% (keeps decimal)
- Input: 7.3  → Display: 7.3% (keeps decimal)

Validation:
- Range: 0% to 100%
- Auto-correct out of range values
- Format on blur event

Logic:
value % 1 === 0 ? value.toFixed(0) : value.toFixed(1)
```

### Input Field Behavior
```
Base Price:
- Type: text (allows comma formatting)
- On blur: Format with commas (2,100,000)
- On submit: Remove commas (2100000)

Discount Percentage:
- Type: text (custom formatting)
- On blur: Remove .0 for whole numbers (8 not 8.0)
- Range: 0-100 (auto-validate)

Payment Amount:
- Type: text (allows comma formatting)
- On blur: Format with commas (500,000)
- On submit: Remove commas (500000)

Read-only fields:
- Always formatted with commas
- 2 decimal places for currency
- 0 decimals for whole amounts
```

### Calculation Precision
```
All calculations use decimal type with 2 decimal places
Rounding: Math.Round(value, 2, MidpointRounding.AwayFromZero)
Display: Format based on field type
  - Currency: 2 decimals (₱1,932,000.00)
  - Whole amounts: 0 decimals (₱2,100,000)
  - Percentage: Smart (8% or 8.5%)

Parse before calculation:
parseFormattedNumber(value) → removes commas → parseFloat
```

### Form Submission Formatting
```
Before submitting form:
1. Remove commas from all amount fields
2. Keep percentage as-is (already validated)
3. Convert to clean numbers for server

Example:
Input: "2,100,000"    → Submit: "2100000"
Input: "168,000.00"   → Submit: "168000.00"
Input: "8%"           → Submit: "8"
```

---

## ⚠️ Validation Rules Summary

### Price Validation
- Minimum price: ₱1.00
- Maximum price: ₱999,999,999.99
- Must be positive number
- Cannot be zero

### Discount Validation
- Percentage: 0% - 100%
- Fixed amount: ₱0.01 - Base Price
- Final price must be ≥ ₱1.00

### Payment Validation
- Add Payment: ≥ ₱0.00
- New Total (Already Paid + Add Payment): ≤ Final Price
- Cannot make balance negative
- Already Paid field: Read-only (database value only)

### Stock Validation
- Stock level: 0 - 999,999
- Cannot sell more than available stock
- Stock cannot go negative

---

## 🎯 Business Logic Summary

### Key Principles
1. **Accuracy**: All calculations must be precise to 2 decimal places
2. **Validation**: Prevent invalid states (negative balances, over-payments)
3. **User Experience**: Real-time updates and clear feedback
4. **Security**: Server-side validation for all calculations
5. **Consistency**: Same calculation logic across all components

### Error Prevention
- Client-side validation for immediate feedback
- Server-side validation for security
- Input sanitization and type checking
- Boundary condition handling
- Graceful error recovery

---

## 🆕 Recent Updates (October 25, 2025)

### Update 1: Comma Formatting for All Amounts
- ✅ All monetary values now display with comma separators
- ✅ Base Price: ₱2,100,000 (not ₱2100000)
- ✅ Discount, Final Price, Payments, Balance all formatted
- ✅ Auto-format on blur, remove commas on submit

### Update 2: Percentage Formatting Improved
- ✅ Remove .0 for whole numbers (8% not 8.0%)
- ✅ Keep decimals when needed (8.5% stays 8.5%)
- ✅ Applies to all percentage displays
- ✅ Loyalty tiers: Silver (5%), Gold (8%), Platinum (10%)

### Update 3: Auto Partial Amount Feature
- ✅ New field: Auto Partial Amount = Final Price ÷ 2
- ✅ Shows 50% of final price for suggested partial payment
- ✅ Green highlighted with copy button
- ✅ Updates automatically when discount changes
- ✅ Example: ₱1,932,000 final → ₱966,000 auto partial

### Update 4: Already Paid Field Deactivated
- ✅ Shows database value only (no auto-update)
- ✅ Prevents calculation conflicts
- ✅ Prevents duplicate additions
- ✅ Only updates after form submission
- ✅ Clear separation: DB value vs. new input

### Update 5: Enhanced Transaction Table Buttons
- ✅ Modern gradient backgrounds
- ✅ Smooth hover animations with lift effect
- ✅ Color-matched shadow effects
- ✅ Print, Edit buttons enhanced
- ✅ Delete Receipt button removed for data protection

### Update 6: Receipt Calculations Improved
- ✅ Clear calculation flow documented
- ✅ Real-time vs. future state distinction
- ✅ Form fields show current state
- ✅ Receipt preview shows future state (after submit)
- ✅ No conflicts between displays

---

## 📝 Key Features Summary

### Formatting
- ✅ All amounts with commas (₱2,100,000)
- ✅ Percentages without .0 (8% not 8.0%)
- ✅ Smart decimal handling
- ✅ Professional appearance

### Payment System
- ✅ Auto Partial Amount (50% suggestion)
- ✅ Already Paid (database value, read-only)
- ✅ Add Payment (user input)
- ✅ Real-time balance calculation
- ✅ No calculation conflicts

### User Experience
- ✅ One-click copy for Auto Partial
- ✅ Clear field labels and purposes
- ✅ Real-time updates
- ✅ Validation feedback
- ✅ Professional design

---

*Last Updated: October 25, 2025*
*Version: 3.0 - Major Update*
