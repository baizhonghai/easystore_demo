import { Component, Injectable, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Observable, tap, catchError, throwError, map } from 'rxjs';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { CartService } from '../cart/cart';
import { API_BASE_URL } from '../api.config';

// 定义订单项接口，匹配后端的 OrderItemDto
export interface OrderItemDto {
  productId: number;
  productName: string;
  priceSnapshot: number; // 加入购物车时的价格
  currentPrice: number; // 商品当前实时价格
  imageUrl: string; // 假设后端也会返回图片URL
  quantity: number;
}

// 定义订单详情接口，匹配后端的 OrderDto
export interface OrderDto {
  id: number;
  totalPrice: number;
  status: string;
  paymentMethod?: string;
  shippingAddress: string;
  receiver: string;
  phone: string;
  createdAt: string; // DateTime 通常序列化为 ISO 字符串
  items: OrderItemDto[];
}

// 更新 CreateOrderResponse 接口以匹配后端 CreateOrderResponseDto
export interface CreateOrderResponse {
  order: OrderDto;
  paymentUrl: string;
}
export interface CreateOrderDto {
  receiver: string;
  phone: string;
  shippingAddress: string;
  paymentMethod?: string;
}

@Injectable({
  providedIn: 'root'
})
export class OrderService {
  private http = inject(HttpClient);
  private router = inject(Router);
  private cartService = inject(CartService);

  createOrder(orderDto: CreateOrderDto): Observable<CreateOrderResponse> {
    // Assumes the backend creates an order from the user's current cart
    return this.http.post<CreateOrderResponse>(`${API_BASE_URL}/orders`, orderDto).pipe(
      tap((response) => {
        // 订单创建成功（无论是否需要支付），都应该清空购物车
        this.cartService.fetchCartCount();
      }),
      catchError(error => {
        console.error('Order creation failed in service', error);
        return throwError(() => new Error('Failed to create order.'));
      })
    );
  }

  getOrderById(id: number): Observable<OrderDto> {
    return this.http.get<OrderDto>(`${API_BASE_URL}/orders/${id}`).pipe(
      catchError(error => {
        console.error(`Failed to fetch order ${id}`, error);
        return throwError(() => new Error(`Could not fetch order ${id}.`));
      })
    );
  }
}

@Component({
  selector: 'app-order-detail',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './order-detail.html',
  styleUrl: './order-detail.css'
})
export class OrderDetail implements OnInit {
  private route = inject(ActivatedRoute);
  private orderService = inject(OrderService);

  order$: Observable<OrderDto> | undefined;
  errorMsg: string | null = null;

  ngOnInit(): void {
    const orderId = this.route.snapshot.paramMap.get('id');
    if (orderId) {
      this.order$ = this.orderService.getOrderById(+orderId).pipe(
        catchError(err => {
          this.errorMsg = 'Could not load order details. The order may not exist or you may not have permission to view it.';
          return throwError(() => err);
        })
      );
    } else {
      this.errorMsg = 'No order ID provided.';
    }
  }
}