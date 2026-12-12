import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { errorMessage } from '../errors';
import { Tool } from '../models';
import { AuthService } from '../services/auth.service';
import { ToolService } from '../services/tool.service';

@Component({
  selector: 'app-tool-detail',
  imports: [RouterLink],
  template: `
    <section class="card narrow">
      @if (tool(); as t) {
        <p class="muted">{{ t.category }}</p>
        <h1>
          {{ t.name }}
          @if (!t.isActive) {
            <span class="badge">Nonaktif</span>
          }
        </h1>
        <p>{{ t.description ?? '-' }}</p>
        <p class="muted">{{ t.url }}</p>
        <div class="row">
          <a class="button" [href]="t.url" target="_blank" rel="noopener">Buka tool</a>
          @if (auth.role() === 'Admin') {
            <a [routerLink]="['/tools', t.id, 'edit']">Edit dan atur akses</a>
          }
        </div>
      } @else if (message()) {
        <p class="alert">{{ message() }}</p>
      } @else {
        <p class="muted">Memuat data...</p>
      }
      <p><a routerLink="/tools">Kembali ke daftar tool</a></p>
    </section>
  `
})
export class ToolDetailPage implements OnInit {
  protected auth = inject(AuthService);
  private route = inject(ActivatedRoute);
  private toolService = inject(ToolService);

  tool = signal<Tool | null>(null);
  message = signal('');

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.toolService.getById(id).subscribe({
      next: t => this.tool.set(t),
      error: (err: HttpErrorResponse) => this.message.set(errorMessage(err))
    });
  }
}
