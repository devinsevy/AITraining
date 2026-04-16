import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Paddle, PaddleDetail } from './models';

@Injectable({ providedIn: 'root' })
export class PaddleDataService {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = 'http://localhost:5051/api';

  getPaddles() {
    return this.http.get<Paddle[]>(`${this.apiBaseUrl}/paddles`);
  }

  getPaddle(id: number) {
    return this.http.get<PaddleDetail>(`${this.apiBaseUrl}/paddles/${id}`);
  }
}
