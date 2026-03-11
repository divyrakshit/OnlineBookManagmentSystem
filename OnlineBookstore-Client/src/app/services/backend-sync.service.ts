import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class BackendSyncService {
  private activeRequests = 0;
  private syncingSubject = new BehaviorSubject<boolean>(false);
  
  syncing$ = this.syncingSubject.asObservable();

  startRequest() {
    this.activeRequests++;
    this.syncingSubject.next(true);
  }

  endRequest() {
    this.activeRequests--;
    if (this.activeRequests <= 0) {
      this.activeRequests = 0;
      this.syncingSubject.next(false);
    }
  }
}
