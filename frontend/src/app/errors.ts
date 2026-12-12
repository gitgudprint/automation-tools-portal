import { HttpErrorResponse } from '@angular/common/http';
import { ProblemDetails } from './models';

export function errorMessage(err: HttpErrorResponse): string {
  if (err.status === 0) {
    return 'Tidak bisa terhubung ke server. Pastikan backend sudah jalan di http://localhost:5139.';
  }
  const problem = err.error as ProblemDetails | null;
  if (problem?.errors) return problem.title ?? 'Data tidak valid.';
  return problem?.detail ?? problem?.title ?? `Terjadi kesalahan (status ${err.status}).`;
}

export function fieldErrors(err: HttpErrorResponse): Record<string, string[]> {
  const problem = err.error as ProblemDetails | null;
  return problem?.errors ?? {};
}
