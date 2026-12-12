import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { errorMessage, fieldErrors } from '../errors';
import { AuthService } from '../services/auth.service';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule],
  template: `
    <section class="card narrow">
      <h1>{{ mode() === 'login' ? 'Login' : 'Daftar akun' }}</h1>

      @if (expired) {
        <p class="alert">Sesi kamu sudah habis, silakan login lagi.</p>
      }
      @if (message()) {
        <p class="alert" [class.success]="success()">{{ message() }}</p>
      }

      <form [formGroup]="form" (ngSubmit)="submit()">
        <label>
          Username
          <input formControlName="username" autocomplete="username" />
        </label>
        @if (invalid('username')) {
          <small class="error">Username wajib diisi.</small>
        }
        @for (e of serverErrors()['Username'] ?? []; track e) {
          <small class="error">{{ e }}</small>
        }

        <label>
          Password
          <input type="password" formControlName="password" autocomplete="current-password" />
        </label>
        @if (invalid('password')) {
          <small class="error">Password wajib diisi{{ mode() === 'register' ? ', minimal 8 karakter' : '' }}.</small>
        }
        @for (e of serverErrors()['Password'] ?? []; track e) {
          <small class="error">{{ e }}</small>
        }

        <button type="submit" [disabled]="loading()">
          {{ loading() ? 'Memproses...' : mode() === 'login' ? 'Login' : 'Daftar' }}
        </button>
      </form>

      <p class="muted">
        @if (mode() === 'login') {
          Belum punya akun? <a href="" (click)="switchMode($event)">Daftar di sini</a>
        } @else {
          Sudah punya akun? <a href="" (click)="switchMode($event)">Login</a>
        }
      </p>
    </section>
  `
})
export class LoginPage {
  private fb = inject(FormBuilder);
  private auth = inject(AuthService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  expired = this.route.snapshot.queryParamMap.has('expired');
  mode = signal<'login' | 'register'>('login');
  loading = signal(false);
  message = signal('');
  success = signal(false);
  serverErrors = signal<Record<string, string[] | undefined>>({});

  form = this.fb.nonNullable.group({
    username: ['', Validators.required],
    password: ['', Validators.required]
  });

  invalid(field: 'username' | 'password'): boolean {
    const c = this.form.controls[field];
    return c.invalid && (c.touched || c.dirty);
  }

  switchMode(event: Event): void {
    event.preventDefault();
    this.message.set('');
    this.serverErrors.set({});
    this.setMode(this.mode() === 'login' ? 'register' : 'login');
  }

  private setMode(mode: 'login' | 'register'): void {
    this.mode.set(mode);
    const pw = this.form.controls.password;
    pw.setValidators(mode === 'register' ? [Validators.required, Validators.minLength(8)] : Validators.required);
    pw.updateValueAndValidity();
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { username, password } = this.form.getRawValue();
    this.loading.set(true);
    this.message.set('');
    this.serverErrors.set({});

    if (this.mode() === 'register') {
      this.auth.register(username, password).subscribe({
        next: () => {
          this.loading.set(false);
          this.success.set(true);
          this.message.set('Akun berhasil dibuat. Silakan login.');
          this.setMode('login');
          this.form.controls.password.reset('');
        },
        error: (err: HttpErrorResponse) => this.showError(err)
      });
      return;
    }

    this.auth.login(username, password).subscribe({
      next: () => {
        const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl') ?? '/tools';
        this.router.navigateByUrl(returnUrl);
      },
      error: (err: HttpErrorResponse) => this.showError(err)
    });
  }

  private showError(err: HttpErrorResponse): void {
    this.loading.set(false);
    this.success.set(false);
    this.message.set(errorMessage(err));
    this.serverErrors.set(fieldErrors(err));
  }
}
