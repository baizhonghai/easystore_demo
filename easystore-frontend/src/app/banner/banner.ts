import { Component, OnInit, OnDestroy, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { RouterModule } from '@angular/router';
import { API_BASE_URL } from '../api.config';

// 定义 Banner 数据接口
export interface BannerData {
  id: number;
  imageUrl: string;
  link: string;
}

@Component({
  selector: 'app-banner',
  standalone: true,
  imports: [CommonModule, HttpClientModule, RouterModule],
  templateUrl: './banner.html',
  styleUrl: './banner.css'
})
export class Banner implements OnInit, OnDestroy {
  private http = inject(HttpClient);

  banners: BannerData[] = [];
  currentBannerIndex = 0;
  errorMsg = '';
  private intervalId: any;

  ngOnInit(): void {
    this.http.get<BannerData[]>(`${API_BASE_URL}/banners`).subscribe({
      next: (data) => {
        this.banners = data;
        if (this.banners.length > 1) {
          this.startSlideshow();
        }
      },
      error: (error) => {
        this.errorMsg = 'Failed to load banners.';
        console.error('Failed to load banners', error);
      },
    });
  }

  ngOnDestroy(): void {
    if (this.intervalId) {
      clearInterval(this.intervalId);
    }
  }

  startSlideshow(): void {
    // 修复 Bug：在设置新的定时器之前，先清除旧的，防止定时器叠加
    if (this.intervalId) {
      clearInterval(this.intervalId);
    }
    this.intervalId = setInterval(() => {
      this.currentBannerIndex = (this.currentBannerIndex + 1) % this.banners.length;
    }, 3000); // 调整速度：从 3000 (3秒) 改为 5000 (5秒)
  }

  goToSlide(index: number): void {
    this.currentBannerIndex = index;
    // 当用户点击时，重置自动播放的计时器
    if (this.banners.length > 1) {
      this.startSlideshow();
    }
  }
}
