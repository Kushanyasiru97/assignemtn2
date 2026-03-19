import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { LocationDetail, PurchaseBillItemRequest, PurchaseBillItem, PurchaseBillSummary, CalculateResponse } from '../interfaces/interface';

@Injectable({ providedIn: 'root' })
export class LocationService {
  constructor(private http: HttpClient) {}

  getLocations(): Observable<LocationDetail[]> {
    return this.http.get<LocationDetail[]>(
      `${environment.apiUrl}/api/location`
    );
  }
}

@Injectable({ providedIn: 'root' })
export class PurchaseBillService {
  constructor(private http: HttpClient) {}

  addItem(request: PurchaseBillItemRequest): Observable<PurchaseBillItem> {
    return this.http.post<PurchaseBillItem>(
      `${environment.apiUrl}/api/purchasebill/add-item`,
      request
    );
  }

  getItems(): Observable<PurchaseBillItem[]> {
    return this.http.get<PurchaseBillItem[]>(
      `${environment.apiUrl}/api/purchasebill/items`
    );
  }

  getSummary(): Observable<PurchaseBillSummary> {
    return this.http.get<PurchaseBillSummary>(
      `${environment.apiUrl}/api/purchasebill/summary`
    );
  }

  calculate(request: PurchaseBillItemRequest): Observable<CalculateResponse> {
    return this.http.post<CalculateResponse>(
      `${environment.apiUrl}/api/purchasebill/calculate`,
      request
    );
  }
}
