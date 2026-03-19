// ─── Auth ─────────────────────────────────────────────────────────────────────

export interface LoginRequest {
  email: string;
  password: string;
}

export interface UserLocation {
  location_Code: string;
  location_Name: string;
}

export interface LoginResponse {
  success: boolean;
  message: string;
  user_Locations?: UserLocation[];
}

// ─── Location ─────────────────────────────────────────────────────────────────

export interface LocationDetail {
  id: number;
  location_Code: string;
  location_Name: string;
}

// ─── Purchase Bill ─────────────────────────────────────────────────────────────

export interface PurchaseBillItemRequest {
  item: string;
  batch: string;
  standardCost: number;
  standardPrice: number;
  margin?: number;
  qty: number;
  freeQty: number;
  discount: number;
}

export interface PurchaseBillItem {
  id: number;
  item: string;
  batch: string;
  standardCost: number;
  standardPrice: number;
  margin: number;
  qty: number;
  freeQty: number;
  discount: number;
  totalCost: number;
  totalSelling: number;
  createdAt: string;
}

export interface PurchaseBillSummary {
  totalItems: number;
  totalQuantity: number;
  grossTotal: number;
  itemDiscount: number;
  overallDiscount: number;
  totalDiscounts: number;
  totalBeforeTax: number;
  netTotal: number;
}

export interface CalculateResponse {
  totalCost: number;
  totalSelling: number;
  margin: number;
}
