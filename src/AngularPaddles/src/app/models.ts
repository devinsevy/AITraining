export interface Paddle {
  id: number;
  title: string;
  description: string;
  imageUrl: string;
}

export interface PaddleReview {
  id: number;
  paddleId: number;
  reviewerName: string;
  rating: number;
  comment: string;
}

export interface PaddleDetail {
  paddle: Paddle;
  reviews: PaddleReview[];
}
