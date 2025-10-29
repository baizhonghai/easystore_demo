import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Category } from '../category/category';
import { Banner } from '../banner/banner';
import { Recommendation } from '../recommendation/recommendation';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, Category, Banner, Recommendation], // 导入并使用 Category, Banner 和 Recommendation 组件
  templateUrl: './home.html',
  styleUrls: ['./home.css']
})
export class Home {
  welcomeMsg = 'Welcome to EasyStore!';
}
