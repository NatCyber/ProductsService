export interface Product {
  id: string;
  name: string;
  description: string;
  price: number;
  colour: string;
  stockQuantity: number;
  createdAt: string;
  updatedAt: string;
}

export interface CreateProductDto {
  name: string;
  description: string;
  price: number;
  colour: string;
  stockQuantity: number;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  expiresAt: string;
}