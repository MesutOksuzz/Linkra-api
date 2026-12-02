import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { UserResponse } from '../../core/models/auth.models';
import { Auth } from '../../core/services/auth';
import { getErrorMessage } from '../../core/utils/error-message';

@Component({
  imports: [DatePipe],
  selector: 'app-profile',
  styleUrl: './profile.css',
  templateUrl: './profile.html',
})
export class Profile {
  private readonly auth = inject(Auth);

  protected readonly loading = signal(true);
  protected readonly profile = signal<UserResponse | null>(null);
  protected readonly errorMessage = signal<string | null>(null);

  constructor() {
    this.auth.me().subscribe({
      next: (result) => {
        this.profile.set(result.response ?? null);
        this.loading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage.set(getErrorMessage(error));
        this.loading.set(false);
      },
    });
  }
}
