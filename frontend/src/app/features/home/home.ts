import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { UserResponse } from '../../core/models/auth.models';
import { Auth } from '../../core/services/auth';
import { getErrorMessage } from '../../core/utils/error-message';

@Component({
  imports: [RouterLink, DatePipe],
  selector: 'app-home',
  styleUrl: './home.css',
  templateUrl: './home.html',
})
export class Home {
  protected readonly auth = inject(Auth);
  protected readonly profile = signal<UserResponse | null>(null);
  protected readonly errorMessage = signal<string | null>(null);

  constructor() {
    if (this.auth.isLoggedIn()) {
      this.auth.me().subscribe({
        next: (result) => this.profile.set(result.response ?? null),
        error: (error: HttpErrorResponse) => this.errorMessage.set(getErrorMessage(error)),
      });
    }
  }
}
