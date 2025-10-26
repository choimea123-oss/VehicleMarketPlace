# Auto Partial Payment - 50% of Final Price

## 🎯 What Changed

Changed the auto-generated field from showing the **full final amount** to showing **half of the final price** (50% partial payment).

---

## ✅ New Calculation

### **Formula:**
```
Base Price - Discount = Final Price
Final Price ÷ 2 = Auto Partial Amount
```

### **Example:**
```
Base Price: ₱2,100,000
Discount (8%): -₱168,000
─────────────────────────
Final Price: ₱1,932,000
÷ 2
─────────────────────────
Auto Partial Amount: ₱966,000 ← This is what shows!
```

---

## 📋 Updated Layout

### **Before:**
```
Auto Total to Collect (₱)
┌──────────────────┬─────────┐
│ 1,932,000.00     │ [Copy]  │ ← Full amount
└──────────────────┴─────────┘
```

### **After:**
```
Auto Partial Amount (₱) (Half of Final - Copy for payment)
┌──────────────────┬─────────┐
│ 966,000.00       │ [Copy]  │ ← Half of final!
└──────────────────┴─────────┘
ℹ️ This is 50% of final price (Base - Discount ÷ 2)
```

---

## 🎨 Field Details

### **Auto Partial Amount:**
- **Shows**: Half of Final Price (50%)
- **Color**: Green (highlighted)
- **Font**: Bold, larger size
- **Button**: Copy button included
- **Updates**: Automatically when discount changes

### **Calculation Flow:**
1. User enters Base Price: `₱2,100,000`
2. User applies Discount (8%): `-₱168,000`
3. System calculates Final Price: `₱1,932,000`
4. **Auto Partial shows**: `₱966,000` (half)
5. Owner copies this amount
6. Owner pastes into "Add Payment Amount"

---

## 🔄 Real-Time Updates

### **Example: Changing Discount**

**Scenario 1: 5% Discount**
```
Base: ₱2,100,000
Discount (5%): -₱105,000
Final: ₱1,995,000
Auto Partial: ₱997,500 ✓ (50%)
```

**Scenario 2: 8% Discount**
```
Base: ₱2,100,000
Discount (8%): -₱168,000
Final: ₱1,932,000
Auto Partial: ₱966,000 ✓ (50%)
```

**Scenario 3: 10% Discount**
```
Base: ₱2,100,000
Discount (10%): -₱210,000
Final: ₱1,890,000
Auto Partial: ₱945,000 ✓ (50%)
```

---

## 💡 Usage Workflow

### **Step-by-Step:**

1. **Set Base Price**
   - Enter: `₱2,100,000`

2. **Apply Discount (Optional)**
   - Select: Percentage (8%)
   - Discount: `-₱168,000`
   - Final: `₱1,932,000`

3. **Check Auto Partial**
   - Shows: `₱966,000` (50% of final)

4. **Copy Amount**
   - Click [Copy] button
   - Value copied: `966000`

5. **Paste into Payment**
   - Paste in "Add Payment Amount"
   - Or write on payment receipt

6. **Add More Payments**
   - Already Paid: `₱966,000`
   - Balance: `₱966,000`
   - Add second payment to complete

---

## 📊 Payment Scenarios

### **Scenario A: Two Equal Payments**

**First Payment:**
```
Auto Partial Amount: ₱966,000 (copy this)
Add Payment: ₱966,000
Already Paid: ₱966,000
Balance: ₱966,000 (50% remaining)
Status: Partial Payment
```

**Second Payment:**
```
Auto Partial Amount: ₱966,000 (same, for reference)
Add Payment: ₱966,000
Already Paid: ₱1,932,000
Balance: ₱0
Status: Paid in Full ✓
```

### **Scenario B: Different Amounts**

**First Payment:**
```
Auto Partial Amount: ₱966,000 (suggested)
Add Payment: ₱500,000 (owner can enter different)
Already Paid: ₱500,000
Balance: ₱1,432,000
Status: Partial Payment
```

**Second Payment:**
```
Auto Partial Amount: ₱966,000 (reference)
Add Payment: ₱1,432,000 (remaining balance)
Already Paid: ₱1,932,000
Balance: ₱0
Status: Paid in Full ✓
```

---

## 🎯 Key Features

### **1. Auto-Calculated**
- Always shows 50% of final price
- Updates when discount changes
- No manual calculation needed

