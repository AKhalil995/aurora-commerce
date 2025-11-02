import { Component, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { CartService } from '../../../core/cart';

interface CheckoutFormModel {
  name: string;
  email: string;
  phone: string;
  address: string;
  city: string;
  state: string;
  zip: string;
  card: string;
  expiry: string;
  cvv: string;
  notes: string;
}

@Component({
  standalone: true,
  selector: 'app-checkout',
  imports: [CommonModule, FormsModule, RouterLink, ButtonModule, InputTextModule],
  templateUrl: './checkout.html',
  styleUrls: ['./checkout.scss'],
})
export class Checkout {
  private cart = inject(CartService);

  form: CheckoutFormModel = {
    name: '',
    email: '',
    phone: '',
    address: '',
    city: '',
    state: '',
    zip: '',
    card: '',
    expiry: '',
    cvv: '',
    notes: '',
  };

  shippingMethod = signal<'standard' | 'express'>('standard');
  paymentMethod = signal<'card' | 'paypal'>('card');

  orderPlaced = signal(false);
  orderNumber = signal('');
  showErrors = signal(false);
  confirmedTotal = signal(0);

  items = computed(() => this.cart.data().items);
  subtotal = computed(() => this.cart.data().subtotal);
  shipping = computed(() => {
    if (this.shippingMethod() === 'express') return 24;
    return this.subtotal() >= 100 ? 0 : 8;
  });
  total = computed(() => this.subtotal() + this.shipping());

  states = ['CA', 'NY', 'TX', 'FL', 'WA', 'CO', 'IL', 'AZ', 'NC', 'GA'];

  get shippingSelection() {
    return this.shippingMethod();
  }

  set shippingSelection(value: 'standard' | 'express') {
    this.shippingMethod.set(value);
  }

  get paymentSelection() {
    return this.paymentMethod();
  }

  set paymentSelection(value: 'card' | 'paypal') {
    this.paymentMethod.set(value);
  }

  placeOrder(formRef: NgForm) {
    this.showErrors.set(false);

    if (!formRef.valid || !this.isFormComplete()) {
      this.showErrors.set(true);
      return;
    }

    this.orderNumber.set(this.generateOrderNumber());
    this.confirmedTotal.set(this.total());
    this.orderPlaced.set(true);
    this.cart.clear();
  }

  estimatedDelivery() {
    return this.shippingMethod() === 'express' ? '2-3 business days' : '5-7 business days';
  }

  private isFormComplete() {
    const requiredKeys: (keyof CheckoutFormModel)[] = [
      'name',
      'email',
      'address',
      'city',
      'state',
      'zip',
    ];
    if (this.paymentMethod() === 'card') {
      requiredKeys.push('card', 'expiry', 'cvv');
    }
    return requiredKeys.every((key) => this.form[key]?.trim().length);
  }

  private generateOrderNumber() {
    const segment = Math.floor(Math.random() * 900000 + 100000);
    return `AO-${segment}`;
  }
}
