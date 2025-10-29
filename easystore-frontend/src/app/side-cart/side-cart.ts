import { Component, inject, OnInit, effect, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CartService, CartItem } from '../cart/cart';
import { Observable, Subscription } from 'rxjs';
import { Router, RouterModule, NavigationEnd, IsActiveMatchOptions } from '@angular/router';

@Component({
  selector: 'app-side-cart',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './side-cart.html',
  styleUrls: ['./side-cart.css']
})
export class SideCart implements OnInit, OnDestroy {
  cartService = inject(CartService);
  private router = inject(Router);
  private routerSubscription: Subscription | undefined;

  constructor() {
    // 使用 effect 来响应 sideCartVisible 的变化
    effect(() => {
      if (this.cartService.sideCartVisible()) {
        this.cartItems$ = this.cartService.getCartItems();
      }
    });
  }

  cartItems$: Observable<CartItem[]> | undefined;
  ngOnInit(): void {
    // 订阅路由事件，以便在侧边栏打开时，导航到其他页面也能刷新内容
    this.routerSubscription = this.router.events.subscribe(event => {
      if (event instanceof NavigationEnd && this.cartService.sideCartVisible()) {
        this.cartItems$ = this.cartService.getCartItems();
      }
    });
  }

  ngOnDestroy(): void {
    this.routerSubscription?.unsubscribe();
  }

  closeSideCart(): void {
    this.cartService.closeSideCart();
  }

  // 导航到购物车页面
  goToCart(): void {
    this.router.navigate(['/cart']);
    this.closeSideCart();
  }

  // 导航到结算页面
  goToCheckout(): void {
    this.router.navigate(['/checkout']);
    this.closeSideCart();
  }

  // 模拟继续购物，实际是关闭侧边栏
  continueShopping(): void {
    this.closeSideCart();
  }

  // 数量变更和删除商品的方法可以复用 CartService 的
  // 但在迷你购物车中通常不直接提供这些复杂交互，而是引导用户去完整购物车页面
}