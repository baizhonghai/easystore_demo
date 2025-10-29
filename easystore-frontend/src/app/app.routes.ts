import { Routes } from '@angular/router';
import { Register } from './register/register';
import { Login } from './login/login';
import { Home } from './home/home';
import { ProductDetail } from './product-detail/product-detail';
import { Search } from './search/search';
import { Cart } from './cart/cart';
import { Checkout } from './checkout/checkout';
import { OrderDetail } from './order-detail/order-detail';
import { OrderList } from './order-list/order-list';
import { MockPayment } from './mock-payment/mock-payment';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'register', component: Register },
  { path: 'login', component: Login },
  { path: 'products/:id', component: ProductDetail }, // 新增商品详情页路由
  { path: 'search', component: Search },
  { path: 'cart', component: Cart },
  { path: 'checkout', component: Checkout },
  { path: 'mock-payment', component: MockPayment },
  { path: 'orders', component: OrderList }, // 新增：订单列表页
  { path: 'orders/:id', component: OrderDetail }, // 订单详情页
  { path: '**', redirectTo: '' }  // 匹配未知路径跳回首页
];

/*
import { Routes } from '@angular/router';

export const routes: Routes = [];
*/
/*就我们写的这个是渲染，不是重定向,标记下，反正我现在也看不太懂
{ path: '', redirectTo: 'home', pathMatch: 'full' },
{ path: 'home', component: HomeComponent },
 */