import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { Observable, switchMap, map, of, shareReplay } from 'rxjs';
import { Product } from '../recommendation/recommendation';
import { API_BASE_URL } from '../api.config';

@Component({
  selector: 'app-search',
  standalone: true,
  imports: [CommonModule, HttpClientModule, RouterModule],
  templateUrl: './search.html',
  styleUrl: './search.css'
})
export class Search implements OnInit {
  private route = inject(ActivatedRoute);
  private http = inject(HttpClient);

  searchTitle$: Observable<string> = of('Search Results');
  products$: Observable<Product[]> = of([]);

  ngOnInit(): void {
    // 1. 创建一个共享的、可被多次订阅的路由参数流
    const params$ = this.route.queryParamMap.pipe(shareReplay(1));

    // 2. 从参数流派生出 searchTitle$
    this.searchTitle$ = params$.pipe(
      map(params => {
        const term = params.get('term');
        if (term) {
          return `Search Results for "${term}"`;
        }
        // 未来可以根据 categoryId 从API获取分类名
        if (params.get('categoryId')) {
          return `Products in Category`;
        }
        return 'All Products';
      })
    );

    // 3. 从参数流派生出 products$
    this.products$ = params$.pipe(
      switchMap(params => {
        const term = params.get('term');
        const categoryId = params.get('categoryId');
        const baseUrl = `${API_BASE_URL}/products`;
        const queryParams: string[] = [];

        if (term) {
          queryParams.push(`searchTerm=${encodeURIComponent(term)}`);
        }
        if (categoryId) {
          queryParams.push(`categoryId=${encodeURIComponent(categoryId)}`);
        }

        const apiUrl = queryParams.length > 0 ? `${baseUrl}?${queryParams.join('&')}` : baseUrl;

        return this.http.get<Product[]>(apiUrl);
      })
    );
  }
}