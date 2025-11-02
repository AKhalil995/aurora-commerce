export interface Dimensions {
  width: number;
  height: number;
  depth: number;
}

export interface Review {
  rating: number;
  comment: string;
  date: string;
  reviewerName: string;
  reviewerEmail: string;
}

export type Category = 'beauty' | 'fragrances' | 'furniture' | 'groceries' | string;
export type SortKey = 'relevance' | 'priceAsc' | 'priceDesc' | 'ratingDesc' | 'newest';

export interface ProductSummary {
  id: number;
  title: string;
  category?: Category | null;
  brand?: string | null;
  price: number;
  rating: number;
  discountPercentage?: number | null;
  stock: number;
  thumbnail?: string | null;
}

export interface ProductDetail extends ProductSummary {
  description: string;
  sku?: string | null;
  availabilityStatus?: string | null;
  warrantyInformation?: string | null;
  shippingInformation?: string | null;
  returnPolicy?: string | null;
  minimumOrderQuantity?: number | null;
  dimensions?: Dimensions | null;
  images: string[];
  reviews: Review[];
}

export interface CartLine {
  productId: number;
  title: string;
  quantity: number;
  unitPrice: number;
  lineTotal: number;
  thumbnail: string;
}

export interface CartDto {
  id: number;
  items: CartLine[];
  subtotal: number;
}

// For paged API responses
export interface Paged<T> {
  items: T[];
  total: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasPrevious: boolean;
  hasNext: boolean;
}

export interface ProductMeta {
  categories: string[];
  brands: string[];
  minPrice: number;
  maxPrice: number;
  minRating: number;
  maxRating: number;
}

export interface ProductFilters {
  search?: string;
  category?: string;
  brand?: string;
  minPrice?: number;
  maxPrice?: number;
  minRating?: number;
  sort?: SortKey | null;
  page: number;
  pageSize: number;
}
