import { Component, inject } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { API_BASE_URL } from '../api.config';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, RouterModule, CommonModule, HttpClientModule],
  templateUrl: './login.html',
  styleUrls: ['./login.css']
})
export class Login {
  errorMsg = '';
  successMsg = '';

  private fb = inject(FormBuilder);
  private http = inject(HttpClient);
  private router = inject(Router);

  loginForm = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]],
  });

  loginUser() {
    this.errorMsg = '';
    this.successMsg = '';

    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      this.errorMsg = 'Please enter a valid email and password.';
      return;
    }

    // 从表单中获取凭证
    const credentials = this.loginForm.value;

    // 发送 POST 请求到后端登录 API
    this.http.post(`${API_BASE_URL}/users/login`, credentials)
      .subscribe({
        next: (response: any) => {
          // 1. 登录成功，后端返回了 token
          console.log('Login successful, token received:', response.token);

          // 2. 将 token 存储到 localStorage
          localStorage.setItem('authToken', response.token);

          // 3. 显示成功消息并重置表单
          this.successMsg = 'Login successful! Redirecting...';
          this.loginForm.reset();

          // 4. 1.5秒后跳转到首页
          setTimeout(() => this.router.navigate(['/']), 1500);
        },
        error: (error) => {
          // 登录失败，显示后端返回的错误信息或通用错误信息
          this.errorMsg = error.error?.message || error.error || 'Login failed. Please check your credentials.';
          console.error('Login failed', error);
        }
      });
  }

  // Helper function to check for invalid fields in the template
  isInvalid(fieldName: string): boolean {
    const control = this.loginForm.get(fieldName);
    return !!(control && control.invalid && (control.dirty || control.touched));
  }
}
