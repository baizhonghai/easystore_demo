import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-mock-payment',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './mock-payment.html',
  styleUrls: ['./mock-payment.css']
})
export class MockPayment implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private http = inject(HttpClient);

  orderId: string | null = null;
  totalPrice: string | null = null;
  private successUrl: string | null = null;

  isPaying = false;
  paymentError: string | null = null;

  ngOnInit(): void {
    this.route.queryParamMap.subscribe(params => {
      this.orderId = params.get('orderId');
      this.totalPrice = params.get('totalPrice');
      this.successUrl = params.get('successUrl');
    });
  }

  simulatePayment(): void {
    if (!this.successUrl || !this.orderId) {
      this.paymentError = 'Payment information is missing. Cannot proceed.';
      return;
    }

    this.isPaying = true;
    this.paymentError = null;

    const notificationDto = {
      orderId: parseInt(this.orderId, 10),
      success: true
    };

    // 调用后端的支付通知接口
    this.http.post(this.successUrl, notificationDto, { responseType: 'text' }).subscribe({
      next: () => {
        // 支付成功，跳转到订单详情页
        // The backend should have updated the order status to 'Paid'
        this.router.navigate(['/orders', this.orderId]);
      },
      error: (err) => {
        this.paymentError = 'Payment notification failed. Please try again.';
        this.isPaying = false;
        console.error('Payment simulation failed', err);
      }
    });
  }
}