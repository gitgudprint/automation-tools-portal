import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { errorMessage, fieldErrors } from '../errors';
import { ToolAccess } from '../models';
import { ToolService } from '../services/tool.service';

@Component({
  selector: 'app-tool-form',
  imports: [ReactiveFormsModule, RouterLink, DatePipe],
  template: `
    <section class="card narrow">
      <h1>{{ id ? 'Edit Tool' : 'Tambah Tool' }}</h1>

      @if (message()) {
        <p class="alert">{{ message() }}</p>
      }

      <form [formGroup]="form" (ngSubmit)="save()" novalidate>
        <label>
          Nama tool
          <input formControlName="name" />
        </label>
        @if (invalid('name')) {
          <small class="error">Nama wajib diisi, 3 sampai 100 karakter.</small>
        }
        @for (e of serverErrors()['Name'] ?? []; track e) {
          <small class="error">{{ e }}</small>
        }

        <label>
          Deskripsi
          <textarea formControlName="description" rows="3"></textarea>
        </label>
        @for (e of serverErrors()['Description'] ?? []; track e) {
          <small class="error">{{ e }}</small>
        }

        <label>
          Kategori
          <input formControlName="category" placeholder="misalnya Training, Dokumen, Event" />
        </label>
        @if (invalid('category')) {
          <small class="error">Kategori wajib diisi.</small>
        }
        @for (e of serverErrors()['Category'] ?? []; track e) {
          <small class="error">{{ e }}</small>
        }

        <label>
          URL tool
          <input formControlName="url" placeholder="https://..." />
        </label>
        @if (invalid('url')) {
          <small class="error">URL wajib diisi.</small>
        }
        @for (e of serverErrors()['Url'] ?? []; track e) {
          <small class="error">{{ e }}</small>
        }

        <label>
          Urutan dalam kategori
          <input type="number" formControlName="sortOrder" />
        </label>
        @if (invalid('sortOrder')) {
          <small class="error">Urutan harus bilangan bulat 0 sampai 999.</small>
        }
        @for (e of serverErrors()['SortOrder'] ?? []; track e) {
          <small class="error">{{ e }}</small>
        }

        <label class="check">
          <input type="checkbox" formControlName="isActive" />
          Aktif (tampil untuk user yang punya akses)
        </label>

        <div class="row">
          <button type="submit" [disabled]="saving()">{{ saving() ? 'Menyimpan...' : 'Simpan' }}</button>
          <a routerLink="/tools">Batal</a>
        </div>
      </form>
    </section>

    @if (id) {
      <section class="card narrow">
        <h2>Hak akses</h2>
        <p class="muted">User di bawah ini bisa melihat dan membuka tool ini.</p>

        @if (accessMessage()) {
          <p class="alert" [class.success]="accessSuccess()">{{ accessMessage() }}</p>
        }

        @if (accesses().length === 0) {
          <p class="muted">Belum ada user yang diberi akses.</p>
        } @else {
          <ul class="access-list">
            @for (a of accesses(); track a.userId) {
              <li>
                <span>{{ a.username }} <small class="muted">sejak {{ a.grantedAt | date: 'd MMM y' }}</small></span>
                <button class="danger" (click)="revoke(a)" [disabled]="accessBusy()">Cabut</button>
              </li>
            }
          </ul>
        }

        <div class="row">
          <input [formControl]="newUsername" placeholder="username" />
          <button (click)="grant()" [disabled]="accessBusy()">Beri akses</button>
        </div>
      </section>
    }
  `
})
export class ToolFormPage implements OnInit {
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private toolService = inject(ToolService);

  id = Number(this.route.snapshot.paramMap.get('id') ?? 0);
  saving = signal(false);
  message = signal('');
  serverErrors = signal<Record<string, string[] | undefined>>({});

  accesses = signal<ToolAccess[]>([]);
  accessMessage = signal('');
  accessSuccess = signal(false);
  accessBusy = signal(false);
  newUsername = new FormControl('', { nonNullable: true });

  form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(100)]],
    description: [''],
    category: ['', Validators.required],
    url: ['', Validators.required],
    sortOrder: [0, [Validators.required, Validators.min(0), Validators.max(999), Validators.pattern('^[0-9]+$')]],
    isActive: [true]
  });

  ngOnInit(): void {
    if (this.route.snapshot.paramMap.has('id') && !(Number.isInteger(this.id) && this.id > 0)) {
      this.router.navigate(['/tools']);
      return;
    }
    if (!this.id) return;

    this.toolService.getById(this.id).subscribe({
      next: t => this.form.patchValue({ ...t, description: t.description ?? '' }),
      error: (err: HttpErrorResponse) => this.message.set(errorMessage(err))
    });
    this.toolService.getAccess(this.id).subscribe({
      next: list => this.accesses.set(list),
      error: (err: HttpErrorResponse) => this.accessMessage.set(errorMessage(err))
    });
  }

  invalid(field: 'name' | 'category' | 'url' | 'sortOrder'): boolean {
    const c = this.form.controls[field];
    return c.invalid && (c.touched || c.dirty);
  }

  save(): void {
    this.serverErrors.set({});
    this.message.set('');

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const v = this.form.getRawValue();
    const data = { ...v, description: v.description || null };

    this.saving.set(true);
    const request = this.id ? this.toolService.update(this.id, data) : this.toolService.create(data);

    request.subscribe({
      next: () => this.router.navigate(['/tools']),
      error: (err: HttpErrorResponse) => {
        this.saving.set(false);
        this.message.set(errorMessage(err));
        this.serverErrors.set(fieldErrors(err));
      }
    });
  }

  grant(): void {
    const username = this.newUsername.value.trim();
    if (!this.id || !username) return;

    this.accessBusy.set(true);
    this.toolService.grantAccess(this.id, username).subscribe({
      next: a => {
        this.accessBusy.set(false);
        this.accesses.update(list => [...list, a]);
        this.newUsername.reset();
        this.accessSuccess.set(true);
        this.accessMessage.set(`Akses diberikan ke ${a.username}.`);
      },
      error: (err: HttpErrorResponse) => {
        this.accessBusy.set(false);
        this.accessSuccess.set(false);
        this.accessMessage.set(errorMessage(err));
      }
    });
  }

  revoke(access: ToolAccess): void {
    if (!this.id) return;

    this.accessBusy.set(true);
    this.toolService.revokeAccess(this.id, access.userId).subscribe({
      next: () => {
        this.accessBusy.set(false);
        this.accesses.update(list => list.filter(a => a.userId !== access.userId));
        this.accessSuccess.set(true);
        this.accessMessage.set(`Akses ${access.username} dicabut.`);
      },
      error: (err: HttpErrorResponse) => {
        this.accessBusy.set(false);
        this.accessSuccess.set(false);
        this.accessMessage.set(errorMessage(err));
      }
    });
  }
}
