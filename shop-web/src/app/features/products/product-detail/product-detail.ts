import { Component, inject, signal, computed } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { RatingModule } from 'primeng/rating';
import { InputNumberModule } from 'primeng/inputnumber';
import { ProductDetail as ProductDetailModel } from '../../../core/models';
import { ProductService } from '../../../core/product';
import { CartService } from '../../../core/cart';

@Component({
  standalone: true,
  selector: 'app-product-detail',
  imports: [
    CommonModule,
    RouterLink,
    FormsModule,
    ButtonModule,
    TagModule,
    RatingModule,
    InputNumberModule,
  ],
  templateUrl: './product-detail.html',
  styleUrls: ['./product-detail.scss'],
})
export class ProductDetail {
  private route = inject(ActivatedRoute);
  private svc = inject(ProductService);
  private cart = inject(CartService);

  p?: ProductDetailModel;
  qty = 1;
  loading = signal(true);
  error = signal<string | null>(null);
  gallery = signal<string[]>([]);
  activeImage = signal(0);
  readonly fallbackImage = 'https://via.placeholder.com/800x1000?text=Image+coming+soon';
  currentImage = computed(() => {
    const images = this.gallery();
    const index = this.activeImage();
    return images[index] ?? this.fallbackImage;
  });

  constructor() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.svc.byId(id).subscribe({
      next: (product) => {
        this.p = product;
        const imgs = [...(product.images ?? [])];
        if (!imgs.length && product.thumbnail) imgs.push(product.thumbnail);
        if (!imgs.length) imgs.push(this.fallbackImage);
        this.gallery.set(imgs);
        this.activeImage.set(0);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Product not found.');
        this.loading.set(false);
      },
    });
  }

  add() {
    if (!this.p) return;
    const max = this.p.stock ?? 1;
    const q = Math.max(1, Math.min(this.qty, max));
    this.cart.add(this.p.id, q);
  }

  selectImage(index: number) {
    this.activeImage.set(index);
  }

  priceAfterDiscount() {
    if (!this.p) return 0;
    const discount = this.p.discountPercentage ?? 0;
    return discount ? (this.p.price * (100 - discount)) / 100 : this.p.price;
  }

  availabilityBadge() {
    if (!this.p) return '';
    if (this.p.stock <= 0) return 'Out of stock';
    if (this.p.stock < 5) return 'Low stock';
    return this.p.availabilityStatus ?? 'In stock';
  }

  highlights() {
    if (!this.p) return [];
    const items: string[] = [];
    if (this.p.warrantyInformation) items.push(`Warranty: ${this.p.warrantyInformation}`);
    if (this.p.shippingInformation) items.push(`Ships: ${this.p.shippingInformation}`);
    if (this.p.returnPolicy) items.push(`Returns: ${this.p.returnPolicy}`);
    if (this.p.minimumOrderQuantity) items.push(`Minimum order: ${this.p.minimumOrderQuantity}`);
    if (this.p.availabilityStatus) items.push(`Status: ${this.p.availabilityStatus}`);
    return items;
  }

  specEntries() {
    if (!this.p) return [];
    const entries: { label: string; value: string }[] = [];
    if (this.p.brand) entries.push({ label: 'Brand', value: this.p.brand });
    if (this.p.category) entries.push({ label: 'Category', value: this.p.category });
    if (this.p.sku) entries.push({ label: 'SKU', value: this.p.sku });
    entries.push({ label: 'Rating', value: `${this.p.rating.toFixed(1)} / 5` });
    entries.push({ label: 'Stock', value: `${this.p.stock} units` });
    return entries;
  }

  dimensions() {
    return this.p?.dimensions ?? null;
  }
}
