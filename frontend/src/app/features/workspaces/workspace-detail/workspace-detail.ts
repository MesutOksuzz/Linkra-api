import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { WorkspaceDetailResponse, WorkspaceMemberResponse } from '../../../core/models/workspace.models';
import { Auth } from '../../../core/services/auth';
import { Workspaces } from '../../../core/services/workspaces';
import { getErrorMessage } from '../../../core/utils/error-message';

@Component({
  imports: [DatePipe, ReactiveFormsModule, RouterLink],
  selector: 'app-workspace-detail',
  styleUrl: './workspace-detail.css',
  templateUrl: './workspace-detail.html',
})
export class WorkspaceDetail {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly workspaces = inject(Workspaces);
  private readonly auth = inject(Auth);

  private readonly workspaceId = this.route.snapshot.paramMap.get('id')!;

  protected readonly loading = signal(true);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly detail = signal<WorkspaceDetailResponse | null>(null);
  protected readonly members = signal<WorkspaceMemberResponse[]>([]);

  protected readonly isOwner = computed(() => this.detail()?.myRole === 'Owner');
  protected readonly currentUserId = computed(() => this.auth.currentUser()?.id ?? null);

  protected readonly adding = signal(false);
  protected readonly memberError = signal<string | null>(null);
  protected readonly memberSuccess = signal<string | null>(null);
  protected readonly removingUserId = signal<string | null>(null);

  protected readonly memberForm = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email, Validators.maxLength(100)]],
  });

  constructor() {
    forkJoin({
      detail: this.workspaces.getById(this.workspaceId),
      members: this.workspaces.getMembers(this.workspaceId),
    }).subscribe({
      next: ({ detail, members }) => {
        this.detail.set(detail.response ?? null);
        this.members.set(members.response ?? []);
        this.loading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage.set(getErrorMessage(error));
        this.loading.set(false);
      },
    });
  }

  protected addMember(): void {
    if (this.memberForm.invalid) {
      this.memberForm.markAllAsTouched();
      return;
    }

    this.adding.set(true);
    this.memberError.set(null);
    this.memberSuccess.set(null);

    this.workspaces.addMember(this.workspaceId, this.memberForm.getRawValue()).subscribe({
      next: (result) => {
        const member = result.response!;
        this.members.update((list) => this.sortMembers([...list, member]));
        this.detail.update((d) => (d ? { ...d, memberCount: d.memberCount + 1 } : d));
        this.memberSuccess.set(`${member.firstName} ${member.lastName} workspace'e eklendi.`);
        this.memberForm.reset();
        this.adding.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.memberError.set(getErrorMessage(error));
        this.adding.set(false);
      },
    });
  }

  protected removeMember(member: WorkspaceMemberResponse): void {
    if (!confirm(`${member.firstName} ${member.lastName} workspace'ten çıkarılsın mı?`)) {
      return;
    }

    this.removingUserId.set(member.userId);
    this.memberError.set(null);
    this.memberSuccess.set(null);

    this.workspaces.removeMember(this.workspaceId, member.userId).subscribe({
      next: () => {
        this.members.update((list) => list.filter((m) => m.userId !== member.userId));
        this.detail.update((d) => (d ? { ...d, memberCount: d.memberCount - 1 } : d));
        this.memberSuccess.set(`${member.firstName} ${member.lastName} workspace'ten çıkarıldı.`);
        this.removingUserId.set(null);
      },
      error: (error: HttpErrorResponse) => {
        this.memberError.set(getErrorMessage(error));
        this.removingUserId.set(null);
      },
    });
  }

  private sortMembers(list: WorkspaceMemberResponse[]): WorkspaceMemberResponse[] {
    return list.sort((a, b) => {
      if (a.role !== b.role) {
        return a.role === 'Owner' ? -1 : 1;
      }
      return `${a.firstName} ${a.lastName}`.localeCompare(`${b.firstName} ${b.lastName}`, 'tr');
    });
  }
}
