import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { Observable, catchError, map, of } from 'rxjs';
import { RouterModule } from '@angular/router';
import { API_BASE_URL } from '../api.config';

// 定义商品数据接口
export interface Product {
  id: number;
  name: string;
  price: number;
  imageUrl: string;
}

// 定义推荐区块接口
export interface RecommendationSection {
  title: string;
  products: Product[];
}

@Component({
  selector: 'app-recommendation',
  standalone: true,
  imports: [CommonModule, HttpClientModule, RouterModule],
  templateUrl: './recommendation.html', // 模板文件保持不变
  styleUrls: ['./recommendation.css'],
})
export class Recommendation implements OnInit {
  private http = inject(HttpClient);

  // 使用 Observable 存储推荐数据，并初始化为 null
  recommendationSections$: Observable<RecommendationSection[] | null> = of(null);
  errorMsg: string | null = null; // 错误信息也初始化为 null

  ngOnInit(): void {
    this.recommendationSections$ = this.http.get<RecommendationSection[]>(`${API_BASE_URL}/home/recommendations`).pipe(
      map(data => data.map(section => ({
        ...section,
        products: section.products.map(product => ({
          ...product,
          imageUrl: `https://picsum.photos/seed/${product.id}/200/200`
        }))
      }))),
      catchError(error => {
        this.errorMsg = 'Failed to load recommendations.'; // 设置错误信息
        console.error('Failed to load recommendations', error);
        return of(null); // 返回一个包含 null 的 Observable，以便模板可以处理错误状态
      })
    );
  }
}