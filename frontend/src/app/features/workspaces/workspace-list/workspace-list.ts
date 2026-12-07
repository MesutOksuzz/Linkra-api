import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { WorkspaceResponse } from '../../../core/models/workspace.models';
import { Workspaces } from '../../../core/services/workspaces';
import { RouterLink } from '@angular/router';
import { getErrorMessage } from '../../../core/utils/error-message';

@Component({
  imports: [DatePipe, ReactiveFormsModule,RouterLink],
  selector: 'app-workspace-list',
  styleUrl: './workspace-list.css',
  templateUrl: './workspace-list.html',
})
export class WorkspaceList {
  private readonly fb = inject(FormBuilder);
  private readonly workspaces = inject(Workspaces);

  protected readonly loading = signal(true);
  protected readonly items = signal<WorkspaceResponse[]>([]);
  protected readonly errorMessage = signal<string | null>(null);

  protected readonly saving = signal(false);
  protected readonly formError = signal<string | null>(null);

  protected readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    description: ['', [Validators.maxLength(1500)]],
  });

  constructor() {
    this.workspaces.getMine().subscribe({
      next: (result) => {
        this.items.set(result.response ?? []);
        this.loading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage.set(getErrorMessage(error));
        this.loading.set(false);
      },
    });
  }

  protected create(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving.set(true);
    this.formError.set(null);

    const { name, description } = this.form.getRawValue();

    this.workspaces.create({ name, description: description || null }).subscribe({
      next: (result) => {
        const created = result.response!;
        this.items.update((list) => [...list, created].sort((a, b) => a.name.localeCompare(b.name, 'tr')));
        this.form.reset();
        this.saving.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.formError.set(getErrorMessage(error));
        this.saving.set(false);
      },
    });
  }
}
