import { HttpInterceptorFn } from '@angular/common/http';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  // 从 localStorage 获取认证令牌
  const authToken = localStorage.getItem('authToken');

  // 如果令牌存在，则克隆请求并添加 Authorization 头
  if (authToken) {
    const authReq = req.clone({
      headers: req.headers.set('Authorization', `Bearer ${authToken}`)
    });
    return next(authReq);
  }

  // 如果没有令牌，则直接传递原始请求
  return next(req);
};