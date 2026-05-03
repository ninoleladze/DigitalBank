export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  phoneNumber?: string;
}

export interface AuthResponse {
  status: number;
  message: string | null;
  value: string | null;
}

export interface VerifyEmailRequest {
  email: string;
  code: string;
}

export interface JwtPayload {
  sub: string;
  email: string;
  name: string;
  role: string;
  firstName: string;
  lastName: string;
  exp: number;
}
