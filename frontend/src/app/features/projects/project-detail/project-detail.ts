import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ProjectDetailResponse } from '../../../core/models/project.models';
import { Projects } from '../../../core/services/projects';
import { getErrorMessage } from '../../../core/utils/error-message';
import { PROJECT_CODE_PATTERN } from '../../../core/utils/project-code';

@Component({
  imports: [DatePipe, ReactiveFormsModule, RouterLink],
  selector: 'app-project-detail',
  styleUrl: './project-detail.css',
  templateUrl: './project-detail.html',
})
export class ProjectDetail {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly projects = inject(Projects);

  private readonly projectId = this.route.snapshot.paramMap.get('id')!;

  protected readonly loading = signal(true);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly project = signal<ProjectDetailResponse | null>(null);
  protected readonly isOwner = computed(() => this.project()?.myRole === 'Owner');

  protected readonly editing = signal(false);
  protected readonly saving = signal(false);
  protected readonly formError = signal<string | null>(null);
  protected readonly successMessage = signal<string | null>(null);

  protected readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    code: ['', [Validators.required, Validators.pattern(PROJECT_CODE_PATTERN)]],
    description: ['', [Validators.maxLength(1500)]],
  });

  constructor() {
    this.projects.getById(this.projectId).subscribe({
      next: (result) => {
        this.project.set(result.response ?? null);
        this.loading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage.set(getErrorMessage(error));
        this.loading.set(false);
      },
    });
  }

  protected startEdit(): void {
    const p = this.project();
    if (!p) {
      return;
    }

    this.form.setValue({ name: p.name, code: p.code, description: p.description ?? '' });
    this.formError.set(null);
    this.successMessage.set(null);
    this.editing.set(true);
  }

  protected cancelEdit(): void {
    this.editing.set(false);
    this.formError.set(null);
  }

  protected save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving.set(true);
    this.formError.set(null);

    const { name, code, description } = this.form.getRawValue();

    this.projects.update(this.projectId, { name, code, description: description || null }).subscribe({
      next: (result) => {
        this.project.set(result.response!);
        this.successMessage.set('Proje güncellendi.');
        this.editing.set(false);
        this.saving.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.formError.set(getErrorMessage(error));
        this.saving.set(false);
      },
    });
  }
}
