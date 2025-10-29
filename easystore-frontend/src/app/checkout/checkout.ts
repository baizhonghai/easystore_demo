import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { OrderService, CreateOrderDto, CreateOrderResponse } from '../order-detail/order-detail';
import { Router } from '@angular/router';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './checkout.html',
  styleUrls: ['./checkout.css']
})
export class Checkout {
  private fb = inject(FormBuilder);
  private orderService = inject(OrderService);
  private router = inject(Router);

  checkoutForm = this.fb.group({
    receiver: ['', [Validators.required, Validators.maxLength(100)]],
    phone: ['', [Validators.required, Validators.maxLength(50)]],
    shippingAddress: ['', [Validators.required, Validators.maxLength(255)]],
    paymentMethod: ['Credit Card'] // Default value
  });

  isSubmitting = false;
  errorMessage: string | null = null;

  onSubmit(): void {
    if (this.checkoutForm.invalid || this.isSubmitting) {
      return;
    }

    this.isSubmitting = true;
    this.errorMessage = null;
    const orderDto: CreateOrderDto = this.checkoutForm.value as CreateOrderDto;

    this.orderService.createOrder(orderDto).subscribe({
      next: (response: CreateOrderResponse) => {
        if (response.paymentUrl && response.order) {
          // 解析后端返回的URL以提取参数
          const url = new URL(response.paymentUrl);
          const params = {
            orderId: url.searchParams.get('orderId'),
            totalPrice: url.searchParams.get('totalPrice'),
            successUrl: url.searchParams.get('successUrl')
          };
          // 跳转到我们自己的模拟支付页面，并带上参数
          this.router.navigate(['/mock-payment'], { queryParams: params });
        } else {
          // 如果没有支付信息，直接跳转到订单详情
          this.router.navigate(['/orders', response.order.id]);
        }
      },
      error: (err) => {
        console.error('Failed to create order', err);
        this.errorMessage = '创建订单失败，请检查您的信息或稍后重试。';
        this.isSubmitting = false;
      }
    });
  }
}