import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { errorMessage } from '../errors';
import { Tool } from '../models';
import { AuthService } from '../services/auth.service';
import { ToolService } from '../services/tool.service';

@Component({
  selector: 'app-tool-list',
  imports: [RouterLink],
  template: `
    <section class="header">
      <div>
        <h1>{{ isAdmin() ? 'Kelola Automation Tools' : 'Tools Saya' }}</h1>
        <p class="muted">
          {{ isAdmin() ? 'Admin melihat semua tool, termasuk yang nonaktif.' : 'Tool yang sudah diberi akses oleh admin.' }}
        </p>
      </div>
      @if (isAdmin()) {
        <a class="button" routerLink="/tools/new">+ Tambah tool</a>
      }
    </section>

    @if (message()) {
      <p class="alert" [class.success]="success()">{{ message() }}</p>
    }

    @if (loading()) {
      <p class="muted">Memuat data...</p>
    } @else if (tools().length === 0) {
      <p class="card muted">Belum ada tool yang bisa kamu pakai. Minta admin untuk memberi akses.</p>
    } @else {
      @for (group of groups(); track group.category) {
        <h2>{{ group.category }}</h2>
        <div class="grid">
          @for (t of group.tools; track t.id) {
            <article class="card tool" [class.inactive]="!t.isActive">
              <h3>
                <a [routerLink]="['/tools', t.id]">{{ t.name }}</a>
                @if (!t.isActive) {
                  <span class="badge">Nonaktif</span>
                }
              </h3>
              <p class="muted">{{ t.description ?? '-' }}</p>
              <div class="actions">
                <a [href]="t.url" target="_blank" rel="noopener">Buka tool</a>
                @if (isAdmin()) {
                  <a [routerLink]="['/tools', t.id, 'edit']">Edit</a>
                  <button class="danger" (click)="remove(t)">Hapus</button>
                }
              </div>
            </article>
          }
        </div>
      }
    }
  `
})
export class ToolListPage implements OnInit {
  private auth = inject(AuthService);
  private toolService = inject(ToolService);

  tools = signal<Tool[]>([]);
  loading = signal(true);
  message = signal('');
  success = signal(false);

  isAdmin = computed(() => this.auth.role() === 'Admin');

  groups = computed(() => {
    const map = new Map<string, Tool[]>();
    for (const t of this.tools()) {
      map.set(t.category, [...(map.get(t.category) ?? []), t]);
    }
    return [...map].map(([category, tools]) => ({ category, tools }));
  });

  ngOnInit(): void {
    this.toolService.getAll().subscribe({
      next: data => {
        this.tools.set(data);
        this.loading.set(false);
      },
      error: (err: HttpErrorResponse) => {
        this.loading.set(false);
        this.success.set(false);
        this.message.set(errorMessage(err));
      }
    });
  }

  remove(tool: Tool): void {
    if (!confirm(`Hapus tool "${tool.name}"? Hak akses user ke tool ini ikut terhapus.`)) return;

    this.toolService.delete(tool.id).subscribe({
      next: () => {
        this.tools.update(list => list.filter(t => t.id !== tool.id));
        this.success.set(true);
        this.message.set(`Tool "${tool.name}" dihapus.`);
      },
      error: (err: HttpErrorResponse) => {
        this.success.set(false);
        this.message.set(errorMessage(err));
      }
    });
  }
}
