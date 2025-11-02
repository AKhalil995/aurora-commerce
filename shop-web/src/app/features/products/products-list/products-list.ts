import { Component, computed, effect, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ProductService } from '../../../core/product';
import { CartService } from '../../../core/cart';
import { ProductSummary, SortKey } from '../../../core/models';
import { ProductCard } from '../product-card/product-card';
import { SelectButtonModule } from 'primeng/selectbutton';
import { SkeletonModule } from 'primeng/skeleton';
import { PaginatorModule } from 'primeng/paginator';
import { PaginatorState } from 'primeng/paginator';
import { SliderModule } from 'primeng/slider';
import { CheckboxModule } from 'primeng/checkbox';
import { RatingModule } from 'primeng/rating';
import { ButtonModule } from 'primeng/button';

@Component({
  standalone: true,
  selector: 'app-products-list',
  imports: [
    CommonModule,
    FormsModule,
    ProductCard,
    SelectButtonModule,
    SkeletonModule,
    PaginatorModule,
    SliderModule,
    CheckboxModule,
    RatingModule,
    ButtonModule,
  ],
  templateUrl: './products-list.html',
  styleUrls: ['./products-list.scss'],
})
export class ProductsList {
  svc = inject(ProductService);
  private cart = inject(CartService);

  addToCart = (id: number) => this.cart.add(id, 1);

  private priceModel: number[] = [];
  ratingModel = signal(0);
  stockOnly = signal(false);

  readonly sortOptions: { label: string; value: SortKey }[] = [
    { label: 'Relevance', value: 'relevance' },
    { label: 'Price: Low → High', value: 'priceAsc' },
    { label: 'Price: High → Low', value: 'priceDesc' },
    { label: 'Rating', value: 'ratingDesc' },
    { label: 'Newest', value: 'newest' },
  ];

  readonly brands = computed(() => this.svc.meta()?.brands ?? []);
  readonly currentBrand = computed(() => this.svc.filters().brand ?? 'all');
  readonly meta = computed(() => this.svc.meta());
  readonly pageCount = computed(() => this.visibleItems().length);
  readonly startIndex = computed(() => {
    if (!this.pageCount()) return 0;
    return (this.svc.page() - 1) * this.svc.pageSize() + 1;
  });
  readonly endIndex = computed(() => {
    if (!this.pageCount()) return 0;
    return this.startIndex() + this.pageCount() - 1;
  });
  readonly visibleItems = computed(() => {
    const items = this.svc.items();
    return this.stockOnly() ? items.filter((p) => p.stock > 0) : items;
  });

  constructor() {
    effect(
      () => {
        const meta = this.meta();
        if (!meta) return;
        if (this.priceModel.length === 0) {
          this.priceModel = [meta.minPrice, meta.maxPrice];
        }
      },
      { allowSignalWrites: true }
    );
  }

  onSortChange(sort: SortKey) {
    this.svc.setSort(sort);
  }

  onBrandChange(brand: string) {
    this.svc.setBrand(brand === 'all' ? undefined : brand);
  }

  onPageChange(e: PaginatorState) {
    if (typeof e.rows === 'number' && e.rows !== this.svc.pageSize()) {
      this.svc.setPageSize(e.rows);
    }
    if (typeof e.page === 'number' && e.page + 1 !== this.svc.page()) {
      this.svc.setPage(e.page + 1);
    }
  }

  onPriceChange(range: number[]) {
    if (!Array.isArray(range) || range.length !== 2) return;
    this.priceModel = [...range];
  }

  applyPriceFilter() {
    if (this.priceModel.length !== 2) return;
    const [min, max] = this.priceModel;
    this.svc.setPriceRange(min, max);
  }

  priceRangeValue(metaMin: number, metaMax: number) {
    if (this.priceModel.length !== 2) {
      return [metaMin, metaMax];
    }
    return this.priceModel;
  }

  onRatingSelect(value: number) {
    this.ratingModel.set(value);
    this.svc.setMinRating(value || undefined);
  }

  toggleStockOnly(state: boolean) {
    this.stockOnly.set(state);
  }

  resetFilters() {
    const meta = this.meta();
    this.svc.setBrand(undefined);
    this.svc.setSort('relevance');
    this.svc.setMinRating(undefined);
    this.stockOnly.set(false);
    this.ratingModel.set(0);

    if (meta) {
      this.priceModel = [meta.minPrice, meta.maxPrice];
      this.svc.setPriceRange(meta.minPrice, meta.maxPrice);
    }
  }

  trackById = (_: number, item: ProductSummary) => item.id;
}
