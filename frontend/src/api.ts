import axios from "axios";
import type { Product, CreateProductDto, LoginRequest, LoginResponse } from "./types";

const api = axios.create({
  baseURL: "/api",
});

api.interceptors.request.use((config) => {
  const token = localStorage.getItem("token");
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem("token");
      window.location.href = "/login";
    }
    return Promise.reject(error);
  }
);

export const productsApi = {
  getAll: async (): Promise<Product[]> => {
    const response = await api.get<Product[]>("/products");
    return response.data;
  },

  getByColour: async (colour: string): Promise<Product[]> => {
    const response = await api.get<Product[]>(`/products/colour/${colour}`);
    return response.data;
  },

  create: async (product: CreateProductDto): Promise<string> => {
    const response = await api.post<string>("/products", product);
    return response.data;
  },
};

export const authApi = {
  login: async (credentials: LoginRequest): Promise<LoginResponse> => {
    const response = await api.post<LoginResponse>("/auth/login", credentials);
    return response.data;
  },
};

export const healthApi = {
  check: async (): Promise<{ status: string }> => {
    const response = await axios.get<{ status: string }>("/health");
    return response.data;
  },
};