import { CommonModule } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { Paddle } from './models';
import { PaddleDataService } from './paddle-data.service';

@Component({
  selector: 'app-paddle-list',
  imports: [CommonModule, RouterLink],
  template: `
    @if (isLoading()) {
      <p class="status-message">Loading paddles...</p>
    } @else if (errorMessage()) {
      <p class="status-message error">{{ errorMessage() }}</p>
    } @else {
      <section class="card-grid">
        @for (paddle of paddles(); track paddle.id) {
          <a class="paddle-card" [routerLink]="['/paddles', paddle.id]">
            <img [src]="paddle.imageUrl" [alt]="paddle.title" />
            <div class="paddle-card-body">
              <h2>{{ paddle.title }}</h2>
              <p>{{ paddle.description }}</p>
            </div>
          </a>
        }
      </section>
    }
  `,
  styles: `
    .card-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
      gap: 1.5rem;
    }

    .paddle-card {
      display: block;
      overflow: hidden;
      border-radius: 1.25rem;
      background: white;
      box-shadow: 0 20px 45px rgba(15, 23, 42, 0.08);
      text-decoration: none;
      transition:
        transform 0.2s ease,
        box-shadow 0.2s ease;
    }

    .paddle-card:hover {
      transform: translateY(-4px);
      box-shadow: 0 24px 55px rgba(37, 99, 235, 0.16);
    }

    .paddle-card img {
      display: block;
      width: 100%;
      height: 190px;
      object-fit: cover;
    }

    .paddle-card-body {
      padding: 1.25rem;
    }

    .paddle-card-body h2 {
      margin: 0 0 0.75rem;
      font-size: 1.2rem;
    }

    .paddle-card-body p {
      margin: 0;
      line-height: 1.6;
      color: #475569;
    }

    .status-message {
      padding: 1rem 0;
      font-weight: 600;
    }

    .error {
      color: #b91c1c;
    }
  `,
})
export class PaddleListComponent implements OnInit {
  private readonly paddleData = inject(PaddleDataService);

  protected readonly paddles = signal<Paddle[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal('');

  async ngOnInit(): Promise<void> {
    try {
      this.paddles.set(await firstValueFrom(this.paddleData.getPaddles()));
    } catch (error) {
      this.errorMessage.set(error instanceof Error ? error.message : 'Unable to load paddles.');
    } finally {
      this.isLoading.set(false);
    }
  }
}
