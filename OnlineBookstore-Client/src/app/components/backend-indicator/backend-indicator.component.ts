import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BackendSyncService } from '../../services/backend-sync.service';

@Component({
  selector: 'app-backend-indicator',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="sync-indicator glass-panel" *ngIf="syncService.syncing$ | async">
      <div class="sync-spinner"></div>
      <span>Syncing with Backend API...</span>
    </div>
  `,
  styles: [`
    .sync-indicator {
      position: fixed;
      bottom: 20px;
      right: 20px;
      padding: 10px 20px;
      border-radius: 50px;
      display: flex;
      align-items: center;
      gap: 12px;
      z-index: 9999;
      background: rgba(var(--primary-rgb), 0.15);
      border: 1px solid rgba(var(--primary-rgb), 0.3);
      backdrop-filter: blur(12px);
      box-shadow: 0 8px 32px rgba(0, 0, 0, 0.1);
      color: var(--primary-color);
      font-weight: 500;
      animation: slideIn 0.3s ease-out;
    }
    
    .sync-spinner {
      width: 18px;
      height: 18px;
      border: 2px solid rgba(var(--primary-rgb), 0.3);
      border-top-color: var(--primary-color);
      border-radius: 50%;
      animation: spin 1s linear infinite;
    }

    @keyframes slideIn {
      from { transform: translateY(20px); opacity: 0; }
      to { transform: translateY(0); opacity: 1; }
    }
    
    @keyframes spin {
      to { transform: rotate(360deg); }
    }
  `]
})
export class BackendIndicatorComponent {
  syncService = inject(BackendSyncService);
}
