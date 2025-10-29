import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { API_BASE_URL } from '../api.config';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, HttpClientModule],
  templateUrl: './register.html',
  styleUrls: ['./register.css']
})
export class Register {
  private fb = inject(FormBuilder);
  private http = inject(HttpClient);

  errorMsg = '';
  successMsg = '';

  // ✅ 定义响应式表单
  registerForm = this.fb.group({
    username: ['', [Validators.required, Validators.minLength(3)]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]],
    confirmPassword: ['', Validators.required]
  });

  // 🚀 提交注册表单
  registerUser() {
    this.errorMsg = '';
    this.successMsg = '';

    if (this.registerForm.invalid) {
      this.errorMsg = '请完整填写表单';
      this.registerForm.markAllAsTouched(); // 触发错误显示
      return;
    }

    const { username, email, password, confirmPassword } = this.registerForm.value;

    if (password !== confirmPassword) {
      this.errorMsg = '两次输入的密码不一致';
      return;
    }

    const userData = { username, email, password };

    console.log('Sending registration data:', userData);

    this.http.post(`${API_BASE_URL}/users/register`, userData).subscribe({
      next: (response: any) => {
        this.successMsg = `用户 "${username}" 注册成功！`;
        console.log('Registration success', response);
        this.registerForm.reset();
      },
      error: (error) => {
        this.errorMsg = error.error?.message || '注册失败，请稍后再试。';
        console.error('Registration failed', error);
      }
    });
  }

  // ✅ 辅助方法：检查字段是否无效
  isInvalid(field: string): boolean {
    const control = this.registerForm.get(field);
    return !!(control && control.invalid && (control.dirty || control.touched));
  }
}
