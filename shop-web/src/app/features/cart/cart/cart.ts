import { Component, inject, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms'; // ✅ needed for [(ngModel)]
import { CartService } from '../../../core/cart';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { InputNumberModule } from 'primeng/inputnumber';
import { RouterLink } from '@angular/router';

@Component({
  standalone: true,
  selector: 'app-cart',
  imports: [CommonModule, FormsModule, TableModule, ButtonModule, InputNumberModule, RouterLink],
  templateUrl: './cart.html',
  styleUrls: ['./cart.scss'],
})
export class Cart {
  c = inject(CartService);
  items = computed(() => this.c.data().items);
  subtotal = computed(() => this.c.data().subtotal);
  isEmpty = computed(() => this.items().length === 0);
  shipping = computed(() => (this.subtotal() >= 100 ? 0 : 12));
  estimatedTotal = computed(() => this.subtotal() + this.shipping());

  remove = (id: number) => this.c.remove(id);
  clear = () => this.c.clear();

  // Use the InputNumber onInput event; it sends { value: number | null, originalEvent: Event }
  onQtyInput(productId: number, e: any) {
    const raw = typeof e?.value === 'number' ? e.value : Number(e?.value ?? e ?? 0);
    const qty = Math.max(0, Math.floor(raw || 0));
    this.c.update(productId, qty);
  }
}
