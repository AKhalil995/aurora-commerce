import { Injectable, signal, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { CartDto } from './models';
import { API_BASE } from './api';

@Injectable({ providedIn: 'root' })
export class CartService {
  private http = inject(HttpClient);
  private apiBase = inject(API_BASE);
  private base = `${this.apiBase}/cart`;

  data = signal<CartDto>({ id: 0, items: [], subtotal: 0 });
  count = signal(0);

  constructor() {
    this.refresh();
  }

  private setData(d: CartDto) {
    this.data.set(d);
    this.count.set(d.items.reduce((sum, i) => sum + i.quantity, 0));
  }

  refresh() {
    this.http.get<CartDto>(this.base).subscribe((d) => this.setData(d));
  }

  add(productId: number, quantity = 1) {
    this.http
      .post<CartDto>(`${this.base}/items`, { productId, quantity })
      .subscribe((d) => this.setData(d));
  }

  // NEW: change quantity (0 removes)
  update(productId: number, quantity: number) {
    this.http
      .patch<CartDto>(`${this.base}/items/${productId}`, { quantity })
      .subscribe((d) => this.setData(d));
  }

  remove(productId: number) {
    this.http.delete<CartDto>(`${this.base}/items/${productId}`).subscribe((d) => this.setData(d));
  }

  clear() {
    this.http.post<CartDto>(`${this.base}/clear`, {}).subscribe((d) => this.setData(d));
  }
}
