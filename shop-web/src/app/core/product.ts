import { Injectable, computed, effect, inject, signal } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import {
  ProductSummary,
  ProductDetail,
  ProductMeta,
  Review,
  Paged,
  ProductFilters,
  SortKey,
} from './models';
import { API_BASE } from './api';
import { Subscription } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class ProductService {
  private http = inject(HttpClient);
  private apiBase = inject(API_BASE);
  private base = `${this.apiBase}/products`;
  private metaUrl = `${this.base}/meta`;

  private debounce?: ReturnType<typeof setTimeout>;
  private listSub?: Subscription;

  private readonly state = signal<ProductFilters>({
    page: 1,
    pageSize: 12,
    sort: 'relevance',
  });

  readonly filters = computed(() => this.state());
  readonly page = computed(() => this.state().page);
  readonly pageSize = computed(() => this.state().pageSize);
  readonly sort = computed<SortKey>(() => this.state().sort ?? 'relevance');

  readonly searchTerm = signal('');
  readonly items = signal<ProductSummary[]>([]);
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);
  readonly total = signal(0);
  readonly totalPages = signal(1);
  readonly hasPrevious = signal(false);
  readonly hasNext = signal(false);
  readonly meta = signal<ProductMeta | null>(null);

  constructor() {
    this.loadMeta();

    effect(() => {
      const term = this.searchTerm().trim();
      clearTimeout(this.debounce);
      this.debounce = setTimeout(() => {
        const normalized = term.length ? term : undefined;
        if (this.state().search === normalized) return;
        this.updateFilters({ search: normalized });
      }, 300);
    });

    effect(() => {
      const filters = this.state();
      this.fetchList(filters);
    });
  }

  private loadMeta() {
    this.http.get<ProductMeta>(this.metaUrl).subscribe({
      next: (meta) => this.meta.set(meta),
      error: () => this.meta.set(null),
    });
  }

  private fetchList(filters: ProductFilters) {
    this.loading.set(true);
    this.error.set(null);

    const params = this.buildParams(filters);

    this.listSub?.unsubscribe();
    this.listSub = this.http.get<Paged<ProductSummary>>(this.base, { params }).subscribe({
      next: (res) => {
        this.items.set(res.items);
        this.total.set(res.total);
        this.totalPages.set(res.totalPages ?? Math.max(1, Math.ceil(res.total / res.pageSize)));
        this.hasPrevious.set(res.hasPrevious ?? res.page > 1);
        this.hasNext.set(
          res.hasNext ?? res.page < (res.totalPages ?? Math.max(1, Math.ceil(res.total / res.pageSize)))
        );
      },
      error: (err) => {
        const message =
          err?.error?.title ?? err?.message ?? 'Failed to load products. Please try again later.';
        this.error.set(message);
        this.items.set([]);
        this.total.set(0);
        this.totalPages.set(1);
        this.hasPrevious.set(false);
        this.hasNext.set(false);
        this.loading.set(false);
        this.listSub = undefined;
      },
      complete: () => {
        this.loading.set(false);
        this.listSub = undefined;
      },
    });
  }

  private buildParams(filters: ProductFilters) {
    let params = new HttpParams()
      .set('page', Math.max(1, filters.page).toString())
      .set('pageSize', Math.max(1, Math.min(100, filters.pageSize)).toString());

    if (filters.search) params = params.set('search', filters.search);
    if (filters.category) params = params.set('category', filters.category);
    if (filters.brand) params = params.set('brand', filters.brand);
    if (typeof filters.minPrice === 'number') params = params.set('minPrice', filters.minPrice.toString());
    if (typeof filters.maxPrice === 'number') params = params.set('maxPrice', filters.maxPrice.toString());
    if (typeof filters.minRating === 'number')
      params = params.set('minRating', filters.minRating.toString());
    if (filters.sort && filters.sort !== 'relevance')
      params = params.set('sort', filters.sort.toLowerCase());

    return params;
  }

  private updateFilters(partial: Partial<ProductFilters>, resetPage = true) {
    this.state.update((current) => {
      const next: ProductFilters = {
        ...current,
        ...partial,
      };

      if (resetPage) next.page = 1;

      next.page = Math.max(1, next.page || 1);
      next.pageSize = Math.max(1, Math.min(100, next.pageSize || 12));
      next.search = next.search?.trim() || undefined;
      next.category = next.category?.trim() || undefined;
      next.brand = next.brand?.trim() || undefined;
      next.sort = next.sort ?? 'relevance';

      return next;
    });
  }

  setSearch(term: string) {
    this.searchTerm.set(term);
  }

  setCategory(category: string) {
    const value = category === 'all' ? undefined : category;
    this.updateFilters({ category: value }, true);
  }

  setBrand(brand?: string | null) {
    this.updateFilters({ brand: brand ?? undefined }, true);
  }

  setPriceRange(min?: number | null, max?: number | null) {
    this.updateFilters(
      {
        minPrice: typeof min === 'number' ? min : undefined,
        maxPrice: typeof max === 'number' ? max : undefined,
      },
      true
    );
  }

  setMinRating(min?: number | null) {
    this.updateFilters({ minRating: typeof min === 'number' ? min : undefined }, true);
  }

  setSort(sort: SortKey) {
    if (this.state().sort === sort) return;
    this.updateFilters({ sort }, true);
  }

  setPage(page: number) {
    this.updateFilters({ page: Math.max(1, Math.floor(page || 1)) }, false);
  }

  setPageSize(size: number) {
    this.updateFilters({ pageSize: Math.max(1, Math.min(100, Math.floor(size || 12))) }, true);
  }

  refresh() {
    this.fetchList(this.state());
  }

  byId(id: number) {
    return this.http.get<ProductDetail>(`${this.base}/${id}`);
  }

  create(payload: Partial<ProductDetail>) {
    return this.http.post<ProductDetail>(this.base, payload);
  }

  update(id: number, payload: Partial<ProductDetail>) {
    return this.http.put<ProductDetail>(`${this.base}/${id}`, payload);
  }

  remove(id: number) {
    return this.http.delete<void>(`${this.base}/${id}`);
  }

  addStock(id: number, amount: number) {
    return this.http.post<{ id: number; stock: number }>(`${this.base}/${id}/add-stock`, { amount });
  }

  addReview(id: number, review: Review) {
    return this.http.post<Review>(`${this.base}/${id}/reviews`, review);
  }
}
