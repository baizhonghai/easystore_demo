import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { switchMap } from 'rxjs/operators';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { Product } from '../recommendation/recommendation'; // 复用已有的 Product 接口
import { CartService } from '../cart/cart';
import { API_BASE_URL } from '../api.config';

@Component({
  selector: 'app-product-detail',
  standalone: true,
  imports: [CommonModule, HttpClientModule, RouterModule],
  templateUrl: './product-detail.html',
  styleUrl: './product-detail.css'
})
export class ProductDetail implements OnInit {
  private route = inject(ActivatedRoute);
  private http = inject(HttpClient);
  private cartService = inject(CartService);

  product: Product | null = null;
  errorMsg = '';
  addingToCart = false;
  addToCartSuccess = false;

  ngOnInit(): void {
    // 订阅路由参数的变化，而不是使用快照
    this.route.paramMap.pipe(
      switchMap(params => {
        const productId = params.get('id');
        if (!productId) {
          this.errorMsg = 'Product ID is missing.';
          return []; // or throwError
        }
        // 重置状态
        this.product = null;
        this.errorMsg = '';
        return this.http.get<Product>(`${API_BASE_URL}/products/${productId}`);
      })
    ).subscribe({
      next: (data) => {
        this.product = { ...data, imageUrl: `https://picsum.photos/seed/${data.id}/400/400` };
      },
      error: (error) => {
        this.errorMsg = 'Failed to load product details. The product may not exist.';
        console.error('Failed to load product details', error);
      }
    });
  }

  onAddToCart(): void {
    if (!this.product || this.addingToCart) return;

    this.addingToCart = true;
    this.addToCartSuccess = false;
    this.errorMsg = '';

    this.cartService.addToCart(this.product.id, 1).subscribe({
      next: () => {
        this.addingToCart = false;
        this.addToCartSuccess = true;
        this.cartService.openSideCart(); // 添加成功后打开迷你购物车
        // 2秒后重置成功状态
        setTimeout(() => this.addToCartSuccess = false, 2000);
      },
      error: (err) => {
        this.addingToCart = false;
        this.errorMsg = 'Failed to add product to cart. Please try again.';
      }
    });
  }
}
