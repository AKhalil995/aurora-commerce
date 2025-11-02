import { Component, inject, computed, signal } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ProductService } from './core/product';
import { CartService } from './core/cart';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, FormsModule, CommonModule],
  templateUrl: './app.html',
  styleUrls: ['./app.scss'],
})
export class App {
  products = inject(ProductService);
  cart = inject(CartService);

  navLinks = [
    { label: 'Home', path: '/products' },
    { label: 'Cart', path: '/cart' },
    { label: 'Checkout', path: '/checkout' },
  ];

  featuredPills = signal(['Free shipping over $100', '24/7 support', 'Secure payments']);
  readonly currentYear = new Date().getFullYear();

  categories = computed(() => {
    const meta = this.products.meta();
    const cats = meta?.categories ?? [];
    return ['all', ...cats];
  });

  activeCategory = computed(() => this.products.filters().category ?? 'all');

  get query(): string {
    return this.products.searchTerm();
  }

  set query(value: string) {
    this.products.setSearch(value);
  }

  setCat(c: string) {
    this.products.setCategory(c);
  }

  resetSearch() {
    this.products.setSearch('');
  }
}
