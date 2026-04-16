import { Routes } from '@angular/router';
import { PaddleDetailComponent } from './paddle-detail.component';
import { PaddleListComponent } from './paddle-list.component';

export const routes: Routes = [
  {
    path: '',
    component: PaddleListComponent,
  },
  {
    path: 'paddles/:id',
    component: PaddleDetailComponent,
  },
];
