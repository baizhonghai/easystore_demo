import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { RouterModule } from '@angular/router';
import { API_BASE_URL } from '../api.config';

// 为了更好的类型安全，我们定义一个接口来描述分类数据的结构
export interface CategoryData {
  id: number;
  name: string;
  children?: CategoryData[];
}

@Component({
  selector: 'app-category',
  standalone: true,
  imports: [CommonModule, HttpClientModule, RouterModule],
  templateUrl: './category.html',
  styleUrl: './category.css'
})
export class Category implements OnInit {
  // 注入 HttpClient
  private http = inject(HttpClient);

  // 用于存储从后端获取的分类数据
  categories: CategoryData[] = [];
  errorMsg: string = '';

  // 用于追踪当前悬停的分类
  hoveredCategory: CategoryData | null = null;

  ngOnInit(): void {
    // 组件初始化时，从后端获取分类数据
    this.http.get<CategoryData[]>(`${API_BASE_URL}/categories`).subscribe({
      next: (data) => this.categories = data,
      error: (error) => this.errorMsg = 'Failed to load categories.'
    });
  }

  onCategoryHover(category: CategoryData): void {
    this.hoveredCategory = category;
  }

  onMouseLeave(): void {
    this.hoveredCategory = null;
  }
}
