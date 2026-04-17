import { CommonModule } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { PaddleDetail } from './models';
import { PaddleDataService } from './paddle-data.service';

@Component({
  selector: 'app-paddle-detail',
  imports: [CommonModule, RouterLink],
  template: `
    <a class="back-link" routerLink="/">&larr; Back to paddle list</a>

    @if (isLoading()) {
      <p class="status-message">Loading paddle details...</p>
    } @else if (errorMessage()) {
      <p class="status-message error">{{ errorMessage() }}</p>
    } @else if (detail(); as detail) {
      <section class="detail-layout">
        <div class="detail-media">
          <img [src]="detail.paddle.imageUrl" [alt]="detail.paddle.title" />
        </div>

        <div class="detail-copy">
          <p class="eyebrow">Shared SQLite detail view</p>
          <h2>{{ detail.paddle.title }}</h2>
          <p>{{ detail.paddle.description }}</p>
        </div>
      </section>

      <section class="review-section">
        <h3>Reviews</h3>

        @for (review of detail.reviews; track review.id) {
          <article class="review-card">
            <div class="review-header">
              <strong>{{ review.reviewerName }}</strong>
              <span>{{ review.rating }}/5</span>
            </div>
            <p>{{ review.comment }}</p>
          </article>
        }
      </section>
    }
  `,
  styles: `
    .back-link {
      display: inline-block;
      margin-bottom: 1rem;
      font-weight: 600;
      text-decoration: none;
    }

    .eyebrow {
      margin: 0 0 0.75rem;
      font-size: 0.85rem;
      font-weight: 700;
      letter-spacing: 0.08em;
      text-transform: uppercase;
      color: #2563eb;
    }

    .detail-layout {
      display: grid;
      grid-template-columns: minmax(0, 430px) minmax(0, 1fr);
      gap: 2rem;
      margin-bottom: 2rem;
    }

    .detail-media,
    .detail-copy,
    .review-card {
      border-radius: 1.25rem;
      background: white;
      box-shadow: 0 20px 45px rgba(15, 23, 42, 0.08);
    }

    .detail-media {
      overflow: hidden;
    }

    .detail-media img {
      display: block;
      width: 100%;
      height: 100%;
      min-height: 320px;
      object-fit: cover;
    }

    .detail-copy {
      padding: 1.75rem;
    }

    .detail-copy h2 {
      margin: 0 0 1rem;
      font-size: 2rem;
    }

    .detail-copy p:last-child {
      margin: 0;
      line-height: 1.7;
      color: #475569;
    }

    .review-section {
      display: grid;
      gap: 1rem;
      margin-bottom: 2rem;
    }

    .review-card {
      padding: 1.25rem;
    }

    .review-header {
      display: flex;
      justify-content: space-between;
      margin-bottom: 0.75rem;
    }

    .status-message {
      padding: 1rem 0;
      font-weight: 600;
    }

    .error {
      color: #b91c1c;
    }

    @media (max-width: 900px) {
      .detail-layout {
        grid-template-columns: 1fr;
      }
    }
  `,
})
export class PaddleDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly paddleData = inject(PaddleDataService);

  protected readonly detail = signal<PaddleDetail | null>(null);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal('');

  async ngOnInit(): Promise<void> {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (!Number.isFinite(id)) {
      this.errorMessage.set('Invalid paddle id.');
      this.isLoading.set(false);
      return;
    }

    try {
      this.detail.set(await firstValueFrom(this.paddleData.getPaddle(id)));
    } catch (error) {
      this.errorMessage.set(
        error instanceof Error ? error.message : 'Unable to load paddle details.',
      );
    } finally {
      this.isLoading.set(false);
    }
  }
}