### **2. Copy-Friendly**
- Green [Copy] button
- One-click copy
- Removes commas for clean number
- Visual "Copied!" feedback

### **3. Clear Labeling**
- Label: "Auto Partial Amount (₱)"
- Subtitle: "(Half of Final - Copy for payment)"
- Helper: "This is 50% of final price"

### **4. Real-Time**
- Updates instantly with price changes
- Updates instantly with discount changes
- Always accurate

---

## 📱 Visual Design

### **Color Coding:**
```
🟢 Green: Auto Partial (action item - copy this!)
⚪ Gray: Already Paid (informational)
⚪ White: Add Payment (user input)
🟡 Yellow: Balance (status)
```

### **Field Hierarchy:**
1. **Auto Partial Amount** - Most prominent (green, bold)
2. **Already Paid** - Secondary (gray)
3. **Add Payment** - Input field (white)
4. **Balance** - Status (dynamic color)

---

## 🔢 Mathematical Accuracy

### **Calculation:**
```javascript
const finalPrice = basePrice - discountAmount;
const autoPartial = finalPrice / 2;
```

### **Examples with Different Bases:**

| Base Price | Discount | Final Price | Auto Partial (50%) |
|------------|----------|-------------|--------------------|
| ₱2,000,000 | 5% (-100,000) | ₱1,900,000 | ₱950,000 |
| ₱2,100,000 | 8% (-168,000) | ₱1,932,000 | ₱966,000 |
| ₱2,500,000 | 10% (-250,000) | ₱2,250,000 | ₱1,125,000 |
| ₱3,000,000 | 0% (0) | ₱3,000,000 | ₱1,500,000 |

---

## ✅ Benefits

### **For Owners:**
1. **Quick Reference** - See suggested partial payment
2. **Easy Copy** - One-click to clipboard
3. **50% Split** - Fair payment division
4. **No Math** - Automatically calculated
5. **Flexible** - Can still enter different amounts

### **For Customers:**
1. **Clear Amount** - Know how much for first payment
2. **Fair Split** - 50/50 payment option
3. **Transparent** - See calculation basis

### **For System:**
1. **Consistent** - Always 50% calculation
2. **Accurate** - Real-time updates
3. **Simple** - Clean formula
4. **Flexible** - Owner can override if needed

---

## 🎨 Field Appearance

### **Auto Partial Amount:**
```css
font-size: 1.1rem (larger)
font-weight: 600 (bold)
color: #28a745 (green)
border: 2px solid #28a745 (green border)
background: #f8f9fa (light gray, read-only)
```

### **Copy Button:**
```css
background: linear-gradient(135deg, #28a745, #20c997)
padding: 8px 16px
border-radius: 4px
On click: Changes to "Copied!" with teal gradient
```

---

## 📝 Complete Payment Flow

### **Example Transaction:**

```
┌─────────────────────────────────────┐
│ PRICING SECTION                     │
├─────────────────────────────────────┤
│ Base Price: ₱2,100,000              │
│ Discount (8%): -₱168,000            │
│ Final Price: ₱1,932,000             │
├─────────────────────────────────────┤
│ PAYMENT SECTION                     │
├─────────────────────────────────────┤
│ Auto Partial Amount: ₱966,000 [Copy]│ ← 50% of final
│ Already Paid: ₱0.00                 │
│ Add Payment: ___________            │ ← Paste here
│ Balance: ₱1,932,000                 │
└─────────────────────────────────────┘
```

**After First Payment:**
```
┌─────────────────────────────────────┐
│ Auto Partial Amount: ₱966,000 [Copy]│ ← Still shows 50%
│ Already Paid: ₱966,000              │ ← Updated!
│ Add Payment: ___________            │
│ Balance: ₱966,000                   │ ← Remaining 50%
└─────────────────────────────────────┘
```

---

## ✅ Summary

### **What It Shows:**
- ✅ Half of Final Price (50%)
- ✅ Discount already deducted
- ✅ Easy to copy and paste
- ✅ Auto-updates with changes

### **What It Doesn't Show:**
- ❌ Full final amount (not needed)
- ❌ Base price (shown separately above)
- ❌ Discount amount (shown separately above)

### **Perfect For:**
- ✅ Partial payment scenarios
- ✅ 50/50 payment splits
- ✅ Quick payment amount reference
- ✅ Copy-paste workflow

---

**Date**: October 25, 2025  
**Status**: ✅ Completed - Auto Partial shows 50% of Final Price with copy button
