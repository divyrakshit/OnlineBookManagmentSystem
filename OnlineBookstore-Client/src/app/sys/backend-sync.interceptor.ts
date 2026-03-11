import { HttpInterceptorFn } from '@angular/common/http';

export const backendSyncInterceptor: HttpInterceptorFn = (req, next) => {
  return next(req);
};
