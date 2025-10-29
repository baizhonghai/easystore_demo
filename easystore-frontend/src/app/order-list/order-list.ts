import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { OrderDto } from '../order-detail/order-detail';
import { RouterModule } from '@angular/router';
import { API_BASE_URL } from '../api.config';

@Component({
  selector: 'app-order-list',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './order-list.html',
  styleUrls: ['./order-list.css']
})
export class OrderList implements OnInit {
  private http = inject(HttpClient);
  orders$: Observable<OrderDto[]> | undefined;

  ngOnInit(): void {
    // 调用后端接口获取所有订单
    this.orders$ = this.http.get<OrderDto[]>(`${API_BASE_URL}/orders`);
  }
}