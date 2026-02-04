export interface AuthResponse {
  isSuccess: boolean;
  message: string;
  token: string;
  fullName: string;
  role: string;
}

export interface User {
  fullName: string;
  email: string;
  role: string;
}
