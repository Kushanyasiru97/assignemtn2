import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { LocationDetail, PurchaseBillItem, PurchaseBillSummary } from '../../interfaces/interface';
import { LocationService, PurchaseBillService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-purchase-bill',
  standalone: true,
  imports: [ReactiveFormsModule,CommonModule],
  templateUrl: './purchase-bill.component.html',
  styleUrl: './purchase-bill.component.scss'
})
export class PurchaseBillComponent {
// Tabs
  activeTab: 'header' | 'details' | 'notes' | 'documents' = 'details';
  activeSubTab: 'items' | 'accounts' | 'taxes' = 'items';

  // Form
  billForm!: FormGroup;
  isSubmitting = false;
  formError = '';
  formSuccess = '';

  // Autocomplete
  readonly itemList = ['Mango', 'Apple', 'Banana', 'Orange', 'Grapes', 'Kiwi', 'Strawberry'];
  filteredItems: string[] = [];
  showDropdown = false;

  // Data
  locations: LocationDetail[] = [];
  billItems: PurchaseBillItem[] = [];
  summary: PurchaseBillSummary = {
    totalItems: 0,
    totalQuantity: 0,
    grossTotal: 0,
    itemDiscount: 0,
    overallDiscount: 0,
    totalDiscounts: 0,
    totalBeforeTax: 0,
    netTotal: 0,
  };

  // Computed display values
  displayTotalCost = 0;
  displayTotalSelling = 0;
  displayMargin = 0;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private locationService: LocationService,
    private billService: PurchaseBillService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.initForm();
    this.loadLocations();
    this.loadItems();
    this.setupCalculations();
  }

  // ─── Form ─────────────────────────────────────────────────────────────────

  initForm(): void {
    this.billForm = this.fb.group({
      item: ['', Validators.required],
      batch: ['', Validators.required],
      standardCost: [0, [Validators.required, Validators.min(0)]],
      standardPrice: [0, [Validators.required, Validators.min(0)]],
      margin: [{ value: 0, disabled: true }],
      qty: [1, [Validators.required, Validators.min(1)]],
      freeQty: [0, Validators.min(0)],
      discount: [0, [Validators.min(0), Validators.max(100)]],
      totalCost: [{ value: 0, disabled: true }],
      totalSelling: [{ value: 0, disabled: true }],
    });
  }

  setupCalculations(): void {
    const fields = ['standardCost', 'standardPrice', 'qty', 'discount'];
    fields.forEach((f) =>
      this.billForm.get(f)?.valueChanges.subscribe(() => this.recalculate())
    );
  }

  recalculate(): void {
    const { standardCost, standardPrice, qty, discount } = this.billForm.value;
    const sc = +standardCost || 0;
    const sp = +standardPrice || 0;
    const q = +qty || 0;
    const d = +discount || 0;

    // Total Cost = (StandardCost × Qty) - discount%
    const gross = sc * q;
    const discountAmt = gross * (d / 100);
    this.displayTotalCost = +(gross - discountAmt).toFixed(2);

    // Total Selling = StandardPrice × Qty
    this.displayTotalSelling = +(sp * q).toFixed(2);

    // Margin %
    this.displayMargin = sc > 0 ? +(((sp - sc) / sc) * 100).toFixed(2) : 0;

    this.billForm.patchValue(
      {
        margin: this.displayMargin,
        totalCost: this.displayTotalCost,
        totalSelling: this.displayTotalSelling,
      },
      { emitEvent: false }
    );
  }


  onItemInput(event: Event): void {
    const val = (event.target as HTMLInputElement).value;
    this.filteredItems = this.itemList.filter((i) =>
      i.toLowerCase().includes(val.toLowerCase())
    );
    this.showDropdown = this.filteredItems.length > 0 && val.length > 0;
  }

  selectItem(item: string): void {
    this.billForm.patchValue({ item });
    this.showDropdown = false;
    this.filteredItems = [];
  }

  onItemBlur(): void {

    setTimeout(() => (this.showDropdown = false), 180);
  }


  loadLocations(): void {
    this.locationService.getLocations().subscribe({
      next: (locs) => (this.locations = locs),
      error: () => console.warn('Could not load locations.'),
    });
  }

  loadItems(): void {
    this.billService.getItems().subscribe({
      next: (items) => {
        this.billItems = items;
        this.recomputeSummary();
      },
      error: () => console.warn('Could not load items.'),
    });
  }


  onAddItem(): void {
    if (this.billForm.invalid) {
      this.billForm.markAllAsTouched();
      this.formError = 'Please fill in all required fields correctly.';
      return;
    }

    this.isSubmitting = true;
    this.formError = '';
    this.formSuccess = '';

    const raw = this.billForm.getRawValue();
    const request = {
      item: raw.item,
      batch: raw.batch,
      standardCost: +raw.standardCost,
      standardPrice: +raw.standardPrice,
      qty: +raw.qty,
      freeQty: +raw.freeQty,
      discount: +raw.discount,
    };

    this.billService.addItem(request).subscribe({
      next: (newItem) => {
        this.isSubmitting = false;
        this.formSuccess = `"${newItem.item}" added successfully.`;
        this.billItems = [newItem, ...this.billItems];
        this.recomputeSummary();
        this.resetForm();
        setTimeout(() => (this.formSuccess = ''), 3000);
      },
      error: (err) => {
        this.isSubmitting = false;
        this.formError = err.error?.message || 'Failed to add item. Please try again.';
      },
    });
  }

  resetForm(): void {
    this.billForm.reset({
      item: '',
      batch: '',
      standardCost: 0,
      standardPrice: 0,
      margin: 0,
      qty: 1,
      freeQty: 0,
      discount: 0,
      totalCost: 0,
      totalSelling: 0,
    });
    this.displayTotalCost = 0;
    this.displayTotalSelling = 0;
    this.displayMargin = 0;
  }


  recomputeSummary(): void {
    const total = this.billItems.length;
    const totalQty = this.billItems.reduce((s, i) => s + i.qty, 0);
    const gross = this.billItems.reduce((s, i) => s + i.standardCost * i.qty, 0);
    const itemDiscount = this.billItems.reduce(
      (s, i) => s + (i.standardCost * i.qty - i.totalCost),
      0
    );
    const beforeTax = gross - itemDiscount;

    this.summary = {
      totalItems: total,
      totalQuantity: totalQty,
      grossTotal: +gross.toFixed(2),
      itemDiscount: +itemDiscount.toFixed(2),
      overallDiscount: 0,
      totalDiscounts: +itemDiscount.toFixed(2),
      totalBeforeTax: +beforeTax.toFixed(2),
      netTotal: +beforeTax.toFixed(2),
    };
  }


  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }


  trackById(_: number, item: PurchaseBillItem): number { return item.id; }

  formatCurrency(val: number): string {
    return val.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
  }
}

