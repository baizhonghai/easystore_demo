import { Component, Injectable, signal, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { tap, catchError, of, Observable, throwError, map, switchMap } from 'rxjs';
import { Product } from '../recommendation/recommendation';
import { RouterModule } from '@angular/router';
import { API_BASE_URL } from '../api.config';

interface CartCountResponse {
  count: number;
}

interface CartDto {
  items: CartItem[];
  grandTotal: number;
}

// 更新 CartItem 接口以匹配后端 DTO
export interface CartItem {
  id: number;
  name: string;
  price: number; // 将使用 currentPrice
  imageUrl: string;
  quantity: number;
}

// 1. 创建一个真正的 CartService
@Injectable({
  providedIn: 'root'
})
export class CartService {
  private http = inject(HttpClient);

  // 使用 signal 来存储购物车商品数量，初始值为 0
  readonly cartItemCount = signal(0);
  readonly grandTotal = signal(0);
  readonly sideCartVisible = signal(false); // 控制迷你购物车显示状态

  // 从后端获取购物车商品数量
  fetchCartCount() {
    // 如果用户未登录，则不发送请求，直接将数量设置为0
    if (!localStorage.getItem('authToken')) {
      this.cartItemCount.set(0);
      return;
    }

    this.http.get<CartCountResponse>(`${API_BASE_URL}/cart/count`).pipe(
      tap(response => {
        this.cartItemCount.set(response.count); // 更新 signal 的值
      }),
      catchError(error => {
        console.error('Failed to fetch cart count', error);
        this.cartItemCount.set(0); // 如果出错，将数量重置为 0
        return of(null);
      })
    ).subscribe();
  }

  // 添加商品到购物车
  addToCart(productId: number, quantity: number): Observable<any> {
    // 如果用户未登录，则不发送请求
    if (!localStorage.getItem('authToken')) {
      return throwError(() => new Error('User not logged in.'));
    }

    const addToCartDto = { productId, quantity };
    return this.http.post(`${API_BASE_URL}/cart/items`, addToCartDto).pipe(
      tap(() => {
        // 添加成功后，重新获取购物车数量以更新UI
        this.fetchCartCount();
      }),
      catchError(error => {
        console.error('Failed to add item to cart', error);
        return throwError(() => new Error('Could not add item to cart.'));
      })
    );
  }

  // 更新购物车中的商品数量
  updateCartItem(productId: number, quantity: number): Observable<any> {
    // 如果用户未登录，则不发送请求
    if (!localStorage.getItem('authToken')) {
      return throwError(() => new Error('User not logged in.'));
    }

    const updateCartItemDto = { quantity };
    return this.http.put(`${API_BASE_URL}/cart/items/${productId}`, updateCartItemDto).pipe(
      tap(() => {
        // 数量更新成功后，刷新购物车数量
        this.fetchCartCount();
      }),
      catchError(error => {
        console.error('Failed to update cart item quantity', error);
        // 让错误继续传播，以便组件可以处理它
        return throwError(() => new Error('Could not update cart item quantity.'));
      })
    );
  }

  // 从购物车中删除商品
  removeCartItem(productId: number): Observable<any> {
    // 如果用户未登录，则不发送请求
    if (!localStorage.getItem('authToken')) {
      return throwError(() => new Error('User not logged in.'));
    }

    return this.http.delete(`${API_BASE_URL}/cart/items/${productId}`).pipe(
      tap(() => {
        // 删除成功后，刷新购物车数量
        this.fetchCartCount();
      }),
      catchError(error => {
        console.error('Failed to remove cart item', error);
        // 让错误继续传播，以便组件可以处理它
        return throwError(() => new Error('Could not remove cart item.'));
      })
    );
  }

  // 切换迷你购物车的显示状态
  toggleSideCart(): void {
    this.sideCartVisible.update(val => !val);
  }
  openSideCart(): void {
    this.sideCartVisible.set(true);
  }
  closeSideCart(): void {
    this.sideCartVisible.set(false);
  }

  // 获取购物车商品列表
  getCartItems(): Observable<CartItem[]> {
    // 如果用户未登录，则不发送请求，并返回一个空的购物车
    if (!localStorage.getItem('authToken')) {
      this.grandTotal.set(0);
      this.cartItemCount.set(0);
      return of([]);
    }

    return this.http.get<CartDto>(`${API_BASE_URL}/cart`).pipe(
      tap(cart => {
        this.grandTotal.set(cart.grandTotal);
      }),
      // 解析后端返回的数据
      map(cart => cart.items.map((item: any) => ({
        id: item.productId,
        name: item.productName,
        price: item.currentPrice, // 使用 currentPrice 作为显示价格
        quantity: item.quantity,
        // 同样，我们用 picsum.photos 来显示图片
        imageUrl: `https://picsum.photos/seed/${item.productId}/200/200`
      })))
    );
  }
}

// 2. Cart 组件保持纯粹，只负责 UI
@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './cart.html',
  styleUrl: './cart.css'
})
export class Cart implements OnInit {
  cartService = inject(CartService);
  cartItems$: Observable<CartItem[]> | undefined;

  ngOnInit(): void {
    this.cartItems$ = this.cartService.getCartItems();
  }

  onQuantityChange(productId: number, event: Event): void {
    const input = event.target as HTMLInputElement;
    const quantity = parseInt(input.value, 10);

    if (!isNaN(quantity) && quantity > 0 && quantity <= 100) {
      // 调用 service 更新数量，成功后再重新获取整个购物车列表以刷新总价等信息
      this.cartItems$ = this.cartService.updateCartItem(productId, quantity).pipe(
        // 使用 switchMap 来在更新成功后切换到获取新列表的 Observable
        switchMap(() => this.cartService.getCartItems())
      );
    }
  }

  onRemoveItem(productId: number): void {
    this.cartItems$ = this.cartService.removeCartItem(productId).pipe(
      // 使用 switchMap 在删除成功后切换到获取新列表的 Observable
      switchMap(() => this.cartService.getCartItems())
    );
  }
}