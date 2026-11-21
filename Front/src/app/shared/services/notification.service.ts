import { Injectable, signal } from '@angular/core';

export type NotificationKind = 'success' | 'error';

export interface NotificationMessage {
  text: string;
  kind: NotificationKind;
}

@Injectable({ providedIn: 'root' })
export class NotificationService {
  readonly message = signal<NotificationMessage | null>(null);
  private timeoutId?: ReturnType<typeof setTimeout>;

  show(text: string, kind: NotificationKind = 'success'): void {
    clearTimeout(this.timeoutId);
    this.message.set({ text, kind });
    this.timeoutId = setTimeout(() => this.dismiss(), 4000);
  }

  dismiss(): void {
    clearTimeout(this.timeoutId);
    this.message.set(null);
  }
}
