import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { BackendSyncService } from './backend-sync.service';
import { finalize } from 'rxjs';

export const backendSyncInterceptor: HttpInterceptorFn = (req, next) => {
  const syncService = inject(BackendSyncService);
  
  // Start the sync indicator
  syncService.startRequest();

  return next(req).pipe(
    finalize(() => {
      // End the sync indicator automatically when the request finishes (success or error)
      syncService.endRequest();
    })
  );
};
