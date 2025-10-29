import { Component, inject, signal, OnInit, OnDestroy } from '@angular/core';
import { Router, RouterModule, NavigationEnd } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { CartService } from './cart/cart';
import { Subscription, filter } from 'rxjs';
import { SideCart } from './side-cart/side-cart'; // 导入 SideCart 组件

@Component({
  selector: 'app-root',
  standalone: true,
  // 在 imports 数组中加入 SideCart
  imports: [RouterModule, FormsModule, CommonModule, SideCart],
  templateUrl: './app.html',
  styleUrls: ['./app.css']
})
export class App implements OnInit, OnDestroy {
  title = signal('EasyStore');
  private router = inject(Router);
  cartService = inject(CartService);
  cartItemCount = this.cartService.cartItemCount;

  searchTerm = '';
  loggedInUser = signal<string | null>(null); // 用于存储登录用户名
  private routerSubscription: Subscription | undefined;

  ngOnInit(): void {
    // 1. 组件初始化时，调用服务获取购物车数量
    this.cartService.fetchCartCount();
    // 2. 检查登录状态
    this.checkLoginStatus();

    // 3. 订阅路由事件，在每次导航结束后检查登录状态（例如登录/注册成功后）
    this.routerSubscription = this.router.events.pipe(
      filter(event => event instanceof NavigationEnd)
    ).subscribe(() => {
      this.checkLoginStatus();
    });
  }

  ngOnDestroy(): void {
    this.routerSubscription?.unsubscribe();
  }

  // 检查用户登录状态并获取用户名
  checkLoginStatus(): void {
    const token = localStorage.getItem('authToken');
    if (token) {
      try {
        // JWT token 格式通常是 header.payload.signature
        // payload 部分是 base64 编码的 JSON
        const payloadBase64 = token.split('.')[1];
        const decodedPayload = JSON.parse(atob(payloadBase64));
        // 假设用户名存储在 'unique_name' 或 'sub' 字段中
        this.loggedInUser.set(decodedPayload.unique_name || decodedPayload.sub || 'User');
      } catch (e) {
        console.error('Error decoding auth token:', e);
        this.loggedInUser.set(null);
        localStorage.removeItem('authToken'); // 移除无效 token
      }
    } else {
      this.loggedInUser.set(null);
    }
  }

  onSearch(): void {
    if (this.searchTerm.trim()) {
      this.router.navigate(['/search'], { queryParams: { term: this.searchTerm.trim() } });
    }
  }

  logout(): void {
    localStorage.removeItem('authToken');
    this.loggedInUser.set(null);
    this.router.navigate(['/login']); // 退出后跳转到登录页
  }
}
